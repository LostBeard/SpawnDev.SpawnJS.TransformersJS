using System.Numerics;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Changes the scores of the tokens before one is chosen. Pass it in <see cref="GenerationOptions.LogitsProcessor"/>.<br/>
    /// Transformers.js has processors for the common cases, which <see cref="GenerationOptions"/> sets up: <see cref="GenerationOptions.RepetitionPenalty"/>,
    /// <see cref="GenerationOptions.BadWordsIds"/>, <see cref="GenerationOptions.Temperature"/> and others. This class is for your own.<br/>
    /// https://huggingface.co/docs/transformers.js/api/generation/logits_process
    /// </summary>
    public class LogitsProcessor : SpawnJSObject
    {
        /// <inheritdoc/>
        public LogitsProcessor(SpawnJSObjectReference _ref) : base(_ref) { }

        FuncCallback<BigInteger[][], Tensor, Tensor>? _callback;
        // The scores returned by the last call. Javascript needs the reference until the callback has returned, so it is released on the next one.
        Tensor? _returned;

        /// <summary>
        /// Creates a processor from a .NET function. It is called before every token, so it should be quick.
        /// </summary>
        /// <param name="process">
        /// Receives the token ids so far for each sequence, and the scores as a <c>float32</c> tensor of [sequences, vocabulary size].
        /// Change the scores in place: <c>using var data = logits.GetData&lt;Float32Array&gt;(); data[tokenId] = float.NegativeInfinity;</c>
        /// Do not dispose the tensor.
        /// </param>
        public LogitsProcessor(Action<long[][], Tensor> process) : base(Transformers.Module.New("LogitsProcessor"))
        {
            // The object is a function that forwards to its own _call method, which subclasses override
            _callback = Callback.Create<BigInteger[][], Tensor, Tensor>((sequences, logits) =>
            {
                _returned?.Dispose();
                _returned = logits;
                try
                {
                    process(System.Array.ConvertAll(sequences, ids => System.Array.ConvertAll(ids, id => (long)id)), logits);
                }
                catch (Exception ex)
                {
                    // An exception that leaves a callback ends the WebAssembly runtime
                    JS.LogError("SpawnDev.SpawnJS.TransformersJS: a logits processor function threw an exception.", ex.ToString());
                }
                return logits;
            });
            JSRef!.Set("_call", _callback);
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _callback?.Dispose();
            _callback = null;
            _returned?.Dispose();
            _returned = null;
        }
    }
}
