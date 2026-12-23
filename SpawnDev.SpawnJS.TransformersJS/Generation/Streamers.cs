using System.Numerics;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// The base class of the streamers, which receive tokens while they are generated. Pass one in <see cref="GenerationOptions.Streamer"/>.
    /// </summary>
    public class BaseStreamer : SpawnJSObject
    {
        /// <inheritdoc/>
        public BaseStreamer(SpawnJSObjectReference _ref) : base(_ref) { }

        internal CallbackGroup? Callbacks;

        /// <summary>
        /// Releases the streamer and its callbacks. Do this after the generation has finished.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Callbacks?.Dispose();
            Callbacks = null;
        }
    }

    /// <summary>
    /// Turns tokens into text while they are generated and passes on each finished word.
    /// </summary>
    public class TextStreamer : BaseStreamer
    {
        /// <inheritdoc/>
        public TextStreamer(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates a text streamer. Works for one input at a time, not for batches.
        /// </summary>
        /// <param name="tokenizer">The tokenizer of the model.</param>
        /// <param name="options">The callbacks, and what to leave out.</param>
        public TextStreamer(PreTrainedTokenizer tokenizer, TextStreamerOptions options) : this(Create("TextStreamer", tokenizer, options, out var callbacks)) => Callbacks = callbacks;

        private protected static SpawnJSObjectReference Create(string className, PreTrainedTokenizer tokenizer, TextStreamerOptions options, out CallbackGroup callbacks)
        {
            callbacks = new CallbackGroup();
            var jsOptions = new TextStreamerJSOptions
            {
                SkipPrompt = options.SkipPrompt,
                SkipSpecialTokens = options.SkipSpecialTokens,
                // Javascript writes the text to the console when there is no callback
                OnText = Callback.Create(CallbackGuard.Wrap(options.OnText ?? (_ => { }), nameof(options.OnText)), callbacks),
            };
            if (options.OnTokens is { } onTokens)
            {
                jsOptions.OnTokens = Callback.Create(CallbackGuard.Wrap<BigInteger[]>(tokens => onTokens(System.Array.ConvertAll(tokens, token => (long)token)), nameof(options.OnTokens)), callbacks);
            }
            if (options is WhisperTextStreamerOptions whisper)
            {
                jsOptions.TimePrecision = whisper.TimePrecision;
                if (whisper.OnChunkStart != null) jsOptions.OnChunkStart = Callback.Create(CallbackGuard.Wrap(whisper.OnChunkStart, nameof(whisper.OnChunkStart)), callbacks);
                if (whisper.OnChunkEnd != null) jsOptions.OnChunkEnd = Callback.Create(CallbackGuard.Wrap(whisper.OnChunkEnd, nameof(whisper.OnChunkEnd)), callbacks);
                if (whisper.OnFinalize != null) jsOptions.OnFinalize = Callback.Create(CallbackGuard.Wrap(whisper.OnFinalize, nameof(whisper.OnFinalize)), callbacks);
            }
            return Transformers.Module.New(className, tokenizer, jsOptions);
        }
    }

    /// <summary>
    /// A <see cref="TextStreamer"/> for Whisper models that also reports when phrases start and end.
    /// </summary>
    public class WhisperTextStreamer : TextStreamer
    {
        /// <inheritdoc/>
        public WhisperTextStreamer(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates a text streamer for a Whisper model.
        /// </summary>
        /// <param name="tokenizer">The tokenizer of the model.</param>
        /// <param name="options">The callbacks, and what to leave out.</param>
        public WhisperTextStreamer(PreTrainedTokenizer tokenizer, WhisperTextStreamerOptions options) : this(Create("WhisperTextStreamer", tokenizer, options, out var callbacks)) => Callbacks = callbacks;
    }

    /// <summary>
    /// Options for <see cref="TextStreamer"/>.
    /// </summary>
    public class TextStreamerOptions
    {
        /// <summary>
        /// Called with each new piece of text, usually a word. An exception thrown here is written to the browser console and does not stop the generation.
        /// </summary>
        public Action<string>? OnText { get; set; }

        /// <summary>
        /// Called with the ids of each new token, for example to measure tokens per second.
        /// </summary>
        public Action<long[]>? OnTokens { get; set; }

        /// <summary>
        /// True to leave out the prompt. Default: false.
        /// </summary>
        public bool? SkipPrompt { get; set; }

        /// <summary>
        /// True to leave out special tokens, such as the end of a message. Default: true.
        /// </summary>
        public bool? SkipSpecialTokens { get; set; }
    }

    /// <summary>
    /// Options for <see cref="WhisperTextStreamer"/>.
    /// </summary>
    public class WhisperTextStreamerOptions : TextStreamerOptions
    {
        /// <summary>
        /// Called when a phrase starts, with its time in seconds. Needs <see cref="AutomaticSpeechRecognitionOptions.ReturnTimestamps"/>.
        /// </summary>
        public Action<double>? OnChunkStart { get; set; }

        /// <summary>
        /// Called when a phrase ends, with its time in seconds. Needs <see cref="AutomaticSpeechRecognitionOptions.ReturnTimestamps"/>.
        /// </summary>
        public Action<double>? OnChunkEnd { get; set; }

        /// <summary>
        /// Called when the generation has finished. For long recordings this is once for each part.
        /// </summary>
        public Action? OnFinalize { get; set; }

        /// <summary>
        /// The seconds that one timestamp token stands for. Default: 0.02.
        /// </summary>
        public double? TimePrecision { get; set; }
    }

    /// <summary>The Javascript options of the streamers, with the callbacks as Javascript functions.</summary>
    [SpawnJSPoco]
    internal class TextStreamerJSOptions
    {
        [JsonPropertyName("skip_prompt"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? SkipPrompt { get; set; }

        [JsonPropertyName("skip_special_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? SkipSpecialTokens { get; set; }

        [JsonPropertyName("callback_function"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ActionCallback<string>? OnText { get; set; }

        [JsonPropertyName("token_callback_function"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ActionCallback<BigInteger[]>? OnTokens { get; set; }

        [JsonPropertyName("on_chunk_start"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ActionCallback<double>? OnChunkStart { get; set; }

        [JsonPropertyName("on_chunk_end"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ActionCallback<double>? OnChunkEnd { get; set; }

        [JsonPropertyName("on_finalize"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ActionCallback? OnFinalize { get; set; }

        [JsonPropertyName("time_precision"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? TimePrecision { get; set; }
    }
}
