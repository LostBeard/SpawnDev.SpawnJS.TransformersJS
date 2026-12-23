namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Assigns labels to audio, such as a spoken command or a kind of sound. Task <c>"audio-classification"</c>.
    /// </summary>
    /// <remarks>Samples passed as an array must already be at the sampling rate of the model, usually 16000. URLs are resampled.</remarks>
    public class AudioClassificationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public AudioClassificationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Classifies audio.
        /// </summary>
        /// <param name="audio">The URL of an audio file, or samples.</param>
        /// <param name="options">How many labels to return. Default: 5.</param>
        /// <returns>The labels, most likely first.</returns>
        public Task<ClassificationOutput[]> Call(AudioInput audio, ClassificationOptions? options = null) => Run<AudioInput, ClassificationOptions, ClassificationOutput[]>(audio, options ?? new());

        /// <summary>
        /// Classifies samples in .NET. They are copied to Javascript.
        /// </summary>
        /// <param name="audio">One channel of samples from -1 to 1.</param>
        /// <param name="options">How many labels to return. Default: 5.</param>
        /// <returns>The labels, most likely first.</returns>
        public async Task<ClassificationOutput[]> Call(float[] audio, ClassificationOptions? options = null)
        {
            using var data = new Float32Array(audio);
            return await Call(data, options);
        }

        /// <summary>
        /// Classifies several recordings.
        /// </summary>
        /// <param name="audios">The URLs of audio files, or samples.</param>
        /// <param name="options">How many labels to return for each. Default: 5.</param>
        /// <returns>For each recording its labels, most likely first.</returns>
        public Task<ClassificationOutput[][]> Call(IEnumerable<AudioInput> audios, ClassificationOptions? options = null) => Run<AudioInput[], ClassificationOptions, ClassificationOutput[][]>(audios.ToArray(), options ?? new());
    }

    /// <summary>
    /// Classifies audio with labels chosen at call time. Task <c>"zero-shot-audio-classification"</c>.
    /// </summary>
    /// <remarks>Samples passed as an array must already be at the sampling rate of the model, usually 48000. URLs are resampled.</remarks>
    public class ZeroShotAudioClassificationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ZeroShotAudioClassificationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Classifies audio.
        /// </summary>
        /// <param name="audio">The URL of an audio file, or samples.</param>
        /// <param name="candidateLabels">The labels to choose from.</param>
        /// <param name="options">The sentence that turns a label into a description.</param>
        /// <returns>The score of each label, in the order of <paramref name="candidateLabels"/>.</returns>
        public Task<ClassificationOutput[]> Call(AudioInput audio, IEnumerable<string> candidateLabels, ZeroShotOptions? options = null) => Run<AudioInput, string[], ZeroShotOptions, ClassificationOutput[]>(audio, candidateLabels.ToArray(), options ?? new());

        /// <summary>
        /// Classifies samples in .NET. They are copied to Javascript.
        /// </summary>
        /// <param name="audio">One channel of samples from -1 to 1.</param>
        /// <param name="candidateLabels">The labels to choose from.</param>
        /// <param name="options">The sentence that turns a label into a description.</param>
        /// <returns>The score of each label, in the order of <paramref name="candidateLabels"/>.</returns>
        public async Task<ClassificationOutput[]> Call(float[] audio, IEnumerable<string> candidateLabels, ZeroShotOptions? options = null)
        {
            using var data = new Float32Array(audio);
            return await Call(data, candidateLabels, options);
        }

        /// <summary>
        /// Classifies several recordings.
        /// </summary>
        /// <param name="audios">The URLs of audio files, or samples.</param>
        /// <param name="candidateLabels">The labels to choose from.</param>
        /// <param name="options">The sentence that turns a label into a description.</param>
        /// <returns>For each recording the score of each label.</returns>
        public Task<ClassificationOutput[][]> Call(IEnumerable<AudioInput> audios, IEnumerable<string> candidateLabels, ZeroShotOptions? options = null) => Run<AudioInput[], string[], ZeroShotOptions, ClassificationOutput[][]>(audios.ToArray(), candidateLabels.ToArray(), options ?? new());
    }

    /// <summary>
    /// Transcribes speech to text, with timestamps when requested. Task <c>"automatic-speech-recognition"</c>.
    /// </summary>
    /// <remarks>Samples passed as an array must already be at the sampling rate of the model, usually 16000. URLs are resampled.</remarks>
    public class AutomaticSpeechRecognitionPipeline : Pipeline
    {
        /// <inheritdoc/>
        public AutomaticSpeechRecognitionPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Transcribes speech.
        /// </summary>
        /// <param name="audio">The URL of an audio file, or samples.</param>
        /// <param name="options">Language, timestamps, and how to split long recordings. Whisper models hear 30 seconds at a time: set <see cref="AutomaticSpeechRecognitionOptions.ChunkLengthS"/> to 30 for longer ones.</param>
        public Task<AutomaticSpeechRecognitionOutput> Call(AudioInput audio, AutomaticSpeechRecognitionOptions? options = null) => Run<AudioInput, AutomaticSpeechRecognitionOptions, AutomaticSpeechRecognitionOutput>(audio, options ?? new());

        /// <summary>
        /// Transcribes samples in .NET. They are copied to Javascript.
        /// </summary>
        /// <param name="audio">One channel of samples from -1 to 1.</param>
        /// <param name="options">Language, timestamps, and how to split long recordings.</param>
        public async Task<AutomaticSpeechRecognitionOutput> Call(float[] audio, AutomaticSpeechRecognitionOptions? options = null)
        {
            using var data = new Float32Array(audio);
            return await Call(data, options);
        }

        /// <summary>
        /// Transcribes several recordings.
        /// </summary>
        /// <param name="audios">The URLs of audio files, or samples.</param>
        /// <param name="options">Language, timestamps, and how to split long recordings.</param>
        public Task<AutomaticSpeechRecognitionOutput[]> Call(IEnumerable<AudioInput> audios, AutomaticSpeechRecognitionOptions? options = null) => Run<AudioInput[], AutomaticSpeechRecognitionOptions, AutomaticSpeechRecognitionOutput[]>(audios.ToArray(), options ?? new());
    }

    /// <summary>
    /// Speaks text. Task <c>"text-to-audio"</c>.
    /// </summary>
    public class TextToAudioPipeline : Pipeline
    {
        /// <inheritdoc/>
        public TextToAudioPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Speaks a text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="options">The voice, for models that need one.</param>
        public Task<RawAudio> Call(string text, TextToAudioOptions? options = null) => Run<string, TextToAudioOptions, RawAudio>(text, options ?? new());

        /// <summary>
        /// Speaks several texts.
        /// </summary>
        /// <inheritdoc cref="Call(string, TextToAudioOptions?)"/>
        public Task<RawAudio[]> Call(IEnumerable<string> texts, TextToAudioOptions? options = null) => Run<string[], TextToAudioOptions, RawAudio[]>(texts.ToArray(), options ?? new());
    }
}
