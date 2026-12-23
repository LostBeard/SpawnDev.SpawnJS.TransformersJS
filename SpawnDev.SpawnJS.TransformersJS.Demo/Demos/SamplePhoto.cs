namespace SpawnDev.SpawnJS.TransformersJS.Demo.Demos
{
    /// <summary>A photo to try a demo with.</summary>
    public record SamplePhoto(string Url, string Name)
    {
        const string Samples = "https://huggingface.co/datasets/Xenova/transformers.js-docs/resolve/main/";

        public static SamplePhoto Cats { get; } = new(Samples + "cats.jpg", "Two cats on a couch");
        public static SamplePhoto Tiger { get; } = new(Samples + "tiger.jpg", "A tiger");
        public static SamplePhoto Corgi { get; } = new(Samples + "corgi.jpg", "A corgi");
        public static SamplePhoto Portrait { get; } = new(Samples + "portrait-of-woman_small.jpg", "A portrait");
        public static SamplePhoto Street { get; } = new(Samples + "young-man-standing-and-leaning-on-car.jpg", "A person leaning on a car");
    }
}
