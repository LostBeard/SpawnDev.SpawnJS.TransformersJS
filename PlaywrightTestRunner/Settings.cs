using System.Reflection;

namespace PlaywrightTestRunner
{
    /// <summary>
    /// Settings of a test run, from environment variables. All are optional.
    /// </summary>
    static class Settings
    {
        /// <summary>The folder that contains the solution.</summary>
        public static string RepositoryRoot { get; } = typeof(Settings).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(x => x.Key == "RepositoryRoot").Value!;

        /// <summary>DEMO_WWWROOT: an already published wwwroot folder to test. Default: publish the demo first, so that a run never tests an old build.</summary>
        public static string? DemoWwwRoot { get; } = Get("DEMO_WWWROOT");

        /// <summary>DEMO_URL: the address of a deployed demo to test, with a slash at the end. Default: test a build on a local web server.</summary>
        public static string? DemoUrl { get; } = Get("DEMO_URL");

        /// <summary>BROWSER_CHANNEL: an installed browser, <c>chrome</c> or <c>msedge</c>. Default: the Chromium of Playwright.</summary>
        public static string? BrowserChannel { get; } = Get("BROWSER_CHANNEL");

        /// <summary>BROWSER_PROFILE: a folder for the browser profile, which keeps downloaded models between runs. Default: a new profile each time.</summary>
        public static string? BrowserProfile { get; } = Get("BROWSER_PROFILE");

        /// <summary>BROWSER_ARGS: more arguments for the browser, with spaces between. <c>--use-webgpu-adapter=swiftshader</c> tests a PC without a graphics card.</summary>
        public static string[] BrowserArgs { get; } = Get("BROWSER_ARGS")?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];

        /// <summary>
        /// BROWSERSTACK=1: use a browser of BrowserStack, by default Chrome on a Mac with Apple Silicon. It needs DEMO_URL, and the
        /// account in BROWSERSTACK_USERNAME and BROWSERSTACK_ACCESS_KEY.
        /// </summary>
        public static bool BrowserStack { get; } = Get("BROWSERSTACK") == "1";

        /// <summary>BROWSERSTACK_CAPS: JSON with other capabilities, such as <c>{"os":"Windows","os_version":"11"}</c>.</summary>
        public static string? BrowserStackCaps { get; } = Get("BROWSERSTACK_CAPS");

        /// <summary>HEADED=1: show the browser.</summary>
        public static bool Headed { get; } = Get("HEADED") == "1";

        /// <summary>
        /// TEST_PAGES: how many pages run tests at the same time. Default: half the processors, because ONNX Runtime uses two or more
        /// threads for each page. More pages than that make every test slower.
        /// </summary>
        public static int TestPages { get; } = Get("TEST_PAGES") is { } pages ? int.Parse(pages) : Math.Max(1, Environment.ProcessorCount / 2);

        /// <summary>TEST_FILTER: a regular expression for the names (<c>Class.Method</c>) of the browser tests to run. Default: all.</summary>
        public static string? TestFilter { get; } = Get("TEST_FILTER");

        /// <summary>TEST_RESULTS: a file to write the results of the browser tests to, as JSON.</summary>
        public static string? TestResults { get; } = Get("TEST_RESULTS");

        /// <summary>SCREENSHOTS: a folder to save a picture of every demo page to.</summary>
        public static string? Screenshots { get; } = Get("SCREENSHOTS");

        /// <summary>The port of the web server. Fixed, because the browser keeps downloaded models for each address.</summary>
        public const int Port = 32317;

        static string? Get(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : null;
    }
}
