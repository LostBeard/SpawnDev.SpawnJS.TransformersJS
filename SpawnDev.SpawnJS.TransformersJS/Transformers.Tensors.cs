namespace SpawnDev.SpawnJS.TransformersJS
{
    // The tensor, math and random functions that the module exports.
    // https://huggingface.co/docs/transformers.js/api/utils/tensor
    public partial class Transformers
    {
        /// <summary>Joins tensors along an existing dimension. Javascript: <c>cat</c>.</summary>
        /// <param name="tensors">The tensors. Their other dimensions must be equal.</param>
        /// <param name="dim">The dimension.</param>
        public Tensor Cat(IEnumerable<Tensor> tensors, int dim = 0) => JSRef!.Call<Tensor[], int, Tensor>("cat", tensors.ToArray(), dim);

        /// <summary>Joins tensors of equal size along a new dimension. Javascript: <c>stack</c>.</summary>
        /// <param name="tensors">The tensors.</param>
        /// <param name="dim">Where the new dimension goes.</param>
        public Tensor Stack(IEnumerable<Tensor> tensors, int dim = 0) => JSRef!.Call<Tensor[], int, Tensor>("stack", tensors.ToArray(), dim);

        /// <summary>The matrix product of two tensors. Javascript: <c>matmul</c>.</summary>
        public Task<Tensor> MatMul(Tensor a, Tensor b) => JSRef!.CallAsync<Tensor, Tensor, Tensor>("matmul", a, b);

        /// <summary>The largest elements of the last dimension, for example the most likely tokens. Javascript: <c>topk</c>.</summary>
        /// <param name="input">The tensor.</param>
        /// <param name="k">How many. Default: all, sorted.</param>
        /// <returns>The values, and their <c>int64</c> indices.</returns>
        public async Task<(Tensor Values, Tensor Indices)> TopK(Tensor input, int k = int.MaxValue)
        {
            var result = await JSRef!.CallAsync<Tensor, int, Tensor[]>("topk", input, k);
            return (result[0], result[1]);
        }

        /// <summary>Takes a part of a tensor. <see cref="Tensor"/> has a faster method for tensors on the CPU. Javascript: <c>slice</c>.</summary>
        /// <param name="data">The tensor.</param>
        /// <param name="starts">The first index, for each of <paramref name="axes"/>.</param>
        /// <param name="ends">The index after the last, for each of <paramref name="axes"/>.</param>
        /// <param name="axes">The dimensions to take a part of.</param>
        /// <param name="steps">The step, for each of <paramref name="axes"/>. Default: 1.</param>
        public Task<Tensor> Slice(Tensor data, int[] starts, int[] ends, int[] axes, int[]? steps = null) => steps == null
            ? JSRef!.CallAsync<Tensor, int[], int[], int[], Tensor>("slice", data, starts, ends, axes)
            : JSRef!.CallAsync<Tensor, int[], int[], int[], int[], Tensor>("slice", data, starts, ends, axes, steps);

        /// <summary>The Fourier transform of real numbers. Javascript: <c>rfft</c>.</summary>
        /// <param name="input">The tensor.</param>
        /// <param name="dim">An <c>int64</c> tensor with the dimension to transform.</param>
        public Task<Tensor> Rfft(Tensor input, Tensor dim) => JSRef!.CallAsync<Tensor, Tensor, Tensor>("rfft", input, dim);

        /// <summary>Scales an image tensor to a size. Javascript: <c>interpolate_4d</c>.</summary>
        /// <param name="input">The tensor: [images, channels, height, width].</param>
        /// <param name="height">The new height.</param>
        /// <param name="width">The new width.</param>
        /// <param name="mode"><c>"nearest"</c>, <c>"bilinear"</c> or <c>"bicubic"</c>.</param>
        public Task<Tensor> Interpolate(Tensor input, int height, int width, string mode = "bilinear") => JSRef!.CallAsync<Tensor, InterpolateOptions, Tensor>("interpolate_4d", input, new() { Size = [height, width], Mode = mode });

        /// <summary>Averages token vectors into one vector for each text, leaving out padding. Javascript: <c>mean_pooling</c>.</summary>
        /// <param name="lastHiddenState">The token vectors: [texts, tokens, vector size].</param>
        /// <param name="attentionMask">1 for each token, 0 for padding: [texts, tokens].</param>
        /// <returns>The vectors: [texts, vector size].</returns>
        public Tensor MeanPooling(Tensor lastHiddenState, Tensor attentionMask) => JSRef!.Call<Tensor, Tensor, Tensor>("mean_pooling", lastHiddenState, attentionMask);

        /// <summary>Normalizes the last dimensions to mean 0 and variance 1. Javascript: <c>layer_norm</c>.</summary>
        /// <param name="input">The tensor.</param>
        /// <param name="normalizedShape">The sizes of the dimensions to normalize. They must be the last ones of the tensor.</param>
        /// <param name="eps">A small number that prevents division by zero.</param>
        public Tensor LayerNorm(Tensor input, int[] normalizedShape, double eps = 1e-5) => JSRef!.Call<Tensor, int[], LayerNormOptions, Tensor>("layer_norm", input, normalizedShape, new() { Eps = eps });

        /// <summary>The standard deviation and average. Javascript: <c>std_mean</c>.</summary>
        /// <param name="input">The tensor.</param>
        /// <param name="dim">The dimension to reduce. Default: all.</param>
        /// <param name="correction">1 for the standard deviation of a sample, 0 for that of a population.</param>
        /// <param name="keepdim">True to keep the reduced dimension with size 1.</param>
        public (Tensor Std, Tensor Mean) StdMean(Tensor input, int? dim = null, int correction = 1, bool keepdim = false)
        {
            var result = JSRef!.Call<Tensor, int?, int, bool, Tensor[]>("std_mean", input, dim, correction, keepdim);
            return (result[0], result[1]);
        }

        /// <summary>Reduces embedding vectors to one bit for each number. Javascript: <c>quantize_embeddings</c>.</summary>
        /// <param name="tensor">The embeddings: [texts, vector size]. The size must be a multiple of 8.</param>
        /// <param name="precision"><c>"binary"</c> for an <c>int8</c> tensor, <c>"ubinary"</c> for a <c>uint8</c> tensor.</param>
        /// <returns>The vectors: [texts, vector size / 8].</returns>
        public Tensor QuantizeEmbeddings(Tensor tensor, string precision = "ubinary") => JSRef!.Call<Tensor, string, Tensor>("quantize_embeddings", tensor, precision);

        /// <summary>A <c>float32</c> tensor filled with a value. Javascript: <c>full</c>.</summary>
        public Tensor Full(int[] size, double value) => JSRef!.Call<int[], double, Tensor>("full", size, value);

        /// <summary>An <c>int64</c> tensor filled with 1, such as an attention mask. Javascript: <c>ones</c>.</summary>
        public Tensor Ones(params int[] size) => JSRef!.Call<int[], Tensor>("ones", size);

        /// <summary>An <c>int64</c> tensor filled with 1, with the size of another. Javascript: <c>ones_like</c>.</summary>
        public Tensor OnesLike(Tensor tensor) => JSRef!.Call<Tensor, Tensor>("ones_like", tensor);

        /// <summary>An <c>int64</c> tensor filled with 0. Javascript: <c>zeros</c>.</summary>
        public Tensor Zeros(params int[] size) => JSRef!.Call<int[], Tensor>("zeros", size);

        /// <summary>An <c>int64</c> tensor filled with 0, with the size of another. Javascript: <c>zeros_like</c>.</summary>
        public Tensor ZerosLike(Tensor tensor) => JSRef!.Call<Tensor, Tensor>("zeros_like", tensor);

        /// <summary>A <c>float32</c> tensor of random numbers from 0 to 1. Javascript: <c>rand</c>.</summary>
        public Tensor Rand(params int[] size) => JSRef!.Call<int[], Tensor>("rand", size);

        /// <summary>A <c>float32</c> tensor of normally distributed random numbers, such as the noise a diffusion model starts from. Javascript: <c>randn</c>.</summary>
        public Tensor RandN(params int[] size) => JSRef!.Call<int[], Tensor>("randn", size);

        /// <summary>
        /// Sets the seed of all random numbers, so that sampling with <see cref="GenerationOptions.DoSample"/> gives the same result again. Javascript: <c>random.seed</c>.
        /// </summary>
        /// <param name="seed">The seed, or null for a random one.</param>
        public void SetSeed(uint? seed) => JSRef!.CallVoid("random.seed", seed);

        /// <summary>Turns scores into probabilities that add up to 1. Javascript: <c>softmax</c>.</summary>
        public Float32Array Softmax(Float32Array scores) => JSRef!.Call<Float32Array, Float32Array>("softmax", scores);

        /// <summary>The natural logarithm of <see cref="Softmax(Float32Array)"/>. Javascript: <c>log_softmax</c>.</summary>
        public Float32Array LogSoftmax(Float32Array scores) => JSRef!.Call<Float32Array, Float32Array>("log_softmax", scores);

        /// <summary>
        /// The dot product of two vectors. For vectors of length 1 this is their cosine similarity, see <see cref="FeatureExtractionOptions.Normalize"/>.
        /// </summary>
        /// <remarks>Runs in .NET: the vectors are not copied to Javascript.</remarks>
        public static double Dot(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
        {
            if (a.Length != b.Length) throw new ArgumentException($"The vectors have different lengths: {a.Length} and {b.Length}.");
            double sum = 0;
            for (var i = 0; i < a.Length; i++) sum += (double)a[i] * b[i];
            return sum;
        }

        /// <summary>
        /// The cosine similarity of two vectors: 1 for the same direction, 0 for unrelated, -1 for opposite. Compares the meaning of texts by their embeddings.
        /// </summary>
        /// <remarks>Runs in .NET: the vectors are not copied to Javascript.</remarks>
        public static double CosSim(ReadOnlySpan<float> a, ReadOnlySpan<float> b) => Dot(a, b) / (Math.Sqrt(Dot(a, a)) * Math.Sqrt(Dot(b, b)));

        [SpawnJSPoco]
        internal class InterpolateOptions
        {
            [JsonPropertyName("size")]
            public int[] Size { get; set; } = [];

            [JsonPropertyName("mode")]
            public string Mode { get; set; } = "bilinear";
        }

        [SpawnJSPoco]
        internal class LayerNormOptions
        {
            [JsonPropertyName("eps")]
            public double Eps { get; set; }
        }
    }
}
