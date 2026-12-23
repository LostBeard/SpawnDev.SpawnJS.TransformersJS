using SpawnDev.SpawnJS.JSObjects;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.UnitTests
{
    /// <summary>
    /// Assertions, and the models and files the tests use. The models are the ones the Transformers.js project tests with: tiny, with random
    /// weights, so their results mean nothing but are always the same. Expected values come from the Transformers.js test suite unless a test says otherwise.
    /// </summary>
    public abstract class TestBase
    {
        /// <summary>The options the Transformers.js test suite uses. Its expected values are for full precision.</summary>
        protected static PretrainedModelOptions Fp32 => new() { Dtype = Dtype.Fp32 };

        protected const string Assets = "https://huggingface.co/datasets/Xenova/transformers.js-docs/resolve/main/";

        /// <summary>For tests that download a model.</summary>
        protected const int ModelTimeout = 180_000;

        /// <summary>The category of a test that needs a page where no other test ran.</summary>
        public const string OwnPage = "OwnPage";

        protected static void Equal<T>(T expected, T actual, string what = "value")
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"{what}: expected '{expected}', got '{actual}'");
        }

        protected static void SequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string what = "values")
        {
            if (!expected.SequenceEqual(actual)) throw new Exception($"{what}: expected [{string.Join(", ", expected)}], got [{string.Join(", ", actual)}]");
        }

        protected static void Close(double expected, double actual, double tolerance = 1e-4, string what = "value")
        {
            if (!(Math.Abs(expected - actual) <= tolerance)) throw new Exception($"{what}: expected {expected} +/- {tolerance}, got {actual}");
        }

        protected static void Close(IReadOnlyList<double> expected, IReadOnlyList<float> actual, double tolerance = 1e-4, string what = "values")
        {
            Equal(expected.Count, actual.Count, $"{what} count");
            for (var i = 0; i < expected.Count; i++) Close(expected[i], actual[i], tolerance, $"{what}[{i}]");
        }

        protected static void True(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        protected static TException Throws<TException>(Action action) where TException : Exception
        {
            try { action(); }
            catch (TException ex) { return ex; }
            throw new Exception($"expected {typeof(TException).Name}, nothing was thrown");
        }

        protected static async Task<TException> ThrowsAsync<TException>(Func<Task> action) where TException : Exception
        {
            try { await action(); }
            catch (TException ex) { return ex; }
            throw new Exception($"expected {typeof(TException).Name}, nothing was thrown");
        }

        /// <summary>The speech recording of the Transformers.js tests: 13 seconds, 16000 samples per second.</summary>
        protected static async Task<Float32Array> LoadSpeech()
        {
            using var response = await SpawnJSRuntime.Instance.Fetch(Assets + "mlk.npy");
            using var buffer = await response.ArrayBuffer();
            // a .npy file: a header, then 64 bit floating point numbers. The Transformers.js tests read all of it as numbers and so do these.
            using var float64 = new Float64Array(buffer);
            return new Float32Array(float64);
        }
    }
}
