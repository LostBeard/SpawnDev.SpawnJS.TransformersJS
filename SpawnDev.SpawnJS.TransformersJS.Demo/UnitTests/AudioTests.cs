using SpawnDev.SpawnJS.JSObjects;
using SpawnDev.UnitTesting;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.UnitTests
{
    public class AudioTests : TestBase
    {
        [TestMethod]
        public async Task RawAudioMembers()
        {
            using var transformers = await Transformers.Init();
            using var audio = new RawAudio([0f, 0.5f, -0.5f, 1f], 8000);
            Equal(8000, audio.SamplingRate);
            Equal(0.5, audio.Duration.TotalMilliseconds);
            SequenceEqual([0f, 0.5f, -0.5f, 1f], audio.ToArray());
            using var blob = audio.ToBlob();
            Equal("audio/wav", blob.Type);
            Equal(44L + 4 * 4, (long)blob.Size); // a WAV header and 32 bit samples
            var url = audio.ToObjectURL();
            True(url.StartsWith("blob:"), url);
            using (var loaded = await RawAudio.Load(url, 8000)) Close([0, 0.5, -0.5, 1], loaded.ToArray(), 1e-3);
            URL.RevokeObjectURL(url);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task AudioClassification()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.AudioClassificationPipeline("hf-internal-testing/tiny-random-unispeech", Fp32);
            using var silence = new Float32Array(16000);
            var output = await pipe.Call(silence);
            Equal("LABEL_0", output[0].Label);
            Close(0.50436872, output[0].Score);
            Close(0.50436872, (await pipe.Call(new float[16000], new() { TopK = 1 })).Single().Score, what: "float[]");
            var batch = await pipe.Call([silence, silence]);
            SequenceEqual([2, 2], batch.Select(x => x.Length));
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task ZeroShotAudioClassification()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.ZeroShotAudioClassificationPipeline("hf-internal-testing/tiny-clap-htsat-unfused", Fp32);
            using var speech = await LoadSpeech();
            var output = await pipe.Call(speech, ["cat", "dog"]);
            SequenceEqual(["cat", "dog"], output.Select(x => x.Label));
            Close(0.49909398, output[0].Score, 1e-3);
            Close(0.50090599, output[1].Score, 1e-3);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task TextToAudio()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.TextToAudioPipeline("Xenova/tiny-random-vits", Fp32);
            using var output = await pipe.Call("hello");
            Equal(16000, output.SamplingRate);
            Equal(6400, output.ToArray().Length);
            Close(-0.0125, output.ToArray().Average(), 1e-2);
        }

        [TestMethod(Timeout = ModelTimeout)]
        public async Task SpeechRecognitionTiny()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.AutomaticSpeechRecognitionPipeline("Xenova/tiny-random-WhisperForConditionalGeneration", Fp32);
            const string expected = "\u0e19\u0e30\u0e04\u0e30\u0e19\u0e30\u0e04\u0e30URURUR";
            using var silence = new Float32Array(16000);
            Equal(expected, (await pipe.Call(silence, new() { MaxNewTokens = 5 })).Text);
            Equal(expected, (await pipe.Call(new float[16000], new() { MaxNewTokens = 5 })).Text, "float[]");
            var batch = await pipe.Call([silence, silence], new() { MaxNewTokens = 5 });
            SequenceEqual([expected, expected], batch.Select(x => x.Text));
        }

        // A real model: speech to text with the time of each word
        [TestMethod(Timeout = 300_000)]
        public async Task SpeechRecognition()
        {
            using var transformers = await Transformers.Init();
            await using var pipe = await transformers.AutomaticSpeechRecognitionPipeline("onnx-community/whisper-tiny_timestamped", Fp32);
            using var speech = await LoadSpeech();
            const string expected = " I have a dream. Good one day. This nation will rise up. Live out the true meaning of its dream.";

            var phrases = await pipe.Call(speech, new() { ReturnTimestamps = true, Language = "en", Task = "transcribe" });
            Equal(expected, phrases.Text);
            Equal(4, phrases.Chunks!.Length);
            Close(2.74, phrases.Chunks[0].End!.Value, 0.1);

            var words = await pipe.Call(speech, new() { ReturnTimestamps = "word", Language = "en", Task = "transcribe" });
            Equal(20, words.Chunks!.Length);
            Equal(" dream.", words.Chunks[3].Text);
            Close(2.52, words.Chunks[3].Start!.Value, 0.1);

            // the text while it is recognized
            using var tokenizer = pipe.Tokenizer!;
            var pieces = new List<string>();
            var starts = new List<double>();
            var finished = 0;
            using var streamer = new WhisperTextStreamer(tokenizer, new() { OnText = pieces.Add, OnChunkStart = starts.Add, OnFinalize = () => finished++ });
            await pipe.Call(speech, new() { ReturnTimestamps = true, Language = "en", Streamer = streamer });
            Equal(expected, string.Concat(pieces));
            Equal(4, starts.Count, "phrases");
            Equal(1, finished, "OnFinalize");
        }
    }
}
