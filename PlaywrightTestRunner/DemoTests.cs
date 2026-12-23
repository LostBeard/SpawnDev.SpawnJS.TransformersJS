using Microsoft.Playwright;
using System.Text;

namespace PlaywrightTestRunner.Browser
{
    /// <summary>
    /// Uses every demo page the way a visitor does, with its real model, and checks the answer.
    /// </summary>
    public class DemoTests
    {
        // downloading a model for the first time is part of it
        const int ModelTimeout = 300_000;

        static async Task Demo(string path, string button, Func<IPage, Task> check)
        {
            var page = await DemoSite.Context.NewPageAsync();
            var errors = new StringBuilder();
            page.PageError += (_, error) => errors.AppendLine(error);
            page.Console += (_, message) => { if (message.Type == "error") errors.AppendLine(message.Text); };
            try
            {
                await page.SetViewportSizeAsync(1280, 900);
                await page.GotoAsync(DemoSite.BaseUrl + path, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                await page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync(new() { Timeout = 60_000 });
                var finished = page.Locator(".status[data-state=done], .status[data-state=failed]");
                await finished.WaitForAsync(new() { Timeout = ModelTimeout });
                Assert.That(await finished.GetAttributeAsync("data-state"), Is.EqualTo("done"), $"{await finished.InnerTextAsync()}\n{errors}");
                await check(page);
                Assert.That(await page.Locator("#blazor-error-ui").IsVisibleAsync(), Is.False, $"unhandled error\n{errors}");
                if (Settings.Screenshots != null) await page.ScreenshotAsync(new() { Path = Path.Combine(Settings.Screenshots, path + ".png") });
            }
            finally
            {
                await page.CloseAsync();
            }
        }

        static async Task<string> FirstText(IPage page, string selector) => await page.Locator(selector).First.InnerTextAsync();

        [Test]
        public Task Chat() => Demo("chat", "Why is the sky blue?", async page =>
        {
            var answer = await page.Locator(".message.assistant").InnerTextAsync();
            Assert.That(answer, Does.Contain("light").IgnoreCase);
        });

        [Test]
        public Task SemanticSearch() => Demo("semantic-search", "Search", async page => Assert.That(await FirstText(page, ".score-label"), Does.Contain("full refund")));

        [Test]
        public Task Sentiment() => Demo("sentiment", "Classify", async page => Assert.That(await FirstText(page, ".score-label"), Is.EqualTo("POSITIVE")));

        [Test]
        public Task ZeroShot() => Demo("zero-shot", "Classify", async page =>
        {
            Assert.That(await page.Locator(".score-label").CountAsync(), Is.EqualTo(5));
            Assert.That(await FirstText(page, ".score-label"), Is.AnyOf("refund", "delivery"));
        });

        [Test]
        public Task Translation() => Demo("translation", "Translate", async page => Assert.That(await FirstText(page, ".output"), Does.Contain("biblioth\u00e8que").IgnoreCase));

        [Test]
        public Task SpeechToText() => Demo("speech-to-text", "Transcribe", async page =>
        {
            Assert.That(await FirstText(page, ".transcript"), Does.Contain("what your country can do for you").IgnoreCase);
            Assert.That(await page.Locator(".transcript button").CountAsync(), Is.GreaterThan(15), "words");
        });

        [Test]
        public Task TextToSpeech() => Demo("text-to-speech", "Speak", async page =>
        {
            var audio = page.Locator("audio");
            Assert.That(await audio.GetAttributeAsync("src"), Does.StartWith("blob:"));
            var seconds = await audio.EvaluateAsync<double>("a => a.readyState > 0 ? a.duration : new Promise(done => a.addEventListener('loadedmetadata', () => done(a.duration)))");
            Assert.That(seconds, Is.InRange(2, 10));
        });

        [Test]
        public Task ObjectDetection() => Demo("object-detection", "Find objects", async page =>
        {
            var labels = await page.Locator(".box").AllInnerTextsAsync();
            Assert.That(labels.Count(x => x.StartsWith("cat")), Is.EqualTo(2), string.Join(", ", labels));
        });

        [Test]
        public Task Segmentation() => Demo("segmentation", "Find clothes", async page =>
        {
            Assert.That(await page.Locator(".legend label").AllInnerTextsAsync(), Has.Some.Contain("Pants"));
            var colored = await page.Locator(".stage canvas").EvaluateAsync<double>("""
                canvas => {
                    const { data } = canvas.getContext('2d').getImageData(0, 0, canvas.width, canvas.height);
                    let count = 0;
                    for (let i = 3; i < data.length; i += 4) if (data[i] > 0) count++;
                    return count / (data.length / 4);
                }
                """);
            Assert.That(colored, Is.InRange(0.05, 0.8), "the part of the photo that is colored");
        });

        // the average of one channel (0 red, 3 alpha) of an image in a rectangle, all from 0 to 1
        static async Task<double> Average(ILocator image, int channel, double left, double top, double width, double height) => await image.EvaluateAsync<double>("""
            async (image, [channel, left, top, width, height]) => {
                await image.decode();
                const canvas = new OffscreenCanvas(image.naturalWidth, image.naturalHeight), context = canvas.getContext("2d");
                context.drawImage(image, 0, 0);
                const { data } = context.getImageData(left * canvas.width, top * canvas.height, width * canvas.width, height * canvas.height);
                let sum = 0;
                for (let i = channel; i < data.length; i += 4) sum += data[i];
                return sum / (data.length / 4) / 255;
            }
            """, new[] { channel, left, top, width, height });

        [Test]
        public Task BackgroundRemoval() => Demo("background-removal", "Remove the background", async page =>
        {
            var image = page.Locator(".stage img");
            Assert.That(await image.GetAttributeAsync("src"), Does.StartWith("blob:"));
            Assert.That(await Average(image, 3, 0.4, 0.4, 0.2, 0.2), Is.GreaterThan(0.95), "the face is visible");
            Assert.That(await Average(image, 3, 0, 0, 0.1, 0.1), Is.LessThan(0.05), "the corner is transparent");
        });

        [Test]
        public Task Depth() => Demo("depth", "Estimate the depth", async page =>
        {
            var image = page.Locator(".stage .over");
            Assert.That(await image.GetAttributeAsync("src"), Does.StartWith("blob:"));
            // near is bright: the street in front, the person, the trees behind
            var street = await Average(image, 0, 0.6, 0.95, 0.3, 0.05);
            var person = await Average(image, 0, 0.5, 0.25, 0.08, 0.1);
            var trees = await Average(image, 0, 0.75, 0, 0.2, 0.1);
            Assert.That(street, Is.GreaterThan(person + 0.1), $"street {street}, person {person}");
            Assert.That(person, Is.GreaterThan(trees + 0.1), $"person {person}, trees {trees}");
        });

        [Test]
        public Task Tokenizer() => Demo("tokenizer", "Split", async page =>
        {
            var tokens = await page.Locator(".token").AllInnerTextsAsync();
            Assert.That(tokens, Has.Count.GreaterThan(12));
            Assert.That(tokens[0], Does.StartWith("Token"));
        });

        [Test]
        public Task ModelAndTensors() => Demo("model", "Run the model", async page =>
        {
            Assert.That(await page.Locator(".steps tbody tr").CountAsync(), Is.EqualTo(3));
            Assert.That(await FirstText(page, ".score-label"), Is.EqualTo("POSITIVE"));
        });

        // Demos run ONNX Runtime in a worker, the test page does not, and it cannot change without a reload of the page
        [Test]
        public async Task FromDemoToTestsAndBack()
        {
            var page = await DemoSite.Context.NewPageAsync();
            try
            {
                async Task RunSentiment()
                {
                    await page.GetByRole(AriaRole.Button, new() { Name = "Classify", Exact = true }).ClickAsync(new() { Timeout = 60_000 });
                    var finished = page.Locator(".status[data-state=done], .status[data-state=failed]");
                    await finished.WaitForAsync(new() { Timeout = ModelTimeout });
                    Assert.That(await FirstText(page, ".score-label"), Is.EqualTo("POSITIVE"), await finished.InnerTextAsync());
                }
                await page.GotoAsync(DemoSite.BaseUrl + "sentiment", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                await RunSentiment();
                await page.GetByRole(AriaRole.Link, new() { Name = "Unit tests" }).ClickAsync();
                await page.Locator("table.unit-test-view.unit-test-ready").WaitForAsync(new() { Timeout = 60_000 });
                var row = page.Locator("table.unit-test-view tbody tr").Filter(new() { Has = page.Locator(".test-method-name", new() { HasTextRegex = new("^\\s*FeatureExtraction\\s*$") }) });
                await row.GetByRole(AriaRole.Button).ClickAsync();
                await row.And(page.Locator(".test-state-done")).WaitForAsync(new() { Timeout = ModelTimeout });
                Assert.That(await row.GetAttributeAsync("class"), Does.Contain("test-success"), await row.InnerTextAsync());
                await page.GetByRole(AriaRole.Link, new() { Name = "Sentiment" }).ClickAsync();
                await RunSentiment();
            }
            finally
            {
                await page.CloseAsync();
            }
        }

        [Test]
        public async Task HomeAndMenu()
        {
            var page = await DemoSite.Context.NewPageAsync();
            try
            {
                await page.SetViewportSizeAsync(1280, 900);
                await page.GotoAsync(DemoSite.BaseUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                var cards = page.Locator(".demos a");
                await cards.First.WaitForAsync(new() { Timeout = 60_000 });
                var count = await cards.CountAsync();
                if (Settings.Screenshots != null)
                {
                    await page.Locator(".hero .hint").WaitForAsync();
                    await page.ScreenshotAsync(new() { Path = Path.Combine(Settings.Screenshots, "home.png") });
                    await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });
                    await page.ScreenshotAsync(new() { Path = Path.Combine(Settings.Screenshots, "home-dark.png") });
                    await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Light });
                }
                // every demo in the menu opens a page of its own
                for (var i = 0; i < count; i++)
                {
                    var link = page.Locator(".sidebar nav ul").Locator("a[href]:not([href*='://']):not([href=tests])").Nth(i);
                    var title = await link.InnerTextAsync();
                    await link.ClickAsync();
                    await Assertions.Expect(page.Locator("h1")).ToHaveTextAsync(title);
                }
                // a phone: no sideways scrolling, and the menu opens
                await page.SetViewportSizeAsync(390, 844);
                await page.GotoAsync(DemoSite.BaseUrl + "object-detection", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                await page.GetByRole(AriaRole.Button, new() { Name = "Menu" }).ClickAsync(new() { Timeout = 60_000 });
                await Assertions.Expect(page.GetByRole(AriaRole.Link, new() { Name = "Chat" })).ToBeVisibleAsync();
                await page.GetByRole(AriaRole.Button, new() { Name = "Menu" }).ClickAsync();
                Assert.That(await page.EvaluateAsync<int>("() => document.documentElement.scrollWidth"), Is.LessThanOrEqualTo(390), "the width of the page");
                if (Settings.Screenshots != null) await page.ScreenshotAsync(new() { Path = Path.Combine(Settings.Screenshots, "phone.png") });
            }
            finally
            {
                await page.CloseAsync();
            }
        }
    }
}
