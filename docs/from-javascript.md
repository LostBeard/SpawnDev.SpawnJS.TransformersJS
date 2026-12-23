# Coming from JavaScript

The API has the names of Transformers.js, written the .NET way. Code from the Transformers.js documentation translates line by line.

```js
import { pipeline } from '@huggingface/transformers';

const pipe = await pipeline('sentiment-analysis', 'Xenova/distilbert-base-uncased-finetuned-sst-2-english', { device: 'webgpu' });
const out = await pipe('I love this!', { top_k: 2 });
```

```csharp
using var transformers = await Transformers.Init();

await using var pipe = await transformers.TextClassificationPipeline("Xenova/distilbert-base-uncased-finetuned-sst-2-english", new() { Device = Device.WebGPU });
var output = await pipe.Call("I love this!", new() { TopK = 2 });
```

| JavaScript | C# |
|---|---|
| `import { ... } from '@huggingface/transformers'` | `using var transformers = await Transformers.Init();` |
| `pipeline('text-generation', model, options)` | `transformers.TextGenerationPipeline(model, options)` |
| `pipe(input, options)` | `pipe.Call(input, options)` |
| `tokenizer(text)`, `model(inputs)`, `processor(image)` | `tokenizer.Call(text)`, `model.Call(inputs)`, `processor.Call(image)` |
| `{ top_k: 3, max_new_tokens: 50 }` | `new() { TopK = 3, MaxNewTokens = 50 }` |
| `{ progress_callback: x => ... }` | `new() { OnProgress = x => ... }` |
| `AutoTokenizer.from_pretrained(id)` | `AutoTokenizer.FromPretrained(id)` |
| `BertModel.from_pretrained(id)` | `PreTrainedModel.FromPretrained("BertModel", id)` |
| `env.allowLocalModels = true` | `env.AllowLocalModels = true` with `using var env = transformers.Env;` |
| `cat([a, b], 0)`, `softmax(x)` | `transformers.Cat([a, b], 0)`, `transformers.Softmax(x)` |
| `tensor.tolist()` | `tensor.ToArray<float>()`, `tensor.ToRows<float>()` |
| `tensor.mul_(2)` | `tensor.MulInPlace(2)` |
| `tensor.slice(null, [1, 3])` | `tensor.Slice(TensorSlice.All, 1..3)` |
| `new TextStreamer(tokenizer, { callback_function })` | `new TextStreamer(tokenizer, new() { OnText = ... })`, or `pipe.Stream(...)` |
| `class X extends StoppingCriteria { _call() { } }` | `new StoppingCriteria(tokenIds => ...)` |
| `class X extends LogitsProcessor { _call() { } }` | `new LogitsProcessor((tokenIds, logits) => ...)` |
| `pipe.dispose()` | `await pipe.DisposeAsync()`, or `await using` |
| `null` for "all" in `top_k` | `ClassificationOptions.All` |

## Differences

- **One input or several.** In JavaScript, a call returns an object or an array depending on its input. In C#, each has a method of its own, so the type is always known. Tasks that return one or more answers for each input always return an array.
- **Options that are not set are left out**, so the defaults of Transformers.js and of the model apply.
- **Streaming.** `TextGenerationPipeline.Stream` does not exist in JavaScript. It joins a `TextStreamer` and an `InterruptableStoppingCriteria` into an `IAsyncEnumerable<string>`.
- **References.** .NET holds a reference to each JavaScript object it uses. Release it with `using`. See [memory](models-and-tensors.md#memory).
- **Errors** of JavaScript arrive as exceptions, with the message of the original error.

## Something is missing

The classes derive from `SpawnJSObject`, so `JSRef` gives access to every property and method of the JavaScript object:

```csharp
int hiddenSize = config.JSRef!.Get<int>("hidden_size");
```
