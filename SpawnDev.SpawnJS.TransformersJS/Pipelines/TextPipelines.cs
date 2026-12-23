namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Assigns labels to text, such as sentiment. Task <c>"text-classification"</c>.
    /// </summary>
    public class TextClassificationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public TextClassificationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Classifies a text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="options">How many labels to return.</param>
        /// <returns>The labels, most likely first. One label unless <see cref="ClassificationOptions.TopK"/> says otherwise.</returns>
        public Task<ClassificationOutput[]> Call(string text, ClassificationOptions? options = null) => Run<string, ClassificationOptions, ClassificationOutput[]>(text, options ?? new());

        /// <summary>
        /// Classifies several texts at once.
        /// </summary>
        /// <param name="texts">The texts.</param>
        /// <param name="options">How many labels to return for each text.</param>
        /// <returns>For each text its labels, most likely first. (Javascript returns a flat array when one label is requested.)</returns>
        public async Task<ClassificationOutput[][]> Call(IEnumerable<string> texts, ClassificationOptions? options = null)
        {
            var input = texts.ToArray();
            options ??= new();
            if ((options.TopK ?? 1) != 1) return await Run<string[], ClassificationOptions, ClassificationOutput[][]>(input, options);
            var flat = await Run<string[], ClassificationOptions, ClassificationOutput[]>(input, options);
            return flat.Select(x => new[] { x }).ToArray();
        }
    }

    /// <summary>
    /// Labels each token of a text, such as the names of people and places. Task <c>"token-classification"</c>.
    /// </summary>
    public class TokenClassificationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public TokenClassificationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Labels the tokens of a text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="options">Which labels to leave out, and whether to join tokens into groups.</param>
        public Task<TokenClassificationOutput[]> Call(string text, TokenClassificationOptions? options = null) => Run<string, TokenClassificationOptions, TokenClassificationOutput[]>(text, options ?? new());

        /// <summary>
        /// Labels the tokens of several texts at once.
        /// </summary>
        /// <inheritdoc cref="Call(string, TokenClassificationOptions?)"/>
        public Task<TokenClassificationOutput[][]> Call(IEnumerable<string> texts, TokenClassificationOptions? options = null) => Run<string[], TokenClassificationOptions, TokenClassificationOutput[][]>(texts.ToArray(), options ?? new());
    }

    /// <summary>
    /// Finds the answer to a question in a text. Task <c>"question-answering"</c>.
    /// </summary>
    public class QuestionAnsweringPipeline : Pipeline
    {
        /// <inheritdoc/>
        public QuestionAnsweringPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Finds the best answer to a question.
        /// </summary>
        /// <param name="question">The question.</param>
        /// <param name="context">The text that contains the answer.</param>
        public Task<QuestionAnsweringOutput> Call(string question, string context) => Run<string, string, QuestionAnsweringOptions, QuestionAnsweringOutput>(question, context, new());

        /// <summary>
        /// Finds the best answers to a question.
        /// </summary>
        /// <param name="question">The question.</param>
        /// <param name="context">The text that contains the answer.</param>
        /// <param name="topK">The number of answers to return.</param>
        /// <returns>The answers, best first.</returns>
        public async Task<QuestionAnsweringOutput[]> Call(string question, string context, int topK)
        {
            if (topK == 1) return new[] { await Call(question, context) };
            return await Run<string, string, QuestionAnsweringOptions, QuestionAnsweringOutput[]>(question, context, new() { TopK = topK });
        }

        /// <summary>
        /// Finds the best answer to each of several questions.
        /// </summary>
        /// <param name="questions">The questions.</param>
        /// <param name="contexts">The text for each question.</param>
        public Task<QuestionAnsweringOutput[]> Call(IEnumerable<string> questions, IEnumerable<string> contexts) => Run<string[], string[], QuestionAnsweringOptions, QuestionAnsweringOutput[]>(questions.ToArray(), contexts.ToArray(), new());

        /// <summary>
        /// Finds the best answers to each of several questions.
        /// </summary>
        /// <param name="questions">The questions.</param>
        /// <param name="contexts">The text for each question.</param>
        /// <param name="topK">The number of answers to return for each question.</param>
        /// <returns>For each question its answers, best first.</returns>
        public async Task<QuestionAnsweringOutput[][]> Call(IEnumerable<string> questions, IEnumerable<string> contexts, int topK)
        {
            if (topK == 1) return (await Call(questions, contexts)).Select(x => new[] { x }).ToArray();
            return await Run<string[], string[], QuestionAnsweringOptions, QuestionAnsweringOutput[][]>(questions.ToArray(), contexts.ToArray(), new() { TopK = topK });
        }
    }

    /// <summary>
    /// Predicts a masked word. Task <c>"fill-mask"</c>.
    /// </summary>
    public class FillMaskPipeline : Pipeline
    {
        /// <inheritdoc/>
        public FillMaskPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Predicts the masked word of a text.
        /// </summary>
        /// <param name="text">The text with the mask token of the model in it: <c>[MASK]</c> or <c>&lt;mask&gt;</c>. <see cref="PreTrainedTokenizer.MaskToken"/> has it.</param>
        /// <param name="options">How many predictions to return. Default: 5.</param>
        /// <returns>The predictions, most likely first.</returns>
        public Task<FillMaskOutput[]> Call(string text, ClassificationOptions? options = null) => Run<string, ClassificationOptions, FillMaskOutput[]>(text, options ?? new());

        /// <summary>
        /// Predicts the masked word of several texts at once.
        /// </summary>
        /// <inheritdoc cref="Call(string, ClassificationOptions?)"/>
        public Task<FillMaskOutput[][]> Call(IEnumerable<string> texts, ClassificationOptions? options = null) => Run<string[], ClassificationOptions, FillMaskOutput[][]>(texts.ToArray(), options ?? new());
    }

    /// <summary>
    /// Summarizes text. Task <c>"summarization"</c>.
    /// </summary>
    public class SummarizationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public SummarizationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Summarizes a text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="options">How to generate, such as the maximum length.</param>
        public Task<SummarizationOutput[]> Call(string text, GenerationOptions? options = null) => Run<string, GenerationOptions, SummarizationOutput[]>(text, options ?? new());

        /// <summary>
        /// Summarizes several texts at once.
        /// </summary>
        /// <inheritdoc cref="Call(string, GenerationOptions?)"/>
        public Task<SummarizationOutput[]> Call(IEnumerable<string> texts, GenerationOptions? options = null) => Run<string[], GenerationOptions, SummarizationOutput[]>(texts.ToArray(), options ?? new());
    }

    /// <summary>
    /// Translates text. Task <c>"translation"</c>.
    /// </summary>
    public class TranslationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public TranslationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Translates a text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="options">The languages, for models that know several, and how to generate.</param>
        public Task<TranslationOutput[]> Call(string text, TranslationOptions? options = null) => Run<string, TranslationOptions, TranslationOutput[]>(text, options ?? new());

        /// <summary>
        /// Translates several texts at once.
        /// </summary>
        /// <inheritdoc cref="Call(string, TranslationOptions?)"/>
        public Task<TranslationOutput[]> Call(IEnumerable<string> texts, TranslationOptions? options = null) => Run<string[], TranslationOptions, TranslationOutput[]>(texts.ToArray(), options ?? new());
    }

    /// <summary>
    /// Generates text from text with an encoder-decoder model such as T5. Task <c>"text2text-generation"</c>.
    /// </summary>
    public class Text2TextGenerationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public Text2TextGenerationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Generates text.
        /// </summary>
        /// <param name="text">The input, usually an instruction.</param>
        /// <param name="options">How to generate, such as the maximum length.</param>
        public Task<GeneratedTextOutput[]> Call(string text, GenerationOptions? options = null) => Run<string, GenerationOptions, GeneratedTextOutput[]>(text, options ?? new());

        /// <summary>
        /// Generates text for several inputs at once.
        /// </summary>
        /// <inheritdoc cref="Call(string, GenerationOptions?)"/>
        public Task<GeneratedTextOutput[]> Call(IEnumerable<string> texts, GenerationOptions? options = null) => Run<string[], GenerationOptions, GeneratedTextOutput[]>(texts.ToArray(), options ?? new());
    }

    /// <summary>
    /// Classifies text with labels chosen at call time. Task <c>"zero-shot-classification"</c>.
    /// </summary>
    public class ZeroShotClassificationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public ZeroShotClassificationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Classifies a text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="candidateLabels">The labels to choose from.</param>
        /// <param name="options">The sentence that turns a label into a statement, and whether several labels can be true.</param>
        public Task<ZeroShotClassificationOutput> Call(string text, IEnumerable<string> candidateLabels, ZeroShotClassificationOptions? options = null) => Run<string, string[], ZeroShotClassificationOptions, ZeroShotClassificationOutput>(text, candidateLabels.ToArray(), options ?? new());

        /// <summary>
        /// Classifies several texts at once.
        /// </summary>
        /// <inheritdoc cref="Call(string, IEnumerable{string}, ZeroShotClassificationOptions?)"/>
        public Task<ZeroShotClassificationOutput[]> Call(IEnumerable<string> texts, IEnumerable<string> candidateLabels, ZeroShotClassificationOptions? options = null) => Run<string[], string[], ZeroShotClassificationOptions, ZeroShotClassificationOutput[]>(texts.ToArray(), candidateLabels.ToArray(), options ?? new());
    }

    /// <summary>
    /// Turns text into embedding vectors, for semantic search and comparing meaning. Task <c>"feature-extraction"</c>.
    /// </summary>
    public class FeatureExtractionPipeline : Pipeline
    {
        /// <inheritdoc/>
        public FeatureExtractionPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Computes the embedding of a text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="options">How to combine the token vectors into one. For sentence embeddings usually <c>new() { Pooling = Pooling.Mean, Normalize = true }</c>.</param>
        /// <returns>A tensor: [1, vector size] with pooling, [1, tokens, vector size] without.</returns>
        public Task<Tensor> Call(string text, FeatureExtractionOptions? options = null) => Run<string, FeatureExtractionOptions, Tensor>(text, options ?? new());

        /// <summary>
        /// Computes the embeddings of several texts at once.
        /// </summary>
        /// <param name="texts">The texts.</param>
        /// <param name="options">How to combine the token vectors into one.</param>
        /// <returns>A tensor: [texts, vector size] with pooling, [texts, tokens, vector size] without. <see cref="Tensor.ToRows{T}"/> gives one array for each text.</returns>
        public Task<Tensor> Call(IEnumerable<string> texts, FeatureExtractionOptions? options = null) => Run<string[], FeatureExtractionOptions, Tensor>(texts.ToArray(), options ?? new());
    }
}
