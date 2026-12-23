# Changelog

All notable changes to SpawnDev.SpawnJS.TransformersJS. The version of the bundled Transformers.js is listed with each release.

## 1.0.0 - not released yet

Bundles Transformers.js 4.3.2. Requires .NET 10 and SpawnDev.SpawnJS 3.

This library replaces SpawnDev.BlazorJS.TransformersJS, which wrapped Transformers.js 3 with SpawnDev.BlazorJS. It is a new library, and code for the old one needs changes.

- All 25 pipelines of Transformers.js, each with typed options and results
- `TextGenerationPipeline.Stream`: chat and text as `IAsyncEnumerable<string>`, with cancellation
- Tokenizers, processors, 31 `AutoModel` classes, and any other model class by name
- `Tensor`, `RawImage`, `RawAudio` and `RawVideo`, with their data in JavaScript memory until you ask for a copy
- Text streamers, stopping criteria and logits processors, built-in and written in C#
- WebGPU: buffers as model input and output without a copy
- `ModelRegistry`: files, sizes, precisions and the cache of a model
- Download progress for each file and for the whole model
- Safe for trimming and AOT
- A demo app with 13 demos and the unit tests
