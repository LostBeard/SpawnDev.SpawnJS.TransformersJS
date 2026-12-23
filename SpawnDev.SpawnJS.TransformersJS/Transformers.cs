namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// The Transformers.js module (<c>@huggingface/transformers</c>): state of the art machine learning models running in the browser.<br/>
    /// Call <see cref="Init(string?)"/> once, then create pipelines and use the tensor functions through the returned instance.
    /// <code>
    /// var transformers = await Transformers.Init();
    /// await using var classifier = await transformers.TextClassificationPipeline();
    /// var result = await classifier.Call("I love transformers!");
    /// </code>
    /// https://huggingface.co/docs/transformers.js
    /// </summary>
    /// <remarks>
    /// The module is loaded once per app and is not put on the page's global scope. Static members of the other classes
    /// (<c>AutoTokenizer.FromPretrained</c>, <c>RawImage.Read</c>, ...) use the same module. The asynchronous ones load it on
    /// first use. Constructors and other synchronous members need <see cref="Init(string?)"/> to have completed first.
    /// </remarks>
    public partial class Transformers : SpawnJSObject
    {
        /// <summary>
        /// The version of Transformers.js bundled with this package.
        /// </summary>
        public const string BundledVersion = "4.3.2";

        /// <summary>
        /// The URL of the bundled Transformers.js module, resolved against the location this app was loaded from.
        /// </summary>
        public static string BundledModuleUrl => new Uri(new Uri(JS.AppBaseUri), $"_content/SpawnDev.SpawnJS.TransformersJS/transformers-{BundledVersion}.min.js").ToString();

        /// <summary>
        /// The URL of the same Transformers.js version on the jsDelivr CDN. Pass it to <see cref="Init(string?)"/> to load from the CDN instead of the app.
        /// </summary>
        public static string CdnModuleUrl => $"https://cdn.jsdelivr.net/npm/@huggingface/transformers@{BundledVersion}";

        static SpawnJSObjectReference? _module;
        static string? _moduleUrl;
        static Task? _loading;

        /// <inheritdoc/>
        public Transformers(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// True once the Transformers.js module has been loaded.
        /// </summary>
        public static bool IsInit => _module != null;

        /// <summary>
        /// Loads the Transformers.js module, once. Later calls return the module that is already loaded.
        /// </summary>
        /// <param name="moduleUrl">
        /// The URL of the module. Default: <see cref="BundledModuleUrl"/>, the copy that ships with this package.
        /// A relative URL is resolved against the location the app was loaded from.
        /// </param>
        /// <returns>A new reference to the module. Disposing it releases the reference, not the module.</returns>
        /// <exception cref="InvalidOperationException">The module is already loaded from a different URL.</exception>
        public static async Task<Transformers> Init(string? moduleUrl = null)
        {
            var url = moduleUrl == null ? null : new Uri(new Uri(JS.AppBaseUri), moduleUrl).ToString();
            if (_loading == null)
            {
                _moduleUrl = url ?? BundledModuleUrl;
                _loading = Load(_moduleUrl);
            }
            else if (url != null && url != _moduleUrl)
            {
                throw new InvalidOperationException($"Transformers.js is already loaded from '{_moduleUrl}'. It cannot also be loaded from '{url}'.");
            }
            await _loading;
            return JS.ReturnAs<SpawnJSObjectReference, Transformers>(_module!);
        }

        static async Task Load(string url)
        {
            try
            {
                _module = await JS.Import<SpawnJSObjectReference>(url);
            }
            catch
            {
                // a failed load (offline, wrong URL) can be tried again
                _loading = null;
                _moduleUrl = null;
                throw;
            }
        }

        /// <summary>
        /// The loaded module, for synchronous members. Throws a clear message when <see cref="Init(string?)"/> has not completed.
        /// </summary>
        internal static SpawnJSObjectReference Module => _module ?? throw new InvalidOperationException("Transformers.js is not loaded yet. Call 'await Transformers.Init()' first.");

        /// <summary>
        /// The loaded module, for asynchronous members. Loads it when needed.
        /// </summary>
        internal static async Task<SpawnJSObjectReference> GetModule()
        {
            if (_module == null) (await Init()).Dispose();
            return _module!;
        }

        /// <summary>
        /// Calls the static <c>from_pretrained</c> method of a class exported by the module.
        /// </summary>
        internal static async Task<T> FromPretrained<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string className, string modelId, PretrainedOptions? options)
        {
            ArgumentException.ThrowIfNullOrEmpty(modelId);
            var module = await GetModule();
            var jsOptions = (options ?? new PretrainedModelOptions()).WithProgressCallback(out var progressCallback);
            using (progressCallback)
            {
                return await module.CallAsync<string, PretrainedOptions, T>($"{className}.from_pretrained", modelId, jsOptions);
            }
        }

        /// <summary>
        /// Global settings: where models are loaded from, caching, logging, and the ONNX Runtime backends.
        /// </summary>
        public TransformersEnv Env => JSRef!.Get<TransformersEnv>("env");

        /// <summary>
        /// The version of the loaded Transformers.js module.
        /// </summary>
        public string Version => JSRef!.Get<string>("env.version");

        /// <summary>
        /// Creates a pipeline: the easiest way to run a model. Downloads the model on first use, then loads it from the browser cache.
        /// </summary>
        /// <typeparam name="TPipeline">The pipeline class of the task, for example <see cref="TransformersJS.TextClassificationPipeline"/>.</typeparam>
        /// <param name="task">The task. <see cref="PipelineTask"/> lists them. The aliases of Transformers.js work too: <c>"sentiment-analysis"</c>, <c>"ner"</c>, <c>"asr"</c>, <c>"text-to-speech"</c>, <c>"embeddings"</c>.</param>
        /// <param name="model">The Hugging Face model id, for example <c>"Xenova/distilbert-base-uncased-finetuned-sst-2-english"</c>. Default: the task's default model.</param>
        /// <param name="options">Where and how to load the model: device, data type, revision, progress reporting.</param>
        public async Task<TPipeline> Pipeline<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPipeline>(string task, string? model = null, PretrainedModelOptions? options = null) where TPipeline : Pipeline
        {
            ArgumentException.ThrowIfNullOrEmpty(task);
            var jsOptions = (options ?? new PretrainedModelOptions()).WithProgressCallback(out var progressCallback);
            using (progressCallback)
            {
                return await JSRef!.CallAsync<string, string?, PretrainedOptions, TPipeline>("pipeline", task, model, jsOptions);
            }
        }

        /// <summary>Creates a pipeline that assigns labels to text, such as sentiment. Task <c>"text-classification"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<TextClassificationPipeline> TextClassificationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<TextClassificationPipeline>(PipelineTask.TextClassification, model, options);

        /// <summary>Creates a pipeline that labels each token of a text, such as named entity recognition. Task <c>"token-classification"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<TokenClassificationPipeline> TokenClassificationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<TokenClassificationPipeline>(PipelineTask.TokenClassification, model, options);

        /// <summary>Creates a pipeline that finds the answer to a question in a text. Task <c>"question-answering"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<QuestionAnsweringPipeline> QuestionAnsweringPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<QuestionAnsweringPipeline>(PipelineTask.QuestionAnswering, model, options);

        /// <summary>Creates a pipeline that predicts a masked word. Task <c>"fill-mask"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<FillMaskPipeline> FillMaskPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<FillMaskPipeline>(PipelineTask.FillMask, model, options);

        /// <summary>Creates a pipeline that summarizes text. Task <c>"summarization"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<SummarizationPipeline> SummarizationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<SummarizationPipeline>(PipelineTask.Summarization, model, options);

        /// <summary>Creates a pipeline that translates text. Task <c>"translation"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<TranslationPipeline> TranslationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<TranslationPipeline>(PipelineTask.Translation, model, options);

        /// <summary>Creates a pipeline that generates text from text with an encoder-decoder model. Task <c>"text2text-generation"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<Text2TextGenerationPipeline> Text2TextGenerationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<Text2TextGenerationPipeline>(PipelineTask.Text2TextGeneration, model, options);

        /// <summary>Creates a pipeline that continues text or a chat with a large language model. Task <c>"text-generation"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<TextGenerationPipeline> TextGenerationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<TextGenerationPipeline>(PipelineTask.TextGeneration, model, options);

        /// <summary>Creates a pipeline that classifies text with labels chosen at call time. Task <c>"zero-shot-classification"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ZeroShotClassificationPipeline> ZeroShotClassificationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ZeroShotClassificationPipeline>(PipelineTask.ZeroShotClassification, model, options);

        /// <summary>Creates a pipeline that turns text into embedding vectors. Task <c>"feature-extraction"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<FeatureExtractionPipeline> FeatureExtractionPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<FeatureExtractionPipeline>(PipelineTask.FeatureExtraction, model, options);

        /// <summary>Creates a pipeline that assigns labels to audio. Task <c>"audio-classification"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<AudioClassificationPipeline> AudioClassificationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<AudioClassificationPipeline>(PipelineTask.AudioClassification, model, options);

        /// <summary>Creates a pipeline that classifies audio with labels chosen at call time. Task <c>"zero-shot-audio-classification"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ZeroShotAudioClassificationPipeline> ZeroShotAudioClassificationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ZeroShotAudioClassificationPipeline>(PipelineTask.ZeroShotAudioClassification, model, options);

        /// <summary>Creates a pipeline that transcribes speech to text. Task <c>"automatic-speech-recognition"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<AutomaticSpeechRecognitionPipeline> AutomaticSpeechRecognitionPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<AutomaticSpeechRecognitionPipeline>(PipelineTask.AutomaticSpeechRecognition, model, options);

        /// <summary>Creates a pipeline that speaks text. Task <c>"text-to-audio"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<TextToAudioPipeline> TextToAudioPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<TextToAudioPipeline>(PipelineTask.TextToAudio, model, options);

        /// <summary>Creates a pipeline that describes an image, or reads the text in it. Task <c>"image-to-text"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ImageToTextPipeline> ImageToTextPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ImageToTextPipeline>(PipelineTask.ImageToText, model, options);

        /// <summary>Creates a pipeline that assigns labels to an image. Task <c>"image-classification"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ImageClassificationPipeline> ImageClassificationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ImageClassificationPipeline>(PipelineTask.ImageClassification, model, options);

        /// <summary>Creates a pipeline that finds the regions of an image and labels them. Task <c>"image-segmentation"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ImageSegmentationPipeline> ImageSegmentationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ImageSegmentationPipeline>(PipelineTask.ImageSegmentation, model, options);

        /// <summary>Creates a pipeline that makes the background of an image transparent. Task <c>"background-removal"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<BackgroundRemovalPipeline> BackgroundRemovalPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<BackgroundRemovalPipeline>(PipelineTask.BackgroundRemoval, model, options);

        /// <summary>Creates a pipeline that classifies an image with labels chosen at call time. Task <c>"zero-shot-image-classification"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ZeroShotImageClassificationPipeline> ZeroShotImageClassificationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ZeroShotImageClassificationPipeline>(PipelineTask.ZeroShotImageClassification, model, options);

        /// <summary>Creates a pipeline that finds and boxes objects in an image. Task <c>"object-detection"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ObjectDetectionPipeline> ObjectDetectionPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ObjectDetectionPipeline>(PipelineTask.ObjectDetection, model, options);

        /// <summary>Creates a pipeline that finds and boxes objects described at call time. Task <c>"zero-shot-object-detection"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ZeroShotObjectDetectionPipeline> ZeroShotObjectDetectionPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ZeroShotObjectDetectionPipeline>(PipelineTask.ZeroShotObjectDetection, model, options);

        /// <summary>Creates a pipeline that answers questions about a document image. Task <c>"document-question-answering"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<DocumentQuestionAnsweringPipeline> DocumentQuestionAnsweringPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<DocumentQuestionAnsweringPipeline>(PipelineTask.DocumentQuestionAnswering, model, options);

        /// <summary>Creates a pipeline that transforms an image, such as upscaling it. Task <c>"image-to-image"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ImageToImagePipeline> ImageToImagePipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ImageToImagePipeline>(PipelineTask.ImageToImage, model, options);

        /// <summary>Creates a pipeline that estimates how far away each pixel of an image is. Task <c>"depth-estimation"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<DepthEstimationPipeline> DepthEstimationPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<DepthEstimationPipeline>(PipelineTask.DepthEstimation, model, options);

        /// <summary>Creates a pipeline that turns images into embedding vectors. Task <c>"image-feature-extraction"</c>.</summary>
        /// <inheritdoc cref="Pipeline{TPipeline}(string, string?, PretrainedModelOptions?)"/>
        public Task<ImageFeatureExtractionPipeline> ImageFeatureExtractionPipeline(string? model = null, PretrainedModelOptions? options = null) => Pipeline<ImageFeatureExtractionPipeline>(PipelineTask.ImageFeatureExtraction, model, options);
    }
}
