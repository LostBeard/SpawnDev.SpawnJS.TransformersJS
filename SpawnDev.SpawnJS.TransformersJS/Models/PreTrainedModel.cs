using System.Text.Json;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// A model. Load one with an auto class, such as <see cref="AutoModel.FromPretrained(string, PretrainedModelOptions?)"/> or
    /// <see cref="AutoModelForCausalLM.FromPretrained(string, PretrainedModelOptions?)"/>. The pipelines are easier for common tasks.<br/>
    /// https://huggingface.co/docs/transformers.js/api/models
    /// </summary>
    /// <remarks>
    /// Use <c>await using</c>, or <c>await model.DisposeAsync()</c>, when done. It frees the memory of the model, which the browser
    /// cannot garbage collect. <see cref="SpawnJSObject.Dispose()"/> only releases this reference to the model.
    /// </remarks>
    public class PreTrainedModel : SpawnJSObject, IAsyncDisposable
    {
        /// <inheritdoc/>
        public PreTrainedModel(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Loads a model with a model class given by name, for models that no auto class covers.
        /// </summary>
        /// <param name="className">The name of the Javascript class, for example <c>"Florence2ForConditionalGeneration"</c> or <c>"CLIPTextModelWithProjection"</c>.</param>
        /// <param name="modelId">The Hugging Face model id.</param>
        /// <param name="options">Where and how to load the model.</param>
        public static Task<PreTrainedModel> FromPretrained(string className, string modelId, PretrainedModelOptions? options = null) => Transformers.FromPretrained<PreTrainedModel>(className, modelId, options);

        /// <summary>The configuration of the model.</summary>
        public PretrainedConfig Config => JSRef!.Get<PretrainedConfig>("config");

        /// <summary>The name of the main input, such as <c>"input_ids"</c> or <c>"pixel_values"</c>.</summary>
        public string MainInputName => JSRef!.Get<string>("main_input_name");

        /// <summary>
        /// The ONNX Runtime sessions of the model by name: <c>"model"</c>, or several such as <c>"encoder_model"</c> and <c>"decoder_model_merged"</c>.
        /// </summary>
        public Dictionary<string, InferenceSession> Sessions => JSRef!.Get<Dictionary<string, InferenceSession>>("sessions");

        /// <summary>
        /// Runs the model.
        /// </summary>
        /// <param name="inputs">The inputs: the result of a tokenizer or processor, or <see cref="ModelInputs"/>.</param>
        /// <returns>The outputs. Dispose them after use.</returns>
        public Task<ModelOutput> Call(SpawnJSObject inputs) => JSRef!.CallAsync<SpawnJSObject, ModelOutput>("_call", inputs);

        /// <summary>
        /// Runs the model with named tensors.
        /// </summary>
        /// <param name="inputs">The tensor for each input name.</param>
        /// <returns>The outputs. Dispose them after use.</returns>
        public Task<ModelOutput> Call(Dictionary<string, Tensor> inputs) => JSRef!.CallAsync<Dictionary<string, Tensor>, ModelOutput>("_call", inputs);

        /// <summary>
        /// Generates token sequences.
        /// </summary>
        /// <param name="inputs">The inputs: the result of a tokenizer, <see cref="PreTrainedTokenizer.ApplyChatTemplate(IEnumerable{ChatMessage}, ChatTemplateOptions?)"/>, or a processor.</param>
        /// <param name="options">How to generate, such as <see cref="GenerationOptions.MaxNewTokens"/>.</param>
        /// <returns>The token ids: <c>int64</c> [sequences, tokens]. They include the prompt, except for encoder-decoder models. <see cref="PreTrainedTokenizer.BatchDecode(Tensor, bool)"/> turns them into text.</returns>
        public Task<Tensor> Generate(SpawnJSObject inputs, GenerationOptions? options = null)
        {
            if (options?.ReturnDictInGenerate == true) throw new ArgumentException($"{nameof(Generate)} returns the token ids. Use {nameof(GenerateOutput)} for all outputs.", nameof(options));
            return Generate<Tensor>(inputs, options ?? new());
        }

        /// <summary>
        /// Generates token sequences and returns everything the model computed: <c>"sequences"</c>, <c>"past_key_values"</c>, and the scores and attentions that were requested.
        /// </summary>
        /// <param name="inputs">The inputs: the result of a tokenizer or processor.</param>
        /// <param name="options">How to generate, such as <see cref="GenerationOptions.MaxNewTokens"/>.</param>
        /// <returns>The outputs. <see cref="ModelOutput.PastKeyValues"/> can be passed to the next generation. The caller owns it and disposes it.</returns>
        public Task<ModelOutput> GenerateOutput(SpawnJSObject inputs, GenerationOptions? options = null)
        {
            options ??= new();
            var restore = options.ReturnDictInGenerate;
            options.ReturnDictInGenerate = true;
            try
            {
                // the options are read before the call returns its task
                return Generate<ModelOutput>(inputs, options);
            }
            finally
            {
                options.ReturnDictInGenerate = restore;
            }
        }

        // Javascript: model.generate({ ...inputs, ...options })
        Task<T> Generate<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(SpawnJSObject inputs, GenerationOptions options)
        {
            using var parameters = JS.New("Object");
            JS.CallVoid("Object.assign", parameters, inputs, options);
            return JSRef!.CallAsync<SpawnJSObjectReference, T>("generate", parameters);
        }

        /// <summary>
        /// Frees the memory of the model, including GPU memory, then releases this reference. The model cannot be used afterwards.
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
    }

    /// <summary>
    /// The output of a model as named tensors.
    /// </summary>
    public class ModelOutput : SpawnJSObject
    {
        /// <inheritdoc/>
        public ModelOutput(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The names of the outputs.</summary>
        public string[] Keys => JSRef!.Keys().ToArray();

        /// <summary>True if there is an output with this name.</summary>
        public bool ContainsKey(string name) => JSRef!.Has(name);

        /// <summary>
        /// An output by name, such as <c>"logits"</c>. Each read returns a new reference to dispose.
        /// </summary>
        public Tensor this[string name] => JSRef!.Get<Tensor>(name) ?? throw new KeyNotFoundException($"There is no output '{name}'. There are: {string.Join(", ", Keys)}.");

        /// <summary>The scores of a classification or language model.</summary>
        public Tensor Logits => this["logits"];

        /// <summary>The vectors of the last layer: [inputs, tokens or patches, vector size].</summary>
        public Tensor LastHiddenState => this["last_hidden_state"];

        /// <summary>The generated token ids, from <see cref="PreTrainedModel.GenerateOutput(SpawnJSObject, GenerationOptions?)"/>.</summary>
        public Tensor Sequences => this["sequences"];

        /// <summary>The cache of the generation, from <see cref="PreTrainedModel.GenerateOutput(SpawnJSObject, GenerationOptions?)"/>. Null for other outputs.</summary>
        public DynamicCache? PastKeyValues => JSRef!.Get<DynamicCache?>("past_key_values");
    }

    /// <summary>
    /// The attention cache of a language model: what it computed for the tokens so far. Pass it in <see cref="GenerationOptions.PastKeyValues"/> to continue
    /// a chat without processing it again.
    /// </summary>
    public class DynamicCache : SpawnJSObject, IAsyncDisposable
    {
        /// <inheritdoc/>
        public DynamicCache(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates an empty cache. A generation it is passed to fills it.
        /// </summary>
        public DynamicCache() : base(Transformers.Module.New("DynamicCache")) { }

        /// <summary>The number of tokens in the cache.</summary>
        public int SequenceLength => JSRef!.Call<int>("get_seq_length");

        /// <summary>
        /// Frees the memory of the cache, including GPU memory, then releases this reference.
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
    }

    /// <summary>
    /// An ONNX Runtime session: one ONNX file, loaded and ready to run.<br/>
    /// https://onnxruntime.ai/docs/api/js/interfaces/InferenceSession-1.html
    /// </summary>
    public class InferenceSession : SpawnJSObject
    {
        /// <inheritdoc/>
        public InferenceSession(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The names of the inputs.</summary>
        public string[] InputNames => JSRef!.Get<string[]>("inputNames");

        /// <summary>The names of the outputs.</summary>
        public string[] OutputNames => JSRef!.Get<string[]>("outputNames");

        /// <summary>
        /// Runs the session directly. <see cref="PreTrainedModel.Call(SpawnJSObject)"/> is easier: it checks the inputs and converts their types.
        /// </summary>
        /// <param name="feeds">The tensor for each input name.</param>
        /// <returns>The tensor for each output name. Dispose them after use.</returns>
        public Task<Dictionary<string, OnnxTensor>> Run(Dictionary<string, OnnxTensor> feeds) => JSRef!.CallAsync<Dictionary<string, OnnxTensor>, Dictionary<string, OnnxTensor>>("run", feeds);
    }

    /// <summary>
    /// The configuration of a model, <c>config.json</c>.
    /// </summary>
    public class PretrainedConfig : SpawnJSObject
    {
        /// <inheritdoc/>
        public PretrainedConfig(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The kind of model, such as <c>"bert"</c>.</summary>
        public string? ModelType { get => JSRef!.Get<string?>("model_type"); set => JSRef!.Set("model_type", value); }

        /// <summary>True for models with an encoder and a decoder.</summary>
        public bool IsEncoderDecoder => JSRef!.Get<bool?>("is_encoder_decoder") ?? false;

        /// <summary>The most tokens the model takes.</summary>
        public int? MaxPositionEmbeddings => JSRef!.Get<int?>("max_position_embeddings");

        /// <summary>The label of each class, for classification models.</summary>
        public Dictionary<string, string>? Id2Label { get => JSRef!.Get<Dictionary<string, string>?>("id2label"); set => JSRef!.Set("id2label", value); }

        /// <summary>The class of each label, for classification models.</summary>
        public Dictionary<string, int>? Label2Id { get => JSRef!.Get<Dictionary<string, int>?>("label2id"); set => JSRef!.Set("label2id", value); }

        /// <summary>
        /// Reads any property of the configuration, by its name in <c>config.json</c>.
        /// </summary>
        public T Get<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string name) => JSRef!.Get<T>(name);

        /// <summary>
        /// Changes any property of the configuration, by its name in <c>config.json</c>. Pass the configuration in <see cref="PretrainedOptions.Config"/> to load a model with it.
        /// </summary>
        public void Set<T>(string name, T value) => JSRef!.Set(name, value);

        /// <summary>
        /// The whole configuration as JSON.
        /// </summary>
        public JsonElement ToJson() => JSRef!.As<JsonElement>();
    }
}
