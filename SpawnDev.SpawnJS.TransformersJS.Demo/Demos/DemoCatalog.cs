namespace SpawnDev.SpawnJS.TransformersJS.Demo.Demos
{
    /// <summary>One demo page.</summary>
    /// <param name="Path">The address, relative to the app.</param>
    /// <param name="Title">The name in the menu and on the page.</param>
    /// <param name="Summary">One sentence for the start page.</param>
    /// <param name="Group">The heading it is listed under.</param>
    /// <param name="Task">The Transformers.js task, or the class it shows.</param>
    /// <param name="Download">The size of the model.</param>
    public record DemoInfo(string Path, string Title, string Summary, string Group, string Task, string Download);

    /// <summary>All demos, in the order of the menu.</summary>
    public static class DemoCatalog
    {
        public static DemoInfo[] All { get; } =
        [
            new("chat", "Chat", "A language model that answers as you read, token by token.", "Text", "text-generation", "up to 370 MB"),
            new("semantic-search", "Semantic search", "Finds the sentence that means the same, without shared words.", "Text", "feature-extraction", "22 MB"),
            new("sentiment", "Sentiment", "Tells whether a text is positive or negative.", "Text", "text-classification", "64 MB"),
            new("zero-shot", "Zero-shot labels", "Sorts text into labels you make up on the spot.", "Text", "zero-shot-classification", "83 MB"),
            new("translation", "Translation", "English to French, German or Spanish.", "Text", "translation", "104 MB"),
            new("speech-to-text", "Speech to text", "Writes down a recording, with the time of each word.", "Audio", "automatic-speech-recognition", "42 MB, or 117 MB for the GPU"),
            new("text-to-speech", "Text to speech", "Reads a text aloud.", "Audio", "text-to-audio", "37 MB, or 109 MB for the GPU"),
            new("object-detection", "Object detection", "Finds objects in a photo and draws a box around each.", "Images", "object-detection", "28 MB, or 103 MB for the GPU"),
            new("segmentation", "Clothes segmentation", "Colors each piece of clothing in a photo.", "Images", "image-segmentation", "4 MB, or 14 MB for the GPU"),
            new("background-removal", "Background removal", "Cuts a person out of a photo.", "Images", "background-removal", "6 MB"),
            new("depth", "Depth estimation", "Estimates how far away each part of a photo is.", "Images", "depth-estimation", "26 MB"),
            new("tokenizer", "Tokenizer", "Shows how a model splits text into tokens.", "Building blocks", "AutoTokenizer", "1 MB"),
            new("model", "Model and tensors", "Runs a model without a pipeline: tokenizer, tensors, softmax.", "Building blocks", "AutoModel", "64 MB"),
        ];

        public static DemoInfo Get(string path) => All.Single(x => x.Path == path);
    }
}
