namespace SpawnDev.SpawnJS.TransformersJS.Demo.Demos
{
    /// <summary>
    /// Explains a failed download. The browser only says "Failed to fetch", whether an add-on, a firewall or the connection is the reason,
    /// so this tries the addresses the demos need and names the one that does not answer.
    /// </summary>
    public static class Downloads
    {
        // a small file that huggingface.co sends itself. Models and photos come from its download servers, after a redirect
        const string SiteFile = "https://huggingface.co/Xenova/modnet/resolve/main/config.json";

        // Chrome and Edge, the same in the middle of a file, Firefox, Safari
        static readonly string[] messages = ["Failed to fetch", "network error", "NetworkError", "Load failed"];

        /// <summary>What the visitor can do about <paramref name="error"/>, or null if it is not a failed download.</summary>
        public static async Task<string?> Explain(SpawnJSRuntime js, string error)
        {
            if (!messages.Any(x => error.Contains(x, StringComparison.OrdinalIgnoreCase))) return null;
            if (!await Answers(js, SiteFile)) return Blocked("huggingface.co", "try again");
            if (!await Answers(js, SamplePhoto.Cats.Url)) return Blocked("*.hf.co (the download servers of Hugging Face)", "try again");
            // ONNX Runtime does not start a second time
            if (await RuntimeFile() is { } file && !await Answers(js, file)) return Blocked($"{new Uri(file).Host} (it has ONNX Runtime, which runs the models)", "reload the page");
            return "A download failed, but its server answers. Try again. If it fails again, an add-on of the browser may block a single file: the console (F12) names it.";
        }

        static string Blocked(string address, string then) => $"The browser could not reach {address}. An ad blocker, a privacy add-on or a firewall may block it. Allow it for this page and {then}.";

        static async Task<string?> RuntimeFile()
        {
            using var transformers = await Transformers.Init();
            using var env = transformers.Env;
            using var onnx = env.Onnx;
            using var wasm = onnx.Wasm;
            return wasm.WasmPaths?.As<OnnxWasmFilePaths>()?.Wasm;
        }

        static async Task<bool> Answers(SpawnJSRuntime js, string url)
        {
            try
            {
                using var response = await js.Fetch(url, new FetchOptions { Method = "HEAD", Cache = "no-store" });
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
