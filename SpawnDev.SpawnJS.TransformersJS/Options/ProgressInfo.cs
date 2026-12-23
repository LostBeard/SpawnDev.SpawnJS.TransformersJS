namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// The values of <see cref="ProgressInfo.Status"/>.
    /// </summary>
    public static class ProgressStatus
    {
        /// <summary>A file is about to load. Has <see cref="ProgressInfo.Name"/> and <see cref="ProgressInfo.File"/>.</summary>
        public const string Initiate = "initiate";
        /// <summary>A file download has started. Has <see cref="ProgressInfo.Name"/> and <see cref="ProgressInfo.File"/>.</summary>
        public const string Download = "download";
        /// <summary>A file has received data. Also has <see cref="ProgressInfo.Progress"/>, <see cref="ProgressInfo.Loaded"/> and <see cref="ProgressInfo.Total"/> of that file.</summary>
        public const string Progress = "progress";
        /// <summary>The combined progress of all files. Has <see cref="ProgressInfo.Progress"/>, <see cref="ProgressInfo.Loaded"/>, <see cref="ProgressInfo.Total"/> and <see cref="ProgressInfo.Files"/>.</summary>
        public const string ProgressTotal = "progress_total";
        /// <summary>A file has loaded. Has <see cref="ProgressInfo.Name"/> and <see cref="ProgressInfo.File"/>.</summary>
        public const string Done = "done";
        /// <summary>The pipeline is ready to use. Has <see cref="ProgressInfo.Task"/> and <see cref="ProgressInfo.Model"/>.</summary>
        public const string Ready = "ready";
    }

    /// <summary>
    /// A progress event raised while a model loads. <see cref="Status"/> says which members have a value.
    /// </summary>
    [SpawnJSPoco]
    public class ProgressInfo
    {
        /// <summary>
        /// The kind of event, one of <see cref="ProgressStatus"/>.
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; } = "";

        /// <summary>
        /// The model id.
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The file name.
        /// </summary>
        [JsonPropertyName("file")]
        public string? File { get; set; }

        /// <summary>
        /// The progress in percent, 0 to 100.
        /// </summary>
        [JsonPropertyName("progress")]
        public double? Progress { get; set; }

        /// <summary>
        /// The number of bytes loaded.
        /// </summary>
        [JsonPropertyName("loaded")]
        public double? Loaded { get; set; }

        /// <summary>
        /// The number of bytes to load.
        /// </summary>
        [JsonPropertyName("total")]
        public double? Total { get; set; }

        /// <summary>
        /// The progress of each file, by file name.
        /// </summary>
        [JsonPropertyName("files")]
        public Dictionary<string, FileProgress>? Files { get; set; }

        /// <summary>
        /// The task of the pipeline that is ready.
        /// </summary>
        [JsonPropertyName("task")]
        public string? Task { get; set; }

        /// <summary>
        /// The model id of the pipeline that is ready.
        /// </summary>
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <inheritdoc/>
        public override string ToString() => Status switch
        {
            ProgressStatus.Ready => $"{Status}: {Model}",
            ProgressStatus.ProgressTotal => $"{Status}: {Progress:0.0}%",
            ProgressStatus.Progress => $"{Status}: {File} {Progress:0.0}%",
            _ => $"{Status}: {File}",
        };
    }

    /// <summary>
    /// The download progress of one file.
    /// </summary>
    [SpawnJSPoco]
    public class FileProgress
    {
        /// <summary>
        /// The number of bytes loaded.
        /// </summary>
        [JsonPropertyName("loaded")]
        public double? Loaded { get; set; }

        /// <summary>
        /// The number of bytes to load.
        /// </summary>
        [JsonPropertyName("total")]
        public double? Total { get; set; }
    }
}
