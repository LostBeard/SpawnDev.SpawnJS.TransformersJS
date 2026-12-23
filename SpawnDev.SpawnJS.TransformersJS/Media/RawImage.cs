namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// An image as raw pixels, the form every vision model works on.<br/>
    /// https://huggingface.co/docs/transformers.js/api/utils/image
    /// </summary>
    /// <remarks>
    /// As in Javascript, the methods that convert or resize change the image itself. They return nothing here, so there is no second
    /// reference to dispose. Use <see cref="Clone"/> first to keep the original.
    /// </remarks>
    public class RawImage : SpawnJSObject
    {
        /// <inheritdoc/>
        public RawImage(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates an image over pixel data. The data is not copied.
        /// </summary>
        /// <param name="data">The pixels, row by row, channels interleaved.</param>
        /// <param name="width">The width in pixels.</param>
        /// <param name="height">The height in pixels.</param>
        /// <param name="channels">The number of channels: 1 grayscale, 2 grayscale and alpha, 3 RGB, 4 RGBA.</param>
        public RawImage(Uint8ClampedArray data, int width, int height, int channels) : base(Transformers.Module.New("RawImage", data, width, height, channels)) { }

        /// <inheritdoc cref="RawImage(Uint8ClampedArray, int, int, int)"/>
        public RawImage(Uint8Array data, int width, int height, int channels) : base(Transformers.Module.New("RawImage", data, width, height, channels)) { }

        /// <summary>
        /// Creates an image from pixel data in .NET. The data is copied to Javascript.
        /// </summary>
        /// <inheritdoc cref="RawImage(Uint8ClampedArray, int, int, int)"/>
        public RawImage(byte[] data, int width, int height, int channels) : base(Create(data, width, height, channels)) { }

        static SpawnJSObjectReference Create(byte[] data, int width, int height, int channels)
        {
            if (data.Length != (long)width * height * channels) throw new ArgumentException($"{width} x {height} x {channels} needs {(long)width * height * channels} bytes. {data.Length} were given.", nameof(data));
            using var jsData = new Uint8ClampedArray(data);
            return Transformers.Module.New("RawImage", jsData, width, height, channels);
        }

        /// <summary>
        /// Reads an image from a URL, a <see cref="Blob"/> or <see cref="JSObjects.File"/>, a canvas, or another image.
        /// </summary>
        public static async Task<RawImage> Read(ImageInput input) => await (await Transformers.GetModule()).CallAsync<ImageInput, RawImage>("RawImage.read", input);

        /// <summary>
        /// Reads an image from the bytes of an image file, such as a PNG or JPEG.
        /// </summary>
        /// <param name="file">The contents of the image file.</param>
        /// <param name="mimeType">The type of the file. Browsers detect common types from the contents, so it can usually be left out.</param>
        public static async Task<RawImage> Read(byte[] file, string mimeType = "")
        {
            using var data = new Uint8Array(file);
            using var blob = new Blob(new TypedArray[] { data }, new BlobOptions { Type = mimeType });
            return await FromBlob(blob);
        }

        /// <summary>Reads an image from a URL.</summary>
        public static async Task<RawImage> FromURL(string url) => await (await Transformers.GetModule()).CallAsync<string, RawImage>("RawImage.fromURL", url);

        /// <summary>Reads an image from a <see cref="Blob"/> or <see cref="JSObjects.File"/>.</summary>
        public static async Task<RawImage> FromBlob(Blob blob) => await (await Transformers.GetModule()).CallAsync<Blob, RawImage>("RawImage.fromBlob", blob);

        /// <summary>Reads the pixels of a canvas. The image is RGBA.</summary>
        public static RawImage FromCanvas(HTMLCanvasElement canvas) => Transformers.Module.Call<HTMLCanvasElement, RawImage>("RawImage.fromCanvas", canvas);

        /// <summary>Reads the pixels of a canvas. The image is RGBA.</summary>
        public static RawImage FromCanvas(OffscreenCanvas canvas) => Transformers.Module.Call<OffscreenCanvas, RawImage>("RawImage.fromCanvas", canvas);

        /// <summary>
        /// Creates an image from a tensor.
        /// </summary>
        /// <param name="tensor">A <c>uint8</c> tensor of 3 dimensions.</param>
        /// <param name="channelFormat">The order of the dimensions: <c>"CHW"</c> (channels first, the usual model output) or <c>"HWC"</c>.</param>
        public static RawImage FromTensor(Tensor tensor, string channelFormat = "CHW") => Transformers.Module.Call<Tensor, string, RawImage>("RawImage.fromTensor", tensor, channelFormat);

        /// <summary>Creates an image over the pixels of an <see cref="ImageData"/>. The data is not copied. The image is RGBA.</summary>
        public static RawImage FromImageData(ImageData imageData)
        {
            using var data = imageData.Data;
            return new RawImage(data, imageData.Width, imageData.Height, 4);
        }

        /// <summary>Draws an image element at its natural size and reads the pixels. The element must have finished loading. The image is RGBA.</summary>
        public static RawImage FromImage(HTMLImageElement image) => Draw(image.NaturalWidth, image.NaturalHeight, (context, width, height) => context.DrawImage(image, 0, 0, width, height));

        /// <summary>Draws the current frame of a video element at its natural size and reads the pixels. The image is RGBA.</summary>
        public static RawImage FromVideo(HTMLVideoElement video) => Draw(video.VideoWidth, video.VideoHeight, (context, width, height) => context.DrawImage(video, 0, 0, width, height));

        /// <summary>Draws a bitmap and reads the pixels. The image is RGBA.</summary>
        public static RawImage FromImageBitmap(ImageBitmap bitmap) => Draw((int)bitmap.Width, (int)bitmap.Height, (context, width, height) => context.DrawImage(bitmap, 0, 0, width, height));

        static RawImage Draw(int width, int height, Action<CanvasRenderingContext2D, int, int> draw)
        {
            if (width <= 0 || height <= 0) throw new InvalidOperationException("The source has no pixels yet. Wait until it has loaded.");
            using var canvas = new OffscreenCanvas(width, height);
            using var context = canvas.Get2DContext(new CanvasRenderingContext2DSettings { WillReadFrequently = true });
            draw(context, width, height);
            return FromCanvas(canvas);
        }

        /// <summary>The width in pixels.</summary>
        public int Width => JSRef!.Get<int>("width");

        /// <summary>The height in pixels.</summary>
        public int Height => JSRef!.Get<int>("height");

        /// <summary>The number of channels: 1 grayscale, 2 grayscale and alpha, 3 RGB, 4 RGBA.</summary>
        public int Channels => JSRef!.Get<int>("channels");

        /// <summary>
        /// The pixels, row by row, channels interleaved. Nothing is copied: writing to it changes the image.
        /// </summary>
        public Uint8Array Data => JSRef!.Get<Uint8Array>("data");

        /// <summary>
        /// Copies the pixels to .NET, row by row, channels interleaved.
        /// </summary>
        public byte[] ToArray()
        {
            using var data = Data;
            return data.ReadBytes();
        }

        /// <summary>Converts this image to grayscale, 1 channel.</summary>
        public void Grayscale() => JSRef!.CallVoid("grayscale");

        /// <summary>Converts this image to RGB, 3 channels.</summary>
        public void Rgb() => JSRef!.CallVoid("rgb");

        /// <summary>Converts this image to RGBA, 4 channels.</summary>
        public void Rgba() => JSRef!.CallVoid("rgba");

        /// <summary>Converts this image to a number of channels: 1, 3 or 4.</summary>
        public void Convert(int channels) => JSRef!.CallVoid("convert", channels);

        /// <summary>
        /// Uses a mask as the alpha channel of this image.
        /// </summary>
        /// <param name="mask">An image of the same size with 1 channel. This image must have 3 or 4.</param>
        public void PutAlpha(RawImage mask) => JSRef!.CallVoid("putAlpha", mask);

        /// <summary>
        /// Returns a resized copy. This image is not changed. Give -1 for the width or the height to keep the aspect ratio.
        /// </summary>
        /// <param name="width">The new width in pixels.</param>
        /// <param name="height">The new height in pixels.</param>
        public Task<RawImage> Resize(int width, int height)
        {
            // Javascript computes the missing size without rounding it, which leaves a fractional width or height on the image
            if (width <= 0 && height > 0) width = Math.Max(1, (int)Math.Round((double)height / Height * Width));
            else if (height <= 0 && width > 0) height = Math.Max(1, (int)Math.Round((double)width / Width * Height));
            return JSRef!.CallAsync<int, int, RawImage>("resize", width, height);
        }

        /// <summary>Returns a copy with transparent or black borders, in pixels. This image is not changed.</summary>
        public Task<RawImage> Pad(int left, int right, int top, int bottom) => JSRef!.CallAsync<int[], RawImage>("pad", [left, right, top, bottom]);

        /// <summary>Returns the part of this image inside a rectangle, in pixels. The maximum coordinates are included. This image is not changed.</summary>
        public Task<RawImage> Crop(int xMin, int yMin, int xMax, int yMax) => JSRef!.CallAsync<int[], RawImage>("crop", [xMin, yMin, xMax, yMax]);

        /// <summary>Returns the center of this image, cut to a size. This image is not changed.</summary>
        public Task<RawImage> CenterCrop(int width, int height) => JSRef!.CallAsync<int, int, RawImage>("center_crop", width, height);

        /// <summary>Splits this image into one image for each channel.</summary>
        public RawImage[] Split() => JSRef!.Call<RawImage[]>("split");

        /// <summary>A copy of this image with its own pixels.</summary>
        public RawImage Clone() => JSRef!.Call<RawImage>("clone");

        /// <summary>
        /// Encodes this image as an image file.
        /// </summary>
        /// <param name="type">The file type.</param>
        /// <param name="quality">The quality of lossy types, 0 to 1.</param>
        public Task<Blob> ToBlob(string type = "image/png", double quality = 1) => JSRef!.CallAsync<string, double, Blob>("toBlob", type, quality);

        /// <summary>
        /// Encodes this image as a data URL, for the <c>src</c> of an <c>img</c> element. For large images an object URL uses less memory:
        /// <c>URL.CreateObjectURL(await image.ToBlob())</c>, revoked after use.
        /// </summary>
        public async Task<string> ToDataURL(string type = "image/png", double quality = 1)
        {
            using var blob = await ToBlob(type, quality);
            return await blob.ToDataURLAsync();
        }

        /// <summary>
        /// This image as a <c>uint8</c> tensor of 3 dimensions.
        /// </summary>
        /// <param name="channelFormat">The order of the dimensions: <c>"CHW"</c> or <c>"HWC"</c>.</param>
        public Tensor ToTensor(string channelFormat = "CHW") => JSRef!.Call<string, Tensor>("toTensor", channelFormat);

        /// <summary>
        /// Draws this image on a new canvas.
        /// </summary>
        public OffscreenCanvas ToCanvas() => JSRef!.Call<OffscreenCanvas>("toCanvas");

        /// <summary>
        /// This image as an <see cref="ImageData"/>, to put on a canvas.
        /// </summary>
        public ImageData ToImageData()
        {
            using var canvas = ToCanvas();
            using var context = canvas.Get2DContext();
            return context.GetImageData(0, 0, canvas.Width, canvas.Height);
        }

        /// <summary>
        /// Downloads this image as a file.
        /// </summary>
        /// <param name="path">The file name. Its extension sets the file type.</param>
        public Task Save(string path) => JSRef!.CallVoidAsync("save", path);

        /// <summary>
        /// The size and channels, for example <c>RawImage 640 x 480 x 3</c>.
        /// </summary>
        public override string ToString() => JSRef == null ? nameof(RawImage) : $"{nameof(RawImage)} {Width} x {Height} x {Channels}";
    }
}
