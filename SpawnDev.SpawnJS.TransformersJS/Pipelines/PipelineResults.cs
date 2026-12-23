namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// A label and how confident the model is in it: the result of the classification pipelines.
    /// </summary>
    [SpawnJSPoco]
    public class ClassificationOutput
    {
        /// <summary>The label.</summary>
        [JsonPropertyName("label")]
        public string Label { get; set; } = "";

        /// <summary>The probability of the label, from 0 to 1.</summary>
        [JsonPropertyName("score")]
        public double Score { get; set; }

        /// <summary>The label and score, for example <c>POSITIVE 99.8%</c>.</summary>
        public override string ToString() => $"{Label} {Score:P1}";
    }

    /// <summary>
    /// The labels of a text sorted by score: the result of <see cref="ZeroShotClassificationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ZeroShotClassificationOutput
    {
        /// <summary>The text that was classified.</summary>
        [JsonPropertyName("sequence")]
        public string Sequence { get; set; } = "";

        /// <summary>The candidate labels, most likely first.</summary>
        [JsonPropertyName("labels")]
        public string[] Labels { get; set; } = System.Array.Empty<string>();

        /// <summary>The score of each label, in the order of <see cref="Labels"/>.</summary>
        [JsonPropertyName("scores")]
        public double[] Scores { get; set; } = System.Array.Empty<double>();
    }

    /// <summary>
    /// A token, or a group of tokens, with its label: the result of <see cref="TokenClassificationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class TokenClassificationOutput
    {
        /// <summary>The text of the token or group.</summary>
        [JsonPropertyName("word")]
        public string Word { get; set; } = "";

        /// <summary>The probability of the label, from 0 to 1.</summary>
        [JsonPropertyName("score")]
        public double Score { get; set; }

        /// <summary>The label of the token, for example <c>B-PER</c>. Null for groups.</summary>
        [JsonPropertyName("entity")]
        public string? Entity { get; set; }

        /// <summary>The label of the group, for example <c>PER</c>. Set with <see cref="TokenClassificationOptions.AggregationStrategy"/> <c>"simple"</c>.</summary>
        [JsonPropertyName("entity_group")]
        public string? EntityGroup { get; set; }

        /// <summary>The position of the token in the tokenized text. Null for groups.</summary>
        [JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>The word and its label.</summary>
        public override string ToString() => $"{Word} ({EntityGroup ?? Entity} {Score:P1})";
    }

    /// <summary>
    /// An answer found in a text: the result of <see cref="QuestionAnsweringPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class QuestionAnsweringOutput
    {
        /// <summary>The answer.</summary>
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = "";

        /// <summary>The probability of the answer, from 0 to 1.</summary>
        [JsonPropertyName("score")]
        public double Score { get; set; }

        /// <summary>The answer and score.</summary>
        public override string ToString() => $"{Answer} ({Score:P1})";
    }

    /// <summary>
    /// A word for the masked position: the result of <see cref="FillMaskPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class FillMaskOutput
    {
        /// <summary>The text with the mask replaced.</summary>
        [JsonPropertyName("sequence")]
        public string Sequence { get; set; } = "";

        /// <summary>The probability of the token, from 0 to 1.</summary>
        [JsonPropertyName("score")]
        public double Score { get; set; }

        /// <summary>The id of the predicted token.</summary>
        [JsonPropertyName("token")]
        public int Token { get; set; }

        /// <summary>The predicted token as text.</summary>
        [JsonPropertyName("token_str")]
        public string TokenStr { get; set; } = "";

        /// <summary>The predicted token and score.</summary>
        public override string ToString() => $"{TokenStr} ({Score:P1})";
    }

    /// <summary>
    /// Text written by a model: the result of the text and image to text pipelines.
    /// </summary>
    [SpawnJSPoco]
    public class GeneratedTextOutput
    {
        /// <summary>The generated text.</summary>
        [JsonPropertyName("generated_text")]
        public string GeneratedText { get; set; } = "";

        /// <summary>The generated text.</summary>
        public override string ToString() => GeneratedText;
    }

    /// <summary>
    /// A chat continued by a model: the result of <see cref="TextGenerationPipeline"/> for chat messages.
    /// </summary>
    [SpawnJSPoco]
    public class GeneratedChatOutput
    {
        /// <summary>
        /// The whole chat: the messages that were passed in, then the reply.
        /// </summary>
        [JsonPropertyName("generated_text")]
        public ChatMessage[] GeneratedText { get; set; } = System.Array.Empty<ChatMessage>();

        /// <summary>The message the model wrote: the last one of <see cref="GeneratedText"/>.</summary>
        [JsonIgnore]
        public ChatMessage? Reply => GeneratedText.Length == 0 ? null : GeneratedText[^1];

        /// <summary>The text of <see cref="Reply"/>.</summary>
        public override string ToString() => Reply?.ToString() ?? "";
    }

    /// <summary>
    /// A summary: the result of <see cref="SummarizationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class SummarizationOutput
    {
        /// <summary>The summary.</summary>
        [JsonPropertyName("summary_text")]
        public string SummaryText { get; set; } = "";

        /// <summary>The summary.</summary>
        public override string ToString() => SummaryText;
    }

    /// <summary>
    /// A translation: the result of <see cref="TranslationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class TranslationOutput
    {
        /// <summary>The translated text.</summary>
        [JsonPropertyName("translation_text")]
        public string TranslationText { get; set; } = "";

        /// <summary>The translated text.</summary>
        public override string ToString() => TranslationText;
    }

    /// <summary>
    /// A transcript: the result of <see cref="AutomaticSpeechRecognitionPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class AutomaticSpeechRecognitionOutput
    {
        /// <summary>The recognized text.</summary>
        [JsonPropertyName("text")]
        public string Text { get; set; } = "";

        /// <summary>The text in parts with timestamps. Set with <see cref="AutomaticSpeechRecognitionOptions.ReturnTimestamps"/>.</summary>
        [JsonPropertyName("chunks")]
        public TranscriptChunk[]? Chunks { get; set; }

        /// <summary>The recognized text.</summary>
        public override string ToString() => Text;
    }

    /// <summary>
    /// A part of a transcript with its time.
    /// </summary>
    [SpawnJSPoco]
    public class TranscriptChunk
    {
        /// <summary>The recognized text.</summary>
        [JsonPropertyName("text")]
        public string Text { get; set; } = "";

        /// <summary>The start and end time in seconds, as in Javascript. <see cref="Start"/> and <see cref="End"/> are easier to use.</summary>
        [JsonPropertyName("timestamp")]
        public double?[] Timestamp { get; set; } = System.Array.Empty<double?>();

        /// <summary>The start time in seconds.</summary>
        [JsonIgnore]
        public double? Start => Timestamp.Length > 0 ? Timestamp[0] : null;

        /// <summary>The end time in seconds. Null when the audio ends in the middle of speech.</summary>
        [JsonIgnore]
        public double? End => Timestamp.Length > 1 ? Timestamp[1] : null;

        /// <summary>The time and text.</summary>
        public override string ToString() => $"[{Start:0.00} - {End:0.00}] {Text}";
    }

    /// <summary>
    /// A rectangle in an image. In pixels, or from 0 to 1 when percentages were requested.
    /// </summary>
    [SpawnJSPoco]
    public class BoundingBox
    {
        /// <summary>The left edge.</summary>
        [JsonPropertyName("xmin")]
        public double XMin { get; set; }

        /// <summary>The top edge.</summary>
        [JsonPropertyName("ymin")]
        public double YMin { get; set; }

        /// <summary>The right edge.</summary>
        [JsonPropertyName("xmax")]
        public double XMax { get; set; }

        /// <summary>The bottom edge.</summary>
        [JsonPropertyName("ymax")]
        public double YMax { get; set; }

        /// <summary>The width.</summary>
        [JsonIgnore]
        public double Width => XMax - XMin;

        /// <summary>The height.</summary>
        [JsonIgnore]
        public double Height => YMax - YMin;
    }

    /// <summary>
    /// An object found in an image: the result of the object detection pipelines.
    /// </summary>
    [SpawnJSPoco]
    public class ObjectDetectionOutput
    {
        /// <summary>What the object is.</summary>
        [JsonPropertyName("label")]
        public string Label { get; set; } = "";

        /// <summary>The probability of the label, from 0 to 1.</summary>
        [JsonPropertyName("score")]
        public double Score { get; set; }

        /// <summary>Where the object is.</summary>
        [JsonPropertyName("box")]
        public BoundingBox Box { get; set; } = new();

        /// <summary>The label and score.</summary>
        public override string ToString() => $"{Label} {Score:P1}";
    }

    /// <summary>
    /// A region of an image: the result of <see cref="ImageSegmentationPipeline"/>. Dispose it to release the mask.
    /// </summary>
    [SpawnJSPoco]
    public class ImageSegmentationOutput : IDisposable
    {
        /// <summary>What the region is. Null for models that have no labels.</summary>
        [JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>The probability of the label, from 0 to 1. Null for semantic segmentation.</summary>
        [JsonPropertyName("score")]
        public double? Score { get; set; }

        /// <summary>The region as an image of the same size with 1 channel: 255 inside, 0 outside.</summary>
        [JsonPropertyName("mask")]
        public RawImage Mask { get; set; } = null!;

        /// <summary>Releases the mask.</summary>
        public void Dispose()
        {
            Mask?.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// The depth of an image: the result of <see cref="DepthEstimationPipeline"/>. Dispose it to release the image and tensor.
    /// </summary>
    [SpawnJSPoco]
    public class DepthEstimationOutput : IDisposable
    {
        /// <summary>The depth map the model predicted, not scaled.</summary>
        [JsonPropertyName("predicted_depth")]
        public Tensor PredictedDepth { get; set; } = null!;

        /// <summary>The depth map as a grayscale image of the same size as the input.</summary>
        [JsonPropertyName("depth")]
        public RawImage Depth { get; set; } = null!;

        /// <summary>Releases the image and tensor.</summary>
        public void Dispose()
        {
            PredictedDepth?.Dispose();
            Depth?.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// An answer read from a document image: the result of <see cref="DocumentQuestionAnsweringPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class DocumentQuestionAnsweringOutput
    {
        /// <summary>The answer. Null when the model did not find one.</summary>
        [JsonPropertyName("answer")]
        public string? Answer { get; set; }

        /// <summary>The answer.</summary>
        public override string ToString() => Answer ?? "";
    }
}
