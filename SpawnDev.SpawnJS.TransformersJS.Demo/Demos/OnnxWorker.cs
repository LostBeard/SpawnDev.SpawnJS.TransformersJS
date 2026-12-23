using Microsoft.AspNetCore.Components;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.Demos
{
    /// <summary>
    /// Decides whether ONNX Runtime runs in a worker. It starts once, with the first model, and cannot change until the browser loads the
    /// page again. Moving between the pages of this app does not do that, so a page that needs the other way asks for a reload.
    /// </summary>
    public static class OnnxWorker
    {
        static bool? _started;

        /// <summary>Call it when a page opens. Reloads the page if ONNX Runtime already runs the other way.</summary>
        public static void Require(NavigationManager navigation, bool worker)
        {
            if (_started is { } started && started != worker) navigation.NavigateTo(navigation.Uri, forceLoad: true);
        }

        /// <summary>Call it before a page loads its first model.</summary>
        public static void Start(Transformers transformers, bool worker)
        {
            _started = worker;
            using var env = transformers.Env;
            using var onnx = env.Onnx;
            using var wasm = onnx.Wasm;
            wasm.Proxy = worker;
        }

        /// <summary>Call it when a page loads models with the default setting, without a worker.</summary>
        public static void StartDefault() => _started = false;
    }
}
