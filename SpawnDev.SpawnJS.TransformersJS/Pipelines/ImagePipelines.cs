namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Assigns labels to an image. Task <c>"image-classification"</c>.
    /// </summary>
    public class ImageClassificationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ImageClassificationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Classifies an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="options">How many labels to return. Default: 5.</param>
        /// <returns>The labels, most likely first.</returns>
        public Task<ClassificationOutput[]> Call(ImageInput image, ClassificationOptions? options = null) => Run<ImageInput, ClassificationOptions, ClassificationOutput[]>(image, options ?? new());

        /// <summary>
        /// Classifies several images at once.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        /// <param name="options">How many labels to return for each image. Default: 5.</param>
        /// <returns>For each image its labels, most likely first.</returns>
        public Task<ClassificationOutput[][]> Call(IEnumerable<ImageInput> images, ClassificationOptions? options = null) => Run<ImageInput[], ClassificationOptions, ClassificationOutput[][]>(images.ToArray(), options ?? new());
    }

    /// <summary>
    /// Classifies an image with labels chosen at call time. Task <c>"zero-shot-image-classification"</c>.
    /// </summary>
    public class ZeroShotImageClassificationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ZeroShotImageClassificationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Classifies an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="candidateLabels">The labels to choose from.</param>
        /// <param name="options">The sentence that turns a label into a description. Default: <c>"This is a photo of {}"</c>.</param>
        /// <returns>The labels, most likely first.</returns>
        public Task<ClassificationOutput[]> Call(ImageInput image, IEnumerable<string> candidateLabels, ZeroShotOptions? options = null) => Run<ImageInput, string[], ZeroShotOptions, ClassificationOutput[]>(image, candidateLabels.ToArray(), options ?? new());

        /// <summary>
        /// Classifies several images at once.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        /// <param name="candidateLabels">The labels to choose from.</param>
        /// <param name="options">The sentence that turns a label into a description.</param>
        /// <returns>For each image its labels, most likely first.</returns>
        public Task<ClassificationOutput[][]> Call(IEnumerable<ImageInput> images, IEnumerable<string> candidateLabels, ZeroShotOptions? options = null) => Run<ImageInput[], string[], ZeroShotOptions, ClassificationOutput[][]>(images.ToArray(), candidateLabels.ToArray(), options ?? new());
    }

    /// <summary>
    /// Finds and boxes objects in an image. Task <c>"object-detection"</c>.
    /// </summary>
    public class ObjectDetectionPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ObjectDetectionPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Finds the objects in an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="options">The lowest score to return (default: 0.9), and whether boxes are in pixels.</param>
        public Task<ObjectDetectionOutput[]> Call(ImageInput image, ObjectDetectionOptions? options = null) => Run<ImageInput, ObjectDetectionOptions, ObjectDetectionOutput[]>(image, options ?? new());
    }

    /// <summary>
    /// Finds and boxes objects described at call time. Task <c>"zero-shot-object-detection"</c>.
    /// </summary>
    public class ZeroShotObjectDetectionPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ZeroShotObjectDetectionPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Finds objects in an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="candidateLabels">What to look for.</param>
        /// <param name="options">The lowest score to return (default: 0.1), how many objects, and whether boxes are in pixels.</param>
        /// <returns>The objects, highest score first.</returns>
        public Task<ObjectDetectionOutput[]> Call(ImageInput image, IEnumerable<string> candidateLabels, ZeroShotObjectDetectionOptions? options = null) => Run<ImageInput, string[], ZeroShotObjectDetectionOptions, ObjectDetectionOutput[]>(image, candidateLabels.ToArray(), options ?? new());

        /// <summary>
        /// Finds objects in several images.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        /// <param name="candidateLabels">What to look for.</param>
        /// <param name="options">The lowest score to return (default: 0.1), how many objects, and whether boxes are in pixels.</param>
        /// <returns>For each image its objects, highest score first.</returns>
        public Task<ObjectDetectionOutput[][]> Call(IEnumerable<ImageInput> images, IEnumerable<string> candidateLabels, ZeroShotObjectDetectionOptions? options = null) => Run<ImageInput[], string[], ZeroShotObjectDetectionOptions, ObjectDetectionOutput[][]>(images.ToArray(), candidateLabels.ToArray(), options ?? new());
    }

    /// <summary>
    /// Finds the regions of an image and labels them. Task <c>"image-segmentation"</c>.
    /// </summary>
    public class ImageSegmentationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ImageSegmentationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Segments an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="options">The kind of segmentation and its thresholds.</param>
        /// <returns>The regions, each with a mask. Dispose them after use.</returns>
        public Task<ImageSegmentationOutput[]> Call(ImageInput image, ImageSegmentationOptions? options = null) => Run<ImageInput, ImageSegmentationOptions, ImageSegmentationOutput[]>(image, options ?? new());
    }

    /// <summary>
    /// Makes the background of an image transparent. Task <c>"background-removal"</c>.
    /// </summary>
    public class BackgroundRemovalPipeline : Pipeline
    {
        /// <inheritdoc/>
        public BackgroundRemovalPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Removes the background of an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas. A <see cref="RawImage"/> passed here is not changed.</param>
        /// <returns>The image with 4 channels. Alpha is 0 where the background was.</returns>
        public Task<RawImage> Call(ImageInput image) => Run<ImageInput, ImageSegmentationOptions, RawImage>(image, new());

        /// <summary>
        /// Removes the background of several images.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        /// <returns>The images with 4 channels. Alpha is 0 where the background was.</returns>
        public Task<RawImage[]> Call(IEnumerable<ImageInput> images) => Run<ImageInput[], ImageSegmentationOptions, RawImage[]>(images.ToArray(), new());
    }

    /// <summary>
    /// Transforms an image, such as upscaling it. Task <c>"image-to-image"</c>.
    /// </summary>
    public class ImageToImagePipeline : Pipeline
    {
        /// <inheritdoc/>
        public ImageToImagePipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Transforms an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        public Task<RawImage> Call(ImageInput image) => JSRef!.CallAsync<ImageInput, RawImage>("_call", image);

        /// <summary>
        /// Transforms several images at once. They must have the same size.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        public Task<RawImage[]> Call(IEnumerable<ImageInput> images) => JSRef!.CallAsync<ImageInput[], RawImage[]>("_call", images.ToArray());
    }

    /// <summary>
    /// Estimates how far away each pixel of an image is. Task <c>"depth-estimation"</c>.
    /// </summary>
    public class DepthEstimationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public DepthEstimationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Estimates the depth of an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <returns>The depth as an image and as the raw tensor. Dispose it after use.</returns>
        public Task<DepthEstimationOutput> Call(ImageInput image) => JSRef!.CallAsync<ImageInput, DepthEstimationOutput>("_call", image);

        /// <summary>
        /// Estimates the depth of several images at once.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        /// <returns>The depth of each image. Dispose them after use.</returns>
        public Task<DepthEstimationOutput[]> Call(IEnumerable<ImageInput> images) => JSRef!.CallAsync<ImageInput[], DepthEstimationOutput[]>("_call", images.ToArray());
    }

    /// <summary>
    /// Describes an image, or reads the text in it. Task <c>"image-to-text"</c>.
    /// </summary>
    public class ImageToTextPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ImageToTextPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Writes text for an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="options">How to generate, such as the maximum length.</param>
        public Task<GeneratedTextOutput[]> Call(ImageInput image, GenerationOptions? options = null) => Run<ImageInput, GenerationOptions, GeneratedTextOutput[]>(image, options ?? new());

        /// <summary>
        /// Writes text for several images.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        /// <param name="options">How to generate, such as the maximum length.</param>
        /// <returns>The results for each image.</returns>
        public Task<GeneratedTextOutput[][]> Call(IEnumerable<ImageInput> images, GenerationOptions? options = null) => Run<ImageInput[], GenerationOptions, GeneratedTextOutput[][]>(images.ToArray(), options ?? new());
    }

    /// <summary>
    /// Answers questions about a document image. Task <c>"document-question-answering"</c>.
    /// </summary>
    public class DocumentQuestionAnsweringPipeline : Pipeline
    {
        /// <inheritdoc/>
        public DocumentQuestionAnsweringPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Answers a question about a document.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="question">The question.</param>
        /// <param name="options">How to generate, such as the maximum length.</param>
        public Task<DocumentQuestionAnsweringOutput[]> Call(ImageInput image, string question, GenerationOptions? options = null) => Run<ImageInput, string, GenerationOptions, DocumentQuestionAnsweringOutput[]>(image, question, options ?? new());
    }

    /// <summary>
    /// Turns images into embedding vectors, for image search and comparing images. Task <c>"image-feature-extraction"</c>.
    /// </summary>
    public class ImageFeatureExtractionPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ImageFeatureExtractionPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Computes the embedding of an image.
        /// </summary>
        /// <param name="image">A URL, <see cref="RawImage"/>, <see cref="Blob"/> or canvas.</param>
        /// <param name="options">Whether to return one vector for the image.</param>
        public Task<Tensor> Call(ImageInput image, ImageFeatureExtractionOptions? options = null) => Run<ImageInput, ImageFeatureExtractionOptions, Tensor>(image, options ?? new());

        /// <summary>
        /// Computes the embeddings of several images at once.
        /// </summary>
        /// <param name="images">URLs, <see cref="RawImage"/>s, <see cref="Blob"/>s or canvases.</param>
        /// <param name="options">Whether to return one vector for each image.</param>
        public Task<Tensor> Call(IEnumerable<ImageInput> images, ImageFeatureExtractionOptions? options = null) => Run<ImageInput[], ImageFeatureExtractionOptions, Tensor>(images.ToArray(), options ?? new());
    }
}
