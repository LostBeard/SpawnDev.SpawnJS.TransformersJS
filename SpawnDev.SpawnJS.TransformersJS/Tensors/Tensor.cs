namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// A multidimensional array: the input and output of every model.<br/>
    /// The data stays in Javascript (or on the GPU) until it is asked for: <see cref="GetData{TTypedArray}"/> gives the typed array
    /// without copying, <see cref="ToArray{T}"/> copies it to .NET.<br/>
    /// https://huggingface.co/docs/transformers.js/api/utils/tensor
    /// </summary>
    /// <remarks>
    /// Methods whose name ends in <c>InPlace</c> change this tensor and correspond to the Javascript methods that end in an underscore
    /// (<c>mul_</c>). They return nothing, so there is no second reference to dispose. All others return a new tensor.
    /// </remarks>
    public class Tensor : SpawnJSObject
    {
        /// <inheritdoc/>
        public Tensor(SpawnJSObjectReference _ref) : base(_ref) { }

        /// <summary>
        /// Creates a tensor over a typed array. The data is not copied.
        /// </summary>
        /// <param name="type">The element type, from <see cref="TensorType"/>. It must match the typed array.</param>
        /// <param name="data">The elements, in row-major order.</param>
        /// <param name="dims">The size of each dimension.</param>
        public Tensor(string type, TypedArray data, params int[] dims) : base(Transformers.Module.New("Tensor", type, data, dims)) { }

        /// <summary>
        /// Creates a tensor over an ONNX Runtime tensor, such as one from <see cref="OnnxTensor.FromGPUBuffer(GPUBuffer, OnnxTensorFromGPUBufferOptions)"/>.
        /// </summary>
        public Tensor(OnnxTensor tensor) : base(Transformers.Module.New("Tensor", tensor)) { }

        /// <summary>Creates a <c>float32</c> tensor from .NET data.</summary>
        /// <param name="data">The elements, in row-major order.</param>
        /// <param name="dims">The size of each dimension. Default: one dimension, the length of <paramref name="data"/>.</param>
        public Tensor(float[] data, params int[] dims) : base(Create(TensorType.Float32, new Float32Array(data), data.Length, dims)) { }

        /// <summary>Creates a <c>float64</c> tensor from .NET data.</summary>
        /// <inheritdoc cref="Tensor(float[], int[])"/>
        public Tensor(double[] data, params int[] dims) : base(Create(TensorType.Float64, new Float64Array(data), data.Length, dims)) { }

        /// <summary>Creates an <c>int64</c> tensor from .NET data, the type of token ids and attention masks.</summary>
        /// <inheritdoc cref="Tensor(float[], int[])"/>
        public Tensor(long[] data, params int[] dims) : base(Create(TensorType.Int64, new BigInt64Array(data), data.Length, dims)) { }

        /// <summary>Creates an <c>int32</c> tensor from .NET data.</summary>
        /// <inheritdoc cref="Tensor(float[], int[])"/>
        public Tensor(int[] data, int[] dims) : base(Create(TensorType.Int32, new Int32Array(data), data.Length, dims)) { }

        /// <summary>Creates a <c>uint8</c> tensor from .NET data.</summary>
        /// <inheritdoc cref="Tensor(float[], int[])"/>
        public Tensor(byte[] data, params int[] dims) : base(Create(TensorType.Uint8, new Uint8Array(data), data.Length, dims)) { }

        static SpawnJSObjectReference Create(string type, TypedArray data, int length, int[] dims)
        {
            using (data) return Transformers.Module.New("Tensor", type, data, dims.Length == 0 ? new[] { length } : dims);
        }

        /// <summary>
        /// The size of each dimension.
        /// </summary>
        public int[] Dims => JSRef!.Get<int[]>("dims");

        /// <summary>
        /// The element type, one of <see cref="TensorType"/>.
        /// </summary>
        public string Type => JSRef!.Get<string>("type");

        /// <summary>
        /// The number of elements.
        /// </summary>
        public long Size => JSRef!.Get<long>("size");

        /// <summary>
        /// Where the data is: <c>"cpu"</c>, <c>"gpu-buffer"</c>, ...
        /// </summary>
        public string Location => JSRef!.Get<string>("location");

        /// <summary>
        /// The ONNX Runtime tensor inside this one.
        /// </summary>
        public OnnxTensor OrtTensor => JSRef!.Get<OnnxTensor>("ort_tensor");

        /// <summary>
        /// The data of a tensor on the CPU as its Javascript typed array. Nothing is copied: writing to it changes the tensor.
        /// </summary>
        /// <typeparam name="TTypedArray">The typed array of <see cref="Type"/>, for example <see cref="Float32Array"/> for <c>float32</c>. See <see cref="TensorType"/>.</typeparam>
        /// <remarks>Data on the GPU has to be downloaded first: <c>tensor.OrtTensor.GetData()</c>.</remarks>
        public TTypedArray GetData<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TTypedArray>() where TTypedArray : TypedArray => JSRef!.Get<TTypedArray>("data");

        /// <summary>
        /// Copies the data of a tensor on the CPU to a .NET array, in row-major order.
        /// </summary>
        /// <typeparam name="T">The .NET type of <see cref="Type"/>, for example <see cref="float"/> for <c>float32</c> and <see cref="long"/> for <c>int64</c>. See <see cref="TensorType"/>.</typeparam>
        /// <exception cref="InvalidOperationException"><typeparamref name="T"/> does not match the element type.</exception>
        public T[] ToArray<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>() where T : struct
        {
            var type = Type;
            if (!TensorTypes.Matches(type, typeof(T))) throw new InvalidOperationException($"The tensor holds {type} data, which cannot be read as {typeof(T).Name}. Convert it first with To(\"...\"), or read it as the matching type.");
            using var data = JSRef!.Get<Uint8Array>("data");
            return data.Read<T>();
        }

        /// <summary>
        /// Copies a tensor of two dimensions to .NET, one array for each row. For example, one embedding for each text.
        /// </summary>
        /// <inheritdoc cref="ToArray{T}"/>
        public T[][] ToRows<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>() where T : struct
        {
            var dims = Dims;
            if (dims.Length != 2) throw new InvalidOperationException($"ToRows needs a tensor of 2 dimensions. This one has {dims.Length}: [{string.Join(", ", dims)}].");
            var all = ToArray<T>();
            var rows = new T[dims[0]][];
            for (var i = 0; i < rows.Length; i++) rows[i] = all.AsSpan(i * dims[1], dims[1]).ToArray();
            return rows;
        }

        /// <summary>
        /// The tensor as nested arrays, for example <c>ToList&lt;float[][]&gt;()</c> for two dimensions. Javascript: <c>tolist()</c>.
        /// <see cref="ToArray{T}"/> is much faster for large tensors.
        /// </summary>
        /// <typeparam name="TList">The nested array type. Elements of an <c>int64</c> tensor are Javascript BigInts: read them as <see cref="System.Numerics.BigInteger"/>.</typeparam>
        public TList ToList<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TList>() => JSRef!.Call<TList>("tolist");

        /// <summary>
        /// The value of a tensor with one element.
        /// </summary>
        public T Item<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>() where T : struct
        {
            var size = Size;
            if (size != 1) throw new InvalidOperationException($"Item needs a tensor with 1 element. This one has {size}.");
            return ToArray<T>()[0];
        }

        /// <summary>
        /// The sub-tensor at an index of the first dimension. A negative index counts from the end. Javascript: <c>tensor[index]</c>.
        /// </summary>
        [System.Runtime.CompilerServices.IndexerName("Row")] // the default name, Item, is taken by the method
        public Tensor this[int index] => JSRef!.Get<Tensor>(index < 0 ? Dims[0] + index : index);

        /// <summary>
        /// Frees the data, including GPU memory, then releases this reference. Javascript: <c>dispose()</c>.<br/>
        /// Needed for tensors on the GPU. <see cref="SpawnJSObject.Dispose()"/> only releases this reference: tensors on the CPU are then garbage collected by the browser.
        /// </summary>
        public void DisposeJS()
        {
            if (JSRef == null) return;
            JSRef.CallVoid("dispose");
            Dispose();
        }

        /// <summary>A copy of this tensor with its own data.</summary>
        public Tensor Clone() => JSRef!.Call<Tensor>("clone");

        /// <summary>Converts to another element type, from <see cref="TensorType"/>.</summary>
        public Tensor To(string type) => JSRef!.Call<string, Tensor>("to", type);

        /// <summary>The number of elements to skip to move one step along each dimension.</summary>
        public int[] Stride() => JSRef!.Call<int[]>("stride");

        // shape

        /// <summary>
        /// Selects part of the tensor. One <see cref="TensorSlice"/> for each dimension: a number for one index, a range for several, <see cref="TensorSlice.All"/> for all.
        /// <code>tensor.Slice(0, 1..3, TensorSlice.All)</code>
        /// </summary>
        public Tensor Slice(params TensorSlice[] slices) => JSRef!.CallApply<Tensor>("slice", TensorSlice.ToArguments(slices, Dims));

        /// <summary>The same data with a new shape. One size can be -1: it is computed from the others.</summary>
        public Tensor View(params int[] dims) => JSRef!.CallApply<Tensor>("view", ToArguments(dims));

        /// <summary>The same data with all dimensions from <paramref name="startDim"/> to <paramref name="endDim"/> joined into one.</summary>
        public Tensor Flatten(int startDim = 0, int endDim = -1) => JSRef!.Call<int, int, Tensor>("flatten", startDim, endDim);

        /// <summary>The same data without the dimensions of size 1.</summary>
        public Tensor Squeeze() => JSRef!.Call<Tensor>("squeeze");

        /// <summary>The same data without the given dimensions, where their size is 1.</summary>
        public Tensor Squeeze(params int[] dims) => JSRef!.Call<int[], Tensor>("squeeze", dims);

        /// <summary>The same data with a new dimension of size 1 at the given position.</summary>
        public Tensor Unsqueeze(int dim) => JSRef!.Call<int, Tensor>("unsqueeze", dim);

        /// <summary>Reorders the dimensions. The data is copied.</summary>
        public Tensor Permute(params int[] dims) => JSRef!.CallApply<Tensor>("permute", ToArguments(dims));

        /// <summary>Reorders the dimensions. The same as <see cref="Permute(int[])"/>.</summary>
        public Tensor Transpose(params int[] dims) => JSRef!.CallApply<Tensor>("transpose", ToArguments(dims));

        /// <summary>Repeats the tensor along each dimension the given number of times.</summary>
        public Tensor Repeat(params int[] repeats) => JSRef!.CallApply<Tensor>("repeat", ToArguments(repeats));

        /// <summary>Tiles the tensor along each dimension the given number of times.</summary>
        public Tensor Tile(params int[] dims) => JSRef!.CallApply<Tensor>("tile", ToArguments(dims));

        // element-wise math

        /// <summary>Adds a number to each element.</summary>
        public Tensor Add(double value) => JSRef!.Call<double, Tensor>("add", value);
        /// <summary>Subtracts a number from each element.</summary>
        public Tensor Sub(double value) => JSRef!.Call<double, Tensor>("sub", value);
        /// <summary>Multiplies each element by a number.</summary>
        public Tensor Mul(double value) => JSRef!.Call<double, Tensor>("mul", value);
        /// <summary>Divides each element by a number.</summary>
        public Tensor Div(double value) => JSRef!.Call<double, Tensor>("div", value);
        /// <summary>The remainder of dividing each element by a number.</summary>
        public Tensor Remainder(double value) => JSRef!.Call<double, Tensor>("remainder", value);
        /// <summary>Negates each element.</summary>
        public Tensor Neg() => JSRef!.Call<Tensor>("neg");
        /// <summary>Applies the sigmoid function to each element.</summary>
        public Tensor Sigmoid() => JSRef!.Call<Tensor>("sigmoid");
        /// <summary>Limits each element to a range.</summary>
        public Tensor Clamp(double min, double max) => JSRef!.Call<double, double, Tensor>("clamp", min, max);
        /// <summary>Rounds each element to a whole number.</summary>
        public Tensor Round() => JSRef!.Call<Tensor>("round");
        /// <summary>A <c>bool</c> tensor: true where the element is greater than a number.</summary>
        public Tensor Gt(double value) => JSRef!.Call<double, Tensor>("gt", value);
        /// <summary>A <c>bool</c> tensor: true where the element is less than a number.</summary>
        public Tensor Lt(double value) => JSRef!.Call<double, Tensor>("lt", value);

        /// <summary>Adds a number to each element of this tensor.</summary>
        public void AddInPlace(double value) => JSRef!.CallVoid("add_", value);
        /// <summary>Subtracts a number from each element of this tensor.</summary>
        public void SubInPlace(double value) => JSRef!.CallVoid("sub_", value);
        /// <summary>Multiplies each element of this tensor by a number.</summary>
        public void MulInPlace(double value) => JSRef!.CallVoid("mul_", value);
        /// <summary>Divides each element of this tensor by a number.</summary>
        public void DivInPlace(double value) => JSRef!.CallVoid("div_", value);
        /// <summary>Replaces each element of this tensor with the remainder of dividing it by a number.</summary>
        public void RemainderInPlace(double value) => JSRef!.CallVoid("remainder_", value);
        /// <summary>Negates each element of this tensor.</summary>
        public void NegInPlace() => JSRef!.CallVoid("neg_");
        /// <summary>Applies the sigmoid function to each element of this tensor.</summary>
        public void SigmoidInPlace() => JSRef!.CallVoid("sigmoid_");
        /// <summary>Limits each element of this tensor to a range.</summary>
        public void ClampInPlace(double min, double max) => JSRef!.CallVoid("clamp_", min, max);
        /// <summary>Rounds each element of this tensor to a whole number.</summary>
        public void RoundInPlace() => JSRef!.CallVoid("round_");

        // reductions

        /// <summary>The sum of all elements, as a tensor with one element.</summary>
        public Tensor Sum() => JSRef!.Call<Tensor>("sum");
        /// <summary>The sum along a dimension.</summary>
        /// <param name="dim">The dimension to reduce. A negative number counts from the end.</param>
        /// <param name="keepDim">True to keep the reduced dimension with size 1.</param>
        public Tensor Sum(int dim, bool keepDim = false) => JSRef!.Call<int, bool, Tensor>("sum", dim, keepDim);
        /// <summary>The average of all elements, as a tensor with one element.</summary>
        public Tensor Mean() => JSRef!.Call<Tensor>("mean");
        /// <summary>The average along a dimension.</summary>
        /// <inheritdoc cref="Sum(int, bool)"/>
        public Tensor Mean(int dim, bool keepDim = false) => JSRef!.Call<int, bool, Tensor>("mean", dim, keepDim);
        /// <summary>The smallest element, as a tensor with one element.</summary>
        public Tensor Min() => JSRef!.Call<Tensor>("min");
        /// <summary>The smallest elements along a dimension.</summary>
        /// <inheritdoc cref="Sum(int, bool)"/>
        public Tensor Min(int dim, bool keepDim = false) => JSRef!.Call<int, bool, Tensor>("min", dim, keepDim);
        /// <summary>The largest element, as a tensor with one element.</summary>
        public Tensor Max() => JSRef!.Call<Tensor>("max");
        /// <summary>The largest elements along a dimension.</summary>
        /// <inheritdoc cref="Sum(int, bool)"/>
        public Tensor Max(int dim, bool keepDim = false) => JSRef!.Call<int, bool, Tensor>("max", dim, keepDim);
        /// <summary>The index of the smallest element, as an <c>int64</c> tensor with one element.</summary>
        public Tensor ArgMin() => JSRef!.Call<Tensor>("argmin");
        /// <summary>The index of the largest element, as an <c>int64</c> tensor with one element.</summary>
        public Tensor ArgMax() => JSRef!.Call<Tensor>("argmax");
        /// <summary>The p-norm of all elements, as a tensor with one element.</summary>
        /// <param name="p">The order of the norm. 2 is the Euclidean length.</param>
        public Tensor Norm(double p = 2) => JSRef!.Call<double, Tensor>("norm", p);
        /// <summary>The p-norm along a dimension.</summary>
        /// <param name="p">The order of the norm. 2 is the Euclidean length.</param>
        /// <param name="dim">The dimension to reduce. A negative number counts from the end.</param>
        /// <param name="keepDim">True to keep the reduced dimension with size 1.</param>
        public Tensor Norm(double p, int dim, bool keepDim = false) => JSRef!.Call<double, int, bool, Tensor>("norm", p, dim, keepDim);
        /// <summary>Scales the vectors along a dimension to length 1.</summary>
        /// <param name="p">The order of the norm. 2 is the Euclidean length.</param>
        /// <param name="dim">The dimension of the vectors.</param>
        public Tensor Normalize(double p = 2, int dim = 1) => JSRef!.Call<double, int, Tensor>("normalize", p, dim);
        /// <summary>Scales the vectors of this tensor along a dimension to length 1.</summary>
        /// <inheritdoc cref="Normalize(double, int)"/>
        public void NormalizeInPlace(double p = 2, int dim = 1) => JSRef!.CallVoid("normalize_", p, dim);

        static object?[] ToArguments(int[] values)
        {
            var args = new object?[values.Length];
            for (var i = 0; i < values.Length; i++) args[i] = values[i];
            return args;
        }

        /// <summary>
        /// The element type and dimensions, for example <c>float32[1, 384]</c>.
        /// </summary>
        public override string ToString() => JSRef == null ? nameof(Tensor) : $"{Type}[{string.Join(", ", Dims)}]";
    }

    /// <summary>
    /// Selects part of one dimension of a tensor. Converts from a number (one index, the dimension is removed), a C# range
    /// (<c>1..3</c>, <c>..5</c>, <c>^2..</c>), or use <see cref="All"/> for the whole dimension. See <see cref="Tensor.Slice(TensorSlice[])"/>.
    /// </summary>
    public readonly struct TensorSlice
    {
        readonly int _index;
        readonly Range _range;
        readonly Kind _kind;

        enum Kind : byte { All, Index, Range }

        TensorSlice(int index) { _index = index; _range = default; _kind = Kind.Index; }
        TensorSlice(Range range) { _index = 0; _range = range; _kind = Kind.Range; }

        /// <summary>The whole dimension. Javascript: <c>null</c>.</summary>
        public static TensorSlice All => default;

        /// <summary>One index. A negative number counts from the end. The dimension is removed from the result.</summary>
        public static implicit operator TensorSlice(int index) => new(index);

        /// <summary>A range of indexes. The dimension is kept.</summary>
        public static implicit operator TensorSlice(Range range) => new(range);

        internal static object?[] ToArguments(TensorSlice[] slices, int[] dims)
        {
            if (slices.Length > dims.Length) throw new ArgumentException($"{slices.Length} slices were given for a tensor of {dims.Length} dimensions.", nameof(slices));
            var args = new object?[slices.Length];
            for (var i = 0; i < slices.Length; i++)
            {
                var slice = slices[i];
                args[i] = slice._kind switch
                {
                    Kind.Index => slice._index,
                    Kind.Range => new[] { slice._range.Start.GetOffset(dims[i]), slice._range.End.GetOffset(dims[i]) },
                    _ => null,
                };
            }
            return args;
        }
    }

    internal static class TensorTypes
    {
        /// <summary>True if the bytes of a tensor of this type can be read as elements of the .NET type.</summary>
        public static bool Matches(string tensorType, System.Type type) => tensorType switch
        {
            TensorType.Float32 => type == typeof(float),
            TensorType.Float16 => type == typeof(Half) || type == typeof(ushort),
            TensorType.Float64 => type == typeof(double),
            TensorType.Int8 or TensorType.Int4 => type == typeof(sbyte),
            TensorType.Uint8 or TensorType.Bool or TensorType.Uint4 => type == typeof(byte),
            TensorType.Int16 => type == typeof(short),
            TensorType.Uint16 => type == typeof(ushort),
            TensorType.Int32 => type == typeof(int),
            TensorType.Uint32 => type == typeof(uint),
            TensorType.Int64 => type == typeof(long),
            TensorType.Uint64 => type == typeof(ulong),
            _ => false,
        };
    }
}
