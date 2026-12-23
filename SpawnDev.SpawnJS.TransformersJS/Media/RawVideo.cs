namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Frames sampled from a video, for models that take video.<br/>
    /// https://huggingface.co/docs/transformers.js/api/utils/video
    /// </summary>
    public class RawVideo : SpawnJSObject
    {
        /// <inheritdoc/>
        public RawVideo(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates a video from images spread evenly over its duration.
        /// </summary>
        /// <param name="frames">The frames, in order.</param>
        /// <param name="duration">The duration in seconds.</param>
        public RawVideo(IEnumerable<RawImage> frames, double duration) : base(Transformers.Module.New("RawVideo", frames.ToArray(), duration)) { }

        /// <summary>
        /// Creates a video from frames with timestamps.
        /// </summary>
        /// <inheritdoc cref="RawVideo(IEnumerable{RawImage}, double)"/>
        public RawVideo(IEnumerable<RawVideoFrame> frames, double duration) : base(Transformers.Module.New("RawVideo", frames.ToArray(), duration)) { }

        /// <summary>
        /// Loads a video and samples frames from it. Set either the number of frames or the frames per second. Javascript: <c>load_video</c>.
        /// </summary>
        /// <param name="source">The URL of the video, its data, or a video element.</param>
        /// <param name="numFrames">The number of frames to take, spread evenly over the video.</param>
        /// <param name="fps">The number of frames to take for each second of video.</param>
        public static async Task<RawVideo> Load(Union<string, Blob, HTMLVideoElement> source, int? numFrames = null, double? fps = null)
        {
            if (numFrames == null && fps == null) throw new ArgumentException("Set either numFrames or fps.");
            return await (await Transformers.GetModule()).CallAsync<Union<string, Blob, HTMLVideoElement>, LoadVideoOptions, RawVideo>("load_video", source, new LoadVideoOptions { NumFrames = numFrames, Fps = fps });
        }

        /// <summary>The sampled frames.</summary>
        public RawVideoFrame[] Frames => JSRef!.Get<RawVideoFrame[]>("frames");

        /// <summary>The duration in seconds.</summary>
        public double Duration => JSRef!.Get<double>("duration");

        /// <summary>The width of the frames in pixels.</summary>
        public int Width => JSRef!.Get<int>("width");

        /// <summary>The height of the frames in pixels.</summary>
        public int Height => JSRef!.Get<int>("height");

        /// <summary>The number of sampled frames per second of video.</summary>
        public double Fps => JSRef!.Get<double>("fps");
    }

    /// <summary>
    /// One frame of a <see cref="RawVideo"/>.
    /// </summary>
    public class RawVideoFrame : SpawnJSObject
    {
        /// <inheritdoc/>
        public RawVideoFrame(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates a frame.
        /// </summary>
        /// <param name="image">The image.</param>
        /// <param name="timestamp">The time of the frame in seconds.</param>
        public RawVideoFrame(RawImage image, double timestamp) : base(Transformers.Module.New("RawVideoFrame", image, timestamp)) { }

        /// <summary>The image.</summary>
        public RawImage Image => JSRef!.Get<RawImage>("image");

        /// <summary>The time of the frame in seconds.</summary>
        public double Timestamp => JSRef!.Get<double>("timestamp");
    }

    [SpawnJSPoco]
    internal class LoadVideoOptions
    {
        [JsonPropertyName("num_frames"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? NumFrames { get; set; }

        [JsonPropertyName("fps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Fps { get; set; }
    }
}
