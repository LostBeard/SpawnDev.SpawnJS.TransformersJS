using SpawnDev.UnitTesting;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.UnitTests
{
    public class TextPipelineTests : TestBase
    {
        [TestMethod(Timeout = ModelTimeout)]
        public async Task TextClassification()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TextClassificationPipeline("hf-internal-testing/tiny-random-BertForSequenceClassification", Fp32);
            Equal(PipelineTask.TextClassification, pipe.TaskName);

            var one = await pipe.Call("a");
            Equal(1, one.Length);
            Equal("LABEL_0", one[0].Label);
            Close(0.50769764, one[0].Score);

            var two = await pipe.Call("a", new() { TopK = 2 });
            SequenceEqual(["LABEL_0", "LABEL_1"], two.Select(x => x.Label));
            Close(0.49230239, two[1].Score);

            Equal(2, (await pipe.Call("a", new() { TopK = ClassificationOptions.All })).Length, "labels with TopK = All");

            // one array for each text, also when one label is requested
            var batch = await pipe.Call(["a", "b c"]);
            Equal(2, batch.Length);
            Equal(1, batch[1].Length);
            Close(0.50775230, batch[1][0].Score);

            var batchTwo = await pipe.Call(["a", "b c"], new() { TopK = 2 });
            Close(0.49230239, batchTwo[0][1].Score);
            Close(0.49224773, batchTwo[1][1].Score);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task TokenClassification()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TokenClassificationPipeline("hf-internal-testing/tiny-random-BertForTokenClassification", Fp32);

            var tokens = await pipe.Call("1 2 3");
            SequenceEqual(["1", "2", "3"], tokens.Select(x => x.Word));
            SequenceEqual(["LABEL_0", "LABEL_0", "LABEL_1"], tokens.Select(x => x.Entity));
            SequenceEqual([1, 2, 3], tokens.Select(x => x.Index!.Value));
            Close(0.5353687, tokens[1].Score);

            var filtered = await pipe.Call("1 2 3", new() { IgnoreLabels = ["LABEL_0"] });
            SequenceEqual(["3"], filtered.Select(x => x.Word));

            var batch = await pipe.Call(["1 2 3", "4 5"]);
            Equal(2, batch.Length);
            Close(0.5007693, batch[1][1].Score);

            var groups = await pipe.Call("1 2 3", new() { AggregationStrategy = "simple" });
            True(groups.All(x => x.EntityGroup != null && x.Entity == null && x.Index == null), "groups have EntityGroup and no Entity or Index");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task QuestionAnswering()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.QuestionAnsweringPipeline("hf-internal-testing/tiny-random-BertForQuestionAnswering", Fp32);

            var best = await pipe.Call("a", "b c");
            Equal("b", best.Answer);
            Close(0.11395697, best.Score);

            var three = await pipe.Call("a", "b c", 3);
            SequenceEqual(["b", "c", "b c"], three.Select(x => x.Answer));
            Close(0.10732574, three[2].Score);

            Equal("b", (await pipe.Call("a", "b c", 1)).Single().Answer);

            var batch = await pipe.Call(["a", "a"], ["b c", "b c"]);
            SequenceEqual(["b", "b"], batch.Select(x => x.Answer));

            var batchThree = await pipe.Call(["a", "a"], ["b c", "b c"], 3);
            SequenceEqual([3, 3], batchThree.Select(x => x.Length));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task FillMask()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.FillMaskPipeline("hf-internal-testing/tiny-random-BertForMaskedLM", Fp32);
            using var tokenizer = pipe.Tokenizer!;
            Equal("[MASK]", tokenizer.MaskToken);

            var five = await pipe.Call("a [MASK] c");
            SequenceEqual([854, 962, 933, 313, 624], five.Select(x => x.Token));
            Equal("a\u03bf c", five[0].Sequence);
            Equal("##\u03bf", five[0].TokenStr);
            Close(0.00133776, five[0].Score, 1e-6);

            var batch = await pipe.Call(["a [MASK] c", "a b [MASK] c"], new() { TopK = 2 });
            SequenceEqual([854, 962], batch[0].Select(x => x.Token));
            SequenceEqual([962, 823], batch[1].Select(x => x.Token));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ZeroShotClassification()
        {
            const string modelId = "hf-internal-testing/tiny-random-BertForSequenceClassification";
            using var transformers = await Transformers.Init();
            // The model was not made for this task, so its labels are changed, which also tests loading with a changed configuration
            using var config = await AutoConfig.FromPretrained(modelId);
            Equal("bert", config.ModelType);
            config.Id2Label = new() { ["0"] = "contradiction", ["1"] = "entailment" };
            config.Label2Id = new() { ["contradiction"] = 0, ["entailment"] = 1 };
            await using var pipe = await transformers.ZeroShotClassificationPipeline(modelId, new() { Dtype = Dtype.Fp32, Config = config });

            string[] texts = ["one day I will see the world", "I love making pizza"];
            string[] labels = ["travel", "cooking", "dancing"];
            var one = await pipe.Call(texts[0], labels);
            Equal(texts[0], one.Sequence);
            SequenceEqual(["dancing", "cooking", "travel"], one.Labels);
            Close(0.33333534, one.Scores[0], 1e-5);

            var multi = await pipe.Call(texts, labels, new() { MultiLabel = true });
            Equal(2, multi.Length);
            Close(0.49231470, multi[0].Scores[0], 1e-5);
            Close(0.49230426, multi[1].Scores[2], 1e-5);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task FeatureExtraction()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.FeatureExtractionPipeline("hf-internal-testing/tiny-random-BertModel", Fp32);
            string[] texts = ["This is a simple test.", "Hello world"];

            using var tokens = await pipe.Call(texts[0]);
            SequenceEqual([1, 20, 32], tokens.Dims);
            Equal(TensorType.Float32, tokens.Type);

            using var one = await pipe.Call(texts[0], new() { Pooling = Pooling.Mean, Normalize = true });
            SequenceEqual([1, 32], one.Dims);
            var vector = one.ToArray<float>();
            Close(1, Transformers.Dot(vector, vector), 1e-5, "length of a normalized vector");

            using var binary = await pipe.Call(texts[0], new() { Pooling = Pooling.Mean, Quantize = true, Precision = "binary" });
            SequenceEqual([1, 4], binary.Dims);
            Equal(TensorType.Int8, binary.Type);
            Equal(-15, (int)binary.ToArray<sbyte>().Average(x => (double)x));

            using var ubinary = await pipe.Call(texts, new() { Pooling = Pooling.Cls, Quantize = true, Precision = "ubinary" });
            SequenceEqual([2, 4], ubinary.Dims);
            Equal(TensorType.Uint8, ubinary.Type);
            Equal(140, (int)ubinary.ToArray<byte>().Average(x => (double)x));

            using var both = await pipe.Call(texts, new() { Pooling = Pooling.Mean, Normalize = true });
            var rows = both.ToRows<float>();
            Equal(2, rows.Length);
            Close(1, Transformers.CosSim(rows[0], vector), 1e-3, "the same text in a batch");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task Translation()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TranslationPipeline("Xenova/tiny-random-M2M100ForConditionalGeneration", Fp32);
            const string text = "\u091c\u0940\u0935\u0928 \u090f\u0915 \u091a\u0949\u0915\u0932\u0947\u091f \u092c\u0949\u0915\u094d\u0938 \u0915\u0940 \u0924\u0930\u0939 \u0939\u0948\u0964";
            var output = await pipe.Call(text, new() { SrcLang = "hi", TgtLang = "fr", MaxNewTokens = 5 });
            Equal("Slovenska \u0442\u04e9\u0441\u043b\u0438 \u0442\u04e9\u0441\u043b\u0438 \u0442\u04e9\u0441\u043b\u0438", output.Single().TranslationText);
            Equal(2, (await pipe.Call([text, text], new() { SrcLang = "hi", TgtLang = "fr", MaxNewTokens = 3 })).Length);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task SummarizationAndText2Text()
        {
            const string modelId = "hf-internal-testing/tiny-random-T5ForConditionalGeneration";
            using var transformers = await Transformers.Init();
            await using (var pipe = await transformers.SummarizationPipeline(modelId, Fp32))
            {
                Equal("", (await pipe.Call("This is a test.", new() { MaxNewTokens = 5 })).Single().SummaryText);
            }
            await using (var pipe = await transformers.Text2TextGenerationPipeline(modelId, Fp32))
            {
                Equal("", (await pipe.Call("This is a test.", new() { MaxNewTokens = 5 })).Single().GeneratedText);
                Equal(2, (await pipe.Call(["This is a test.", "Another"], new() { MaxNewTokens = 5 })).Length);
            }
        }
    }
}
