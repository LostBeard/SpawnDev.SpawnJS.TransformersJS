using SpawnDev.SpawnJS.JSObjects;
using SpawnDev.UnitTesting;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.UnitTests
{
    /// <summary>
    /// Tokenizers, processors and models without a pipeline, and WebGPU.
    /// </summary>
    public class ModelTests : TestBase
    {
        [TestMethod(Timeout = ModelTimeout)]
        public async Task Tokenizer()
        {
            using var tokenizer = await AutoTokenizer.FromPretrained("Xenova/bert-base-uncased");
            SequenceEqual([101, 7592, 2088, 999, 102], tokenizer.Encode("Hello world!"));
            SequenceEqual([7592, 2088, 999], tokenizer.Encode("Hello world!", addSpecialTokens: false));
            SequenceEqual(["hello", "world", "!"], tokenizer.Tokenize("Hello world!"));
            Equal("[CLS] hello world! [SEP]", tokenizer.Decode([101, 7592, 2088, 999, 102]));
            Equal("hello world!", tokenizer.Decode([101, 7592, 2088, 999, 102], skipSpecialTokens: true));
            Equal(2088, tokenizer.ConvertTokensToIds("world"));
            Equal(512.0, tokenizer.ModelMaxLength);
            Equal("[PAD]", tokenizer.PadToken);
            Equal(0, tokenizer.PadTokenId);
            Equal(102, tokenizer.SepTokenId);
            True(tokenizer.AllSpecialTokens.Contains("[MASK]") && tokenizer.AllSpecialIds.Contains(103), "special tokens");
            True(!tokenizer.HasChatTemplate, "HasChatTemplate");
            Equal("BertTokenizer", tokenizer.Config.GetProperty("tokenizer_class").GetString());

            using var one = tokenizer.Call("Hello world!");
            SequenceEqual(["input_ids", "attention_mask", "token_type_ids"], one.Keys);
            using (var ids = one.InputIds)
            {
                Equal("int64[1, 5]", ids.ToString());
                SequenceEqual([101L, 7592L, 2088L, 999L, 102L], ids.ToArray<long>());
                Equal("hello world!", tokenizer.BatchDecode(ids, skipSpecialTokens: true).Single());
                Equal("hello world!", tokenizer.Decode(ids, skipSpecialTokens: true));
            }
            using (var types = one.TokenTypeIds) True(types != null, "TokenTypeIds");
            Throws<KeyNotFoundException>(() => _ = one["pixel_values"]);

            using var batch = tokenizer.Call(["Hello world!", "Hi"], new() { Padding = true, Truncation = true });
            using (var mask = batch.AttentionMask) SequenceEqual([1L, 1L, 1L, 0L, 0L], mask.ToRows<long>()[1]);
            using var pair = tokenizer.Call("a", new() { TextPair = "b", Padding = "max_length", MaxLength = 8 });
            using (var types = pair.TokenTypeIds!) SequenceEqual([0L, 0L, 0L, 1L, 1L, 0L, 0L, 0L], types.ToArray<long>());
            SequenceEqual(["hello", "world"], tokenizer.BatchDecode([[7592], [2088]]));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ChatTemplate()
        {
            using var tokenizer = await AutoTokenizer.FromPretrained("HuggingFaceTB/SmolLM2-135M-Instruct");
            True(tokenizer.HasChatTemplate, "HasChatTemplate");
            ChatMessage[] chat = [ChatMessage.System("Be brief."), ChatMessage.User("Hi")];
            var text = tokenizer.RenderChatTemplate(chat, new() { AddGenerationPrompt = true });
            Equal("<|im_start|>system\nBe brief.<|im_end|>\n<|im_start|>user\nHi<|im_end|>\n<|im_start|>assistant\n", text);
            using var inputs = tokenizer.ApplyChatTemplate(chat, new() { AddGenerationPrompt = true });
            using var ids = inputs.InputIds;
            Equal(text, tokenizer.Decode(ids));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ModelForward()
        {
            const string modelId = "hf-internal-testing/tiny-random-BertForSequenceClassification";
            using var transformers = await Transformers.Init();
            using var tokenizer = await AutoTokenizer.FromPretrained(modelId);
            await using var model = await AutoModelForSequenceClassification.FromPretrained(modelId, Fp32);
            Equal("input_ids", model.MainInputName);
            using (var config = model.Config)
            {
                Equal("bert", config.ModelType);
                Equal(512, config.MaxPositionEmbeddings);
                Equal(32, config.Get<int>("hidden_size"));
                Equal("bert", config.ToJson().GetProperty("model_type").GetString());
            }

            using var inputs = tokenizer.Call("a");
            using var output = await model.Call(inputs);
            SequenceEqual(["logits"], output.Keys);
            using var logits = output.Logits;
            SequenceEqual([1, 2], logits.Dims);
            using var data = logits.GetData<Float32Array>();
            using var probabilities = transformers.Softmax(data);
            Close(0.50769764, probabilities[0]);

            // the same with tensors made by hand
            using var ids = inputs.InputIds;
            using var mask = transformers.OnesLike(ids);
            using var types = transformers.ZerosLike(ids);
            using var second = await model.Call(new Dictionary<string, Tensor> { ["input_ids"] = ids, ["attention_mask"] = mask, ["token_type_ids"] = types });
            using var secondLogits = second.Logits;
            SequenceEqual(logits.ToArray<float>(), secondLogits.ToArray<float>());

            // and with ONNX Runtime directly
            var session = model.Sessions["model"];
            using (session)
            {
                True(session.InputNames.Contains("input_ids") && session.OutputNames.Contains("logits"), "session names");
                using var ortIds = ids.OrtTensor;
                using var ortMask = mask.OrtTensor;
                using var ortTypes = types.OrtTensor;
                var results = await session.Run(new() { ["input_ids"] = ortIds, ["attention_mask"] = ortMask, ["token_type_ids"] = ortTypes });
                using var result = new Tensor(results["logits"]);
                SequenceEqual(logits.ToArray<float>(), result.ToArray<float>());
                foreach (var item in results.Values) item.Dispose();
            }
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ModelByClassName()
        {
            const string modelId = "hf-internal-testing/tiny-random-BertModel";
            using var tokenizer = await AutoTokenizer.FromPretrained(modelId);
            await using var byName = await PreTrainedModel.FromPretrained("BertModel", modelId, Fp32);
            await using var auto = await AutoModel.FromPretrained(modelId, Fp32);
            using var inputs = tokenizer.Call("a");
            using var a = await byName.Call(inputs);
            using var b = await auto.Call(inputs);
            using var hiddenA = a.LastHiddenState;
            using var hiddenB = b.LastHiddenState;
            Equal(3, hiddenA.Dims.Length);
            SequenceEqual(hiddenA.ToArray<float>(), hiddenB.ToArray<float>());
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ImageProcessorAndModel()
        {
            const string modelId = "hf-internal-testing/tiny-random-vit";
            using var processor = await AutoProcessor.FromPretrained(modelId);
            await using var model = await AutoModelForImageClassification.FromPretrained(modelId, Fp32);
            using (var cats = await RawImage.Read(Assets + "cats.jpg"))
            using (var wide = await processor.Call(cats)) SequenceEqual([480, 640], wide.OriginalSizes!.Single());
            using var image = await RawImage.Read(Assets + "white-image.png");
            using var inputs = await processor.Call(image);
            using (var pixels = inputs.PixelValues!) Equal(4, pixels.Dims.Length);
            True(inputs.InputIds == null, "an image has no InputIds");
            using var output = await model.Call(inputs);
            using (var logits = output.Logits) SequenceEqual([1, 2], logits.Dims);

            using var imageProcessor = processor.ImageProcessor!;
            using var both = await imageProcessor.Call([image, image]);
            using (var pixels = both.PixelValues!) Equal(2, pixels.Dims[0]);
            using var auto = await AutoImageProcessor.FromPretrained(modelId);
            using var again = await auto.Call(image);
            True(again.ContainsKey("pixel_values"), "AutoImageProcessor");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task AudioFeatureExtractor()
        {
            const string modelId = "Xenova/tiny-random-WhisperForConditionalGeneration";
            using var extractor = await AutoFeatureExtractor.FromPretrained(modelId);
            Equal(16000, extractor.SamplingRate);
            using var silence = new Float32Array(16000);
            using var inputs = await extractor.Call(silence);
            using var features = inputs.InputFeatures!;
            SequenceEqual([1, 80, 3000], features.Dims);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task WebGPU()
        {
            if (!await TransformersEnv.IsWebGPUAvailable(allowSoftware: true)) throw new UnsupportedTestException("this browser has no WebGPU adapter");
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.FeatureExtractionPipeline("hf-internal-testing/tiny-random-BertModel", new() { Dtype = Dtype.Fp32, Device = Device.WebGPU });
            await using var cpu = await transformers.FeatureExtractionPipeline("hf-internal-testing/tiny-random-BertModel", Fp32);
            using var a = await pipe.Call("This is a simple test.", new() { Pooling = Pooling.Mean, Normalize = true });
            using var b = await cpu.Call("This is a simple test.", new() { Pooling = Pooling.Mean, Normalize = true });
            Close(1, Transformers.CosSim(a.ToArray<float>(), b.ToArray<float>()), 1e-3, "similarity of the WebGPU and WebAssembly results");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task WebGPUBuffers()
        {
            if (!await TransformersEnv.IsWebGPUAvailable(allowSoftware: true)) throw new UnsupportedTestException("this browser has no WebGPU adapter");
            const string modelId = "hf-internal-testing/tiny-random-vit";
            using var transformers = await Transformers.Init();
            // leave the output on the GPU
            var options = new PretrainedModelOptions { Dtype = Dtype.Fp32, Device = Device.WebGPU, SessionOptions = new() { PreferredOutputLocation = "gpu-buffer" } };
            await using var model = await AutoModelForImageClassification.FromPretrained(modelId, options);
            using var processor = await AutoProcessor.FromPretrained(modelId);
            using var image = await RawImage.Read(Assets + "white-image.png");
            using var inputs = await processor.Call(image);
            using var expectedOutput = await model.Call(inputs);
            var expectedLogits = expectedOutput.Logits;
            Equal("gpu-buffer", expectedLogits.Location);
            using var expectedOrt = expectedLogits.OrtTensor;
            using (var buffer = expectedOrt.GPUBuffer) True(buffer != null, "GPUBuffer");
            using var expected = await expectedOrt.GetData<Float32Array>();

            // the input from a buffer that is already on the GPU
            using var env = transformers.Env;
            using var onnx = env.Onnx;
            using var webgpu = onnx.WebGPU;
            using var device = (await webgpu.GetDevice())!;
            using var pixels = inputs.PixelValues!;
            using var data = pixels.GetData<Float32Array>();
            using var gpuBuffer = device.CreateBuffer(new GPUBufferDescriptor { Size = (ulong)data.ByteLength, Usage = GPUBufferUsage.Storage | GPUBufferUsage.CopyDst | GPUBufferUsage.CopySrc });
            using (var queue = device.Queue) queue.WriteBuffer(gpuBuffer, 0, data);
            using var ortInput = OnnxTensor.FromGPUBuffer(gpuBuffer, new() { DataType = TensorType.Float32, Dims = pixels.Dims });
            using var input = new Tensor(ortInput);
            using var output = await model.Call(new Dictionary<string, Tensor> { ["pixel_values"] = input });
            var logits = output.Logits;
            using var ort = logits.OrtTensor;
            using var actual = await ort.GetData<Float32Array>();
            Close(expected.ToArray().Select(x => (double)x).ToArray(), actual.ToArray(), 1e-4, "logits");
            logits.DisposeJS();
            expectedLogits.DisposeJS();
            gpuBuffer.Destroy();
        }
    }
}
