namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// The base class of all pipelines. A pipeline bundles a model with what it needs to go from input to answer: tokenizer, image or
    /// audio processing, and decoding of the output.<br/>
    /// Create one with the methods of <see cref="Transformers"/>, run it with its <c>Call</c> methods.<br/>
    /// https://huggingface.co/docs/transformers.js/api/pipelines
    /// </summary>
    /// <remarks>
    /// Use <c>await using</c>, or <c>await pipeline.DisposeAsync()</c>, when done. It frees the memory of the model, which the browser
    /// cannot garbage collect. <see cref="SpawnJSObject.Dispose()"/> only releases this reference to the pipeline.
    /// </remarks>
    public class Pipeline : SpawnJSObject, IAsyncDisposable
    {
        /// <inheritdoc/>
        public Pipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// The task of the pipeline, one of <see cref="PipelineTask"/>. Javascript: <c>task</c>.
        /// </summary>
        public string TaskName => JSRef!.Get<string>("task");

        /// <summary>
        /// The model.
        /// </summary>
        public PreTrainedModel Model => JSRef!.Get<PreTrainedModel>("model");

        /// <summary>
        /// The tokenizer, for tasks that involve text.
        /// </summary>
        public PreTrainedTokenizer? Tokenizer => JSRef!.Get<PreTrainedTokenizer?>("tokenizer");

        /// <summary>
        /// The processor, for tasks that involve images or audio.
        /// </summary>
        public Processor? Processor => JSRef!.Get<Processor?>("processor");

        /// <summary>
        /// Frees the memory of the model, including GPU memory, then releases this reference. The pipeline cannot be used afterwards.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            if (JSRef != null)
            {
                await JSRef.CallVoidAsync("dispose");
                Dispose();
            }
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Runs the pipeline with any arguments and return type, for models that return more than the typed <c>Call</c> methods cover.
        /// </summary>
        /// <typeparam name="T">The type to read the result as.</typeparam>
        /// <param name="args">The arguments of the Javascript pipeline call.</param>
        public Task<T> CallAs<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(params object?[] args) => JSRef!.CallApplyAsync<T>("_call", args);

        // A Transformers.js pipeline is a function that forwards to its own _call method, so pipe._call(...) is pipe(...).

        private protected Task<TResult> Run<T1, T2, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TResult>(T1 input, T2 options) => JSRef!.CallAsync<T1, T2, TResult>("_call", input, options);

        private protected Task<TResult> Run<T1, T2, T3, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TResult>(T1 input1, T2 input2, T3 options) => JSRef!.CallAsync<T1, T2, T3, TResult>("_call", input1, input2, options);
    }
}
