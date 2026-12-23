namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// The tasks a pipeline can be created for. Each has a typed factory method on <see cref="Transformers"/>.
    /// </summary>
    public static class PipelineTask
    {
        /// <summary>Assign labels to text. Alias: <c>"sentiment-analysis"</c>.</summary>
        public const string TextClassification = "text-classification";
        /// <summary>Label each token of a text. Alias: <c>"ner"</c>.</summary>
        public const string TokenClassification = "token-classification";
        /// <summary>Find the answer to a question in a text.</summary>
        public const string QuestionAnswering = "question-answering";
        /// <summary>Predict a masked word.</summary>
        public const string FillMask = "fill-mask";
        /// <summary>Summarize text.</summary>
        public const string Summarization = "summarization";
        /// <summary>Translate text.</summary>
        public const string Translation = "translation";
        /// <summary>Generate text from text with an encoder-decoder model.</summary>
        public const string Text2TextGeneration = "text2text-generation";
        /// <summary>Continue text or a chat with a large language model.</summary>
        public const string TextGeneration = "text-generation";
        /// <summary>Classify text with labels chosen at call time.</summary>
        public const string ZeroShotClassification = "zero-shot-classification";
        /// <summary>Turn text into embedding vectors. Alias: <c>"embeddings"</c>.</summary>
        public const string FeatureExtraction = "feature-extraction";
        /// <summary>Assign labels to audio.</summary>
        public const string AudioClassification = "audio-classification";
        /// <summary>Classify audio with labels chosen at call time.</summary>
        public const string ZeroShotAudioClassification = "zero-shot-audio-classification";
        /// <summary>Transcribe speech to text. Alias: <c>"asr"</c>.</summary>
        public const string AutomaticSpeechRecognition = "automatic-speech-recognition";
        /// <summary>Speak text. Alias: <c>"text-to-speech"</c>.</summary>
        public const string TextToAudio = "text-to-audio";
        /// <summary>Describe an image, or read the text in it.</summary>
        public const string ImageToText = "image-to-text";
        /// <summary>Assign labels to an image.</summary>
        public const string ImageClassification = "image-classification";
        /// <summary>Find the regions of an image and label them.</summary>
        public const string ImageSegmentation = "image-segmentation";
        /// <summary>Make the background of an image transparent.</summary>
        public const string BackgroundRemoval = "background-removal";
        /// <summary>Classify an image with labels chosen at call time.</summary>
        public const string ZeroShotImageClassification = "zero-shot-image-classification";
        /// <summary>Find and box objects in an image.</summary>
        public const string ObjectDetection = "object-detection";
        /// <summary>Find and box objects described at call time.</summary>
        public const string ZeroShotObjectDetection = "zero-shot-object-detection";
        /// <summary>Answer questions about a document image.</summary>
        public const string DocumentQuestionAnswering = "document-question-answering";
        /// <summary>Transform an image, such as upscaling it.</summary>
        public const string ImageToImage = "image-to-image";
        /// <summary>Estimate how far away each pixel of an image is.</summary>
        public const string DepthEstimation = "depth-estimation";
        /// <summary>Turn images into embedding vectors.</summary>
        public const string ImageFeatureExtraction = "image-feature-extraction";
    }

    /// <summary>
    /// The devices a model can run on. In a browser: <see cref="WebGPU"/>, <see cref="Wasm"/> and the WebNN devices.
    /// </summary>
    public static class Device
    {
        /// <summary>Let Transformers.js choose.</summary>
        public const string Auto = "auto";
        /// <summary>Let Transformers.js choose a GPU device.</summary>
        public const string GPU = "gpu";
        /// <summary>The CPU, through WebAssembly. The default in browsers. Works everywhere.</summary>
        public const string Wasm = "wasm";
        /// <summary>The GPU, through WebGPU. The fastest choice where the browser supports it. See <c>TransformersEnv.IsWebGPUAvailable()</c>.</summary>
        public const string WebGPU = "webgpu";
        /// <summary>WebNN, device chosen by the browser.</summary>
        public const string WebNN = "webnn";
        /// <summary>WebNN on a neural processing unit.</summary>
        public const string WebNNNpu = "webnn-npu";
        /// <summary>WebNN on the GPU.</summary>
        public const string WebNNGpu = "webnn-gpu";
        /// <summary>WebNN on the CPU.</summary>
        public const string WebNNCpu = "webnn-cpu";
    }

    /// <summary>
    /// The model data types (precision and quantization). Smaller types download faster and use less memory, at some cost in quality.
    /// A model repository usually has some of these, not all: <see cref="ModelRegistry.GetAvailableDtypes(string, ModelFilesOptions?)"/> lists them.
    /// </summary>
    public static class Dtype
    {
        /// <summary>Let Transformers.js choose from the model's configuration and the device.</summary>
        public const string Auto = "auto";
        /// <summary>32 bit floating point: full precision. The default on WebGPU.</summary>
        public const string Fp32 = "fp32";
        /// <summary>16 bit floating point. On WebGPU it needs the shader-f16 feature: <c>TransformersEnv.IsWebGPUFp16Available()</c>.</summary>
        public const string Fp16 = "fp16";
        /// <summary>8 bit quantized. The default on WebAssembly.</summary>
        public const string Q8 = "q8";
        /// <summary>8 bit signed integer.</summary>
        public const string Int8 = "int8";
        /// <summary>8 bit unsigned integer.</summary>
        public const string Uint8 = "uint8";
        /// <summary>4 bit quantized. A good choice for language models.</summary>
        public const string Q4 = "q4";
        /// <summary>4 bit quantized in the bitsandbytes format.</summary>
        public const string Bnb4 = "bnb4";
        /// <summary>4 bit quantized weights with 16 bit floating point math. The usual choice for language models on WebGPU.</summary>
        public const string Q4F16 = "q4f16";
        /// <summary>2 bit quantized.</summary>
        public const string Q2 = "q2";
        /// <summary>2 bit quantized weights with 16 bit floating point math.</summary>
        public const string Q2F16 = "q2f16";
        /// <summary>1 bit quantized.</summary>
        public const string Q1 = "q1";
        /// <summary>1 bit quantized weights with 16 bit floating point math.</summary>
        public const string Q1F16 = "q1f16";
    }

    /// <summary>
    /// How <see cref="FeatureExtractionPipeline"/> combines the token vectors of a text into one vector.
    /// The model's page on Hugging Face says which one it was trained with.
    /// </summary>
    public static class Pooling
    {
        /// <summary>Do not combine: one vector for each token.</summary>
        public const string None = "none";
        /// <summary>The average of all token vectors.</summary>
        public const string Mean = "mean";
        /// <summary>The vector of the first token.</summary>
        public const string Cls = "cls";
        /// <summary>The vector of the first token. The same as <see cref="Cls"/>.</summary>
        public const string FirstToken = "first_token";
        /// <summary>The vector of the last token.</summary>
        public const string Eos = "eos";
        /// <summary>The vector of the last token. The same as <see cref="Eos"/>.</summary>
        public const string LastToken = "last_token";
    }

    /// <summary>
    /// How much Transformers.js and ONNX Runtime write to the browser console. See <see cref="TransformersEnv.LogLevel"/>.
    /// </summary>
    public enum TransformersLogLevel
    {
        /// <summary>Everything.</summary>
        Debug = 10,
        /// <summary>Information, warnings and errors.</summary>
        Info = 20,
        /// <summary>Warnings and errors. The default.</summary>
        Warning = 30,
        /// <summary>Errors only.</summary>
        Error = 40,
        /// <summary>Nothing.</summary>
        None = 50,
    }

    /// <summary>
    /// The element types of a <see cref="Tensor"/>.
    /// </summary>
    public static class TensorType
    {
        /// <summary>32 bit floating point. Data: <see cref="Float32Array"/>, <see cref="float"/>.</summary>
        public const string Float32 = "float32";
        /// <summary>16 bit floating point. Data: <see cref="Float16Array"/>, or <see cref="Uint16Array"/> in browsers without it.</summary>
        public const string Float16 = "float16";
        /// <summary>64 bit floating point. Data: <see cref="Float64Array"/>, <see cref="double"/>.</summary>
        public const string Float64 = "float64";
        /// <summary>Strings. Data: a Javascript array of strings.</summary>
        public const string String = "string";
        /// <summary>8 bit signed integer. Data: <see cref="Int8Array"/>, <see cref="sbyte"/>.</summary>
        public const string Int8 = "int8";
        /// <summary>8 bit unsigned integer. Data: <see cref="Uint8Array"/>, <see cref="byte"/>.</summary>
        public const string Uint8 = "uint8";
        /// <summary>16 bit signed integer. Data: <see cref="Int16Array"/>, <see cref="short"/>.</summary>
        public const string Int16 = "int16";
        /// <summary>16 bit unsigned integer. Data: <see cref="Uint16Array"/>, <see cref="ushort"/>.</summary>
        public const string Uint16 = "uint16";
        /// <summary>32 bit signed integer. Data: <see cref="Int32Array"/>, <see cref="int"/>.</summary>
        public const string Int32 = "int32";
        /// <summary>32 bit unsigned integer. Data: <see cref="Uint32Array"/>, <see cref="uint"/>.</summary>
        public const string Uint32 = "uint32";
        /// <summary>64 bit signed integer: token ids and attention masks. Data: <see cref="BigInt64Array"/>, <see cref="long"/>.</summary>
        public const string Int64 = "int64";
        /// <summary>64 bit unsigned integer. Data: <see cref="BigUint64Array"/>, <see cref="ulong"/>.</summary>
        public const string Uint64 = "uint64";
        /// <summary>Boolean, one byte each. Data: <see cref="Uint8Array"/>, 0 or 1.</summary>
        public const string Bool = "bool";
        /// <summary>4 bit unsigned integer. Data: <see cref="Uint8Array"/>.</summary>
        public const string Uint4 = "uint4";
        /// <summary>4 bit signed integer. Data: <see cref="Int8Array"/>.</summary>
        public const string Int4 = "int4";
    }
}
