namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Options for generating text, used by the text pipelines and <see cref="PreTrainedModel.Generate(SpawnJSObject, GenerationOptions?)"/>.<br/>
    /// https://huggingface.co/docs/transformers.js/api/generation/configuration_utils
    /// </summary>
    /// <remarks>An option left null is not sent, so the model's own generation configuration applies, then the Transformers.js default.</remarks>
    [SpawnJSPoco]
    public class GenerationOptions
    {
        // length

        /// <summary>The most tokens the result can have, including the input. <see cref="MaxNewTokens"/> is usually easier. Default: 20.</summary>
        [JsonPropertyName("max_length"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? MaxLength { get; set; }

        /// <summary>The most tokens to generate, not counting the input. Wins over <see cref="MaxLength"/>.</summary>
        [JsonPropertyName("max_new_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? MaxNewTokens { get; set; }

        /// <summary>The fewest tokens the result can have, including the input. Default: 0.</summary>
        [JsonPropertyName("min_length"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? MinLength { get; set; }

        /// <summary>The fewest tokens to generate, not counting the input.</summary>
        [JsonPropertyName("min_new_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? MinNewTokens { get; set; }

        // sampling

        /// <summary>True to choose tokens at random by probability, for varied text. Default: false, always the most likely token.</summary>
        [JsonPropertyName("do_sample"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? DoSample { get; set; }

        /// <summary>With <see cref="DoSample"/>: how random the choice is. Below 1 is more focused, above 1 is more varied. Default: 1.</summary>
        [JsonPropertyName("temperature"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Temperature { get; set; }

        /// <summary>With <see cref="DoSample"/>: choose from this many of the most likely tokens. Default: 50.</summary>
        [JsonPropertyName("top_k"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TopK { get; set; }

        /// <summary>With <see cref="DoSample"/>: choose from the most likely tokens whose probabilities add up to this. Default: 1, all.</summary>
        [JsonPropertyName("top_p"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? TopP { get; set; }

        /// <summary>The number of results to generate for each input. Default: 1.</summary>
        [JsonPropertyName("num_return_sequences"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? NumReturnSequences { get; set; }

        /// <summary>The number of beams for beam search. Default: 1, no beam search.</summary>
        [JsonPropertyName("num_beams"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? NumBeams { get; set; }

        // repetition and restrictions

        /// <summary>Above 1 makes tokens that were already used less likely. Default: 1, no penalty.</summary>
        [JsonPropertyName("repetition_penalty"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? RepetitionPenalty { get; set; }

        /// <summary>Groups of this many tokens can appear only once. Default: 0, no limit.</summary>
        [JsonPropertyName("no_repeat_ngram_size"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? NoRepeatNgramSize { get; set; }

        /// <summary>Token sequences that must not be generated.</summary>
        [JsonPropertyName("bad_words_ids"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int[][]? BadWordsIds { get; set; }

        /// <summary>Tokens that must not be generated.</summary>
        [JsonPropertyName("suppress_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int[]? SuppressTokens { get; set; }

        /// <summary>Tokens that must not be generated first.</summary>
        [JsonPropertyName("begin_suppress_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int[]? BeginSuppressTokens { get; set; }

        /// <summary>The token to generate first. Used by multilingual models to set the language.</summary>
        [JsonPropertyName("forced_bos_token_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? ForcedBosTokenId { get; set; }

        /// <summary>The token to generate last when <see cref="MaxLength"/> is reached.</summary>
        [JsonPropertyName("forced_eos_token_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? ForcedEosTokenId { get; set; }

        /// <summary>Above 1 follows the prompt more closely (classifier free guidance). It runs the model twice for each token.</summary>
        [JsonPropertyName("guidance_scale"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? GuidanceScale { get; set; }

        // special tokens

        /// <summary>The id of the padding token.</summary>
        [JsonPropertyName("pad_token_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? PadTokenId { get; set; }

        /// <summary>The id of the token that starts a sequence.</summary>
        [JsonPropertyName("bos_token_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? BosTokenId { get; set; }

        /// <summary>The ids of the tokens that end the generation.</summary>
        [JsonPropertyName("eos_token_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<int, int[]>? EosTokenId { get; set; }

        /// <summary>The id of the first token of the decoder, for encoder-decoder models.</summary>
        [JsonPropertyName("decoder_start_token_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<int, int[]>? DecoderStartTokenId { get; set; }

        /// <summary>The first tokens of the decoder, for encoder-decoder models.</summary>
        [JsonPropertyName("decoder_input_ids"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Tensor? DecoderInputIds { get; set; }

        // output

        /// <summary>True to include the attentions. For models exported with them, with <see cref="PreTrainedModel.GenerateOutput(SpawnJSObject, GenerationOptions?)"/>.</summary>
        [JsonPropertyName("output_attentions"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? OutputAttentions { get; set; }

        /// <summary>True to include the scores of the tokens, with <see cref="PreTrainedModel.GenerateOutput(SpawnJSObject, GenerationOptions?)"/>.</summary>
        [JsonPropertyName("output_scores"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? OutputScores { get; set; }

        /// <summary>Set by <see cref="PreTrainedModel.GenerateOutput(SpawnJSObject, GenerationOptions?)"/>. The other methods expect it to be null.</summary>
        [JsonPropertyName("return_dict_in_generate"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? ReturnDictInGenerate { get; set; }

        // hooks

        /// <summary>
        /// Receives the tokens while they are generated, such as a <see cref="TextStreamer"/>. <see cref="TextGenerationPipeline.Stream(string, TextGenerationOptions?, CancellationToken)"/> is easier for chat.
        /// </summary>
        [JsonPropertyName("streamer"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public BaseStreamer? Streamer { get; set; }

        /// <summary>
        /// Decides when to stop, in addition to the length and end tokens. Use an <see cref="InterruptableStoppingCriteria"/> for a stop button.
        /// </summary>
        [JsonPropertyName("stopping_criteria"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<StoppingCriteria, StoppingCriteriaList, StoppingCriteria[]>? StoppingCriteria { get; set; }

        /// <summary>
        /// Changes the scores of the tokens before one is chosen.
        /// </summary>
        [JsonPropertyName("logits_processor"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public LogitsProcessor[]? LogitsProcessor { get; set; }

        /// <summary>
        /// The cache of an earlier generation, to continue a chat without processing it again. The caller then owns the cache and disposes it.
        /// </summary>
        [JsonPropertyName("past_key_values"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DynamicCache? PastKeyValues { get; set; }
    }

    /// <summary>
    /// Options for <see cref="TextGenerationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class TextGenerationOptions : GenerationOptions
    {
        /// <summary>False to return only the new text for text input. Chats always return the whole chat. Default: true.</summary>
        [JsonPropertyName("return_full_text"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? ReturnFullText { get; set; }

        /// <summary>Whether to add the start and end tokens of the model to text input. Default: the tokenizer decides.</summary>
        [JsonPropertyName("add_special_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? AddSpecialTokens { get; set; }

        /// <summary>The tools the model can call, for chat templates that support them.</summary>
        [JsonPropertyName("tools"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ChatTool[]? Tools { get; set; }

        /// <summary>Documents the model can use, for chat templates that support them. Usually with the keys <c>title</c> and <c>text</c>.</summary>
        [JsonPropertyName("documents"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string>[]? Documents { get; set; }

        /// <summary>A chat template to use in place of the model's, or the name of one of its templates.</summary>
        [JsonPropertyName("chat_template"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ChatTemplate { get; set; }

        /// <summary>
        /// Variables for the chat template, such as <c>new() { ["enable_thinking"] = false }</c>.
        /// </summary>
        [JsonPropertyName("tokenizer_encode_kwargs"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, Union<string, bool, double>>? TokenizerEncodeKwargs { get; set; }

        internal TextGenerationOptions Clone() => (TextGenerationOptions)MemberwiseClone();
    }

    /// <summary>
    /// Options for <see cref="TranslationPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class TranslationOptions : GenerationOptions
    {
        /// <summary>The language of the text, for models that know several. The code depends on the model: <c>"en"</c>, <c>"eng_Latn"</c>, <c>"en_XX"</c>.</summary>
        [JsonPropertyName("src_lang"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? SrcLang { get; set; }

        /// <summary>The language to translate to, for models that know several. The code depends on the model: <c>"fr"</c>, <c>"fra_Latn"</c>, <c>"fr_XX"</c>.</summary>
        [JsonPropertyName("tgt_lang"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? TgtLang { get; set; }
    }

    /// <summary>
    /// Options for <see cref="AutomaticSpeechRecognitionPipeline"/>.
    /// </summary>
    [SpawnJSPoco]
    public class AutomaticSpeechRecognitionOptions : GenerationOptions
    {
        /// <summary>True for timestamps of phrases, <c>"word"</c> for timestamps of words. The result then has <see cref="AutomaticSpeechRecognitionOutput.Chunks"/>. Word timestamps need a model exported for them. Default: false.</summary>
        [JsonPropertyName("return_timestamps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Union<bool, string>? ReturnTimestamps { get; set; }

        /// <summary>The seconds of audio to process at a time. Set it to 30 to transcribe more than 30 seconds with a Whisper model. Default: 0, all at once.</summary>
        [JsonPropertyName("chunk_length_s"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? ChunkLengthS { get; set; }

        /// <summary>The seconds by which chunks overlap on each side. Default: a sixth of <see cref="ChunkLengthS"/>.</summary>
        [JsonPropertyName("stride_length_s"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? StrideLengthS { get; set; }

        /// <summary>Whether to force full sequences. Default: false.</summary>
        [JsonPropertyName("force_full_sequences"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? ForceFullSequences { get; set; }

        /// <summary>The language that is spoken, such as <c>"english"</c> or <c>"en"</c>. Default: detected, or English, depending on the model.</summary>
        [JsonPropertyName("language"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Language { get; set; }

        /// <summary><c>"transcribe"</c> to write in the language that is spoken, <c>"translate"</c> to write in English. For multilingual models.</summary>
        [JsonPropertyName("task"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Task { get; set; }
    }
}
