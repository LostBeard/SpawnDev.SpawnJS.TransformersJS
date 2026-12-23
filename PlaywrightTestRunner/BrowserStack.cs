using Microsoft.Playwright;
using System.Text.Json;

namespace PlaywrightTestRunner.Browser
{
    /// <summary>
    /// A browser of BrowserStack, for graphics cards this computer does not have. It opens the deployed demo, so it needs no tunnel.
    /// </summary>
    static class BrowserStack
    {
        public static async Task<IBrowser> Connect(IPlaywright playwright)
        {
            if (Settings.DemoUrl == null) throw new InvalidOperationException("BROWSERSTACK=1 needs DEMO_URL: the browser cannot reach a web server on this computer.");
            var version = typeof(IPlaywright).Assembly.GetName().Version!;
            var caps = new Dictionary<string, string>
            {
                ["os"] = "OS X",
                ["os_version"] = "Golden Gate",
                ["browser"] = "chrome",
                ["browser_version"] = "latest",
                ["name"] = "Demo tests",
                ["build"] = "SpawnDev.SpawnJS.TransformersJS",
                ["browserstack.idleTimeout"] = "300",
                ["client.playwrightVersion"] = version.ToString(3),
            };
            if (Settings.BrowserStackCaps != null)
            {
                foreach (var (name, value) in JsonSerializer.Deserialize<Dictionary<string, string>>(Settings.BrowserStackCaps)!) caps[name] = value;
            }
            TestContext.Progress.WriteLine($"BrowserStack: {caps["os"]} {caps["os_version"]}, {caps["browser"]} {caps["browser_version"]}");
            caps["browserstack.username"] = Account("BROWSERSTACK_USERNAME");
            caps["browserstack.accessKey"] = Account("BROWSERSTACK_ACCESS_KEY");
            return await playwright.Chromium.ConnectAsync("wss://cdp.browserstack.com/playwright?caps=" + Uri.EscapeDataString(JsonSerializer.Serialize(caps)), new() { Timeout = 180_000 });
        }

        /// <summary>BrowserStack ends a session that is silent, as it is while a test waits for a download or a model.</summary>
        public static async Task KeepAlive(IBrowserContext context, CancellationToken stop)
        {
            try
            {
                using var timer = new PeriodicTimer(TimeSpan.FromSeconds(20));
                while (await timer.WaitForNextTickAsync(stop)) await context.CookiesAsync();
            }
            catch (OperationCanceledException) { }
            // the session is over. The test that uses it reports that
            catch (PlaywrightException) { }
        }

        static string Account(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : throw new InvalidOperationException($"BROWSERSTACK=1 needs {name}.");
    }
}
