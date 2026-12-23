namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Finds out which files a model needs, how large they are and whether they are cached, and removes them from the cache.
    /// <code>
    /// if (!await ModelRegistry.IsPipelineCached(PipelineTask.TextGeneration, modelId, new() { Dtype = Dtype.Q4 }))
    ///     message = "The model will be downloaded.";
    /// </code>
    /// https://huggingface.co/docs/transformers.js/api/utils/model_registry
    /// </summary>
    /// <remarks>Pass the same device and data type as when the model is loaded. They decide which files are used.</remarks>
    public static class ModelRegistry
    {
        /// <summary>Lists the files that loading a model with its tokenizer and processor downloads.</summary>
        /// <param name="modelId">The Hugging Face model id.</param>
        /// <param name="options">The device and data type.</param>
        public static Task<string[]> GetFiles(string modelId, ModelFilesOptions? options = null) => Call<string[]>("get_files", modelId, options);

        /// <summary>Lists the files that creating a pipeline downloads.</summary>
        /// <param name="task">The task, from <see cref="PipelineTask"/>.</param>
        /// <param name="modelId">The Hugging Face model id.</param>
        /// <param name="options">The device and data type.</param>
        public static Task<string[]> GetPipelineFiles(string task, string modelId, ModelFilesOptions? options = null) => Call<string[]>("get_pipeline_files", task, modelId, options);

        /// <summary>Lists the files of a model, without its tokenizer and processor.</summary>
        /// <inheritdoc cref="GetFiles(string, ModelFilesOptions?)"/>
        public static Task<string[]> GetModelFiles(string modelId, ModelFilesOptions? options = null) => Call<string[]>("get_model_files", modelId, options);

        /// <summary>Lists the files of the tokenizer of a model.</summary>
        /// <param name="modelId">The Hugging Face model id.</param>
        public static async Task<string[]> GetTokenizerFiles(string modelId) => await (await Transformers.GetModule()).CallAsync<string, string[]>("ModelRegistry.get_tokenizer_files", modelId);

        /// <summary>Lists the files of the processor of a model.</summary>
        /// <param name="modelId">The Hugging Face model id.</param>
        public static async Task<string[]> GetProcessorFiles(string modelId) => await (await Transformers.GetModule()).CallAsync<string, string[]>("ModelRegistry.get_processor_files", modelId);

        /// <summary>
        /// Lists the data types that a model repository has all files for, such as <see cref="Dtype.Fp32"/> and <see cref="Dtype.Q4"/>. Empty if it has no ONNX files.
        /// </summary>
        /// <param name="modelId">The Hugging Face model id.</param>
        /// <param name="options">The revision.</param>
        public static Task<string[]> GetAvailableDtypes(string modelId, ModelFilesOptions? options = null) => Call<string[]>("get_available_dtypes", modelId, options);

        /// <summary>Whether all files of a model are cached, so that it loads without a download.</summary>
        /// <inheritdoc cref="GetFiles(string, ModelFilesOptions?)"/>
        public static Task<bool> IsCached(string modelId, ModelFilesOptions? options = null) => Call<bool>("is_cached", modelId, options);

        /// <summary>Which files of a model are cached.</summary>
        /// <inheritdoc cref="GetFiles(string, ModelFilesOptions?)"/>
        public static Task<CacheCheckResult> IsCachedFiles(string modelId, ModelFilesOptions? options = null) => Call<CacheCheckResult>("is_cached_files", modelId, options);

        /// <summary>Whether all files of a pipeline are cached, so that it loads without a download.</summary>
        /// <inheritdoc cref="GetPipelineFiles(string, string, ModelFilesOptions?)"/>
        public static Task<bool> IsPipelineCached(string task, string modelId, ModelFilesOptions? options = null) => Call<bool>("is_pipeline_cached", task, modelId, options);

        /// <summary>Which files of a pipeline are cached.</summary>
        /// <inheritdoc cref="GetPipelineFiles(string, string, ModelFilesOptions?)"/>
        public static Task<CacheCheckResult> IsPipelineCachedFiles(string task, string modelId, ModelFilesOptions? options = null) => Call<CacheCheckResult>("is_pipeline_cached_files", task, modelId, options);

        /// <summary>The size and type of a file, without downloading it.</summary>
        /// <param name="modelId">The Hugging Face model id.</param>
        /// <param name="fileName">The path of the file in the repository, such as one from <see cref="GetFiles(string, ModelFilesOptions?)"/>.</param>
        /// <param name="options">The revision.</param>
        public static async Task<FileMetadata> GetFileMetadata(string modelId, string fileName, PretrainedOptions? options = null) => await (await Transformers.GetModule()).CallAsync<string, string, PretrainedOptions, FileMetadata>("ModelRegistry.get_file_metadata", modelId, fileName, options ?? new());

        /// <summary>Removes the files of a model from the cache.</summary>
        /// <inheritdoc cref="GetFiles(string, ModelFilesOptions?)"/>
        public static Task<CacheClearResult> ClearCache(string modelId, ModelFilesOptions? options = null) => Call<CacheClearResult>("clear_cache", modelId, options);

        /// <summary>Removes the files of a pipeline from the cache.</summary>
        /// <inheritdoc cref="GetPipelineFiles(string, string, ModelFilesOptions?)"/>
        public static Task<CacheClearResult> ClearPipelineCache(string task, string modelId, ModelFilesOptions? options = null) => Call<CacheClearResult>("clear_pipeline_cache", task, modelId, options);

        static async Task<T> Call<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string method, string modelId, ModelFilesOptions? options)
        {
            var module = await Transformers.GetModule();
            return await module.CallAsync<string, ModelFilesOptions, T>($"ModelRegistry.{method}", modelId, options ?? new());
        }

        static async Task<T> Call<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string method, string task, string modelId, ModelFilesOptions? options)
        {
            var module = await Transformers.GetModule();
            return await module.CallAsync<string, string, ModelFilesOptions, T>($"ModelRegistry.{method}", task, modelId, options ?? new());
        }
    }

    /// <summary>
    /// Options for <see cref="ModelRegistry"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ModelFilesOptions
    {
        /// <summary>The device, as in <see cref="PretrainedModelOptions.Device"/>.</summary>
        [JsonPropertyName("device"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<string, Dictionary<string, string>>? Device { get; set; }

        /// <summary>The data type, as in <see cref="PretrainedModelOptions.Dtype"/>.</summary>
        [JsonPropertyName("dtype"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<string, Dictionary<string, string>>? Dtype { get; set; }

        /// <summary>The configuration, as in <see cref="PretrainedOptions.Config"/>.</summary>
        [JsonPropertyName("config"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public PretrainedConfig? Config { get; set; }

        /// <summary>The name of the ONNX file, as in <see cref="PretrainedModelOptions.ModelFileName"/>.</summary>
        [JsonPropertyName("model_file_name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ModelFileName { get; set; }

        /// <summary>The model revision: a branch name, tag or commit id. Default: <c>"main"</c>.</summary>
        [JsonPropertyName("revision"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Revision { get; set; }

        /// <summary>False to leave out the files of the tokenizer. Default: true.</summary>
        [JsonPropertyName("include_tokenizer"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IncludeTokenizer { get; set; }

        /// <summary>False to leave out the files of the processor. Default: true.</summary>
        [JsonPropertyName("include_processor"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IncludeProcessor { get; set; }
    }

    /// <summary>
    /// Which files are cached.
    /// </summary>
    [SpawnJSPoco]
    public class CacheCheckResult
    {
        /// <summary>True if all files are cached.</summary>
        [JsonPropertyName("allCached")]
        public bool AllCached { get; set; }

        /// <summary>The files.</summary>
        [JsonPropertyName("files")]
        public CachedFile[] Files { get; set; } = [];
    }

    /// <summary>
    /// A file of a <see cref="CacheCheckResult"/>.
    /// </summary>
    [SpawnJSPoco]
    public class CachedFile
    {
        /// <summary>The path of the file in the repository.</summary>
        [JsonPropertyName("file")]
        public string File { get; set; } = "";

        /// <summary>True if it is cached.</summary>
        [JsonPropertyName("cached")]
        public bool Cached { get; set; }
    }

    /// <summary>
    /// What was removed from the cache.
    /// </summary>
    [SpawnJSPoco]
    public class CacheClearResult
    {
        /// <summary>The number of files that were removed.</summary>
        [JsonPropertyName("filesDeleted")]
        public int FilesDeleted { get; set; }

        /// <summary>The number of files that were cached before.</summary>
        [JsonPropertyName("filesCached")]
        public int FilesCached { get; set; }

        /// <summary>The files.</summary>
        [JsonPropertyName("files")]
        public ClearedFile[] Files { get; set; } = [];
    }

    /// <summary>
    /// A file of a <see cref="CacheClearResult"/>.
    /// </summary>
    [SpawnJSPoco]
    public class ClearedFile
    {
        /// <summary>The path of the file in the repository.</summary>
        [JsonPropertyName("file")]
        public string File { get; set; } = "";

        /// <summary>True if it was removed.</summary>
        [JsonPropertyName("deleted")]
        public bool Deleted { get; set; }

        /// <summary>True if it was cached before.</summary>
        [JsonPropertyName("wasCached")]
        public bool WasCached { get; set; }
    }

    /// <summary>
    /// The size and type of a file.
    /// </summary>
    [SpawnJSPoco]
    public class FileMetadata
    {
        /// <summary>False if the file was not found.</summary>
        [JsonPropertyName("exists")]
        public bool Exists { get; set; }

        /// <summary>The size in bytes.</summary>
        [JsonPropertyName("size")]
        public long? Size { get; set; }

        /// <summary>The MIME type.</summary>
        [JsonPropertyName("contentType")]
        public string? ContentType { get; set; }

        /// <summary>True if the file is cached.</summary>
        [JsonPropertyName("fromCache")]
        public bool? FromCache { get; set; }
    }
}
