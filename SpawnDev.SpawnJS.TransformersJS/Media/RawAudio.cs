namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Audio samples with their sampling rate: the output of text to speech.<br/>
    /// https://huggingface.co/docs/transformers.js/api/utils/audio
    /// </summary>
    public class RawAudio : SpawnJSObject
    {
        /// <inheritdoc/>
        public RawAudio(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates audio over samples. The data is not copied.
        /// </summary>
        /// <param name="audio">One channel of samples from -1 to 1.</param>
        /// <param name="samplingRate">The number of samples per second.</param>
        public RawAudio(Float32Array audio, int samplingRate) : base(Transformers.Module.New("RawAudio", audio, samplingRate)) { }

        /// <summary>
        /// Creates audio from samples in .NET. The data is copied to Javascript.
        /// </summary>
        /// <inheritdoc cref="RawAudio(Float32Array, int)"/>
        public RawAudio(float[] audio, int samplingRate) : base(Create(audio, samplingRate)) { }

        static SpawnJSObjectReference Create(float[] audio, int samplingRate)
        {
            using var data = new Float32Array(audio);
            return Transformers.Module.New("RawAudio", data, samplingRate);
        }

        /// <summary>
        /// Downloads and decodes an audio file, resampled to one channel at a sampling rate. Javascript: <c>load_audio</c>.
        /// </summary>
        /// <param name="url">The URL of the audio file, in any format the browser can decode.</param>
        /// <param name="samplingRate">The number of samples per second of the result. Speech models use 16000.</param>
        public static async Task<Float32Array> Load(string url, int samplingRate) => await (await Transformers.GetModule()).CallAsync<string, int, Float32Array>("load_audio", url, samplingRate);

        /// <summary>The number of samples per second.</summary>
        public int SamplingRate => JSRef!.Get<int>("sampling_rate");

        /// <summary>
        /// The samples, from -1 to 1. Nothing is copied, except when Javascript created the audio in several chunks.
        /// </summary>
        public Float32Array Data => JSRef!.Get<Float32Array>("data");

        /// <summary>The length of the audio.</summary>
        public TimeSpan Duration
        {
            get
            {
                using var data = Data;
                return TimeSpan.FromSeconds((double)data.Length / SamplingRate);
            }
        }

        /// <summary>Copies the samples to .NET.</summary>
        public float[] ToArray()
        {
            using var data = Data;
            return data.ToArray();
        }

        /// <summary>
        /// Encodes the audio as a WAV file.
        /// </summary>
        public Blob ToBlob() => JSRef!.Call<Blob>("toBlob");

        /// <summary>
        /// Encodes the audio as a WAV file in an object URL, for the <c>src</c> of an <c>audio</c> element. Release it with <c>URL.RevokeObjectURL</c> after use.
        /// </summary>
        public string ToObjectURL()
        {
            using var blob = ToBlob();
            return URL.CreateObjectURL(blob);
        }

        /// <summary>
        /// Downloads the audio as a WAV file.
        /// </summary>
        public Task Save(string path) => JSRef!.CallVoidAsync("save", path);
    }
}
