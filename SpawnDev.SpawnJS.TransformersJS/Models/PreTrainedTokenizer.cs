using System.Text.Json;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Turns text into the token ids a model reads, and token ids back into text. Load one with <see cref="AutoTokenizer.FromPretrained(string, PretrainedOptions?)"/>.<br/>
    /// https://huggingface.co/docs/transformers.js/api/tokenizers
    /// </summary>
    public class PreTrainedTokenizer : SpawnJSObject
    {
        /// <inheritdoc/>
        public PreTrainedTokenizer(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Tokenizes a text into the input of a model.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="options">Padding, truncation, and the second text for models that take pairs.</param>
        /// <returns>The tensors to pass to the model: token ids and attention mask, each [1, tokens].</returns>
        public BatchEncoding Call(string text, TokenizerOptions? options = null) => JSRef!.Call<string, TokenizerOptions, BatchEncoding>("_call", text, options ?? new());

        /// <summary>
        /// Tokenizes several texts into the input of a model. Texts of different lengths need <c>new() { Padding = true, Truncation = true }</c>.
        /// </summary>
        /// <param name="texts">The texts.</param>
        /// <param name="options">Padding, truncation, and the second texts for models that take pairs.</param>
        /// <returns>The tensors to pass to the model: token ids and attention mask, each [texts, tokens].</returns>
        public BatchEncoding Call(IEnumerable<string> texts, TokenizerOptions? options = null) => JSRef!.Call<string[], TokenizerOptions, BatchEncoding>("_call", texts.ToArray(), options ?? new());

        /// <summary>
        /// Splits a text into tokens, as text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="addSpecialTokens">True to add the special tokens of the model, such as <c>[CLS]</c>.</param>
        public string[] Tokenize(string text, bool addSpecialTokens = false) => JSRef!.Call<string, EncodeOptions, string[]>("tokenize", text, new() { AddSpecialTokens = addSpecialTokens });

        /// <summary>
        /// Turns a text into token ids.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="addSpecialTokens">True to add the special tokens of the model, such as <c>[CLS]</c>.</param>
        public int[] Encode(string text, bool addSpecialTokens = true) => JSRef!.Call<string, EncodeOptions, int[]>("encode", text, new() { AddSpecialTokens = addSpecialTokens });

        /// <summary>
        /// Turns token ids into text.
        /// </summary>
        /// <param name="tokenIds">The token ids. Must not be empty.</param>
        /// <param name="skipSpecialTokens">True to leave out special tokens, such as <c>[CLS]</c>.</param>
        public string Decode(IEnumerable<int> tokenIds, bool skipSpecialTokens = false) => JSRef!.Call<int[], DecodeOptions, string>("decode", tokenIds.ToArray(), new() { SkipSpecialTokens = skipSpecialTokens });

        /// <summary>
        /// Turns a tensor of token ids into text.
        /// </summary>
        /// <param name="tokenIds">The token ids of one sequence: [tokens] or [1, tokens].</param>
        /// <param name="skipSpecialTokens">True to leave out special tokens, such as <c>[CLS]</c>.</param>
        public string Decode(Tensor tokenIds, bool skipSpecialTokens = false) => JSRef!.Call<Tensor, DecodeOptions, string>("decode", tokenIds, new() { SkipSpecialTokens = skipSpecialTokens });

        /// <summary>
        /// Turns a tensor of token ids into text, such as the result of <see cref="PreTrainedModel.Generate(SpawnJSObject, GenerationOptions?)"/>.
        /// </summary>
        /// <param name="tokenIds">The token ids: [sequences, tokens].</param>
        /// <param name="skipSpecialTokens">True to leave out special tokens, such as <c>[CLS]</c>.</param>
        /// <returns>The text of each sequence.</returns>
        public string[] BatchDecode(Tensor tokenIds, bool skipSpecialTokens = false) => JSRef!.Call<Tensor, DecodeOptions, string[]>("batch_decode", tokenIds, new() { SkipSpecialTokens = skipSpecialTokens });

        /// <summary>
        /// Turns several sequences of token ids into text.
        /// </summary>
        /// <inheritdoc cref="BatchDecode(Tensor, bool)"/>
        public string[] BatchDecode(IEnumerable<int[]> tokenIds, bool skipSpecialTokens = false) => JSRef!.Call<int[][], DecodeOptions, string[]>("batch_decode", tokenIds.ToArray(), new() { SkipSpecialTokens = skipSpecialTokens });

        /// <summary>
        /// The id of a token, or null if the vocabulary does not have it.
        /// </summary>
        public int? ConvertTokensToIds(string token) => JSRef!.Call<string, int?>("convert_tokens_to_ids", token);

        /// <summary>
        /// The ids of tokens, null where the vocabulary does not have the token.
        /// </summary>
        public int?[] ConvertTokensToIds(IEnumerable<string> tokens) => JSRef!.Call<string[], int?[]>("convert_tokens_to_ids", tokens.ToArray());

        /// <summary>
        /// Writes a chat in the format the model was trained with, and tokenizes it.
        /// </summary>
        /// <param name="messages">The chat.</param>
        /// <param name="options">Set <see cref="ChatTemplateOptions.AddGenerationPrompt"/> to have the model write the next message.</param>
        /// <returns>The tensors to pass to <see cref="PreTrainedModel.Generate(SpawnJSObject, GenerationOptions?)"/>.</returns>
        public BatchEncoding ApplyChatTemplate(IEnumerable<ChatMessage> messages, ChatTemplateOptions? options = null) => JSRef!.Call<ChatMessage[], ChatTemplateOptions, BatchEncoding>("apply_chat_template", messages.ToArray(), (options ?? new()).With(tokenize: true));

        /// <summary>
        /// Writes a chat in the format the model was trained with, as text. Javascript: <c>apply_chat_template</c> with <c>tokenize: false</c>.
        /// </summary>
        /// <param name="messages">The chat.</param>
        /// <param name="options">Set <see cref="ChatTemplateOptions.AddGenerationPrompt"/> to have the model write the next message.</param>
        public string RenderChatTemplate(IEnumerable<ChatMessage> messages, ChatTemplateOptions? options = null) => JSRef!.Call<ChatMessage[], ChatTemplateOptions, string>("apply_chat_template", messages.ToArray(), (options ?? new()).With(tokenize: false));

        /// <summary>True if the model has a chat template.</summary>
        public bool HasChatTemplate => JSRef!.TypeOf("chat_template") == "string" || JSRef.Get<SpawnJSObjectReference?>("chat_template").IsNotNullDisposed();

        /// <summary>The configuration of the tokenizer, <c>tokenizer_config.json</c>.</summary>
        public JsonElement Config => JSRef!.Get<JsonElement>("config");

        /// <summary>The most tokens the model takes. Infinity when the model does not say.</summary>
        public double ModelMaxLength => JSRef!.Get<double>("model_max_length");

        /// <summary>The side that is padded, <c>"left"</c> or <c>"right"</c>. Text generation pads left.</summary>
        public string PaddingSide { get => JSRef!.Get<string>("padding_side"); set => JSRef!.Set("padding_side", value); }

        /// <summary>The token to put where a word should be predicted, such as <c>[MASK]</c>.</summary>
        public string? MaskToken => JSRef!.Get<string?>("mask_token");
        /// <summary>The id of <see cref="MaskToken"/>.</summary>
        public int? MaskTokenId => JSRef!.Get<int?>("mask_token_id");
        /// <summary>The token that fills up shorter texts of a batch.</summary>
        public string? PadToken => JSRef!.Get<string?>("pad_token");
        /// <summary>The id of <see cref="PadToken"/>.</summary>
        public int? PadTokenId => JSRef!.Get<int?>("pad_token_id");
        /// <summary>The token between two texts.</summary>
        public string? SepToken => JSRef!.Get<string?>("sep_token");
        /// <summary>The id of <see cref="SepToken"/>.</summary>
        public int? SepTokenId => JSRef!.Get<int?>("sep_token_id");
        /// <summary>The token for text the vocabulary does not have.</summary>
        public string? UnkToken => JSRef!.Get<string?>("unk_token");
        /// <summary>The id of <see cref="UnkToken"/>.</summary>
        public int? UnkTokenId => JSRef!.Get<int?>("unk_token_id");
        /// <summary>The token that starts a text.</summary>
        public string? BosToken => JSRef!.Get<string?>("bos_token");
        /// <summary>The id of <see cref="BosToken"/>.</summary>
        public int? BosTokenId => JSRef!.Get<int?>("bos_token_id");
        /// <summary>The token that ends a text.</summary>
        public string? EosToken => JSRef!.Get<string?>("eos_token");
        /// <summary>The id of <see cref="EosToken"/>.</summary>
        public int? EosTokenId => JSRef!.Get<int?>("eos_token_id");
        /// <summary>All special tokens.</summary>
        public string[] AllSpecialTokens => JSRef!.Get<string[]>("all_special_tokens");
        /// <summary>The ids of all special tokens.</summary>
        public int[] AllSpecialIds => JSRef!.Get<int[]>("all_special_ids");
    }

    internal static class ReferenceExtensions
    {
        public static bool IsNotNullDisposed(this SpawnJSObjectReference? reference)
        {
            if (reference == null) return false;
            reference.Dispose();
            return true;
        }
    }

    /// <summary>
    /// The input of a model as named tensors: the result of a tokenizer or processor. Pass it to <see cref="PreTrainedModel.Call(SpawnJSObject)"/>
    /// or <see cref="PreTrainedModel.Generate(SpawnJSObject, GenerationOptions?)"/>.
    /// </summary>
    public class ModelInputs : SpawnJSObject
    {
        /// <inheritdoc/>
        public ModelInputs(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates empty inputs, to fill with the indexer.
        /// </summary>
        public ModelInputs() : base(JS.New("Object")) { }

        /// <summary>The names of the inputs.</summary>
        public string[] Keys => JSRef!.Keys().ToArray();

        /// <summary>True if there is an input with this name.</summary>
        public bool ContainsKey(string name) => JSRef!.Has(name);

        /// <summary>
        /// An input by name, such as <c>"input_ids"</c>. Each read returns a new reference to dispose.
        /// </summary>
        public Tensor this[string name]
        {
            get => JSRef!.Get<Tensor>(name) ?? throw new KeyNotFoundException($"There is no '{name}'. There are: {string.Join(", ", Keys)}.");
            set => JSRef!.Set(name, value);
        }

        /// <summary>
        /// Adds the inputs of another object to these, such as the tokens of a prompt to the pixels of an image.
        /// </summary>
        public void Add(ModelInputs other) => JS.CallVoid("Object.assign", this, other);
    }

    /// <summary>
    /// The result of a tokenizer.
    /// </summary>
    public class BatchEncoding : ModelInputs
    {
        /// <inheritdoc/>
        public BatchEncoding(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The token ids: <c>int64</c> [texts, tokens].</summary>
        public Tensor InputIds => this["input_ids"];

        /// <summary>1 for each token, 0 for padding: <c>int64</c> [texts, tokens].</summary>
        public Tensor AttentionMask => this["attention_mask"];

        /// <summary>0 for the tokens of the first text, 1 for the second. Null for models that do not use it.</summary>
        public Tensor? TokenTypeIds => JSRef!.Get<Tensor?>("token_type_ids");
    }

    /// <summary>
    /// Options for <see cref="PreTrainedTokenizer.Call(string, TokenizerOptions?)"/>.
    /// </summary>
    [SpawnJSPoco]
    public class TokenizerOptions
    {
        /// <summary>The second text, or one for each text, for models that take pairs.</summary>
        [JsonPropertyName("text_pair"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<string, string[]>? TextPair { get; set; }

        /// <summary>True to pad to the longest text, <c>"max_length"</c> to pad to <see cref="MaxLength"/>. Default: false.</summary>
        [JsonPropertyName("padding"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<bool, string>? Padding { get; set; }

        /// <summary>True to cut texts to <see cref="MaxLength"/>. Default: false.</summary>
        [JsonPropertyName("truncation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Truncation { get; set; }

        /// <summary>The most tokens for each text. Default: the most the model takes.</summary>
        [JsonPropertyName("max_length"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? MaxLength { get; set; }

        /// <summary>False to leave out the special tokens of the model, such as <c>[CLS]</c>. Default: true.</summary>
        [JsonPropertyName("add_special_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? AddSpecialTokens { get; set; }

        /// <summary>Whether to return <see cref="BatchEncoding.TokenTypeIds"/>. Default: the model decides.</summary>
        [JsonPropertyName("return_token_type_ids"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? ReturnTokenTypeIds { get; set; }
    }

    /// <summary>
    /// Options for <see cref="PreTrainedTokenizer.ApplyChatTemplate(IEnumerable{ChatMessage}, ChatTemplateOptions?)"/>.
    /// </summary>
    /// <remarks>Derive from this class to add variables that a chat template uses, such as <c>enable_thinking</c>.</remarks>
    [SpawnJSPoco]
    public class ChatTemplateOptions
    {
        /// <summary>True to end with the start of an assistant message, so that the model writes the next message. Default: false.</summary>
        [JsonPropertyName("add_generation_prompt"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? AddGenerationPrompt { get; set; }

        /// <summary>A chat template to use in place of the model's, or the name of one of its templates.</summary>
        [JsonPropertyName("chat_template"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ChatTemplate { get; set; }

        /// <summary>The tools the model can call, for chat templates that support them.</summary>
        [JsonPropertyName("tools"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ChatTool[]? Tools { get; set; }

        /// <summary>Documents the model can use, for chat templates that support them. Usually with the keys <c>title</c> and <c>text</c>.</summary>
        [JsonPropertyName("documents"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string>[]? Documents { get; set; }

        /// <summary>Whether to let reasoning models think before they answer, for chat templates that support it.</summary>
        [JsonPropertyName("enable_thinking"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? EnableThinking { get; set; }

        /// <summary>True to cut the chat to <see cref="MaxLength"/>. Default: false.</summary>
        [JsonPropertyName("truncation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Truncation { get; set; }

        /// <summary>The most tokens. Default: the most the model takes.</summary>
        [JsonPropertyName("max_length"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? MaxLength { get; set; }

        /// <summary>Whether the result is tokens or text. Set by the method that is called.</summary>
        [JsonPropertyName("tokenize"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Tokenize { get; set; }

        internal ChatTemplateOptions With(bool tokenize)
        {
            var copy = (ChatTemplateOptions)MemberwiseClone();
            copy.Tokenize = tokenize;
            return copy;
        }
    }

    [SpawnJSPoco]
    internal class EncodeOptions
    {
        [JsonPropertyName("add_special_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? AddSpecialTokens { get; set; }
    }

    [SpawnJSPoco]
    internal class DecodeOptions
    {
        [JsonPropertyName("skip_special_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? SkipSpecialTokens { get; set; }
    }
}
