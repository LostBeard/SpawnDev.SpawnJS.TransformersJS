# Models and tensors

Pipelines cover the common cases. For everything else, use the parts they are made of: a tokenizer or processor makes tensors, a model turns them into other tensors.

## Tokenizers

```csharp
using var tokenizer = await AutoTokenizer.FromPretrained("Xenova/bert-base-uncased");

int[] ids = tokenizer.Encode("Hello world!");                        // 101, 7592, 2088, 999, 102
string text = tokenizer.Decode(ids, skipSpecialTokens: true);        // hello world!
string[] tokens = tokenizer.Tokenize("Hello world!");                // hello, world, !

// tensors for a model
using BatchEncoding inputs = tokenizer.Call(["Hello world!", "Hi"], new() { Padding = true, Truncation = true });
using Tensor inputIds = inputs.InputIds;                             // int64[2, 5]
```

## Models

`AutoModel` and the `AutoModelFor...` classes pick the right model class from the configuration on the Hub.

```csharp
await using var model = await AutoModelForSequenceClassification.FromPretrained(modelId, new() { Dtype = Dtype.Q8 });

using ModelOutput output = await model.Call(inputs);
using Tensor logits = output.Logits;
using Tensor sameTensor = output["logits"];      // outputs by name, output.Keys lists them
```

Inputs can also be a dictionary:

```csharp
using ModelOutput output = await model.Call(new Dictionary<string, Tensor>
{
    ["input_ids"] = inputIds,
    ["attention_mask"] = attentionMask,
});
```

A model class without an `Auto` class is loaded by its JavaScript name: `PreTrainedModel.FromPretrained("BertModel", modelId)`.

## Processors

A processor prepares images or audio.

```csharp
using var processor = await AutoProcessor.FromPretrained("Xenova/vit-base-patch16-224");
await using var model = await AutoModelForImageClassification.FromPretrained("Xenova/vit-base-patch16-224");

using var image = await RawImage.Read(photoUrl);
using ProcessorOutput inputs = await processor.Call(image);
using ModelOutput output = await model.Call(inputs);
```

Models that take text and images differ in the order of the arguments. `processor.Call(text, image)` and `processor.Call([image], text)` cover both. `CallAs<ProcessorOutput>(...)` passes anything else.

## Tensors

```csharp
using var a = new Tensor(new float[] { 1, 2, 3, 4, 5, 6 }, 2, 3);     // float32[2, 3]
using var row = a[0];                                                // float32[3]
using var columns = a.Slice(TensorSlice.All, 1..3);                  // float32[2, 2]
using var transposed = a.Transpose(1, 0);                            // float32[3, 2]
using var mean = a.Mean(1);                                          // float32[2]

float[] values = a.ToArray<float>();
float[][] rows = a.ToRows<float>();
```

Operations return a new tensor. Those that change the tensor itself end in `InPlace`: `a.MulInPlace(2)`. In JavaScript they end in an underscore.

| Read with | Copies to .NET | Use it for |
|---|---|---|
| `GetData<Float32Array>()` | No | Passing the data on to another browser API |
| `ToArray<T>()`, `ToRows<T>()` | Yes | Working with the values in C# |
| `Item<T>()` | One value | A tensor with a single element |

`int64` tensors are read as `long`, `bool` tensors as `byte`.

Functions over tensors are methods of `Transformers`, as in JavaScript: `Cat`, `Stack`, `MatMul`, `TopK`, `Interpolate`, `MeanPooling`, `Ones`, `Zeros`, `Full`, `RandN` and others.

## Images

`RawImage` holds pixels in JavaScript memory.

```csharp
using var photo = await RawImage.Read(photoUrl);
using var small = await photo.Resize(320, -1);      // -1 keeps the aspect ratio
small.Grayscale();

using Blob jpeg = await small.ToBlob("image/jpeg", 0.9);
using OffscreenCanvas canvas = small.ToCanvas();
```

`Resize`, `Crop`, `CenterCrop` and `Pad` return a new image. `Grayscale`, `Rgb`, `Rgba` and `PutAlpha` change the image itself. This is how Transformers.js does it.

## WebGPU buffers

A model can read its input from the GPU and leave its output there. Other WebGPU code, such as [SpawnDev.ILGPU](https://github.com/LostBeard/SpawnDev.ILGPU), can then use the same buffers without a copy.

```csharp
await using var model = await AutoModelForImageClassification.FromPretrained(modelId, new()
{
    Device = Device.WebGPU,
    SessionOptions = new() { PreferredOutputLocation = "gpu-buffer" },
});

// the device ONNX Runtime uses. It exists after the first model was loaded.
using var env = transformers.Env;
using var onnx = env.Onnx;
using var webgpu = onnx.WebGPU;
using GPUDevice device = (await webgpu.GetDevice())!;

// input: any buffer of that device with the usage flag STORAGE
using var ortInput = OnnxTensor.FromGPUBuffer(gpuBuffer, new() { DataType = TensorType.Float32, Dims = [1, 3, 224, 224] });
using var input = new Tensor(ortInput);
using ModelOutput output = await model.Call(new Dictionary<string, Tensor> { ["pixel_values"] = input });

// output: a buffer, or the values when you need them
Tensor logits = output.Logits;
using OnnxTensor ortLogits = logits.OrtTensor;
using GPUBuffer outputBuffer = ortLogits.GPUBuffer;
using Float32Array values = await ortLogits.GetData<Float32Array>();
logits.DisposeJS();
```

## Memory

There are two kinds of memory to free:

| Object | Free it with | Why |
|---|---|---|
| Pipelines, models, `DynamicCache` | `await using` or `DisposeAsync()` | Their weights are in WebAssembly or GPU memory. The browser cannot collect it. |
| Tensors on the GPU | `DisposeJS()` | The same. Tensors are only on the GPU when you ask for it. |
| Everything else: tensors, images, tokenizers, outputs | `using` or `Dispose()` | It releases the reference from .NET. The JavaScript garbage collector does the rest. |

`Dispose()` on a pipeline or model only releases the reference. The model stays in memory, which is right when another reference uses it.

Properties that return an object, such as `output.Logits` or `pipe.Tokenizer`, create a new reference each time. Keep it in a `using` variable.
