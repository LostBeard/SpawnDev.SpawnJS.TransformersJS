# Getting started

This page goes from an empty Blazor WebAssembly project to a running model.

## 1. Create the project

```bash
dotnet new blazorwasm -o MyApp
cd MyApp
dotnet add package SpawnDev.SpawnJS.TransformersJS
dotnet add package SpawnDev.SpawnJS.Blazor
```

## 2. Register the runtime

Add one line to `Program.cs`. [SpawnDev.SpawnJS](https://github.com/LostBeard/SpawnDev.SpawnJS) connects .NET to the browser.

```csharp
using SpawnDev.SpawnJS;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSpawnJSRuntime();

await builder.Build().RunAsync();
```

Add the namespace to `_Imports.razor`:

```razor
@using SpawnDev.SpawnJS.TransformersJS
```

## 3. Run a model

`Transformers.Init()` loads the Transformers.js module that comes with the package. Call it where you need it: the module is loaded once, and later calls return at once.

```csharp
using var transformers = await Transformers.Init();
await using var pipe = await transformers.TextClassificationPipeline("Xenova/distilbert-base-uncased-finetuned-sst-2-english");

ClassificationOutput[] result = await pipe.Call("I love this!");
Console.WriteLine($"{result[0].Label} {result[0].Score:P1}");
```

The first time, the model is downloaded from Hugging Face. Creating a pipeline is slow and calling it is fast, so keep the pipeline in a field and free it when the page goes away. The [quick start](../README.md#quick-start) shows a complete component.

## 4. Show the download

```csharp
await using var pipe = await transformers.TextClassificationPipeline(modelId, new()
{
    OnProgress = progress =>
    {
        if (progress.Status != ProgressStatus.ProgressTotal) return;
        percent = progress.Progress ?? 0;
        StateHasChanged();
    },
});
```

`ProgressStatus.ProgressTotal` covers all files of the model together. The other statuses are for single files.

## 5. Use the GPU

```csharp
var gpu = await TransformersEnv.IsWebGPUFp16Available();
await using var pipe = await transformers.TextGenerationPipeline("HuggingFaceTB/SmolLM2-360M-Instruct", new()
{
    Device = gpu ? Device.WebGPU : Device.Wasm,
    Dtype = gpu ? Dtype.Q4F16 : Dtype.Q8,
});
```

## Find a model

[This list](https://huggingface.co/models?library=transformers.js) on the Hugging Face Hub shows the models that work with Transformers.js. Filter it by task, and pass the name of the model (`owner/name`) to the pipeline of that task. Without a name, a pipeline uses the default model of Transformers.js for its task.

Check the license and the size of a model before you use it. The files are in its `onnx` folder.

## Next

- [Pipelines](pipelines.md): every task with an example
- [Text generation](text-generation.md): chat and streaming
- [Configuration](configuration.md): precision, cache, self-hosting
