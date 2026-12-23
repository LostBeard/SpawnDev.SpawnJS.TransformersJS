using SpawnDev.SpawnJS.JSObjects;
using SpawnDev.UnitTesting;
using System.Text.Json;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.UnitTests
{
    public class TextGenerationTests : TestBase
    {
        const string Llama = "hf-internal-testing/tiny-random-LlamaForCausalLM";
        static readonly ChatMessage[] Chat = [ChatMessage.System("a"), ChatMessage.User("b")];

        [TestMethod(Timeout = ModelTimeout)]
        public async Task PipelineText()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TextGenerationPipeline(Llama, Fp32);
            Equal("helloerdingsdelete mely", (await pipe.Call("hello", new() { MaxNewTokens = 3 })).Single().GeneratedText);
            Equal("erdingsdelete mely", (await pipe.Call("hello", new() { MaxNewTokens = 3, ReturnFullText = false })).Single().GeneratedText);
            Equal("helloerdingsdelete mely", (await pipe.Call(["hello"], new() { MaxNewTokens = 3 })).Single().Single().GeneratedText);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task PipelineChat()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TextGenerationPipeline(Llama, Fp32);
            var output = (await pipe.Call(Chat, new() { MaxNewTokens = 3 })).Single();
            SequenceEqual(["system", "user", "assistant"], output.GeneratedText.Select(x => x.Role));
            Equal("a", output.GeneratedText[0].Text);
            Equal(" Southern abund Load", output.Reply!.Text);

            var batch = await pipe.Call(new[] { Chat }, new() { MaxNewTokens = 3 });
            Equal(" Southern abund Load", batch.Single().Single().Reply!.Text);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task PipelineStream()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TextGenerationPipeline(Llama, Fp32);
            var pieces = new List<string>();
            await foreach (var text in pipe.Stream(Chat, new() { MaxNewTokens = 3 })) pieces.Add(text);
            // no space at the start, unlike the result of Call: the streamer of Transformers.js decodes the new tokens without the prompt
            Equal("Southern abund Load", string.Concat(pieces));
            True(pieces.Count > 1, $"the text came in {pieces.Count} pieces");

            pieces.Clear();
            await foreach (var text in pipe.Stream("hello", new() { MaxNewTokens = 3 })) pieces.Add(text);
            Equal("erdingsdelete mely", string.Concat(pieces));

            // the same options object can be used again: Stream does not change it
            var options = new TextGenerationOptions { MaxNewTokens = 3 };
            await foreach (var _ in pipe.Stream("hello", options)) { }
            True(options.Streamer == null && options.StoppingCriteria == null, "the options were changed");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task PipelineStreamCancel()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TextGenerationPipeline(Llama, Fp32);
            using var cancel = new CancellationTokenSource();
            var tokens = 0;
            await ThrowsAsync<OperationCanceledException>(async () =>
            {
                await foreach (var _ in pipe.Stream("hello", new() { MaxNewTokens = 500 }, cancel.Token))
                {
                    if (++tokens == 2) cancel.Cancel();
                }
            });
            Equal(2, tokens, "pieces before cancel");

            // leaving the loop stops the generation, and the pipeline still works
            await foreach (var _ in pipe.Stream("hello", new() { MaxNewTokens = 500 })) break;
            Equal("helloerdingsdelete mely", (await pipe.Call("hello", new() { MaxNewTokens = 3 })).Single().GeneratedText);

            using var streamer = new TextStreamer(pipe.Tokenizer!, new());
            await ThrowsAsync<ArgumentException>(async () => { await foreach (var _ in pipe.Stream("hello", new() { Streamer = streamer })) { } });
        }

        static async Task<long[]> Generate(PreTrainedModel model, PreTrainedTokenizer tokenizer, GenerationOptions? options = null)
        {
            using var inputs = tokenizer.Call("hello");
            using var output = await model.Generate(inputs, options);
            return output.ToArray<long>();
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task GenerateDecoderOnly()
        {
            await using var model = await AutoModelForCausalLM.FromPretrained(Llama, Fp32);
            using var tokenizer = await AutoTokenizer.FromPretrained(Llama);
            Equal(20, (await Generate(model, tokenizer)).Length, "default length");
            Equal(7, (await Generate(model, tokenizer, new() { MaxNewTokens = 5 })).Length);
            long[] expected = [1, 22172, 31583, 18824, 16621, 8136, 16012];
            SequenceEqual(expected, await Generate(model, tokenizer, new() { EosTokenId = new[] { 18547, 16012 }, MinLength = 4 }), "MinLength");
            SequenceEqual(expected, await Generate(model, tokenizer, new() { EosTokenId = new[] { 18547, 16012 }, MinNewTokens = 2 }), "MinNewTokens");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task GenerateEncoderDecoder()
        {
            const string modelId = "hf-internal-testing/tiny-random-T5ForConditionalGeneration";
            await using var model = await AutoModelForSeq2SeqLM.FromPretrained(modelId, Fp32);
            using var tokenizer = await AutoTokenizer.FromPretrained(modelId);
            using var config = model.Config;
            True(config.IsEncoderDecoder, "IsEncoderDecoder");
            Equal(6, (await Generate(model, tokenizer, new() { MaxNewTokens = 5 })).Length);
            SequenceEqual([0, 11924, 11924, 11924, 11924], await Generate(model, tokenizer, new() { EosTokenId = 0, MinLength = 3, MaxLength = 5 }));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task GenerateSampledWithSeed()
        {
            using var transformers = await Transformers.Init();
            await using var model = await AutoModelForCausalLM.FromPretrained(Llama, Fp32);
            using var tokenizer = await AutoTokenizer.FromPretrained(Llama);
            var options = new GenerationOptions { DoSample = true, MaxNewTokens = 10 };
            transformers.SetSeed(42);
            SequenceEqual([1, 22172, 28220, 5345, 27342, 14352, 24712, 19249, 24075, 19934, 8678, 30868], await Generate(model, tokenizer, options), "seed 42");
            transformers.SetSeed(123);
            SequenceEqual([1, 22172, 10131, 867, 12403, 24755, 16382, 21742, 24662, 19120, 22952, 945], await Generate(model, tokenizer, options), "seed 123");
            transformers.SetSeed(null);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task StoppingCriteriaKinds()
        {
            await using var model = await AutoModelForCausalLM.FromPretrained(Llama, Fp32);
            using var tokenizer = await AutoTokenizer.FromPretrained(Llama);

            var calls = new List<long[]>();
            using var custom = new StoppingCriteria(ids => { calls.Add(ids); return ids.Length >= 3; });
            Equal(3, (await Generate(model, tokenizer, new() { MaxNewTokens = 5, StoppingCriteria = custom })).Length, "custom");
            SequenceEqual([1, 22172, 18547], calls.Single());

            using var maxLength = new MaxLengthCriteria(4);
            Equal(4, (await Generate(model, tokenizer, new() { MaxNewTokens = 5, StoppingCriteria = maxLength })).Length, "MaxLengthCriteria");

            using var eos = new EosTokenCriteria(8143);
            Equal(4, (await Generate(model, tokenizer, new() { MaxNewTokens = 5, StoppingCriteria = new StoppingCriteria[] { eos, maxLength } })).Length, "EosTokenCriteria in an array");

            using var list = new StoppingCriteriaList();
            using var interrupt = new InterruptableStoppingCriteria();
            list.Push(interrupt);
            interrupt.Interrupt();
            True(interrupt.Interrupted, "Interrupted");
            Equal(3, (await Generate(model, tokenizer, new() { MaxNewTokens = 5, StoppingCriteria = list })).Length, "interrupted");
            interrupt.Reset();
            Equal(7, (await Generate(model, tokenizer, new() { MaxNewTokens = 5, StoppingCriteria = list })).Length, "after Reset");

            using var failing = new StoppingCriteria(_ => throw new Exception("expected by the test"));
            Equal(3, (await Generate(model, tokenizer, new() { MaxNewTokens = 5, StoppingCriteria = failing })).Length, "a function that throws stops the generation");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task CustomLogitsProcessor()
        {
            await using var model = await AutoModelForCausalLM.FromPretrained(Llama, Fp32);
            using var tokenizer = await AutoTokenizer.FromPretrained(Llama);
            var lengths = new List<int>();
            var vocabulary = 0;
            using var processor = new LogitsProcessor((ids, logits) =>
            {
                lengths.Add(ids.Single().Length);
                vocabulary = logits.Dims[^1];
                using var data = logits.GetData<Float32Array>();
                data[12199] = 1000; // "hello"
            });
            var output = await Generate(model, tokenizer, new() { MaxNewTokens = 3, LogitsProcessor = [processor] });
            SequenceEqual([1, 22172, 12199, 12199, 12199], output);
            SequenceEqual([2, 3, 4], lengths);
            Equal(32000, vocabulary);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task TextStreamerPieces()
        {
            using var transformers = await Transformers.Init();
            await using var model = await AutoModelForCausalLM.FromPretrained(Llama, Fp32);
            using var tokenizer = await AutoTokenizer.FromPretrained(Llama);
            var pieces = new List<string>();
            var tokens = new List<long>();
            using var streamer = new TextStreamer(tokenizer, new() { OnText = pieces.Add, OnTokens = tokens.AddRange, SkipSpecialTokens = true });
            long[] expected = [1, 22172, 18547, 8143, 22202, 9456, 17213, 15330, 26591, 15721];
            SequenceEqual(expected, await Generate(model, tokenizer, new() { MaxLength = 10, Streamer = streamer }));
            SequenceEqual(["hello", "erdingsdelete ", "melytabular ", "Stadiumoba ", "alcune ", "drug"], pieces);
            SequenceEqual(expected, tokens);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task PastKeyValues()
        {
            await using var model = await AutoModelForCausalLM.FromPretrained(Llama, Fp32);
            using var tokenizer = await AutoTokenizer.FromPretrained(Llama);
            using var first = tokenizer.Call("1");
            using var output = await model.GenerateOutput(first, new() { MaxNewTokens = 5 });
            await using var cache = output.PastKeyValues!;
            True(cache.SequenceLength > 0, "SequenceLength");
            using var sequences = output.Sequences;
            var text = tokenizer.BatchDecode(sequences).Single();
            using var next = tokenizer.Call(text + "2", new() { AddSpecialTokens = false });
            using var generated = await model.Generate(next, new() { PastKeyValues = cache, MaxNewTokens = 3 });
            SequenceEqual([1, 259, 29896, 24959, 22063, 17192, 12189, 22468, 29906, 3399, 24823, 26470], generated.ToArray<long>());

            await using var empty = new DynamicCache();
            Equal(0, empty.SequenceLength);
            Throws<ArgumentException>(() => model.Generate(first, new() { ReturnDictInGenerate = true }));
        }

        [TestMethod]
        public async Task ChatMessageMembers()
        {
            ChatMessage message = ChatMessage.User(ChatContent.Image, "What is ", "this?");
            Equal("What is this?", message.Text);
            Equal("tool", ChatMessage.Tool("5 degrees", "get_weather").Role);
            var tool = new ChatTool("get_weather", "The weather of a city", JsonDocument.Parse("""{ "type": "object", "properties": { "city": { "type": "string" } } }""").RootElement);
            // to Javascript and back
            using var js = SpawnJSRuntime.Instance.ReturnAs<ChatTool, SpawnJSObjectReference>(tool);
            Equal("string", js.Get<string>("function.parameters.properties.city.type"));
            using var jsPlain = SpawnJSRuntime.Instance.ReturnAs<ChatTool, SpawnJSObjectReference>(new ChatTool("now", "The time"));
            True(!jsPlain.Has("function.parameters"), "a function without parameters has none");
            using var jsMessage = SpawnJSRuntime.Instance.ReturnAs<ChatMessage, SpawnJSObjectReference>(message);
            Equal("image", jsMessage.Get<string>("content.0.type"));
            True(!jsMessage.Has("name") && !jsMessage.Has("tool_calls"), "members that are null are left out");
            var back = jsMessage.As<ChatMessage>();
            Equal("What is this?", back.Text);
            await Task.CompletedTask;
        }
    }
}
