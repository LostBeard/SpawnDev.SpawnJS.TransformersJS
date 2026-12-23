<div align="center">

# SpawnDev.SpawnJS.TransformersJS

**Hugging Face models in the browser, from C#.**

A strongly typed .NET wrapper for [Transformers.js](https://github.com/huggingface/transformers.js) 4. Text, speech and images, on WebGPU or WebAssembly.
No JavaScript to write, no server to run, nothing leaves the device.

[![NuGet](https://img.shields.io/nuget/v/SpawnDev.SpawnJS.TransformersJS.svg?label=nuget&logo=nuget)](https://www.nuget.org/packages/SpawnDev.SpawnJS.TransformersJS)
[![Downloads](https://img.shields.io/nuget/dt/SpawnDev.SpawnJS.TransformersJS.svg?label=downloads)](https://www.nuget.org/packages/SpawnDev.SpawnJS.TransformersJS)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/LICENSE.txt)
[![.NET 10](https://img.shields.io/badge/.NET-10-512bd4.svg)](https://dotnet.microsoft.com/)
[![Transformers.js 4.3.2](https://img.shields.io/badge/Transformers.js-4.3.2-ffd21e.svg)](https://github.com/huggingface/transformers.js/releases)
[![Live demo](https://img.shields.io/badge/live%20demo-GitHub%20Pages-2ea44f.svg)](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/)
[![Sponsor](https://img.shields.io/badge/sponsor-LostBeard-ea4aaa.svg?logo=githubsponsors)](https://github.com/sponsors/LostBeard)

[**Live demo**](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/) | [Docs](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/tree/main/docs) | [Pipelines](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/pipelines.md) | [Changelog](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/CHANGELOG.md)

<a href="https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/object-detection"><img src="https://raw.githubusercontent.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/main/docs/images/object-detection.png" alt="The object detection demo: two cats and two remote controls, each with a box and a score" width="720"></a>

<sub>Object detection from the live demo. The model runs in the visitor's browser, called from C#.</sub>

</div>

---

## What it is

[Transformers.js](https://huggingface.co/docs/transformers.js) runs thousands of [models from the Hugging Face Hub](https://huggingface.co/models?library=transformers.js) in the browser with ONNX Runtime. SpawnDev.SpawnJS.TransformersJS gives a Blazor WebAssembly app the same API in C#: the same names, the same calls, with .NET types, `Task`, `IAsyncEnumerable` and `IDisposable`.

```csharp
using var transformers = await Transformers.Init();
await using var pipe = await transformers.TextClassificationPipeline();

var result = await pipe.Call("I love this!");
// POSITIVE 100.0%
```

The package contains Transformers.js 4.3.2. It uses [SpawnDev.SpawnJS](https://github.com/LostBeard/SpawnDev.SpawnJS) for browser interop.

## Highlights

- **All 25 pipelines, typed.** Text, audio, vision and multimodal tasks, each with its own class, options and results. IntelliSense shows what a task takes and returns.
- **Chat that streams.** `await foreach` over the answer while the model writes it, with a `CancellationToken` to stop it.
- **WebGPU and WebAssembly.** Choose the device and the precision (`fp16`, `q8`, `q4f16` and others) for each model.
- **Below the pipelines too.** Tokenizers, processors, 31 `AutoModel` classes, tensors, streamers, stopping criteria and logits processors.
- **Data stays in JavaScript memory.** Pass a `Blob`, a canvas, a `Float32Array` or a WebGPU buffer. Pixels and samples are not copied to .NET unless you ask for them with `ToArray()`.
- **Trim and AOT safe.** The analyzers run on every build, and the test suite runs against a trimmed, published app.
- **Tested against the original.** The tests expect the values of the Transformers.js test suite, in a real browser with real models.

## Try it

The [live demo](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/) is a Blazor WebAssembly app. Each page downloads its model once and runs it on your device.

| Demo | What it does |
|------|--------------|
| [Chat](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/chat) | A language model that answers token by token, on your GPU |
| [Semantic search](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/semantic-search) | Finds the sentence that means the same, without shared words |
| [Speech to text](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/speech-to-text) | Writes down a file or a recording, with the time of each word |
| [Text to speech](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/text-to-speech) | Reads a text aloud |
| [Translation](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/translation) | English to French, German or Spanish |
| [Object detection](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/object-detection) | Finds objects in a photo and draws a box around each |
| [Clothes segmentation](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/segmentation) | Colors each piece of clothing in a photo |
| [Background removal](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/background-removal) | Cuts a person out of a photo |
| [Depth estimation](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/depth) | Estimates how far away each part of a photo is |
| [Tokenizer](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/tokenizer) | Shows how a model splits text into tokens |

[Sentiment](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/sentiment), [zero-shot labels](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/zero-shot), [model and tensors](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/model) and the [unit tests](https://lostbeard.github.io/SpawnDev.SpawnJS.TransformersJS/tests) are there as well.

## Install

```bash
dotnet add package SpawnDev.SpawnJS.TransformersJS
dotnet add package SpawnDev.SpawnJS.Blazor
```

Requires **.NET 10** and a Blazor WebAssembly project. `SpawnDev.SpawnJS.Blazor` starts the SpawnJS runtime.

## Quick start

Register the runtime in `Program.cs`:

```csharp
using SpawnDev.SpawnJS;

builder.Services.AddSpawnJSRuntime();
```

Then load a pipeline and call it:

```razor
@page "/"
@using SpawnDev.SpawnJS.TransformersJS
@implements IAsyncDisposable

<input @bind="text" />
<button @onclick="Classify">Classify</button>
<p>@answer</p>

@code {
    TextClassificationPipeline? pipe;
    string text = "I love this!";
    string? answer;

    async Task Classify()
    {
        if (pipe == null)
        {
            using var transformers = await Transformers.Init();
            pipe = await transformers.TextClassificationPipeline("Xenova/distilbert-base-uncased-finetuned-sst-2-english");
        }
        var result = await pipe.Call(text);
        answer = $"{result[0].Label} {result[0].Score:P1}";
    }

    public async ValueTask DisposeAsync()
    {
        if (pipe != null) await pipe.DisposeAsync();
    }
}
```

The first call downloads the model from Hugging Face. The browser keeps it for the next visit.

### Chat, streamed

```csharp
await using var pipe = await transformers.TextGenerationPipeline(
    "HuggingFaceTB/SmolLM2-360M-Instruct",
    new() { Device = Device.WebGPU, Dtype = Dtype.Q4 });

ChatMessage[] messages =
[
    ChatMessage.System("You are a helpful assistant."),
    ChatMessage.User("Why is the sky blue?"),
];

await foreach (var text in pipe.Stream(messages, new() { MaxNewTokens = 256 }, cancellationToken))
{
    Console.Write(text);
}
```

### Speech to text

```csharp
await using var pipe = await transformers.AutomaticSpeechRecognitionPipeline("onnx-community/whisper-tiny_timestamped");

var output = await pipe.Call(audioUrl, new() { ReturnTimestamps = "word", ChunkLengthS = 30, StrideLengthS = 5 });

foreach (var word in output.Chunks!) Console.WriteLine($"{word.Start:0.00} s {word.Text}");
```

### Search by meaning

```csharp
await using var pipe = await transformers.FeatureExtractionPipeline("Xenova/all-MiniLM-L6-v2");

using var output = await pipe.Call([query, .. documents], new() { Pooling = Pooling.Mean, Normalize = true });
float[][] vectors = output.ToRows<float>();

var best = documents
    .Select((text, i) => (text, score: Transformers.Dot(vectors[0], vectors[i + 1])))
    .MaxBy(x => x.score);
```

### A model without a pipeline

```csharp
const string modelId = "Xenova/distilbert-base-uncased-finetuned-sst-2-english";
using var tokenizer = await AutoTokenizer.FromPretrained(modelId);
await using var model = await AutoModelForSequenceClassification.FromPretrained(modelId);

using var inputs = tokenizer.Call(["I love this!", "Not for me."], new() { Padding = true });
using var output = await model.Call(inputs);
using var logits = output.Logits;   // float32[2, 2]
```

## Pipelines

| | Method of `Transformers` | Returns |
|---|---|---|
| **Text** | `TextClassificationPipeline` | Labels with scores |
| | `TokenClassificationPipeline` | Names, places and other entities |
| | `QuestionAnsweringPipeline` | The answer, taken from a text |
| | `FillMaskPipeline` | Words for a gap |
| | `SummarizationPipeline`, `TranslationPipeline`, `Text2TextGenerationPipeline` | Text |
| | `TextGenerationPipeline` | Text or a chat reply, at once or streamed |
| | `ZeroShotClassificationPipeline` | Scores for labels you choose |
| | `FeatureExtractionPipeline` | Embeddings |
| **Audio** | `AutomaticSpeechRecognitionPipeline` | A transcript, with times |
| | `AudioClassificationPipeline`, `ZeroShotAudioClassificationPipeline` | Labels with scores |
| | `TextToAudioPipeline` | `RawAudio` |
| **Images** | `ImageClassificationPipeline`, `ZeroShotImageClassificationPipeline` | Labels with scores |
| | `ObjectDetectionPipeline`, `ZeroShotObjectDetectionPipeline` | Labels with boxes |
| | `ImageSegmentationPipeline` | A mask for each label |
| | `BackgroundRemovalPipeline`, `ImageToImagePipeline` | `RawImage` |
| | `DepthEstimationPipeline` | A depth map |
| | `ImageToTextPipeline`, `DocumentQuestionAnsweringPipeline` | Text |
| | `ImageFeatureExtractionPipeline` | Embeddings |

[docs/pipelines.md](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/pipelines.md) has an example for each.

## Device and precision

| Setting | Use it for |
|---|---|
| `Device.Wasm` (default) with `Dtype.Q8` (default) | Small models. Runs in every browser. |
| `Device.WebGPU` with `Dtype.Q4` or `Dtype.Fp32` | Language models and large vision models. |
| `Device.WebGPU` with `Dtype.Q4F16` or `Dtype.Fp16` | The same with a smaller download, on a GPU with 16 bit floats: `TransformersEnv.IsWebGPUFp16Available()`. Not every GPU that has them [calculates right](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/troubleshooting.md#the-output-is-nonsense-on-webgpu). |

Not every model has every precision. `ModelRegistry.GetAvailableDtypes(modelId)` lists them. See [docs/configuration.md](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/configuration.md) for download progress, caching, self-hosting and threads.

## Memory

A model holds memory that the browser cannot collect. Use `await using`, or call `DisposeAsync()`, for pipelines and models. Use `using` for everything else that comes from the library: tensors, images, tokenizers. [docs/models-and-tensors.md](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/models-and-tensors.md#memory) has the details.

## Documentation

| Page | Content |
|---|---|
| [Getting started](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/getting-started.md) | From an empty project to a running model |
| [Pipelines](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/pipelines.md) | Every task with an example |
| [Text generation](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/text-generation.md) | Chat, streaming, tools, sampling, custom stopping and logits |
| [Models and tensors](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/models-and-tensors.md) | Tokenizers, processors, models, tensors, WebGPU buffers, memory |
| [Configuration](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/configuration.md) | Device, precision, progress, cache, self-hosting, threads |
| [Coming from JavaScript](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/from-javascript.md) | How the JavaScript API maps to C# |
| [Troubleshooting](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/docs/troubleshooting.md) | Known problems and what to do |

## Repository layout

| Folder | Content |
|---|---|
| `SpawnDev.SpawnJS.TransformersJS` | The library, with the bundled Transformers.js |
| `SpawnDev.SpawnJS.TransformersJS.Demo` | The live demo and the unit tests |
| `PlaywrightTestRunner` | Publishes the demo and runs its tests in a browser |
| `docs` | The documentation |

## Build and test

```bash
dotnet build
dotnet test PlaywrightTestRunner
```

The test run publishes the demo as a trimmed Release build, serves it, and runs the unit tests and every demo page in Chromium. It downloads models from Hugging Face. Environment variables narrow it down:

| Variable | Effect |
|---|---|
| `TEST_FILTER` | A regular expression for `Class.Method` of the unit tests |
| `TEST_PAGES` | How many pages run tests at the same time |
| `BROWSER_CHANNEL` | An installed browser, `chrome` or `msedge`, in place of Playwright's Chromium |
| `BROWSER_PROFILE` | A folder that keeps downloaded models between runs |
| `BROWSER_ARGS` | More arguments for the browser. `--use-webgpu-adapter=swiftshader` tests a PC without a graphics card |
| `DEMO_URL` | Tests a deployed demo at this address in place of a local build |
| `BROWSERSTACK` | `1` tests `DEMO_URL` in Chrome on a Mac of [BrowserStack](https://www.browserstack.com/). The account comes from `BROWSERSTACK_USERNAME` and `BROWSERSTACK_ACCESS_KEY`, other systems from `BROWSERSTACK_CAPS` |

To run the demo: `dotnet run --project SpawnDev.SpawnJS.TransformersJS.Demo`.

## Contributing

Issues and pull requests are welcome. A good report names the model, the device, the precision and the browser. If the same call fails in plain Transformers.js, it belongs in [their repository](https://github.com/huggingface/transformers.js/issues).

## Support the project

SpawnDev libraries are built and maintained by the SpawnDev development team, which uses AI agents in its daily work. If this library saves you time, [sponsoring on GitHub](https://github.com/sponsors/LostBeard) funds more of it. Stars, issues and sharing what you build with it help just as much.

## Credits

- [**Transformers.js**](https://github.com/huggingface/transformers.js) by Joshua Lochner ([@xenova](https://github.com/xenova)) and Hugging Face, which does the work.
- [**ONNX Runtime**](https://github.com/microsoft/onnxruntime) by Microsoft, which runs the models.
- [**SpawnDev.SpawnJS**](https://github.com/LostBeard/SpawnDev.SpawnJS), typed C# access to the browser's APIs.

Created by Todd Tanner ([@LostBeard](https://github.com/LostBeard)) together with a crew of Claude AI agents.

## License

[MIT](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/LICENSE.txt). The package contains Transformers.js, under the Apache License 2.0, and ONNX Runtime Web, under the MIT License. See [THIRD-PARTY-NOTICES.txt](https://github.com/LostBeard/SpawnDev.SpawnJS.TransformersJS/blob/main/THIRD-PARTY-NOTICES.txt). Models have licenses of their own.
