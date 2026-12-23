namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Loads the tokenizer of a model.
    /// </summary>
    public static class AutoTokenizer
    {
        /// <summary>
        /// Loads the tokenizer of a model.
        /// </summary>
        /// <param name="modelId">The Hugging Face model id.</param>
        /// <param name="options">The revision, and progress reporting.</param>
        public static Task<PreTrainedTokenizer> FromPretrained(string modelId, PretrainedOptions? options = null) => Transformers.FromPretrained<PreTrainedTokenizer>("AutoTokenizer", modelId, options);
    }

    /// <summary>
    /// Loads the processor of a model, which prepares its images, audio and text.
    /// </summary>
    public static class AutoProcessor
    {
        /// <summary>
        /// Loads the processor of a model.
        /// </summary>
        /// <inheritdoc cref="AutoTokenizer.FromPretrained(string, PretrainedOptions?)"/>
        public static Task<Processor> FromPretrained(string modelId, PretrainedOptions? options = null) => Transformers.FromPretrained<Processor>("AutoProcessor", modelId, options);
    }

    /// <summary>
    /// Loads the image processor of a model.
    /// </summary>
    public static class AutoImageProcessor
    {
        /// <summary>
        /// Loads the image processor of a model.
        /// </summary>
        /// <inheritdoc cref="AutoTokenizer.FromPretrained(string, PretrainedOptions?)"/>
        public static Task<ImageProcessor> FromPretrained(string modelId, PretrainedOptions? options = null) => Transformers.FromPretrained<ImageProcessor>("AutoImageProcessor", modelId, options);
    }

    /// <summary>
    /// Loads the audio feature extractor of a model.
    /// </summary>
    public static class AutoFeatureExtractor
    {
        /// <summary>
        /// Loads the audio feature extractor of a model.
        /// </summary>
        /// <inheritdoc cref="AutoTokenizer.FromPretrained(string, PretrainedOptions?)"/>
        public static Task<FeatureExtractor> FromPretrained(string modelId, PretrainedOptions? options = null) => Transformers.FromPretrained<FeatureExtractor>("AutoFeatureExtractor", modelId, options);
    }

    /// <summary>
    /// Loads the configuration of a model.
    /// </summary>
    public static class AutoConfig
    {
        /// <summary>
        /// Loads the configuration of a model. Change it and pass it in <see cref="PretrainedOptions.Config"/> to load the model with it.
        /// </summary>
        /// <inheritdoc cref="AutoTokenizer.FromPretrained(string, PretrainedOptions?)"/>
        public static Task<PretrainedConfig> FromPretrained(string modelId, PretrainedOptions? options = null) => Transformers.FromPretrained<PretrainedConfig>("AutoConfig", modelId, options);
    }

    /// <summary>
    /// Loads a model with the class that its configuration names. The other auto classes load it for one task.
    /// </summary>
    public static class AutoModel
    {
        /// <summary>
        /// Loads a model.
        /// </summary>
        /// <param name="modelId">The Hugging Face model id.</param>
        /// <param name="options">Where and how to load the model: device, data type, revision, progress reporting.</param>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModel", modelId, options);
    }
    /// <summary>
    /// Loads a model that assigns labels to text. <see cref="TextClassificationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForSequenceClassification
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForSequenceClassification", modelId, options);
    }
    /// <summary>
    /// Loads a model that labels each token of a text. <see cref="TokenClassificationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForTokenClassification
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForTokenClassification", modelId, options);
    }
    /// <summary>
    /// Loads a model that writes text from text with an encoder and a decoder, such as a translation model. <see cref="Text2TextGenerationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForSeq2SeqLM
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForSeq2SeqLM", modelId, options);
    }
    /// <summary>
    /// Loads a model that transcribes speech, such as Whisper. <see cref="AutomaticSpeechRecognitionPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForSpeechSeq2Seq
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForSpeechSeq2Seq", modelId, options);
    }
    /// <summary>
    /// Loads a model that speaks text through a spectrogram, such as SpeechT5. <see cref="TextToAudioPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForTextToSpectrogram
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForTextToSpectrogram", modelId, options);
    }
    /// <summary>
    /// Loads a model that speaks text directly, such as VITS. <see cref="TextToAudioPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForTextToWaveform
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForTextToWaveform", modelId, options);
    }
    /// <summary>
    /// Loads a model that continues text: a large language model. <see cref="TextGenerationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForCausalLM
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForCausalLM", modelId, options);
    }
    /// <summary>
    /// Loads a model that predicts masked words. <see cref="FillMaskPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForMaskedLM
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForMaskedLM", modelId, options);
    }
    /// <summary>
    /// Loads a model that finds the answer to a question in a text. <see cref="QuestionAnsweringPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForQuestionAnswering
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForQuestionAnswering", modelId, options);
    }
    /// <summary>
    /// Loads a model that writes text for an image. <see cref="ImageToTextPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForVision2Seq
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForVision2Seq", modelId, options);
    }
    /// <summary>
    /// Loads a model that assigns labels to an image. <see cref="ImageClassificationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForImageClassification
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForImageClassification", modelId, options);
    }
    /// <summary>
    /// Loads a model that finds the regions of an image. <see cref="ImageSegmentationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForImageSegmentation
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForImageSegmentation", modelId, options);
    }
    /// <summary>
    /// Loads a model that assigns a class to each pixel of an image. <see cref="ImageSegmentationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForSemanticSegmentation
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForSemanticSegmentation", modelId, options);
    }
    /// <summary>
    /// Loads a model that finds the regions of an image for every kind of segmentation. <see cref="ImageSegmentationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForUniversalSegmentation
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForUniversalSegmentation", modelId, options);
    }
    /// <summary>
    /// Loads a model that finds and boxes objects in an image. <see cref="ObjectDetectionPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForObjectDetection
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForObjectDetection", modelId, options);
    }
    /// <summary>
    /// Loads a model that finds and boxes objects described at call time. <see cref="ZeroShotObjectDetectionPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForZeroShotObjectDetection
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForZeroShotObjectDetection", modelId, options);
    }
    /// <summary>
    /// Loads a model that masks what a point or box of an image shows, such as Segment Anything.
    /// </summary>
    public static class AutoModelForMaskGeneration
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForMaskGeneration", modelId, options);
    }
    /// <summary>
    /// Loads a model that transcribes speech, such as wav2vec 2.0. <see cref="AutomaticSpeechRecognitionPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForCTC
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForCTC", modelId, options);
    }
    /// <summary>
    /// Loads a model that assigns labels to audio. <see cref="AudioClassificationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForAudioClassification
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForAudioClassification", modelId, options);
    }
    /// <summary>
    /// Loads a model that turns speech into a vector that identifies the speaker.
    /// </summary>
    public static class AutoModelForXVector
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForXVector", modelId, options);
    }
    /// <summary>
    /// Loads a model that assigns labels to each moment of a recording, such as who speaks.
    /// </summary>
    public static class AutoModelForAudioFrameClassification
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForAudioFrameClassification", modelId, options);
    }
    /// <summary>
    /// Loads a model that answers questions about a document image. <see cref="DocumentQuestionAnsweringPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForDocumentQuestionAnswering
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForDocumentQuestionAnswering", modelId, options);
    }
    /// <summary>
    /// Loads a model that separates the foreground of an image with soft edges.
    /// </summary>
    public static class AutoModelForImageMatting
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForImageMatting", modelId, options);
    }
    /// <summary>
    /// Loads a model that transforms an image, such as upscaling it. <see cref="ImageToImagePipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForImageToImage
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForImageToImage", modelId, options);
    }
    /// <summary>
    /// Loads a model that estimates how far away each pixel of an image is. <see cref="DepthEstimationPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForDepthEstimation
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForDepthEstimation", modelId, options);
    }
    /// <summary>
    /// Loads a model that estimates which way the surface at each pixel of an image faces.
    /// </summary>
    public static class AutoModelForNormalEstimation
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForNormalEstimation", modelId, options);
    }
    /// <summary>
    /// Loads a model that finds the joints of people in an image.
    /// </summary>
    public static class AutoModelForPoseEstimation
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForPoseEstimation", modelId, options);
    }
    /// <summary>
    /// Loads a model that turns an image into vectors. <see cref="ImageFeatureExtractionPipeline"/> is the easier way to use one.
    /// </summary>
    public static class AutoModelForImageFeatureExtraction
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForImageFeatureExtraction", modelId, options);
    }
    /// <summary>
    /// Loads a model that writes text for a prompt with images: a vision language model.
    /// </summary>
    public static class AutoModelForImageTextToText
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForImageTextToText", modelId, options);
    }
    /// <summary>
    /// Loads a model that writes text for a prompt with audio.
    /// </summary>
    public static class AutoModelForAudioTextToText
    {
        /// <inheritdoc cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/>
        public static Task<PreTrainedModel> FromPretrained(string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>("AutoModelForAudioTextToText", modelId, options);
    }
}
