# Text generation

```csharp
await using var pipe = await transformers.TextGenerationPipeline(
    "HuggingFaceTB/SmolLM2-360M-Instruct",
    new() { Device = Device.WebGPU, Dtype = Dtype.Q4 });
```

Use a model with "Instruct" or "it" in its name for chat. Base models only continue a text.

## Chat

A chat is a list of messages. The result is the whole chat with the reply at its end.

```csharp
List<ChatMessage> messages =
[
    ChatMessage.System("Answer in one sentence."),
    ChatMessage.User("Why is the sky blue?"),
];

GeneratedChatOutput[] output = await pipe.Call(messages, new() { MaxNewTokens = 128 });
ChatMessage reply = output[0].Reply!;
messages.Add(reply);
```

## Streaming

`Stream` returns the text while the model writes it. It takes the same input and options as `Call`.

```csharp
await foreach (string text in pipe.Stream(messages, new() { MaxNewTokens = 256 }, cancellationToken))
{
    answer += text;
    StateHasChanged();
}
```

With some tokenizers, such as the one of Llama, the first piece has no space at the start, while the text of `Call` has one. Transformers.js does the same in JavaScript. It matters when you continue a text and add the pieces to it.

Cancelling the token stops the model after the current token and throws `OperationCanceledException`. Leaving the loop with `break` stops the model too.

## Continue a text

```csharp
GeneratedTextOutput[] output = await pipe.Call("Once upon a time", new() { MaxNewTokens = 50, ReturnFullText = false });
Console.WriteLine(output[0].GeneratedText);
```

## Sampling

By default the model always takes the most likely token. For more variety:

```csharp
TextGenerationOptions options = new()
{
    MaxNewTokens = 200,
    DoSample = true,
    Temperature = 0.7,
    TopK = 40,
    RepetitionPenalty = 1.1,
};
transformers.SetSeed(42);   // the same text every time
```

[`GenerationOptions`](../SpawnDev.SpawnJS.TransformersJS/Options/GenerationOptions.cs) lists every setting.

## Tools

Describe functions to a model that was trained to call them. The model answers with a call, in a format of its own. You run the function and add its result as a message.

```csharp
var parameters = JsonDocument.Parse("""
    { "type": "object", "properties": { "city": { "type": "string" } }, "required": ["city"] }
    """).RootElement;

TextGenerationOptions options = new() { Tools = [new ChatTool("get_weather", "The weather in a city", parameters)] };

GeneratedChatOutput[] output = await pipe.Call(messages, options);
messages.Add(output[0].Reply!);
messages.Add(ChatMessage.Tool("5 degrees, rain", "get_weather"));
```

## Without the pipeline

```csharp
using var tokenizer = await AutoTokenizer.FromPretrained(modelId);
await using var model = await AutoModelForCausalLM.FromPretrained(modelId);

using BatchEncoding inputs = tokenizer.ApplyChatTemplate(messages, new() { AddGenerationPrompt = true });
using Tensor output = await model.Generate(inputs, new() { MaxNewTokens = 128 });
string text = tokenizer.BatchDecode(output, skipSpecialTokens: true)[0];
```

The output starts with the tokens of the input. `RenderChatTemplate` returns the text the model sees, which helps when a chat template behaves differently than expected.

### Keep the cache between turns

`GenerateOutput` with `ReturnDictInGenerate` returns the cache of the model. Pass it to the next call, and the model does not read the earlier turns again.

```csharp
using ModelOutput first = await model.GenerateOutput(inputs, new() { MaxNewTokens = 128, ReturnDictInGenerate = true });
await using DynamicCache cache = first.PastKeyValues!;

using ModelOutput second = await model.GenerateOutput(nextInputs, new() { MaxNewTokens = 128, ReturnDictInGenerate = true, PastKeyValues = cache });
```

## Streamers

`Stream` is the simple way. A `TextStreamer` works with `Call` and `Generate`, and also reports tokens:

```csharp
using var streamer = new TextStreamer(tokenizer, new()
{
    SkipPrompt = true,
    SkipSpecialTokens = true,
    OnText = text => Console.Write(text),
    OnTokens = ids => count += ids.Length,
});
using Tensor output = await model.Generate(inputs, new() { MaxNewTokens = 128, Streamer = streamer });
```

`WhisperTextStreamer` does the same for speech recognition, with the start and end of each phrase:

```csharp
using var tokenizer = speech.Tokenizer!;
using var streamer = new WhisperTextStreamer(tokenizer, new()
{
    OnChunkStart = seconds => Console.Write($"\n{seconds:0.0} s "),
    OnText = text => Console.Write(text),
});
await speech.Call(audioUrl, new() { ReturnTimestamps = true, Streamer = streamer });
```

## Stop when you want

```csharp
// after 5 seconds
var time = Stopwatch.StartNew();
using var timeLimit = new StoppingCriteria(tokenIds => time.Elapsed.TotalSeconds > 5);

// from a button
using var button = new InterruptableStoppingCriteria();
void Stop() => button.Interrupt();

using Tensor output = await model.Generate(inputs, new() { StoppingCriteria = new StoppingCriteria[] { timeLimit, button } });
```

## Change the scores

A `LogitsProcessor` sees the scores of all tokens before one is chosen. This one forbids a token:

```csharp
int forbidden = tokenizer.ConvertTokensToIds("sorry")!.Value;
using var processor = new LogitsProcessor((tokenIds, logits) =>
{
    using var data = logits.GetData<Float32Array>();
    data[forbidden] = float.NegativeInfinity;
});
using Tensor output = await model.Generate(inputs, new() { LogitsProcessor = [processor] });
```

It runs for every token, so keep it short. `BadWordsIds`, `SuppressTokens`, `RepetitionPenalty` and `NoRepeatNgramSize` in the options cover common cases without one.
