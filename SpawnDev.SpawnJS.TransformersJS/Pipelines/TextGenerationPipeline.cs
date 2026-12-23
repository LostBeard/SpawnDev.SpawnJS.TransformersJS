using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Continues text or a chat with a large language model. Task <c>"text-generation"</c>.
    /// <code>
    /// await foreach (var text in generator.Stream([ChatMessage.User("Tell me a joke.")], new() { MaxNewTokens = 200 }))
    /// {
    ///     reply += text;
    ///     StateHasChanged();
    /// }
    /// </code>
    /// </summary>
    public class TextGenerationPipeline : Pipeline
    {
        /// <inheritdoc/>
        public TextGenerationPipeline(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Continues a text.
        /// </summary>
        /// <param name="text">The text to continue.</param>
        /// <param name="options">How to generate. <see cref="GenerationOptions.MaxNewTokens"/> defaults to 256.</param>
        /// <returns>The results: one, or <see cref="GenerationOptions.NumReturnSequences"/>. They start with <paramref name="text"/> unless <see cref="TextGenerationOptions.ReturnFullText"/> is false.</returns>
        public Task<GeneratedTextOutput[]> Call(string text, TextGenerationOptions? options = null) => Run<string, TextGenerationOptions, GeneratedTextOutput[]>(text, options ?? new());

        /// <summary>
        /// Continues several texts at once.
        /// </summary>
        /// <param name="texts">The texts to continue.</param>
        /// <param name="options">How to generate.</param>
        /// <returns>The results for each text.</returns>
        public Task<GeneratedTextOutput[][]> Call(IEnumerable<string> texts, TextGenerationOptions? options = null) => RunBatch<string, GeneratedTextOutput>(texts.ToArray(), options);

        /// <summary>
        /// Writes the next message of a chat, with the chat template of the model.
        /// </summary>
        /// <param name="messages">The chat so far.</param>
        /// <param name="options">How to generate. <see cref="GenerationOptions.MaxNewTokens"/> defaults to 256.</param>
        /// <returns>The results: one, or <see cref="GenerationOptions.NumReturnSequences"/>. <see cref="GeneratedChatOutput.Reply"/> is the new message.</returns>
        public Task<GeneratedChatOutput[]> Call(IEnumerable<ChatMessage> messages, TextGenerationOptions? options = null) => Run<ChatMessage[], TextGenerationOptions, GeneratedChatOutput[]>(messages.ToArray(), options ?? new());

        /// <summary>
        /// Writes the next message of several chats at once.
        /// </summary>
        /// <param name="chats">The chats.</param>
        /// <param name="options">How to generate.</param>
        /// <returns>The results for each chat.</returns>
        public Task<GeneratedChatOutput[][]> Call(IEnumerable<ChatMessage[]> chats, TextGenerationOptions? options = null) => RunBatch<ChatMessage[], GeneratedChatOutput>(chats.ToArray(), options);

        // Javascript returns the results of a batch of one without the outer array only when the input was not an array, so a batch always comes back nested.
        Task<TOutput[][]> RunBatch<TInput, TOutput>(TInput[] inputs, TextGenerationOptions? options) => Run<TInput[], TextGenerationOptions, TOutput[][]>(inputs, options ?? new());

        /// <summary>
        /// Continues a text and returns the new text while it is written.
        /// </summary>
        /// <param name="text">The text to continue.</param>
        /// <param name="options">How to generate. <see cref="GenerationOptions.Streamer"/> must be null: this method uses its own.</param>
        /// <param name="cancellationToken">Stops the generation after the current token.</param>
        /// <returns>The new text in pieces of about one word.</returns>
        public IAsyncEnumerable<string> Stream(string text, TextGenerationOptions? options = null, CancellationToken cancellationToken = default) => StreamInput(text, options, cancellationToken);

        /// <summary>
        /// Writes the next message of a chat and returns its text while it is written.
        /// </summary>
        /// <param name="messages">The chat so far.</param>
        /// <param name="options">How to generate. <see cref="GenerationOptions.Streamer"/> must be null: this method uses its own.</param>
        /// <param name="cancellationToken">Stops the generation after the current token.</param>
        /// <returns>The reply in pieces of about one word.</returns>
        public IAsyncEnumerable<string> Stream(IEnumerable<ChatMessage> messages, TextGenerationOptions? options = null, CancellationToken cancellationToken = default) => StreamInput(messages.ToArray(), options, cancellationToken);

        async IAsyncEnumerable<string> StreamInput<TInput>(TInput input, TextGenerationOptions? options, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            if (options?.Streamer != null) throw new ArgumentException($"{nameof(Stream)} uses its own streamer. Leave {nameof(GenerationOptions.Streamer)} null, or use {nameof(Call)}.", nameof(options));
            cancellationToken.ThrowIfCancellationRequested();

            // Synchronous continuations: the reader runs inside the token callback, so text reaches the page as each token is
            // produced even when the backend does not return to the event loop between tokens.
            var channel = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true, SingleWriter = true, AllowSynchronousContinuations = true });
            using var tokenizer = Tokenizer ?? throw new InvalidOperationException("This pipeline has no tokenizer.");
            using var streamer = new TextStreamer(tokenizer, new TextStreamerOptions { SkipPrompt = true, OnText = text => channel.Writer.TryWrite(text) });
            using var interrupt = new InterruptableStoppingCriteria();
            using var stoppingCriteria = new StoppingCriteriaList();
            stoppingCriteria.Push(interrupt);
            options?.StoppingCriteria?.Match(stoppingCriteria.Push, stoppingCriteria.Extend, stoppingCriteria.Extend);

            var streamOptions = (options ?? new()).Clone();
            streamOptions.Streamer = streamer;
            streamOptions.StoppingCriteria = stoppingCriteria;

            // The result repeats what was streamed, so it is not converted to .NET
            var generation = Complete(Run<TInput, TextGenerationOptions, SpawnJSObjectReference>(input, streamOptions), channel.Writer);
            var finished = false;
            try
            {
                using var registration = cancellationToken.Register(interrupt.Interrupt);
                await foreach (var text in channel.Reader.ReadAllAsync(CancellationToken.None))
                {
                    if (cancellationToken.IsCancellationRequested) break;
                    yield return text;
                }
                finished = !cancellationToken.IsCancellationRequested;
            }
            finally
            {
                // Also reached when the caller leaves its loop early. The streamer and criteria are in use until the generation ends.
                if (!finished) interrupt.Interrupt();
                await generation.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
            cancellationToken.ThrowIfCancellationRequested();
            await generation;
        }

        static async Task Complete(Task<SpawnJSObjectReference> generation, ChannelWriter<string> writer)
        {
            try
            {
                (await generation)?.Dispose();
            }
            finally
            {
                writer.TryComplete();
            }
        }
    }
}
