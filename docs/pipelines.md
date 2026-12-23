# Pipelines

A pipeline is a model with everything around it: it takes text, audio or images and returns a typed answer. Create one with a method of `Transformers`, then use its `Call` methods.

```csharp
using var transformers = await Transformers.Init();
await using var pipe = await transformers.SummarizationPipeline("Xenova/distilbart-cnn-6-6");
```

All of these methods take a model name and [options](configuration.md), both optional. Every `Call` takes one input or several. Several inputs are run as one batch, unless noted.

- [Text](#text): [classification](#text-classification), [zero-shot classification](#zero-shot-classification), [entities](#token-classification), [question answering](#question-answering), [fill mask](#fill-mask), [summarization](#summarization), [translation](#translation), [text to text](#text-to-text), [generation](#text-generation), [embeddings](#feature-extraction)
- [Audio](#audio): [speech recognition](#speech-recognition), [classification](#audio-classification), [zero-shot classification](#zero-shot-audio-classification), [text to speech](#text-to-audio)
- [Images](#images): [classification](#image-classification), [zero-shot classification](#zero-shot-image-classification), [object detection](#object-detection), [zero-shot object detection](#zero-shot-object-detection), [segmentation](#image-segmentation), [background removal](#background-removal), [depth](#depth-estimation), [image to image](#image-to-image), [captions](#image-to-text), [documents](#document-question-answering), [embeddings](#image-feature-extraction)

## Text

### Text classification

```csharp
await using var pipe = await transformers.TextClassificationPipeline("Xenova/distilbert-base-uncased-finetuned-sst-2-english");

ClassificationOutput[] best = await pipe.Call("I love this!");
ClassificationOutput[] all = await pipe.Call("I love this!", new() { TopK = ClassificationOptions.All });
ClassificationOutput[][] batch = await pipe.Call(["I love this!", "Not for me."]);
```

### Zero-shot classification

The labels are yours. With `MultiLabel`, each label gets a score of its own. Without it, the scores add up to 1.

```csharp
await using var pipe = await transformers.ZeroShotClassificationPipeline("Xenova/nli-deberta-v3-xsmall");

ZeroShotClassificationOutput output = await pipe.Call(
    "My parcel arrived with a broken lid.",
    ["delivery", "payment", "praise"],
    new() { MultiLabel = true });

Console.WriteLine($"{output.Labels[0]} {output.Scores[0]:P1}");   // the highest score first
```

### Token classification

Finds names, places and other entities. With `AggregationStrategy = "simple"`, the tokens of one entity are joined.

```csharp
await using var pipe = await transformers.TokenClassificationPipeline("Xenova/bert-base-NER");

foreach (TokenClassificationOutput entity in await pipe.Call("Ada Lovelace lived in London.", new() { AggregationStrategy = "simple" }))
{
    Console.WriteLine($"{entity.Word}: {entity.EntityGroup}");
}
```

### Question answering

The answer is a part of the context.

```csharp
await using var pipe = await transformers.QuestionAnsweringPipeline("Xenova/distilbert-base-cased-distilled-squad");

QuestionAnsweringOutput answer = await pipe.Call("Who wrote the first program?", "Ada Lovelace wrote the first program in 1843.");
QuestionAnsweringOutput[] three = await pipe.Call("Who wrote the first program?", "Ada Lovelace wrote the first program in 1843.", topK: 3);
```

### Fill mask

```csharp
await using var pipe = await transformers.FillMaskPipeline("Xenova/bert-base-uncased");

FillMaskOutput[] words = await pipe.Call("The capital of France is [MASK].", new() { TopK = 3 });
Console.WriteLine(words[0].TokenStr);
```

The mask token differs between models. `pipe.Tokenizer!.MaskToken` has it.

### Summarization

```csharp
await using var pipe = await transformers.SummarizationPipeline("Xenova/distilbart-cnn-6-6");

SummarizationOutput[] output = await pipe.Call(article, new() { MaxNewTokens = 100 });
Console.WriteLine(output[0].SummaryText);
```

### Translation

Some models translate one pair of languages. Others need both languages, in the codes of the model.

```csharp
await using var french = await transformers.TranslationPipeline("Xenova/opus-mt-en-fr");
TranslationOutput[] output = await french.Call("The library opens at nine.");

await using var many = await transformers.TranslationPipeline("Xenova/nllb-200-distilled-600M");
TranslationOutput[] hindi = await many.Call("The library opens at nine.", new() { SrcLang = "eng_Latn", TgtLang = "hin_Deva" });
```

### Text to text

```csharp
await using var pipe = await transformers.Text2TextGenerationPipeline("Xenova/LaMini-Flan-T5-783M");

GeneratedTextOutput[] output = await pipe.Call("Give me three tips for good sleep.", new() { MaxNewTokens = 100 });
```

### Text generation

For chat and for continuing a text. [Text generation](text-generation.md) covers it in full.

```csharp
await using var pipe = await transformers.TextGenerationPipeline("HuggingFaceTB/SmolLM2-360M-Instruct");

GeneratedChatOutput[] output = await pipe.Call([ChatMessage.User("Name three colors.")], new() { MaxNewTokens = 50 });
Console.WriteLine(output[0].Reply!.Text);

await foreach (string text in pipe.Stream([ChatMessage.User("Name three more.")])) Console.Write(text);
```

### Feature extraction

Turns text into vectors (embeddings) for search and clustering.

```csharp
await using var pipe = await transformers.FeatureExtractionPipeline("Xenova/all-MiniLM-L6-v2");

using Tensor output = await pipe.Call(["A cat sleeps.", "A kitten naps."], new() { Pooling = Pooling.Mean, Normalize = true });
float[][] vectors = output.ToRows<float>();
double similarity = Transformers.CosSim(vectors[0], vectors[1]);
```

Without `Pooling`, the output has a vector for each token.

## Audio

An audio input is a URL, an object URL of a `Blob`, or samples as `Float32Array`, `Float64Array` or `float[]`. A URL is decoded and resampled for the model. Samples must have the sampling rate of the model, mostly 16000 Hz. `RawAudio.Load(url, 16000)` gives you samples to reuse.

### Speech recognition

```csharp
await using var pipe = await transformers.AutomaticSpeechRecognitionPipeline("onnx-community/whisper-tiny_timestamped");

AutomaticSpeechRecognitionOutput text = await pipe.Call(audioUrl);

// phrases with times, for audio longer than 30 seconds
var phrases = await pipe.Call(audioUrl, new() { ReturnTimestamps = true, ChunkLengthS = 30, StrideLengthS = 5 });

// a time for each word: needs a model with "timestamped" in its name
var words = await pipe.Call(audioUrl, new() { ReturnTimestamps = "word" });
foreach (TranscriptChunk word in words.Chunks!) Console.WriteLine($"{word.Start:0.00} s {word.Text}");

// multilingual models: name the language, or translate to English
var english = await pipe.Call(audioUrl, new() { Language = "french", Task = "translate" });
```

To show the text while it is recognized, pass a [`WhisperTextStreamer`](text-generation.md#streamers).

### Audio classification

```csharp
await using var pipe = await transformers.AudioClassificationPipeline("Xenova/wav2vec2-large-xlsr-53-gender-recognition-librispeech");
ClassificationOutput[] output = await pipe.Call(audioUrl);
```

### Zero-shot audio classification

```csharp
await using var pipe = await transformers.ZeroShotAudioClassificationPipeline("Xenova/clap-htsat-unfused");
ClassificationOutput[] output = await pipe.Call(audioUrl, ["dog", "vacuum cleaner"]);
```

The results are in the order of your labels.

### Text to audio

```csharp
await using var pipe = await transformers.TextToAudioPipeline("Xenova/mms-tts-eng");

using RawAudio audio = await pipe.Call("Hello from C#.");
string url = audio.ToObjectURL();   // for <audio src="@url">, free it with URL.RevokeObjectURL(url)
```

## Images

An image input is a URL, a `RawImage`, a `Blob`, a canvas or an `OffscreenCanvas`. For an image element, a video frame, an `ImageBitmap` or a `byte[]`, make a `RawImage` first: `RawImage.FromImage`, `FromVideo`, `FromImageBitmap`, `Read(bytes)`.

### Image classification

```csharp
await using var pipe = await transformers.ImageClassificationPipeline("Xenova/vit-base-patch16-224");
ClassificationOutput[] output = await pipe.Call(photoUrl, new() { TopK = 3 });
```

### Zero-shot image classification

```csharp
await using var pipe = await transformers.ZeroShotImageClassificationPipeline("Xenova/clip-vit-base-patch32");
ClassificationOutput[] output = await pipe.Call(photoUrl, ["a cat", "a dog"], new() { HypothesisTemplate = "a photo of {}" });
```

### Object detection

One image for each call.

```csharp
await using var pipe = await transformers.ObjectDetectionPipeline("onnx-community/rfdetr_nano-ONNX");

foreach (ObjectDetectionOutput item in await pipe.Call(photoUrl, new() { Threshold = 0.8 }))
{
    Console.WriteLine($"{item.Label} {item.Score:P0} at {item.Box.XMin}, {item.Box.YMin}, {item.Box.Width} x {item.Box.Height}");
}
```

`Percentage = true` gives coordinates from 0 to 1 in place of pixels.

### Zero-shot object detection

```csharp
await using var pipe = await transformers.ZeroShotObjectDetectionPipeline("Xenova/owlvit-base-patch32");
ObjectDetectionOutput[] output = await pipe.Call(photoUrl, ["a cat", "a remote control"], new() { TopK = 5, Threshold = 0.1 });
```

These models need a setting in browsers with Transformers.js 4.3.2. See [troubleshooting](troubleshooting.md#owl-vit-and-owlv2-do-not-load).

### Image segmentation

One image for each call. Each result has a mask: an image of the same size with 1 channel, 255 where the label is.

```csharp
await using var pipe = await transformers.ImageSegmentationPipeline("Xenova/segformer_b0_clothes");

foreach (ImageSegmentationOutput item in await pipe.Call(photoUrl))
{
    using (item) Console.WriteLine($"{item.Label}: {item.Mask.Width} x {item.Mask.Height}");
}
```

### Background removal

```csharp
await using var pipe = await transformers.BackgroundRemovalPipeline("Xenova/modnet");

using RawImage cutout = await pipe.Call(photoUrl);   // RGBA, the background is transparent
using Blob png = await cutout.ToBlob();
```

### Depth estimation

```csharp
await using var pipe = await transformers.DepthEstimationPipeline("onnx-community/depth-anything-v2-small");

using DepthEstimationOutput output = await pipe.Call(photoUrl);
RawImage picture = output.Depth;             // the size of the photo, near is bright
Tensor values = output.PredictedDepth;       // the values of the model
```

### Image to image

Super resolution, for example. It is slow on the CPU: it took about a minute for 256 by 256 pixels on a small PC that was busy with other work.

```csharp
await using var pipe = await transformers.ImageToImagePipeline("Xenova/swin2SR-classical-sr-x2-64");
using RawImage larger = await pipe.Call(photoUrl);
```

### Image to text

```csharp
await using var pipe = await transformers.ImageToTextPipeline("Xenova/vit-gpt2-image-captioning");
GeneratedTextOutput[] output = await pipe.Call(photoUrl);
```

### Document question answering

One image for each call. `Answer` is null when the model finds none.

```csharp
await using var pipe = await transformers.DocumentQuestionAnsweringPipeline("Xenova/donut-base-finetuned-docvqa");
DocumentQuestionAnsweringOutput[] output = await pipe.Call(photoUrl, "What is the invoice number?");
```

### Image feature extraction

```csharp
await using var pipe = await transformers.ImageFeatureExtractionPipeline("Xenova/clip-vit-base-patch32");
using Tensor output = await pipe.Call([photoUrl, otherPhotoUrl]);
float[][] vectors = output.ToRows<float>();
```

## More than the typed methods

`CallAs<T>` calls the pipeline with any arguments and reads the result as any type SpawnJS can read:

```csharp
JsonElement output = await pipe.CallAs<JsonElement>("I love this!", new ClassificationOptions { TopK = 2 });
```

`transformers.Pipeline<TPipeline>(task, model, options)` creates a pipeline from the name of its task, one of `PipelineTask`.
