using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using System.Diagnostics;

namespace PlaywrightTestRunner.Browser
{
    /// <summary>
    /// The published demo app, on a local web server or deployed, and the browser that opens it. Shared by all tests of a run.
    /// </summary>
    [SetUpFixture]
    public class DemoSite
    {
        static WebApplication? _server;
        static IPlaywright? _playwright;
        static IBrowser? _browser;
        static IBrowserContext? _context;
        static readonly CancellationTokenSource _stop = new();

        /// <summary>The address of the demo app.</summary>
        public static string BaseUrl { get; } = Settings.DemoUrl ?? $"http://localhost:{Settings.Port}/";

        /// <summary>The browser context all pages are opened in, so they share downloaded models.</summary>
        public static IBrowserContext Context => _context ?? throw new InvalidOperationException("The browser was not started.");

        [OneTimeSetUp]
        public async Task Start()
        {
            if (Settings.DemoUrl == null)
            {
                var wwwRoot = Settings.DemoWwwRoot ?? await Publish();
                _server = Serve(wwwRoot);
                await _server.StartAsync();
            }
            await StartBrowser();
        }

        [OneTimeTearDown]
        public async Task Stop()
        {
            _stop.Cancel();
            if (_context != null) await _context.CloseAsync();
            if (_browser != null) await _browser.CloseAsync();
            _playwright?.Dispose();
            if (_server != null) await _server.DisposeAsync();
        }

        static async Task<string> Publish()
        {
            const string name = "SpawnDev.SpawnJS.TransformersJS.Demo";
            var output = Path.Combine(TestContext.CurrentContext.WorkDirectory, "demo-publish");
            if (Directory.Exists(output)) Directory.Delete(output, true);
            var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var argument in new[] { "publish", Path.Combine(Settings.RepositoryRoot, name, name + ".csproj"), "-c", "Release", "-o", output, "-nologo", "-v", "q" }) start.ArgumentList.Add(argument);
            using var process = Process.Start(start)!;
            var log = await Task.WhenAll(process.StandardOutput.ReadToEndAsync(), process.StandardError.ReadToEndAsync());
            await process.WaitForExitAsync();
            Assert.That(process.ExitCode, Is.Zero, $"dotnet publish failed:\n{string.Concat(log)}");
            return Path.Combine(output, "wwwroot");
        }

        static WebApplication Serve(string wwwRoot)
        {
            Assert.That(File.Exists(Path.Combine(wwwRoot, "index.html")), $"There is no published app in {wwwRoot}");
            var builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.UseUrls(BaseUrl);
            var app = builder.Build();
            app.Use((context, next) =>
            {
                // cross-origin isolation, which WebAssembly threads need
                context.Response.Headers["Cross-Origin-Embedder-Policy"] = "credentialless";
                context.Response.Headers["Cross-Origin-Opener-Policy"] = "same-origin";
                context.Response.Headers.CacheControl = "no-cache";
                return next();
            });
            var types = new FileExtensionContentTypeProvider();
            types.Mappings[".mjs"] = "text/javascript";
            types.Mappings[".dat"] = "application/octet-stream";
            app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(wwwRoot), ContentTypeProvider = types });
            // the addresses of pages; a missing file stays a 404
            app.MapFallback(context =>
            {
                if (Path.HasExtension(context.Request.Path)) { context.Response.StatusCode = StatusCodes.Status404NotFound; return Task.CompletedTask; }
                context.Response.ContentType = "text/html";
                return context.Response.SendFileAsync(Path.Combine(wwwRoot, "index.html"));
            });
            return app;
        }

        static async Task StartBrowser()
        {
            if (Settings.BrowserStack)
            {
                _playwright = await Playwright.CreateAsync();
                _browser = await BrowserStack.Connect(_playwright);
                _context = await _browser.NewContextAsync();
                _ = BrowserStack.KeepAlive(_context, _stop.Token);
                return;
            }
            if (Settings.BrowserChannel == null)
            {
                var exitCode = Microsoft.Playwright.Program.Main(["install", "chromium"]);
                Assert.That(exitCode, Is.Zero, "playwright install failed");
            }
            _playwright = await Playwright.CreateAsync();
            string[] args = ["--enable-unsafe-webgpu", .. Settings.BrowserArgs];
            if (Settings.BrowserProfile != null)
            {
                _context = await _playwright.Chromium.LaunchPersistentContextAsync(Settings.BrowserProfile, new() { Channel = Settings.BrowserChannel, Headless = !Settings.Headed, Args = args });
            }
            else
            {
                _browser = await _playwright.Chromium.LaunchAsync(new() { Channel = Settings.BrowserChannel, Headless = !Settings.Headed, Args = args });
                _context = await _browser.NewContextAsync();
            }
        }
    }
}
