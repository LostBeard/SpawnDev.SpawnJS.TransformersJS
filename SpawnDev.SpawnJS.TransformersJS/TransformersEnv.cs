namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Global settings of Transformers.js: where models are loaded from, caching, logging, and the ONNX Runtime backends. Get it from <see cref="Transformers.Env"/>.
    /// Change settings before the first model is loaded.<br/>
    /// https://huggingface.co/docs/transformers.js/api/env
    /// </summary>
    public class TransformersEnv : SpawnJSObject
    {
        /// <inheritdoc/>
        public TransformersEnv(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The version of Transformers.js.</summary>
        public string Version => JSRef!.Get<string>("version");

        /// <summary>The settings of ONNX Runtime, which runs the models. Javascript: <c>env.backends.onnx</c>.</summary>
        public OnnxEnv Onnx => JSRef!.Get<OnnxEnv>("backends.onnx");

        /// <summary>How much is written to the browser console. Default: <see cref="TransformersLogLevel.Warning"/>.</summary>
        public TransformersLogLevel LogLevel { get => (TransformersLogLevel)JSRef!.Get<int>("logLevel"); set => JSRef!.Set("logLevel", (int)value); }

        /// <summary>Whether models can be downloaded from <see cref="RemoteHost"/>. Default: true.</summary>
        public bool AllowRemoteModels { get => JSRef!.Get<bool>("allowRemoteModels"); set => JSRef!.Set("allowRemoteModels", value); }

        /// <summary>The server that models are downloaded from. Default: <c>"https://huggingface.co/"</c>.</summary>
        public string RemoteHost { get => JSRef!.Get<string>("remoteHost"); set => JSRef!.Set("remoteHost", value); }

        /// <summary>The path of a model on <see cref="RemoteHost"/>. Default: <c>"{model}/resolve/{revision}/"</c>.</summary>
        public string RemotePathTemplate { get => JSRef!.Get<string>("remotePathTemplate"); set => JSRef!.Set("remotePathTemplate", value); }

        /// <summary>Whether to look for models at <see cref="LocalModelPath"/> first. Default in browsers: false.</summary>
        public bool AllowLocalModels { get => JSRef!.Get<bool>("allowLocalModels"); set => JSRef!.Set("allowLocalModels", value); }

        /// <summary>The URL path of models that are served with the app. Default: <c>"/models/"</c>.</summary>
        public string LocalModelPath { get => JSRef!.Get<string>("localModelPath"); set => JSRef!.Set("localModelPath", value); }

        /// <summary>Whether to keep downloaded files in the browser's Cache storage. Default: true where it is available, which needs HTTPS or localhost.</summary>
        public bool UseBrowserCache { get => JSRef!.Get<bool>("useBrowserCache"); set => JSRef!.Set("useBrowserCache", value); }

        /// <summary>Whether to also cache the ONNX Runtime WebAssembly files. Default: true where Cache storage is available.</summary>
        public bool UseWasmCache { get => JSRef!.Get<bool>("useWasmCache"); set => JSRef!.Set("useWasmCache", value); }

        /// <summary>The name of the cache. Default: <c>"transformers-cache"</c>.</summary>
        public string CacheKey { get => JSRef!.Get<string>("cacheKey"); set => JSRef!.Set("cacheKey", value); }

        /// <summary>Whether to use <see cref="CustomCache"/>. Default: false.</summary>
        public bool UseCustomCache { get => JSRef!.Get<bool>("useCustomCache"); set => JSRef!.Set("useCustomCache", value); }

        /// <summary>A cache to use in place of the default one, such as another <see cref="Cache"/>. Default: null.</summary>
        public Cache? CustomCache { get => JSRef!.Get<Cache?>("customCache"); set => JSRef!.Set("customCache", value); }

        /// <summary>
        /// Whether to share cached model files between websites with the experimental Cross-Origin Storage API. Default: false. It needs a browser extension:
        /// https://github.com/WICG/cross-origin-storage
        /// </summary>
        public bool ExperimentalUseCrossOriginStorage { get => JSRef!.Get<bool>("experimental_useCrossOriginStorage"); set => JSRef!.Set("experimental_useCrossOriginStorage", value); }

        /// <summary>
        /// The function that downloads files. Set it to add request headers, such as an access token for private models. The callback must stay alive while models are loaded.
        /// </summary>
        /// <remarks>A token in a web page can be read by everyone who opens the page. Use one only in apps that are not public.</remarks>
        public void SetFetch(FuncCallback<Union<string, URL>, SpawnJSObjectReference?, Task<Response>> fetch) => JSRef!.Set("fetch", fetch);

        /// <summary>
        /// Whether this browser has WebGPU and a graphics card it can use. Models then run faster with <see cref="Device.WebGPU"/>.
        /// </summary>
        /// <param name="allowSoftware">
        /// True to also accept a WebGPU that the browser calculates on the processor because there is no graphics card. Models give the same
        /// results with it, far slower than with <see cref="Device.Wasm"/>, so it is only good for tests. Default: false.
        /// </param>
        public static async Task<bool> IsWebGPUAvailable(bool allowSoftware = false)
        {
            using var adapter = await RequestAdapter(allowSoftware);
            return adapter != null;
        }

        /// <summary>
        /// Whether WebGPU can use 16 bit floating point numbers here, which <see cref="Dtype.Fp16"/> and <see cref="Dtype.Q4F16"/> need.
        /// </summary>
        /// <param name="allowSoftware">True to also accept a WebGPU without a graphics card, see <see cref="IsWebGPUAvailable"/>. Default: false.</param>
        public static async Task<bool> IsWebGPUFp16Available(bool allowSoftware = false)
        {
            using var adapter = await RequestAdapter(allowSoftware);
            if (adapter == null) return false;
            using var features = adapter.Features;
            return features.Has("shader-f16");
        }

        static async Task<GPUAdapter?> RequestAdapter(bool allowSoftware)
        {
            using var navigator = new Navigator();
            using var gpu = navigator.Gpu;
            if (gpu == null) return null;
            GPUAdapter? adapter;
            try
            {
                adapter = await gpu.RequestAdapter();
            }
            catch
            {
                // some browsers reject instead of returning null when the graphics driver is blocked
                return null;
            }
            if (adapter == null || allowSoftware) return adapter;
            // the property moved from the adapter to its info, older browsers have the first
            var software = adapter.JSRef!.Get<bool?>("info?.isFallbackAdapter") ?? adapter.JSRef.Get<bool?>("isFallbackAdapter") ?? false;
            if (!software) return adapter;
            adapter.Dispose();
            return null;
        }
    }

    /// <summary>
    /// The settings of ONNX Runtime.<br/>
    /// https://onnxruntime.ai/docs/api/js/interfaces/Env.html
    /// </summary>
    public class OnnxEnv : SpawnJSObject
    {
        /// <inheritdoc/>
        public OnnxEnv(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The settings of the WebAssembly backend.</summary>
        public OnnxWasmEnv Wasm => JSRef!.Get<OnnxWasmEnv>("wasm");

        /// <summary>The settings of the WebGPU backend.</summary>
        public OnnxWebGPUEnv WebGPU => JSRef!.Get<OnnxWebGPUEnv>("webgpu");

        /// <summary>The devices that models can run on here, such as <see cref="Device.WebGPU"/> and <see cref="Device.Wasm"/>.</summary>
        public string[] GetSupportedDevices() => JSRef!.Call<string[]>("getSupportedDevices");

        /// <summary>True to have ONNX Runtime check more and write more to the browser console. Default: false.</summary>
        public bool Debug { get => JSRef!.Get<bool?>("debug") ?? false; set => JSRef!.Set("debug", value); }

        /// <summary>The version of each part of ONNX Runtime, such as <c>"web"</c> and <c>"common"</c>.</summary>
        public Dictionary<string, string> Versions => JSRef!.Get<Dictionary<string, string>>("versions");
    }

    /// <summary>
    /// The settings of the WebAssembly backend of ONNX Runtime. Change them before the first model is loaded.<br/>
    /// https://onnxruntime.ai/docs/api/js/interfaces/Env.WebAssemblyFlags.html
    /// </summary>
    public class OnnxWasmEnv : SpawnJSObject
    {
        /// <inheritdoc/>
        public OnnxWasmEnv(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// The number of threads. More than one needs a page that is cross-origin isolated. Default: 0, chosen from the number of processors, or 1 without isolation.
        /// </summary>
        public int NumThreads { get => JSRef!.Get<int?>("numThreads") ?? 0; set => JSRef!.Set("numThreads", value); }

        /// <summary>
        /// True to run ONNX Runtime in a web worker, so that the page stays responsive while a model runs. Default: false. Set it before the first
        /// model is loaded: after that, a change makes every model on the page fail. Tensors on the GPU need it off.
        /// </summary>
        public bool Proxy { get => JSRef!.Get<bool?>("proxy") ?? false; set => JSRef!.Set("proxy", value); }

        /// <summary>
        /// Where the ONNX Runtime WebAssembly files are: the URL of a folder that ends in a slash, or the URL of each file. Default: the jsDelivr CDN.
        /// Set it to serve the files from your own site.
        /// </summary>
        public Union<string, OnnxWasmFilePaths>? WasmPaths
        {
            get
            {
                var type = JSRef!.TypeOf("wasmPaths");
                if (type == "string") return JSRef.Get<string>("wasmPaths");
                if (type == "object" && JSRef.Get<OnnxWasmFilePaths?>("wasmPaths") is { } paths) return paths;
                return null;
            }
            set => JSRef!.Set("wasmPaths", value);
        }

        /// <summary>The milliseconds that loading the WebAssembly files can take. Default: 0, no limit.</summary>
        public int InitTimeout { get => JSRef!.Get<int?>("initTimeout") ?? 0; set => JSRef!.Set("initTimeout", value); }
    }

    /// <summary>
    /// The URL of each ONNX Runtime WebAssembly file, for <see cref="OnnxWasmEnv.WasmPaths"/>.
    /// </summary>
    [SpawnJSPoco]
    public class OnnxWasmFilePaths
    {
        /// <summary>The URL of the <c>.wasm</c> file.</summary>
        [JsonPropertyName("wasm"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Wasm { get; set; }

        /// <summary>The URL of the <c>.mjs</c> file.</summary>
        [JsonPropertyName("mjs"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Mjs { get; set; }
    }

    /// <summary>
    /// The settings of the WebGPU backend of ONNX Runtime. Change them before the first model is loaded.<br/>
    /// https://onnxruntime.ai/docs/api/js/interfaces/Env.WebGpuFlags.html
    /// </summary>
    public class OnnxWebGPUEnv : SpawnJSObject
    {
        /// <inheritdoc/>
        public OnnxWebGPUEnv(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>The graphics card to use when there are two: <c>"high-performance"</c> (the default) or <c>"low-power"</c>.</summary>
        public string? PowerPreference { get => JSRef!.Get<string?>("powerPreference"); set => JSRef!.Set("powerPreference", value); }

        /// <summary>True to use the software fallback of the browser, for testing. Default: false.</summary>
        public bool ForceFallbackAdapter { get => JSRef!.Get<bool?>("forceFallbackAdapter") ?? false; set => JSRef!.Set("forceFallbackAdapter", value); }

        /// <summary>
        /// The WebGPU device that the models run on, or null if none has been created. Use it for your own WebGPU code to share buffers with a model: <see cref="OnnxTensor.GPUBuffer"/>, <see cref="OnnxTensor.FromGPUBuffer(GPUBuffer, OnnxTensorFromGPUBufferOptions)"/>.
        /// </summary>
        public Task<GPUDevice?> GetDevice() => JSRef!.GetAsync<GPUDevice?>("device");

        /// <summary>
        /// Has the models run on a WebGPU device you created. Call it before the first model is loaded.
        /// </summary>
        public void SetDevice(GPUDevice device) => JSRef!.Set("device", device);
    }
}
