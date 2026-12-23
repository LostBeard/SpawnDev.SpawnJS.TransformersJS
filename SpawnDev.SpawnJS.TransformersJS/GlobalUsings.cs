global using SpawnDev.SpawnJS;
global using SpawnDev.SpawnJS.JSObjects;
global using System.Diagnostics.CodeAnalysis;
global using System.Text.Json.Serialization;

// The inputs Transformers.js accepts wherever it takes an image or audio. A using alias keeps signatures short while callers
// still get the implicit conversions of Union: Call("https://..."), Call(rawImage), Call(canvas), Call(float32Array).
global using ImageInput = SpawnDev.SpawnJS.Union<string, SpawnDev.SpawnJS.TransformersJS.RawImage, SpawnDev.SpawnJS.JSObjects.URL, SpawnDev.SpawnJS.JSObjects.Blob, SpawnDev.SpawnJS.JSObjects.HTMLCanvasElement, SpawnDev.SpawnJS.JSObjects.OffscreenCanvas>;
global using AudioInput = SpawnDev.SpawnJS.Union<string, SpawnDev.SpawnJS.JSObjects.URL, SpawnDev.SpawnJS.JSObjects.Float32Array, SpawnDev.SpawnJS.JSObjects.Float64Array>;