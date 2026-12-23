namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Options for loading a tokenizer, processor or configuration from the Hugging Face Hub.
    /// <see cref="PretrainedModelOptions"/> adds the options for loading a model or a pipeline.
    /// </summary>
    /// <remarks>An option left null is not sent, so the Transformers.js default applies.</remarks>
    [SpawnJSPoco]
    public class PretrainedOptions
    {
        /// <summary>
        /// Called while files download and load. Use <see cref="ProgressInfo.Status"/> to tell the events apart, and
        /// <see cref="ProgressStatus.ProgressTotal"/> for one progress bar over all files of a pipeline.
        /// </summary>
        /// <remarks>
        /// The Javascript callback this becomes is released when loading finishes. An exception thrown here is written to the
        /// browser console and does not stop the load.
        /// </remarks>
        [JsonIgnore]
        public Action<ProgressInfo>? OnProgress { get; set; }

        /// <summary>
        /// The Javascript form of <see cref="OnProgress"/>, for code that owns the callback itself and disposes it.
        /// <see cref="OnProgress"/> is simpler, and wins when both are set.
        /// </summary>
        [JsonPropertyName("progress_callback"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ActionCallback<ProgressInfo>? ProgressCallback { get; set; }

        /// <summary>
        /// A configuration to use in place of the model's own <c>config.json</c>. Load one with <see cref="AutoConfig.FromPretrained(string, PretrainedOptions?)"/>, change it, and pass it here.
        /// </summary>
        [JsonPropertyName("config"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public PretrainedConfig? Config { get; set; }

        /// <summary>
        /// The directory for downloaded files. For server side Javascript: browsers use the browser cache.
        /// </summary>
        [JsonPropertyName("cache_dir"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CacheDir { get; set; }

        /// <summary>
        /// True to use only files that are already local or cached, and never the network. Default: false.
        /// </summary>
        [JsonPropertyName("local_files_only"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? LocalFilesOnly { get; set; }

        /// <summary>
        /// The model revision: a branch name, tag or commit id. Default: <c>"main"</c>. A commit id makes sure the files never change.
        /// </summary>
        [JsonPropertyName("revision"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Revision { get; set; }

        /// <summary>
        /// These options with <see cref="OnProgress"/> as a Javascript callback, which the caller disposes when loading is done.
        /// The options object the user passed is not changed, so it can be reused, also for loads that overlap.
        /// </summary>
        internal PretrainedOptions WithProgressCallback(out ActionCallback<ProgressInfo>? callback)
        {
            callback = null;
            var onProgress = OnProgress;
            if (onProgress == null) return this;
            callback = new ActionCallback<ProgressInfo>(CallbackGuard.Wrap(onProgress, nameof(OnProgress)));
            var copy = (PretrainedOptions)MemberwiseClone();
            copy.ProgressCallback = callback;
            return copy;
        }
    }

    /// <summary>
    /// Options for loading a model or a pipeline.
    /// </summary>
    /// <remarks>An option left null is not sent, so the Transformers.js default applies.</remarks>
    [SpawnJSPoco]
    public class PretrainedModelOptions : PretrainedOptions
    {
        /// <summary>
        /// The device to run on, from <see cref="TransformersJS.Device"/>. Default: <c>"wasm"</c>.<br/>
        /// A dictionary sets it for each file of a model that has several: <c>new Dictionary&lt;string, string&gt; { ["vision_encoder"] = "webgpu", ["decoder_model_merged"] = "wasm" }</c>
        /// </summary>
        [JsonPropertyName("device"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<string, Dictionary<string, string>>? Device { get; set; }

        /// <summary>
        /// The data type of the model, from <see cref="TransformersJS.Dtype"/>. Default: <c>"q8"</c> on WebAssembly, <c>"fp32"</c> elsewhere.<br/>
        /// A dictionary sets it for each file of a model that has several: <c>new Dictionary&lt;string, string&gt; { ["encoder_model"] = "fp32", ["decoder_model_merged"] = "q4" }</c>
        /// </summary>
        [JsonPropertyName("dtype"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<string, Dictionary<string, string>>? Dtype { get; set; }

        /// <summary>
        /// The folder in the model repository that holds the ONNX files. Default: <c>"onnx"</c>.
        /// </summary>
        [JsonPropertyName("subfolder"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Subfolder { get; set; }

        /// <summary>
        /// The name of the ONNX file, without its data type and <c>.onnx</c> suffixes, in place of the model's own. For models with one file.
        /// </summary>
        [JsonPropertyName("model_file_name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ModelFileName { get; set; }

        /// <summary>
        /// Whether to load external data files, used by models larger than 2 GB: false for none, true for one, or the number of files.
        /// A dictionary sets it for each file of a model that has several. Default: the model's configuration decides.
        /// </summary>
        [JsonPropertyName("use_external_data_format"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<bool, int, Dictionary<string, int>>? UseExternalDataFormat { get; set; }

        /// <summary>
        /// Options for the ONNX Runtime session. Transformers.js fills in suitable defaults.
        /// </summary>
        [JsonPropertyName("session_options"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SessionOptions? SessionOptions { get; set; }
    }

    /// <summary>
    /// Options for an ONNX Runtime inference session.
    /// https://onnxruntime.ai/docs/api/js/interfaces/InferenceSession.SessionOptions.html
    /// </summary>
    [SpawnJSPoco]
    public class SessionOptions
    {
        /// <summary>
        /// The names of the execution providers to try, in order, such as <c>"webgpu"</c> or <c>"wasm"</c>. Default: set from <see cref="PretrainedModelOptions.Device"/>.
        /// </summary>
        [JsonPropertyName("executionProviders"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[]? ExecutionProviders { get; set; }

        /// <summary>
        /// Values for named dimensions the model leaves open, such as <c>batch_size</c>. Fixed dimensions can make a model faster and are required by WebNN and graph capture.
        /// </summary>
        [JsonPropertyName("freeDimensionOverrides"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, int>? FreeDimensionOverrides { get; set; }

        /// <summary>
        /// The graph optimization level: <c>"disabled"</c>, <c>"basic"</c>, <c>"extended"</c>, <c>"layout"</c> or <c>"all"</c>.
        /// </summary>
        [JsonPropertyName("graphOptimizationLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? GraphOptimizationLevel { get; set; }

        /// <summary>
        /// Whether to use the CPU memory arena.
        /// </summary>
        [JsonPropertyName("enableCpuMemArena"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? EnableCpuMemArena { get; set; }

        /// <summary>
        /// Whether to use memory patterns.
        /// </summary>
        [JsonPropertyName("enableMemPattern"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? EnableMemPattern { get; set; }

        /// <summary>
        /// The execution mode: <c>"sequential"</c> or <c>"parallel"</c>.
        /// </summary>
        [JsonPropertyName("executionMode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ExecutionMode { get; set; }

        /// <summary>
        /// An id for this session in log messages.
        /// </summary>
        [JsonPropertyName("logId"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? LogId { get; set; }

        /// <summary>
        /// The lowest severity to log: 0 verbose, 1 information, 2 warning, 3 error, 4 fatal.
        /// </summary>
        [JsonPropertyName("logSeverityLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? LogSeverityLevel { get; set; }

        /// <summary>
        /// The verbosity of log messages.
        /// </summary>
        [JsonPropertyName("logVerbosityLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? LogVerbosityLevel { get; set; }

        /// <summary>
        /// Where the outputs should be: <c>"cpu"</c> or <c>"gpu-buffer"</c>, for all outputs or for each output name.<br/>
        /// <c>"gpu-buffer"</c> on WebGPU leaves the result on the GPU, where <see cref="OnnxTensor.GPUBuffer"/> gives it to other WebGPU code without a copy.
        /// </summary>
        [JsonPropertyName("preferredOutputLocation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<string, Dictionary<string, string>>? PreferredOutputLocation { get; set; }

        /// <summary>
        /// Whether to record the WebGPU commands once and replay them. For models with fixed input sizes that run entirely on WebGPU.
        /// </summary>
        [JsonPropertyName("enableGraphCapture"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? EnableGraphCapture { get; set; }

        /// <summary>
        /// Additional session configuration entries, as nested name and value groups.
        /// </summary>
        [JsonPropertyName("extra"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, Dictionary<string, string>>? Extra { get; set; }
    }
}
