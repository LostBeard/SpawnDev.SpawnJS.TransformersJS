using System.Numerics;

namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Decides when a generation stops. Pass it in <see cref="GenerationOptions.StoppingCriteria"/>.<br/>
    /// https://huggingface.co/docs/transformers.js/api/generation/stopping_criteria
    /// </summary>
    public class StoppingCriteria : SpawnJSObject
    {
        /// <inheritdoc/>
        public StoppingCriteria(SpawnJSObjectReference _ref) : base(_ref) { }

        FuncCallback<BigInteger[][], bool[]>? _callback;

        /// <summary>
        /// Creates a stopping criteria from a .NET function. It is called after every token, so it should be quick.
        /// </summary>
        /// <param name="isDone">Receives the token ids of one sequence, including the prompt, and returns true to stop it.</param>
        public StoppingCriteria(Func<long[], bool> isDone) : base(Transformers.Module.New("StoppingCriteria"))
        {
            // The object is a function that forwards to its own _call method, which subclasses override
            _callback = Callback.Create<BigInteger[][], bool[]>(sequences => sequences.Select(ids => IsDone(isDone, ids)).ToArray());
            JSRef!.Set("_call", _callback);
        }

        static bool IsDone(Func<long[], bool> isDone, BigInteger[] ids)
        {
            try
            {
                return isDone(System.Array.ConvertAll(ids, id => (long)id));
            }
            catch (Exception ex)
            {
                // An exception that leaves a callback ends the WebAssembly runtime. Stop the generation and say why.
                JS.LogError("SpawnDev.SpawnJS.TransformersJS: a stopping criteria function threw an exception. The generation was stopped.", ex.ToString());
                return true;
            }
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _callback?.Dispose();
            _callback = null;
        }
    }

    /// <summary>
    /// Stops a generation from outside, such as from a stop button. <see cref="TextGenerationPipeline.Stream(string, TextGenerationOptions?, CancellationToken)"/> does this with a <see cref="CancellationToken"/>.
    /// </summary>
    public class InterruptableStoppingCriteria : StoppingCriteria
    {
        /// <inheritdoc/>
        public InterruptableStoppingCriteria(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates the stopping criteria.
        /// </summary>
        public InterruptableStoppingCriteria() : base(Transformers.Module.New("InterruptableStoppingCriteria")) { }

        /// <summary>True after <see cref="Interrupt"/> was called.</summary>
        public bool Interrupted => JSRef!.Get<bool>("interrupted");

        /// <summary>Stops the generation after the current token.</summary>
        public void Interrupt() => JSRef!.CallVoid("interrupt");

        /// <summary>Makes the criteria usable for another generation.</summary>
        public void Reset() => JSRef!.CallVoid("reset");
    }

    /// <summary>
    /// Stops when a sequence reaches a length.
    /// </summary>
    public class MaxLengthCriteria : StoppingCriteria
    {
        /// <inheritdoc/>
        public MaxLengthCriteria(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates the stopping criteria.
        /// </summary>
        /// <param name="maxLength">The most tokens a sequence can have, including the prompt.</param>
        public MaxLengthCriteria(int maxLength) : base(Transformers.Module.New("MaxLengthCriteria", maxLength)) { }
    }

    /// <summary>
    /// Stops when one of the given tokens is generated.
    /// </summary>
    public class EosTokenCriteria : StoppingCriteria
    {
        /// <inheritdoc/>
        public EosTokenCriteria(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates the stopping criteria.
        /// </summary>
        /// <param name="tokenIds">The ids of the tokens that end the generation.</param>
        public EosTokenCriteria(params int[] tokenIds) : base(Transformers.Module.New("EosTokenCriteria", tokenIds)) { }
    }

    /// <summary>
    /// Several stopping criteria. The generation stops when one of them says so.
    /// </summary>
    public class StoppingCriteriaList : SpawnJSObject
    {
        /// <inheritdoc/>
        public StoppingCriteriaList(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates an empty list.
        /// </summary>
        public StoppingCriteriaList() : base(Transformers.Module.New("StoppingCriteriaList")) { }

        /// <summary>Adds a stopping criteria.</summary>
        public void Push(StoppingCriteria item) => JSRef!.CallVoid("push", item);

        /// <summary>Adds the stopping criteria of another list.</summary>
        public void Extend(StoppingCriteriaList items) => JSRef!.CallVoid("extend", items);

        /// <summary>Adds several stopping criteria.</summary>
        public void Extend(StoppingCriteria[] items) => JSRef!.CallVoid("extend", items);
    }
}
