# Configuration

## Options of a model

Every pipeline method and `FromPretrained` of the model classes take `PretrainedModelOptions`:

```csharp
await using var pipe = await transformers.TextGenerationPipeline(modelId, new()
{
    Device = Device.WebGPU,
    Dtype = Dtype.Q4F16,
    Revision = "main",
    OnProgress = progress => Console.WriteLine(progress),
});
```

### Device

| Value | Runs on |
|---|---|
| `Device.Wasm` | The CPU. The default. |
| `Device.WebGPU` | The GPU. Check `TransformersEnv.IsWebGPUAvailable()` first. |
| `Device.WebNN`, `WebNNGpu`, `WebNNNpu`, `WebNNCpu` | WebNN, behind a flag in current browsers |

### Dtype

The precision of the weights. A smaller one downloads faster and needs less memory, and is a little less accurate. The default is `Q8` on `Wasm` and `Fp32` on other devices.

| Value | Bits for each weight | Notes |
|---|---|---|
| `Fp32` | 32 | The original |
| `Fp16` | 16 | On WebGPU it needs `TransformersEnv.IsWebGPUFp16Available()` |
| `Q8`, `Int8`, `Uint8` | 8 | Best on `Wasm` |
| `Q4`, `Bnb4` | 4 | |
| `Q4F16` | 4, calculates with 16 | The smallest for language models on WebGPU. Needs 16 bit floats, like `Fp16` |

Models with several parts can have a value for each. The names are the names of the files:

```csharp
PretrainedModelOptions options = new()
{
    Dtype = new Dictionary<string, string> { ["encoder_model"] = Dtype.Fp32, ["decoder_model_merged"] = Dtype.Q4 },
    Device = Device.WebGPU,
};
```

`await ModelRegistry.GetAvailableDtypes(modelId)` tells what a model offers.

## Download and cache

The browser keeps downloaded files in its Cache Storage. `ModelRegistry` looks into it:

```csharp
bool ready = await ModelRegistry.IsPipelineCached(PipelineTask.TextGeneration, modelId, new() { Dtype = Dtype.Q4F16 });

string[] files = await ModelRegistry.GetPipelineFiles(PipelineTask.TextGeneration, modelId, new() { Dtype = Dtype.Q4F16 });
FileMetadata info = await ModelRegistry.GetFileMetadata(modelId, files[0]);

CacheClearResult result = await ModelRegistry.ClearCache(modelId);
```

Browsers may delete cached files when storage runs low. `navigator.storage.persist()` asks them not to.

## Settings for all models

`transformers.Env` has the settings of the module. Change them before you load a model.

```csharp
using var env = transformers.Env;
env.AllowLocalModels = true;       // look on your server first
env.LocalModelPath = "models/";    // in this folder
env.AllowRemoteModels = false;     // and nowhere else
env.LogLevel = TransformersLogLevel.Error;
```

## Host everything yourself

An app can work without any other server.

**Models.** Download the files of a model from its page on the Hub, keep the folder structure (`models/onnx-community/rfdetr_nano-ONNX/onnx/model_quantized.onnx`), and use the settings above. Your server has to serve `.onnx` files, and a missing file must be a 404 and not your `index.html`.

**ONNX Runtime.** Its WebAssembly files come from the jsDelivr CDN by default. To serve them yourself, copy two files from the [`onnxruntime-web`](https://www.npmjs.com/package/onnxruntime-web) package. The version has to be the one Transformers.js was built with: `onnx.Versions["web"]`.

```csharp
using var onnx = env.Onnx;
using var wasm = onnx.Wasm;
wasm.WasmPaths = new OnnxWasmFilePaths
{
    Mjs = "/ort/ort-wasm-simd-threaded.asyncify.mjs",
    Wasm = "/ort/ort-wasm-simd-threaded.asyncify.wasm",
};
```

**Transformers.js.** It is in the package, and served from `_content/SpawnDev.SpawnJS.TransformersJS/`. To use another build or a CDN, pass its address to the first `Transformers.Init(url)`.

## Threads

On `Wasm`, a model runs on several threads when the page is [cross-origin isolated](https://developer.mozilla.org/en-US/docs/Web/API/Window/crossOriginIsolated), and on one when it is not. Your server turns it on with two headers:

```
Cross-Origin-Opener-Policy: same-origin
Cross-Origin-Embedder-Policy: credentialless
```

`wasm.NumThreads` limits the number of threads. The setting has no effect after the first model was loaded.

## Keep the page responsive

On `Wasm`, a model blocks the page while it runs. Move ONNX Runtime to a worker before you load the first model:

```csharp
using var env = transformers.Env;
using var onnx = env.Onnx;
using var wasm = onnx.Wasm;
wasm.Proxy = true;
```

A run takes about as long as before, and the page keeps responding. ONNX Runtime starts once, with the first model. If you change `Proxy` after that, every model on the page fails until the page is loaded again. In a Blazor app, moving to another page of the app does not load the page again. Leave it off for language models on WebGPU: Transformers.js can only keep their cache on the GPU without the worker, and copying it for each token is slow (3 tokens per second in place of 12 in one measurement). Tensors on the GPU (`PreferredOutputLocation`, `OnnxTensor.FromGPUBuffer`) need it off too.
