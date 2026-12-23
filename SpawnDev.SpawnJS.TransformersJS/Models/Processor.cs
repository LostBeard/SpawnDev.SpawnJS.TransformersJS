using System.Text.Json;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Prepares images, audio and text for a model. Load one with <see cref="AutoProcessor.FromPretrained(string, PretrainedOptions?)"/>.<br/>
    /// https://huggingface.co/docs/transformers.js/api/processors
    /// </summary>
    /// <remarks>
    /// The arguments depend on the model. The <c>Call</c> methods cover images, audio, and text with images. For others use
    /// <see cref="CallAs{T}(object?[])"/> with the arguments the model's page on Hugging Face shows.
    /// </remarks>
    public class Processor : SpawnJSObject
    {
        /// <inheritdoc/>
        public Processor(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Prepares an image.
        /// </summary>
        public Task<ProcessorOutput> Call(RawImage image) => JSRef!.CallAsync<RawImage, ProcessorOutput>("_call", image);

        /// <summary>
        /// Prepares several images.
        /// </summary>
        public Task<ProcessorOutput> Call(IEnumerable<RawImage> images) => JSRef!.CallAsync<RawImage[], ProcessorOutput>("_call", images.ToArray());

        /// <summary>
        /// Prepares audio.
        /// </summary>
        /// <param name="audio">One channel of samples from -1 to 1, at the sampling rate of the model. <see cref="RawAudio.Load(string, int)"/> gives this.</param>
        public Task<ProcessorOutput> Call(Float32Array audio) => JSRef!.CallAsync<Float32Array, ProcessorOutput>("_call", audio);

        /// <summary>
        /// Prepares a prompt with images, for models that take both. Most of these models expect the text of <see cref="RenderChatTemplate(IEnumerable{ChatMessage}, ChatTemplateOptions?)"/>.
        /// </summary>
        /// <param name="text">The prompt, with the placeholder of the model for each image.</param>
        /// <param name="images">The images, in the order of the placeholders.</param>
        /// <remarks>Some models, such as Florence-2 and PaliGemma, take the images first: use <see cref="Call(IEnumerable{RawImage}, string)"/> for them.</remarks>
        public Task<ProcessorOutput> Call(string text, params RawImage[] images) => JSRef!.CallAsync<string, RawImage[], ProcessorOutput>("_call", text, images);

        /// <summary>
        /// Prepares images with a prompt, for models that take the images first, such as Florence-2 and PaliGemma.
        /// </summary>
        /// <param name="images">The images.</param>
        /// <param name="text">The prompt.</param>
        public Task<ProcessorOutput> Call(IEnumerable<RawImage> images, string text) => JSRef!.CallAsync<RawImage[], string, ProcessorOutput>("_call", images.ToArray(), text);

        /// <summary>
        /// Calls the processor with any arguments and return type.
        /// </summary>
        public Task<T> CallAs<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(params object?[] args) => JSRef!.CallApplyAsync<T>("_call", args);

        /// <summary>
        /// Writes a chat in the format the model was trained with, as text for <see cref="Call(string, RawImage[])"/>.
        /// </summary>
        public string RenderChatTemplate(IEnumerable<ChatMessage> messages, ChatTemplateOptions? options = null) => JSRef!.Call<ChatMessage[], ChatTemplateOptions, string>("apply_chat_template", messages.ToArray(), (options ?? new()).With(tokenize: false));

        /// <summary>
        /// Turns a tensor of token ids into text. For processors that have a tokenizer.
        /// </summary>
        /// <param name="tokenIds">The token ids: [sequences, tokens].</param>
        /// <param name="skipSpecialTokens">True to leave out special tokens.</param>
        public string[] BatchDecode(Tensor tokenIds, bool skipSpecialTokens = false) => JSRef!.Call<Tensor, DecodeOptions, string[]>("batch_decode", tokenIds, new() { SkipSpecialTokens = skipSpecialTokens });

        /// <summary>The configuration of the processor.</summary>
        public JsonElement Config => JSRef!.Get<JsonElement>("config");

        /// <summary>The tokenizer, or null.</summary>
        public PreTrainedTokenizer? Tokenizer => JSRef!.Get<PreTrainedTokenizer?>("tokenizer");

        /// <summary>The image processor, or null.</summary>
        public ImageProcessor? ImageProcessor => JSRef!.Get<ImageProcessor?>("image_processor");

        /// <summary>The audio feature extractor, or null.</summary>
        public FeatureExtractor? FeatureExtractor => JSRef!.Get<FeatureExtractor?>("feature_extractor");
    }

    /// <summary>
    /// Prepares images for a model. Load one with <see cref="AutoImageProcessor.FromPretrained(string, PretrainedOptions?)"/>.
    /// </summary>
    public class ImageProcessor : SpawnJSObject
    {
        /// <inheritdoc/>
        public ImageProcessor(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>Prepares an image.</summary>
        public Task<ProcessorOutput> Call(RawImage image) => JSRef!.CallAsync<RawImage, ProcessorOutput>("_call", image);

        /// <summary>Prepares several images.</summary>
        public Task<ProcessorOutput> Call(IEnumerable<RawImage> images) => JSRef!.CallAsync<RawImage[], ProcessorOutput>("_call", images.ToArray());

        /// <summary>The configuration, <c>preprocessor_config.json</c>.</summary>
        public JsonElement Config => JSRef!.Get<JsonElement>("config");
    }

    /// <summary>
    /// Prepares audio for a model. Load one with <see cref="AutoFeatureExtractor.FromPretrained(string, PretrainedOptions?)"/>.
    /// </summary>
    public class FeatureExtractor : SpawnJSObject
    {
        /// <inheritdoc/>
        public FeatureExtractor(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Prepares audio.
        /// </summary>
        /// <param name="audio">One channel of samples from -1 to 1, at <see cref="SamplingRate"/>.</param>
        public Task<ProcessorOutput> Call(Float32Array audio) => JSRef!.CallAsync<Float32Array, ProcessorOutput>("_call", audio);

        /// <summary>The number of samples per second the model expects.</summary>
        public int? SamplingRate => JSRef!.Get<int?>("config.sampling_rate");

        /// <summary>The configuration, <c>preprocessor_config.json</c>.</summary>
        public JsonElement Config => JSRef!.Get<JsonElement>("config");
    }

    /// <summary>
    /// The result of a processor. Which members have a value depends on the model: <see cref="ModelInputs.Keys"/> lists them.
    /// </summary>
    public class ProcessorOutput : ModelInputs
    {
        /// <inheritdoc/>
        public ProcessorOutput(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The prepared images: <c>float32</c>, usually [images, channels, height, width].</summary>
        public Tensor? PixelValues => JSRef!.Get<Tensor?>("pixel_values");

        /// <summary>The spectrogram, for audio models that use one.</summary>
        public Tensor? InputFeatures => JSRef!.Get<Tensor?>("input_features");

        /// <summary>The prepared samples, for audio models that use them directly.</summary>
        public Tensor? InputValues => JSRef!.Get<Tensor?>("input_values");

        /// <summary>The token ids, for models that also take text.</summary>
        public Tensor? InputIds => JSRef!.Get<Tensor?>("input_ids");

        /// <summary>The [height, width] of each image before it was prepared.</summary>
        public int[][]? OriginalSizes => JSRef!.Get<int[][]?>("original_sizes");

        /// <summary>The [height, width] of each image after resizing.</summary>
        public int[][]? ReshapedInputSizes => JSRef!.Get<int[][]?>("reshaped_input_sizes");
    }
}
