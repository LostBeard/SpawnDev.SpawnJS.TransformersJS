using SpawnDev.SpawnJS.JSObjects;
using SpawnDev.UnitTesting;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.UnitTests
{
    /// <summary>
    /// <see cref="RawImage"/> without models.
    /// </summary>
    public class RawImageTests : TestBase
    {
        // 2 x 2: red, green / blue, white
        static readonly byte[] Rgb = [255, 0, 0, 0, 255, 0, 0, 0, 255, 255, 255, 255];
        static readonly byte[] Rgba = [255, 0, 0, 255, 0, 255, 0, 255, 0, 0, 255, 255, 255, 255, 255, 255];

        [TestMethod]
        public async Task CreateAndConvert()
        {
            using var transformers = await Transformers.Init();
            using var image = new RawImage(Rgb, 2, 2, 3);
            Equal("RawImage 2 x 2 x 3", image.ToString());
            SequenceEqual(Rgb, image.ToArray());
            using var copy = image.Clone();
            image.Rgba();
            SequenceEqual(Rgba, image.ToArray());
            Equal(3, copy.Channels, "the clone was not changed");
            image.Grayscale();
            Equal(4, image.ToArray().Length);
            image.Convert(3);
            Equal(3, image.Channels);
            Throws<ArgumentException>(() => new RawImage(Rgb, 3, 2, 3));

            using var data = new Uint8ClampedArray(Rgb);
            using var shared = new RawImage(data, 2, 2, 3);
            data[0] = 7;
            Equal((byte)7, shared.ToArray()[0], "the pixels are not copied");
        }

        [TestMethod]
        public async Task ResizeCropPad()
        {
            using var transformers = await Transformers.Init();
            using var image = new RawImage(new byte[640 * 480 * 3], 640, 480, 3);
            using var half = await image.Resize(320, -1);
            Equal("RawImage 320 x 240 x 3", half.ToString());
            using var small = await image.Resize(-1, 100);
            Equal("RawImage 133 x 100 x 3", small.ToString()); // 133.33 in Javascript
            using var center = await small.CenterCrop(50, 60);
            Equal("RawImage 50 x 60 x 3", center.ToString());
            using var padded = await center.Pad(1, 2, 3, 4);
            Equal("RawImage 53 x 67 x 3", padded.ToString());
            using var corner = await padded.Crop(0, 0, 9, 19);
            Equal("RawImage 10 x 20 x 3", corner.ToString());
            Equal("RawImage 640 x 480 x 3", image.ToString(), "the input was not changed");

            // the right pixels, not only the right size: the blue pixel of a 2 x 2 image, then with a black border on its left
            using var colors = new RawImage(Rgb, 2, 2, 3);
            using var blue = await colors.Crop(0, 1, 0, 1);
            SequenceEqual<byte>([0, 0, 255], blue.ToArray());
            using var bordered = await blue.Pad(1, 0, 0, 0);
            SequenceEqual<byte>([0, 0, 0, 0, 0, 255], bordered.ToArray());
        }

        [TestMethod]
        public async Task TensorsAndChannels()
        {
            using var transformers = await Transformers.Init();
            using var image = new RawImage(Rgb, 2, 2, 3);
            using var chw = image.ToTensor();
            Equal("uint8[3, 2, 2]", chw.ToString());
            SequenceEqual<byte>([255, 0, 0, 255], chw.ToArray<byte>().Take(4));
            using var hwc = image.ToTensor("HWC");
            SequenceEqual([2, 2, 3], hwc.Dims);
            using var back = RawImage.FromTensor(chw);
            SequenceEqual(Rgb, back.ToArray());

            var channels = image.Split();
            Equal(3, channels.Length);
            SequenceEqual<byte>([255, 0, 0, 255], channels[0].ToArray());
            back.PutAlpha(channels[0]);
            SequenceEqual<byte>([255, 0, 0, 255, 0, 255, 0, 0], back.ToArray().Take(8));
            foreach (var channel in channels) channel.Dispose();
        }

        [TestMethod]
        public async Task CanvasBlobAndImageData()
        {
            using var transformers = await Transformers.Init();
            using var image = new RawImage(Rgb, 2, 2, 3);
            using var canvas = image.ToCanvas();
            using (var fromCanvas = RawImage.FromCanvas(canvas)) SequenceEqual(Rgba, fromCanvas.ToArray());
            using (var read = await RawImage.Read(canvas)) SequenceEqual(Rgba, read.ToArray());

            using var imageData = image.ToImageData();
            using (var fromImageData = RawImage.FromImageData(imageData)) SequenceEqual(Rgba, fromImageData.ToArray());

            using var blob = await image.ToBlob();
            Equal("image/png", blob.Type);
            using (var fromBlob = await RawImage.FromBlob(blob)) SequenceEqual(Rgba, fromBlob.ToArray());
            using (var read = await RawImage.Read(blob)) SequenceEqual(Rgba, read.ToArray());

            using var buffer = await blob.ArrayBuffer();
            using var bytes = new Uint8Array(buffer);
            using (var fromBytes = await RawImage.Read(bytes.ReadBytes())) SequenceEqual(Rgba, fromBytes.ToArray());

            var dataUrl = await image.ToDataURL();
            True(dataUrl.StartsWith("data:image/png;base64,"), "ToDataURL");
            using (var fromUrl = await RawImage.FromURL(dataUrl)) SequenceEqual(Rgba, fromUrl.ToArray());
        }

        [TestMethod]
        public async Task ImageElementAndBitmap()
        {
            using var transformers = await Transformers.Init();
            using var source = new RawImage(Rgb, 2, 2, 3);
            using var element = new HTMLImageElement();
            element.Src = await source.ToDataURL();
            await element.Decode();
            using (var fromElement = RawImage.FromImage(element)) SequenceEqual(Rgba, fromElement.ToArray());
            using var empty = new HTMLImageElement();
            Throws<InvalidOperationException>(() => RawImage.FromImage(empty));

            using var canvas = source.ToCanvas();
            using var bitmap = canvas.TransferToImageBitmap();
            using (var fromBitmap = RawImage.FromImageBitmap(bitmap)) SequenceEqual(Rgba, fromBitmap.ToArray());
        }

        [TestMethod(Timeout = 60_000)]
        public async Task ReadUrl()
        {
            using var transformers = await Transformers.Init();
            using var image = await RawImage.Read(Assets + "cats.jpg");
            Equal(640, image.Width);
            Equal(480, image.Height);
            using var url = new URL(Assets + "white-image.png");
            using var white = await RawImage.Read(url);
            True(white.ToArray().All(x => x == 255), "all pixels are white");
        }

        [TestMethod]
        public async Task Video()
        {
            using var transformers = await Transformers.Init();
            using var a = new RawImage(Rgb, 2, 2, 3);
            using var b = new RawImage(Rgb, 2, 2, 3);
            using var video = new RawVideo([a, b], 4);
            Equal(4.0, video.Duration);
            Equal(2, video.Width);
            var frames = video.Frames;
            Equal(2, frames.Length);
            True(frames[1].Timestamp > frames[0].Timestamp, "timestamps go up");
            using (var image = frames[0].Image) SequenceEqual(Rgb, image.ToArray());
            foreach (var frame in frames) frame.Dispose();
        }
    }

    public class ImagePipelineTests : TestBase
    {
        const string White = Assets + "white-image.png";
        const string Blue = Assets + "blue-image.png";
        const string Cats = Assets + "cats.jpg";

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ImageClassification()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ImageClassificationPipeline("hf-internal-testing/tiny-random-vit", Fp32);
            var output = await pipe.Call(White, new() { TopK = 1 });
            Equal("LABEL_1", output.Single().Label);
            Close(0.50205338, output[0].Score);
            Equal(2, (await pipe.Call(White)).Length);
            using var image = await RawImage.Read(White);
            Close(0.50205338, (await pipe.Call(image))[0].Score, what: "RawImage");
            using var canvas = image.ToCanvas();
            Close(0.50205338, (await pipe.Call(canvas))[0].Score, what: "canvas");
            using var blob = await image.ToBlob();
            Close(0.50205338, (await pipe.Call(blob))[0].Score, what: "Blob");
            var batch = await pipe.Call([White, image], new() { TopK = 1 });
            SequenceEqual([1, 1], batch.Select(x => x.Length));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ZeroShotImageClassification()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ZeroShotImageClassificationPipeline("hf-internal-testing/tiny-random-GroupViTModel", Fp32);
            var output = await pipe.Call(White, ["cat", "dog"]);
            SequenceEqual(["cat", "dog"], output.Select(x => x.Label));
            Close(0.59906626, output[0].Score);
            Equal(2, (await pipe.Call([White, Blue], ["cat", "dog"], new() { HypothesisTemplate = "a picture of {}" })).Length);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ObjectDetection()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ObjectDetectionPipeline("hf-internal-testing/tiny-random-DetrForObjectDetection", Fp32);
            Equal(0, (await pipe.Call(White)).Length, "objects at the default threshold");
            var all = await pipe.Call(White, new() { Threshold = 0 });
            Equal(12, all.Length);
            Equal("LABEL_31", all[0].Label);
            Close(0.02036044, all[0].Score);
            Close(56, all[0].Box.XMin, 1);
            Close(167, all[0].Box.YMax, 1);
        }

        // A real model and photo, with boxes from 0 to 1
        [TestMethod(Timeout = ModelTimeout)]
        public async Task ObjectDetectionPhoto()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ObjectDetectionPipeline("Xenova/yolos-tiny", Fp32);
            var objects = await pipe.Call(Cats, new() { Threshold = 0.9, Percentage = true });
            SequenceEqual(["cat", "cat", "remote", "remote"], objects.Select(x => x.Label).Order());
            var remote = objects.Where(x => x.Label == "remote").MinBy(x => x.Box.XMin)!;
            Close(0.99213, remote.Score, 0.01);
            Close(32 / 640.0, remote.Box.XMin, 0.01);
            Close(78 / 480.0, remote.Box.YMin, 0.01);
            Close((185 - 32) / 640.0, remote.Box.Width, 0.01);
            Close((117 - 78) / 480.0, remote.Box.Height, 0.01);
        }

        // The ONNX Runtime build that Transformers.js 4.3.2 loads cannot cast to double, which OWL-ViT and OWLv2 need. The build without
        // WebGPU can. A page loads ONNX Runtime once, so this test needs a page where no model was loaded yet.
        [TestMethod(Timeout = ModelTimeout, Category = OwnPage)]
        public async Task ZeroShotObjectDetection()
        {
            using var transformers = await Transformers.Init();
            using var env = transformers.Env;
            using var onnx = env.Onnx;
            using var wasm = onnx.Wasm;
            if (wasm.JSRef!.Has("wasmBinary")) throw new UnsupportedTestException("ONNX Runtime is already loaded. Reload the page and run this test first.");
            var paths = wasm.WasmPaths!.As<OnnxWasmFilePaths>()!;
            wasm.WasmPaths = new OnnxWasmFilePaths { Mjs = paths.Mjs!.Replace(".asyncify.", "."), Wasm = paths.Wasm!.Replace(".asyncify.", ".") };
            await using var pipe = await transformers.ZeroShotObjectDetectionPipeline("hf-internal-testing/tiny-random-OwlViTForObjectDetection", Fp32);
            string[] labels = ["hello", "hello world"];
            Equal(512, (await pipe.Call(White, labels)).Length);
            var three = await pipe.Call(White, labels, new() { TopK = 3, Threshold = 0.05 });
            Equal(3, three.Length);
            Equal("hello", three[0].Label);
            Close(0.60284203, three[0].Score, 1e-3);
            var batch = await pipe.Call([White, Blue], labels, new() { TopK = 3, Threshold = 0.05 });
            Close(0.66223663, batch[1][0].Score, 1e-3);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ImageFeatureExtraction()
        {
            using var transformers = await Transformers.Init();
            await using (var pipe = await transformers.ImageFeatureExtractionPipeline("hf-internal-testing/tiny-random-ViTMAEModel", Fp32))
            {
                using var output = await pipe.Call(White);
                SequenceEqual([1, 91, 32], output.Dims);
            }
            await using (var pipe = await transformers.ImageFeatureExtractionPipeline("hf-internal-testing/tiny-random-CLIPModel", Fp32))
            {
                using var output = await pipe.Call([White, Blue]);
                SequenceEqual([2, 64], output.Dims);
                using var mean = output.Mean();
                Close(-0.11006652, mean.Item<float>());
            }
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task DepthEstimation()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.DepthEstimationPipeline("hf-internal-testing/tiny-random-DPTForDepthEstimation", Fp32);
            using var output = await pipe.Call(White);
            SequenceEqual([224, 224], output.PredictedDepth.Dims);
            Equal("RawImage 224 x 224 x 1", output.Depth.ToString());
            var batch = await pipe.Call([White, Blue]);
            Equal(2, batch.Length);
            foreach (var item in batch) item.Dispose();
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ImageToImage()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ImageToImagePipeline("hf-internal-testing/tiny-random-Swin2SRForImageSuperResolution", Fp32);
            using var white = new RawImage(Enumerable.Repeat((byte)255, 32 * 32 * 3).ToArray(), 32, 32, 3);
            using var output = await pipe.Call(white);
            Equal("RawImage 64 x 64 x 3", output.ToString());
            Close(110.107421875, output.ToArray().Average(x => (double)x), 0.5);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ImageToText()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ImageToTextPipeline("hf-internal-testing/tiny-random-VisionEncoderDecoderModel-vit-gpt2", Fp32);
            Equal("", (await pipe.Call(White, new() { MaxNewTokens = 5 })).Single().GeneratedText);
            Equal(2, (await pipe.Call([White, Blue], new() { MaxNewTokens = 5 })).Length);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task DocumentQuestionAnswering()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.DocumentQuestionAnsweringPipeline("hf-internal-testing/tiny-random-VisionEncoderDecoderModel-donutswin-mbart", Fp32);
            using var white = new RawImage(Enumerable.Repeat((byte)255, 64 * 32 * 3).ToArray(), 64, 32, 3);
            Equal(null, (await pipe.Call(white, "What is the invoice number?", new() { MaxNewTokens = 5 })).Single().Answer);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task BackgroundRemoval()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.BackgroundRemovalPipeline("onnx-community/mediapipe_selfie_segmentation", Fp32);
            using var image = await RawImage.Read(Assets + "portrait-of-woman_small.jpg");
            using var output = await pipe.Call(image);
            Equal($"RawImage {image.Width} x {image.Height} x 4", output.ToString());
            var pixels = output.ToArray();
            var alpha = Enumerable.Range(0, pixels.Length / 4).Select(i => pixels[i * 4 + 3]).ToArray();
            var visible = alpha.Count(x => x > 127) / (double)alpha.Length;
            True(visible is > 0.1 and < 0.9, $"the person is visible and the background is not: {visible:P0} of the pixels are visible");
            Equal(3, image.Channels, "the input was not changed");
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ImageSegmentation()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ImageSegmentationPipeline("Xenova/segformer_b0_clothes", Fp32);
            using var image = await RawImage.Read(Assets + "young-man-standing-and-leaning-on-car.jpg");
            var output = await pipe.Call(image);
            SequenceEqual(["Background", "Hair", "Upper-clothes", "Pants", "Left-shoe", "Right-shoe", "Face", "Right-leg", "Left-arm", "Right-arm", "Bag"], output.Select(x => x.Label!));
            foreach (var item in output)
            {
                using (item)
                {
                    Equal($"RawImage {image.Width} x {image.Height} x 1", item.Mask.ToString());
                    True(item.Score == null, "semantic segmentation has no score");
                }
            }
        }
    }
}
