# Troubleshooting

## Failed to fetch

`Failed to fetch` in Chrome and Edge, `NetworkError when attempting to fetch resource` in Firefox, `Load failed` in Safari: the browser could not download a file, and does not tell the page why. The console of the browser (F12) names the file and the reason.

A common reason is an ad blocker or privacy add-on. `ERR_BLOCKED_BY_CLIENT` in the console means that. Three addresses have to be allowed, in a firewall too:

| Address | What comes from it |
|---|---|
| `huggingface.co` | The configuration of the models. It redirects large files to its download servers |
| `*.hf.co`, such as `us.aws.cdn.hf.co` | The models |
| `cdn.jsdelivr.net` | ONNX Runtime, which runs the models |

To not depend on them, [host everything yourself](configuration.md#host-everything-yourself).

## Every model fails after changing `Proxy`

`worker not ready` or `WebAssembly is not initialized yet.`

ONNX Runtime starts once, with the first model. Set `OnnxWasmEnv.Proxy` before that, or load the page again. See [keep the page responsive](configuration.md#keep-the-page-responsive).

## After one model failed, all others fail with the same message

This is a bug in Transformers.js 4.3.2. When ONNX Runtime cannot load a model, or a model fails while it runs, every later model on the page fails with the first error. Reload the page. It is fixed in the source of Transformers.js, and this package will include it with their next release.

A model name that does not exist and a failed download do not cause this. They happen before ONNX Runtime is involved.

## OWL-ViT and OWLv2 do not load

`Could not find an implementation for Cast(13) node with name '/class_head/Cast'`

These models, used for zero-shot object detection, need an operation that is missing in the ONNX Runtime build that Transformers.js 4.3.2 loads. The build without WebGPU support has it. Choose that build before you load the first model:

```csharp
using var env = transformers.Env;
using var onnx = env.Onnx;
using var wasm = onnx.Wasm;
var paths = wasm.WasmPaths!.As<OnnxWasmFilePaths>()!;
wasm.WasmPaths = new OnnxWasmFilePaths
{
    Mjs = paths.Mjs!.Replace(".asyncify.", "."),
    Wasm = paths.Wasm!.Replace(".asyncify.", "."),
};
```

The page cannot use WebGPU for its models then.

## A model does not fit into memory

`Out of memory`, `Can't create a session`, or a page that reloads itself: the model is too large for the browser. Use a smaller precision (`Dtype.Q4F16`, `Dtype.Q8`) or a smaller model, and free models you no longer need with `DisposeAsync()`. A browser tab can use at most 4 GB for WebAssembly, and phones allow far less.

## WebGPU is not available

`TransformersEnv.IsWebGPUAvailable()` returns false when the browser has no WebGPU, has it switched off, or does not support the graphics card. It is also false when the browser has only a software adapter, which calculates WebGPU on the processor: a chat model needed 10 seconds for each token with it, and is much faster on `Wasm`. `chrome://gpu` shows the reason in Chrome. WebGPU needs a secure page: `https://`, or `http://localhost`.

A GPU without 16 bit floats cannot run `Fp16` and `Q4F16`. Use `Fp32` or `Q4`.

## The output is nonsense on WebGPU

Random words or noise for a depth map, without an error: models with 16 bit floats can calculate wrong on a GPU that reports support for them. We saw it with `Fp16` and `Q4F16` on an Intel Iris Plus Graphics 640 with a driver from 2018, where `Q4` was correct and as fast. Use `Q4` or `Fp32`. A newer driver may help too.

A single model can be wrong on every GPU. We saw two, on an Apple GPU too:

| Model | On WebGPU |
|---|---|
| `Xenova/modnet` (background removal) | The wrong cutout with every precision, because of a bug in the ONNX Runtime of Transformers.js 4.3.2 ([report](https://github.com/huggingface/transformers.js/issues/2023), [test page](https://lostbeard.github.io/onnxruntime-web-conv-channels/)). Use `Wasm` |
| `onnx-community/rfdetr_nano-ONNX` (object detection) | Finds nothing with `Fp16`, and boxes are off with `Q4`. Use `Fp32` |

The same bug makes other models wrong that have a `Conv` with 6, 9, 15, 99 or another number of input channels that is a multiple of 3 but not of 4 (3 itself is right).

Compare a model on WebGPU with its result on `Wasm` before you rely on it.

## A file is not found

`Could not locate file: ".../onnx/model_q4f16.onnx"`: the model does not have this precision. `ModelRegistry.GetAvailableDtypes(modelId)` lists what it has.

`Unauthorized access to file`: the name of the model is wrong, or the model is private or needs an agreement on its page.

## The wrong output length or a repeating answer

Set `MaxNewTokens`. Small language models repeat themselves with the default settings: try `RepetitionPenalty = 1.2`, or sampling with `DoSample = true`.

## A model is slow

- Look at `crossOriginIsolated` in the console of the browser. If it is false, WebAssembly runs on one thread. See [threads](configuration.md#threads).
- Language models need WebGPU to be fast.
- The first run on WebGPU is slower than the next ones, because the browser compiles the shaders.

## It works in development but not when published

Report it, please. The library is tested against a trimmed Release build, so this should not happen. If your own classes are passed to JavaScript, mark them with `[SpawnJSPoco]`.
