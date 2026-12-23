namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Options for the pipelines that return a list of the best matches.
    /// </summary>
    [SpawnJSPoco]
    public class ClassificationOptions
    {
        /// <summary>
        /// The value of <see cref="TopK"/> that returns every label. Javascript: <c>top_k: null</c>.
        /// </summary>
        public const int All = int.MaxValue;

        /// <summary>
        /// The number of results to return, or <see cref="All"/>. Default: 1 for text classification, 5 for the others.
        /// </summary>
        [JsonPropertyName("top_k"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TopK { get; set; }
    }

    /// <summary>
    /// Options for <see cref="TokenClassificationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class TokenClassificationOptions
    {
        /// <summary>
        /// The labels to leave out of the result. Default: <c>["O"]</c>, the label of tokens that are not part of a name.
        /// </summary>
        [JsonPropertyName("ignore_labels"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[]? IgnoreLabels { get; set; }

        /// <summary>
        /// <c>"simple"</c> to join the tokens of one name into a group, with <see cref="TokenClassificationOutput.EntityGroup"/>. Default: <c>"none"</c>, one result for each token.
        /// </summary>
        [JsonPropertyName("aggregation_strategy"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? AggregationStrategy { get; set; }
    }

    [SpawnJSPoco]
    internal class QuestionAnsweringOptions
    {
        [JsonPropertyName("top_k"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TopK { get; set; }
    }

    /// <summary>
    /// Options for the zero-shot image and audio classification pipelines.
    /// </summary>
    [SpawnJSPoco]
    public class ZeroShotOptions
    {
        /// <summary>
        /// The sentence that turns a label into a description. <c>{}</c> is replaced by the label. Default: <c>"This is a photo of {}"</c> for images, <c>"This is a sound of {}."</c> for audio.
        /// </summary>
        [JsonPropertyName("hypothesis_template"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? HypothesisTemplate { get; set; }
    }

    /// <summary>
    /// Options for <see cref="ZeroShotClassificationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ZeroShotClassificationOptions
    {
        /// <summary>
        /// The sentence that turns a label into a statement about the text. <c>{}</c> is replaced by the label. Default: <c>"This example is {}."</c>
        /// </summary>
        [JsonPropertyName("hypothesis_template"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? HypothesisTemplate { get; set; }

        /// <summary>
        /// True when several labels can be true at once: each is then scored on its own from 0 to 1. Default: false, the scores add up to 1.
        /// </summary>
        [JsonPropertyName("multi_label"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? MultiLabel { get; set; }
    }

    /// <summary>
    /// Options for <see cref="FeatureExtractionPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class FeatureExtractionOptions
    {
        /// <summary>
        /// How to combine the token vectors into one, from <see cref="TransformersJS.Pooling"/>. Default: <c>"none"</c>.
        /// </summary>
        [JsonPropertyName("pooling"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Pooling { get; set; }

        /// <summary>
        /// True to scale each vector to length 1. The dot product of two such vectors is their cosine similarity. Default: false.
        /// </summary>
        [JsonPropertyName("normalize"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Normalize { get; set; }

        /// <summary>
        /// True to reduce each number of the vectors to one bit, for very large search indexes. Default: false.
        /// </summary>
        [JsonPropertyName("quantize"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Quantize { get; set; }

        /// <summary>
        /// The element type for <see cref="Quantize"/>: <c>"binary"</c> gives an <c>int8</c> tensor (default), <c>"ubinary"</c> a <c>uint8</c> tensor. Each element holds 8 bits.
        /// </summary>
        [JsonPropertyName("precision"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Precision { get; set; }
    }

    /// <summary>
    /// Options for <see cref="ImageFeatureExtractionPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ImageFeatureExtractionOptions
    {
        /// <summary>
        /// True to return the pooled output, one vector for each image, for models that have it. Default: the last hidden state, one vector for each patch.
        /// </summary>
        [JsonPropertyName("pool"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Pool { get; set; }
    }

    /// <summary>
    /// Options for <see cref="ObjectDetectionPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ObjectDetectionOptions
    {
        /// <summary>
        /// The lowest score to return. Default: 0.9.
        /// </summary>
        [JsonPropertyName("threshold"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Threshold { get; set; }

        /// <summary>
        /// True for boxes from 0 to 1 instead of pixels, which is easier to draw over a scaled image. Default: false.
        /// </summary>
        [JsonPropertyName("percentage"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Percentage { get; set; }
    }

    /// <summary>
    /// Options for <see cref="ZeroShotObjectDetectionPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ZeroShotObjectDetectionOptions
    {
        /// <summary>
        /// The lowest score to return. Default: 0.1.
        /// </summary>
        [JsonPropertyName("threshold"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Threshold { get; set; }

        /// <summary>
        /// The most objects to return. Default: all.
        /// </summary>
        [JsonPropertyName("top_k"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TopK { get; set; }

        /// <summary>
        /// True for boxes from 0 to 1 instead of pixels, which is easier to draw over a scaled image. Default: false.
        /// </summary>
        [JsonPropertyName("percentage"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Percentage { get; set; }
    }

    /// <summary>
    /// Options for <see cref="ImageSegmentationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ImageSegmentationOptions
    {
        /// <summary>
        /// The lowest score for a region to be returned. Default: 0.5.
        /// </summary>
        [JsonPropertyName("threshold"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Threshold { get; set; }

        /// <summary>
        /// The probability from which a pixel belongs to a mask. Default: 0.5.
        /// </summary>
        [JsonPropertyName("mask_threshold"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? MaskThreshold { get; set; }

        /// <summary>
        /// How much of a mask must be left after overlaps are removed for the region to be returned. Default: 0.8.
        /// </summary>
        [JsonPropertyName("overlap_mask_area_threshold"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? OverlapMaskAreaThreshold { get; set; }

        /// <summary>
        /// The kind of segmentation: <c>"panoptic"</c>, <c>"instance"</c> or <c>"semantic"</c>. Default: the first of these the model supports.
        /// </summary>
        [JsonPropertyName("subtask"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Subtask { get; set; }

        /// <summary>
        /// The ids of labels whose regions are joined into one.
        /// </summary>
        [JsonPropertyName("label_ids_to_fuse"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int[]? LabelIdsToFuse { get; set; }

        /// <summary>
        /// The [height, width] of the masks. Default: the size of the image.
        /// </summary>
        [JsonPropertyName("target_sizes"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int[][]? TargetSizes { get; set; }
    }

    /// <summary>
    /// Options for <see cref="TextToAudioPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class TextToAudioOptions
    {
        /// <summary>
        /// The voice, for models that need one: the URL of a file of 32 bit floating point numbers, the numbers, or a tensor.
        /// </summary>
        [JsonPropertyName("speaker_embeddings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<string, URL, Float32Array, Tensor>? SpeakerEmbeddings { get; set; }

        /// <summary>
        /// The number of denoising steps, for models that have them. More steps give better audio and take longer.
        /// </summary>
        [JsonPropertyName("num_inference_steps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? NumInferenceSteps { get; set; }

        /// <summary>
        /// The speed of the speech, for models that support it. 1 is normal.
        /// </summary>
        [JsonPropertyName("speed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Speed { get; set; }
    }
}
