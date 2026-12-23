namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// An ONNX Runtime tensor, the object inside a <see cref="Tensor"/>. Use it to share data with other WebGPU code without a copy:
    /// <see cref="GPUBuffer"/> of an output, <see cref="FromGPUBuffer(GPUBuffer, OnnxTensorFromGPUBufferOptions)"/> for an input.<br/>
    /// https://onnxruntime.ai/docs/api/js/interfaces/Tensor-1.html
    /// </summary>
    public class OnnxTensor : SpawnJSObject
    {
        /// <inheritdoc/>
        public OnnxTensor(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates a tensor over a WebGPU buffer. Nothing is copied. Wrap it with <see cref="Tensor(OnnxTensor)"/> to pass it to a model.
        /// </summary>
        /// <param name="buffer">
        /// The buffer, created on the device ONNX Runtime uses: <see cref="OnnxWebGPUEnv.GetDevice"/>. It needs the usage flag STORAGE,
        /// and COPY_SRC to be read back.
        /// </param>
        /// <param name="options">The dimensions and element type.</param>
        public static OnnxTensor FromGPUBuffer(GPUBuffer buffer, OnnxTensorFromGPUBufferOptions options)
        {
            // ONNX Runtime's Tensor class is bundled inside Transformers.js and not exported, so it is reached through a tensor's constructor
            using var data = new Uint8Array(1);
            using var probe = new Tensor(TensorType.Uint8, data, 1);
            return probe.JSRef!.Call<GPUBuffer, OnnxTensorFromGPUBufferOptions, OnnxTensor>("ort_tensor.constructor.fromGpuBuffer", buffer, options);
        }

        /// <summary>The size of each dimension.</summary>
        public int[] Dims => JSRef!.Get<int[]>("dims");

        /// <summary>The element type, one of <see cref="TensorType"/>.</summary>
        public string Type => JSRef!.Get<string>("type");

        /// <summary>The number of elements.</summary>
        public long Size => JSRef!.Get<long>("size");

        /// <summary>Where the data is: <c>"cpu"</c>, <c>"cpu-pinned"</c>, <c>"texture"</c>, <c>"gpu-buffer"</c>, <c>"ml-tensor"</c> or <c>"none"</c>.</summary>
        public string Location => JSRef!.Get<string>("location");

        /// <summary>
        /// The WebGPU buffer that holds the data. Only when <see cref="Location"/> is <c>"gpu-buffer"</c>: throws otherwise.
        /// </summary>
        public GPUBuffer GPUBuffer => JSRef!.Get<GPUBuffer>("gpuBuffer");

        /// <summary>
        /// The data as its Javascript typed array, downloaded from the GPU when needed.
        /// </summary>
        /// <typeparam name="TTypedArray">The typed array of <see cref="Type"/>, for example <see cref="Float32Array"/> for <c>float32</c>.</typeparam>
        /// <param name="releaseData">True to free the GPU data after the download. The tensor is then on the CPU.</param>
        public Task<TTypedArray> GetData<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TTypedArray>(bool releaseData = false) where TTypedArray : TypedArray => JSRef!.CallAsync<bool, TTypedArray>("getData", releaseData);

        /// <summary>
        /// The same data with a new shape.
        /// </summary>
        public OnnxTensor Reshape(params int[] dims) => JSRef!.Call<int[], OnnxTensor>("reshape", dims);

        /// <summary>
        /// Frees the data, including GPU memory that ONNX Runtime owns, then releases this reference.
        /// </summary>
        public void DisposeJS()
        {
            if (JSRef == null) return;
            JSRef.CallVoid("dispose");
            Dispose();
        }
    }

    /// <summary>
    /// Options for <see cref="OnnxTensor.FromGPUBuffer(GPUBuffer, OnnxTensorFromGPUBufferOptions)"/>.
    /// </summary>
    [SpawnJSPoco]
    public class OnnxTensorFromGPUBufferOptions
    {
        /// <summary>
        /// The size of each dimension.
        /// </summary>
        [JsonPropertyName("dims")]
        public int[] Dims { get; set; } = System.Array.Empty<int>();

        /// <summary>
        /// The element type: <c>"float32"</c> (default), <c>"float16"</c>, <c>"int32"</c>, <c>"int64"</c>, <c>"uint32"</c>, <c>"uint8"</c> or <c>"bool"</c>.
        /// </summary>
        [JsonPropertyName("dataType"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? DataType { get; set; }

        /// <summary>
        /// Called when the tensor is disposed, for example to destroy the buffer. Without it the buffer stays yours. You own this callback and dispose it.
        /// </summary>
        [JsonPropertyName("dispose"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ActionCallback? OnDispose { get; set; }
    }
}
