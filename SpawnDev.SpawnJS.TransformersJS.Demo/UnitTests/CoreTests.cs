using SpawnDev.SpawnJS.JSObjects;
using SpawnDev.UnitTesting;
using System.Numerics;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.UnitTests
{
    public class CoreTests : TestBase
    {
        [TestMethod]
        public async Task InitLoadsOnce()
        {
            using var first = await Transformers.Init();
            using var second = await Transformers.Init();
            True(Transformers.IsInit, "IsInit");
            True(first.JSEquals(second), "both are the same module");
            Equal(Transformers.BundledVersion, first.Version, "the version of the bundled module");
            await ThrowsAsync<InvalidOperationException>(() => Transformers.Init(Transformers.CdnModuleUrl));
        }

        [TestMethod]
        public async Task Env()
        {
            using var transformers = await Transformers.Init();
            using var env = transformers.Env;
            Equal(Transformers.BundledVersion, env.Version);
            Equal("https://huggingface.co/", env.RemoteHost);
            True(env.AllowRemoteModels && env.UseBrowserCache && env.UseWasmCache, "defaults that are true");
            True(!env.AllowLocalModels && !env.UseCustomCache && env.CustomCache == null, "defaults that are off");
            var level = env.LogLevel;
            env.LogLevel = TransformersLogLevel.Error;
            Equal(TransformersLogLevel.Error, env.LogLevel);
            env.LogLevel = level;

            using var onnx = env.Onnx;
            True(onnx.GetSupportedDevices().Contains(Device.Wasm), "wasm is supported");
            True(onnx.Versions.ContainsKey("web"), "Versions");
            using var wasm = onnx.Wasm;
            var proxy = wasm.Proxy;
            wasm.Proxy = !proxy;
            Equal(!proxy, wasm.Proxy);
            wasm.Proxy = proxy;
            var before = wasm.WasmPaths;
            True(before != null, "Transformers.js sets the paths of the WebAssembly files");
            wasm.WasmPaths = "https://example.com/ort/";
            Equal("https://example.com/ort/", wasm.WasmPaths!.As<string>());
            wasm.WasmPaths = new OnnxWasmFilePaths { Mjs = "a.mjs", Wasm = "a.wasm" };
            Equal("a.wasm", wasm.WasmPaths!.As<OnnxWasmFilePaths>()!.Wasm);
            wasm.WasmPaths = before;
            using var webgpu = onnx.WebGPU;
            Equal("high-performance", webgpu.PowerPreference);
        }

        // Runs both ways: a PC has a graphics card, the machines of GitHub Actions have a software adapter
        [TestMethod]
        public async Task WebGPUWithoutGraphicsCard()
        {
            using var navigator = new Navigator();
            using var gpu = navigator.Gpu;
            using var adapter = gpu == null ? null : await gpu.RequestAdapter();
            if (adapter == null)
            {
                True(!await TransformersEnv.IsWebGPUAvailable(allowSoftware: true), "there is no adapter");
                throw new UnsupportedTestException("this browser has no WebGPU adapter");
            }
            using var info = adapter.Info;
            var software = info.JSRef!.Get<bool>("isFallbackAdapter");
            True(software || info.Architecture != "swiftshader", "SwiftShader calculates on the processor");
            Equal(!software, await TransformersEnv.IsWebGPUAvailable(), "a graphics card");
            Equal(true, await TransformersEnv.IsWebGPUAvailable(allowSoftware: true), "any adapter");
            if (software) Equal(false, await TransformersEnv.IsWebGPUFp16Available(), "16 bit floats without a graphics card");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ProgressAndErrors()
        {
            using var transformers = await Transformers.Init();
            var events = new List<ProgressInfo>();
            var options = new PretrainedModelOptions { Dtype = Dtype.Fp32, OnProgress = events.Add };
            await using (await transformers.FillMaskPipeline("hf-internal-testing/tiny-random-BertForMaskedLM", options)) { }
            True(events.Any(x => x.Status == ProgressStatus.Ready), $"a ready event: {string.Join(", ", events.Select(x => x.Status).Distinct())}");
            True(events.Any(x => x.Status == ProgressStatus.Done && x.File!.EndsWith(".onnx")), "a done event for the model file");
            True(options.ProgressCallback == null, "the options were not changed");

            // an exception in the callback does not stop the load
            await using (await transformers.FillMaskPipeline("hf-internal-testing/tiny-random-BertForMaskedLM", new() { Dtype = Dtype.Fp32, OnProgress = _ => throw new Exception("expected by the test") })) { }

            var error = await ThrowsAsync<Exception>(() => AutoTokenizer.FromPretrained("SpawnDev/this-model-does-not-exist"));
            True(error.Message.Contains("this-model-does-not-exist"), $"the message names the model: {error.Message}");
            await ThrowsAsync<ArgumentException>(() => AutoTokenizer.FromPretrained(""));
        }

        [TestMethod]
        public async Task TensorCreateAndRead()
        {
            using var transformers = await Transformers.Init();
            using var tensor = new Tensor([1f, 2f, 3f, 4f, 5f, 6f], 2, 3);
            Equal("float32[2, 3]", tensor.ToString());
            Equal(6L, tensor.Size);
            Equal("cpu", tensor.Location);
            SequenceEqual([1f, 2f, 3f, 4f, 5f, 6f], tensor.ToArray<float>());
            SequenceEqual([4f, 5f, 6f], tensor.ToRows<float>()[1]);
            SequenceEqual([4f, 5f, 6f], tensor.ToList<float[][]>()[1]);
            SequenceEqual([3, 1], tensor.Stride());
            using (var row = tensor[1]) SequenceEqual([4f, 5f, 6f], row.ToArray<float>());
            using (var row = tensor[-2]) SequenceEqual([1f, 2f, 3f], row.ToArray<float>());
            Throws<InvalidOperationException>(() => tensor.ToArray<double>());
            Throws<InvalidOperationException>(() => tensor.Item<float>());

            using var longs = new Tensor([1L, -2L, long.MaxValue]);
            Equal(TensorType.Int64, longs.Type);
            SequenceEqual([1L, -2L, long.MaxValue], longs.ToArray<long>());
            SequenceEqual<BigInteger>([1, -2, long.MaxValue], longs.ToList<BigInteger[]>());

            using var doubles = new Tensor([0.5, 0.25]);
            SequenceEqual([0.5, 0.25], doubles.ToArray<double>());
            using var ints = new Tensor([7, 8], [2, 1]);
            SequenceEqual([7, 8], ints.ToArray<int>());
            using var bytes = new Tensor(new byte[] { 1, 255 });
            SequenceEqual<byte>([1, 255], bytes.ToArray<byte>());
        }

        [TestMethod]
        public async Task TensorSharesItsData()
        {
            using var transformers = await Transformers.Init();
            using var data = new Float32Array([1f, 2f, 3f]);
            using var tensor = new Tensor(TensorType.Float32, data, 3);
            data[1] = 20;
            SequenceEqual([1f, 20f, 3f], tensor.ToArray<float>());
            using var same = tensor.GetData<Float32Array>();
            True(same.JSEquals(data), "GetData gives the same typed array");
            using var clone = tensor.Clone();
            data[1] = 2;
            SequenceEqual([1f, 20f, 3f], clone.ToArray<float>());
        }

        [TestMethod]
        public async Task TensorShape()
        {
            using var transformers = await Transformers.Init();
            using var tensor = new Tensor(Enumerable.Range(0, 24).Select(x => (float)x).ToArray(), 2, 3, 4);
            void Check(Tensor result, int[] dims, float first)
            {
                using (result)
                {
                    SequenceEqual(dims, result.Dims, "dims");
                    Equal(first, result.ToArray<float>()[0], "first element");
                }
            }
            Check(tensor.View(4, -1), [4, 6], 0);
            Check(tensor.Flatten(), [24], 0);
            Check(tensor.Flatten(1), [2, 12], 0);
            Check(tensor.Unsqueeze(0), [1, 2, 3, 4], 0);
            Check(tensor.Unsqueeze(0).Squeeze(), [2, 3, 4], 0);
            Check(tensor.Permute(2, 0, 1), [4, 2, 3], 0);
            Check(tensor.Slice(1), [3, 4], 12);
            Check(tensor.Slice(1, 1..3, TensorSlice.All), [2, 4], 16);
            Check(tensor.Slice(TensorSlice.All, ^1.., 2), [2, 1], 10);
            using var permuted = tensor.Permute(2, 1, 0);
            SequenceEqual([0f, 12f, 4f, 16f], permuted.ToArray<float>().Take(4));
            Throws<ArgumentException>(() => tensor.Slice(0, 0, 0, 0));
        }

        [TestMethod]
        public async Task TensorMath()
        {
            using var transformers = await Transformers.Init();
            using var tensor = new Tensor([1f, 2f, 3f, 4f], 2, 2);
            void Check(Tensor result, params double[] expected)
            {
                using (result) Close(expected, result.ToArray<float>());
            }
            Check(tensor.Add(1), 2, 3, 4, 5);
            Check(tensor.Sub(1), 0, 1, 2, 3);
            Check(tensor.Mul(2), 2, 4, 6, 8);
            Check(tensor.Div(2), 0.5, 1, 1.5, 2);
            Check(tensor.Remainder(3), 1, 2, 0, 1);
            Check(tensor.Neg(), -1, -2, -3, -4);
            Check(tensor.Clamp(2, 3), 2, 2, 3, 3);
            Check(tensor.Sum(), 10);
            Check(tensor.Sum(0), 4, 6);
            Check(tensor.Mean(), 2.5);
            Check(tensor.Mean(1), 1.5, 3.5);
            Check(tensor.Min(), 1);
            Check(tensor.Max(1), 2, 4);
            Check(tensor.Norm(), Math.Sqrt(30));
            Check(tensor.Normalize(), 1 / Math.Sqrt(5), 2 / Math.Sqrt(5), 0.6, 0.8);
            using (var kept = tensor.Mean(1, keepDim: true)) SequenceEqual([2, 1], kept.Dims);
            using (var index = tensor.ArgMax()) Equal(3L, index.Item<long>());
            using (var greater = tensor.Gt(2))
            {
                Equal(TensorType.Bool, greater.Type);
                SequenceEqual<byte>([0, 0, 1, 1], greater.ToArray<byte>());
            }
            using (var ints = tensor.To(TensorType.Int64)) SequenceEqual([1L, 2L, 3L, 4L], ints.ToArray<long>());
            tensor.MulInPlace(10);
            tensor.AddInPlace(1);
            SequenceEqual([11f, 21f, 31f, 41f], tensor.ToArray<float>());
        }

        [TestMethod(Timeout = 60_000)]
        public async Task TensorFunctions()
        {
            using var transformers = await Transformers.Init();
            using var a = new Tensor([1f, 2f, 3f, 4f], 2, 2);
            using var b = new Tensor([5f, 6f, 7f, 8f], 2, 2);
            using (var cat = transformers.Cat([a, b])) Equal("float32[4, 2]", cat.ToString());
            using (var cat = transformers.Cat([a, b], 1)) SequenceEqual([1f, 2f, 5f, 6f, 3f, 4f, 7f, 8f], cat.ToArray<float>());
            using (var stack = transformers.Stack([a, b])) SequenceEqual([2, 2, 2], stack.Dims);
            using (var product = await transformers.MatMul(a, b)) SequenceEqual([19f, 22f, 43f, 50f], product.ToArray<float>());
            using (var ones = transformers.Ones(2, 2)) SequenceEqual([1L, 1L, 1L, 1L], ones.ToArray<long>());
            using (var zeros = transformers.ZerosLike(a)) Equal("int64[2, 2]", zeros.ToString());
            using (var full = transformers.Full([3], 0.5)) SequenceEqual([0.5f, 0.5f, 0.5f], full.ToArray<float>());

            var (values, indices) = await transformers.TopK(a, 1);
            using (values) SequenceEqual([2f, 4f], values.ToArray<float>());
            using (indices) SequenceEqual([1L, 1L], indices.ToArray<long>());
            var (all, allIndices) = await transformers.TopK(a);
            using (all) SequenceEqual([2f, 1f, 4f, 3f], all.ToArray<float>());
            allIndices.Dispose();

            using (var part = await transformers.Slice(a, [1], [2], [0])) SequenceEqual([3f, 4f], part.ToArray<float>());
            var (std, mean) = transformers.StdMean(a);
            using (std) Close(1.2909944, std.Item<float>());
            using (mean) Close(2.5, mean.Item<float>());
            using (var normalized = transformers.LayerNorm(a, [2])) Close([-1, 1, -1, 1], normalized.ToArray<float>(), 1e-3);

            using var hidden = new Tensor([1f, 2f, 3f, 4f, 100f, 100f], 1, 3, 2);
            using var mask = new Tensor([1L, 1L, 0L], 1, 3);
            using (var pooled = transformers.MeanPooling(hidden, mask)) Close([2, 3], pooled.ToArray<float>());

            using var image = new Tensor(Enumerable.Range(0, 120).Select(x => (float)x).ToArray(), 2, 3, 4, 5);
            using (var resized = await transformers.Interpolate(image, 3, 2))
            {
                SequenceEqual([2, 3, 3, 2], resized.Dims);
                Close([1.5833335, 4.0833335, 8.25, 10.75], resized.ToArray<float>().Take(4).ToArray());
            }

            transformers.SetSeed(42);
            using (var random = transformers.Rand(1)) Close(0.6394268, random.Item<float>());
            transformers.SetSeed(null);

            using var scores = new Float32Array([1f, 2f, 3f]);
            using (var probabilities = transformers.Softmax(scores)) Close([0.09003057, 0.24472848, 0.66524094], probabilities.ToArray());
            using (var logs = transformers.LogSoftmax(scores)) Close([-2.4076059, -1.4076059, -0.4076059], logs.ToArray());
            Close(32, Transformers.Dot([1f, 2f, 3f], [4f, 5f, 6f]));
            Close(0.9746318, Transformers.CosSim([1f, 2f, 3f], [4f, 5f, 6f]));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task Registry()
        {
            const string modelId = "hf-internal-testing/tiny-random-BertForMaskedLM";
            var options = new ModelFilesOptions { Dtype = Dtype.Fp32 };
            var files = await ModelRegistry.GetPipelineFiles(PipelineTask.FillMask, modelId, options);
            True(files.Contains("onnx/model.onnx") && files.Contains("tokenizer.json") && files.Contains("config.json"), $"files: {string.Join(", ", files)}");
            True((await ModelRegistry.GetModelFiles(modelId, options)).Contains("onnx/model.onnx"), "GetModelFiles");
            True((await ModelRegistry.GetTokenizerFiles(modelId)).Contains("tokenizer.json"), "GetTokenizerFiles");
            True((await ModelRegistry.GetAvailableDtypes(modelId)).Contains(Dtype.Fp32), "GetAvailableDtypes");

            var file = await ModelRegistry.GetFileMetadata(modelId, "onnx/model.onnx");
            True(file.Exists && file.Size > 1000, $"exists {file.Exists}, size {file.Size}");
            await ThrowsAsync<Exception>(() => ModelRegistry.GetAvailableDtypes("SpawnDev/this-model-does-not-exist"));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task RegistryCache()
        {
            // a model no other test uses, because it is removed from the cache
            const string modelId = "hf-internal-testing/tiny-random-RobertaForMaskedLM";
            var options = new ModelFilesOptions { Dtype = Dtype.Fp32 };
            using var transformers = await Transformers.Init();
            await using (await transformers.FillMaskPipeline(modelId, Fp32)) { }
            True(await ModelRegistry.IsPipelineCached(PipelineTask.FillMask, modelId, options), "cached after loading");
            var check = await ModelRegistry.IsPipelineCachedFiles(PipelineTask.FillMask, modelId, options);
            True(check.AllCached && check.Files.Length > 2 && check.Files.All(x => x.Cached), "IsPipelineCachedFiles");
            var cleared = await ModelRegistry.ClearPipelineCache(PipelineTask.FillMask, modelId, options);
            Equal(check.Files.Length, cleared.FilesDeleted, "files deleted");
            True(cleared.Files.All(x => x.Deleted && x.WasCached), "ClearPipelineCache");
            True(!await ModelRegistry.IsPipelineCached(PipelineTask.FillMask, modelId, options), "not cached after clearing");
        }
    }
}
