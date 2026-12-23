using Microsoft.AspNetCore.Components;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.Demos
{
    /// <summary>
    /// The base of the demo pages. It loads the pipeline, model or tokenizer on the first run, keeps it for the next ones, and frees it
    /// with the page.
    /// </summary>
    public abstract class DemoPage<T> : ComponentBase, IAsyncDisposable where T : SpawnJSObject
    {
        T? _loaded;
        bool _disposed;

        [Inject]
        protected SpawnJSRuntime JS { get; set; } = default!;

        [Inject]
        NavigationManager Navigation { get; set; } = default!;

        protected DemoRun Run { get; } = new();

        /// <summary>
        /// Runs models in a worker, so that the page keeps responding. False for chat: Transformers.js can only leave the cache of a
        /// language model on the GPU without the worker, and copying it for each token makes an answer about four times slower.
        /// </summary>
        protected virtual bool UseWorker => true;

        /// <summary>Loads what the demo runs.</summary>
        protected abstract Task<T> Load(Transformers transformers);

        protected override void OnInitialized()
        {
            OnnxWorker.Require(Navigation, UseWorker);
            Run.Changed += StateHasChanged;
        }

        /// <summary>Runs <paramref name="action"/>. The first time, it loads the model before.</summary>
        protected Task Execute(Func<T, Task> action) => Run.Start(LoadOnce, () => action(_loaded!));

        /// <summary>Frees what is loaded, so that the next run loads again.</summary>
        protected async Task Unload()
        {
            var loaded = _loaded;
            _loaded = null;
            if (loaded is IAsyncDisposable model) await model.DisposeAsync();
            else loaded?.Dispose();
        }

        async Task LoadOnce()
        {
            if (_loaded != null) return;
            using var transformers = await Transformers.Init();
            OnnxWorker.Start(transformers, UseWorker);
            _loaded = await Load(transformers);
            // the page was left while the model was loading
            if (_disposed) await Unload();
            ObjectDisposedException.ThrowIf(_disposed, this);
        }

        public virtual async ValueTask DisposeAsync()
        {
            _disposed = true;
            Run.Changed -= StateHasChanged;
            await Unload();
            GC.SuppressFinalize(this);
        }
    }
}
