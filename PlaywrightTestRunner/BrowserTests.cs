using Microsoft.Playwright;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PlaywrightTestRunner.Browser
{
    /// <summary>
    /// Runs the tests on the <c>/tests</c> page of the demo app, several at a time in pages of their own, and reports all failures.
    /// </summary>
    public class BrowserTests
    {
        record BrowserTest(int Row, string Name, int Timeout, bool OwnPage);
        record BrowserTestResult(string Name, string Result, double Duration, string Message);

        [Test]
        public async Task UnitTests()
        {
            var tests = await FindTests();
            Assert.That(tests, Is.Not.Empty, "The test page has no tests, or TEST_FILTER matches none");
            // the longest first, so that no page is left with a long test at the end
            var queue = new ConcurrentQueue<BrowserTest>(tests.OrderByDescending(x => x.Timeout));
            var results = new ConcurrentBag<BrowserTestResult>();
            var time = Stopwatch.StartNew();
            await Task.WhenAll(Enumerable.Range(0, Math.Min(Settings.TestPages, tests.Count)).Select(_ => RunTests(queue, results)));
            Report(results.OrderBy(x => x.Name, StringComparer.Ordinal).ToList(), tests.Count, time.Elapsed);
        }

        static async Task<IPage> OpenTestPage()
        {
            var page = await DemoSite.Context.NewPageAsync();
            await page.GotoAsync(DemoSite.BaseUrl + "tests", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await page.Locator("table.unit-test-view.unit-test-ready").WaitForAsync(new() { Timeout = 60_000 });
            return page;
        }

        static async Task<List<BrowserTest>> FindTests()
        {
            var page = await OpenTestPage();
            var rows = await page.EvaluateAsync<string[][]>("""
                () => [...document.querySelectorAll('table.unit-test-view tbody tr')].map(row =>
                    [row.querySelector('.test-type-name').innerText.trim() + '.' + row.querySelector('.test-method-name').innerText.trim(), row.dataset.testTimeout, row.dataset.testCategory ?? ''])
                """);
            await page.CloseAsync();
            return rows
                .Select((row, i) => new BrowserTest(i, row[0], int.TryParse(row[1], out var timeout) && timeout > 0 ? timeout : 30_000, row[2] == "OwnPage"))
                .Where(x => Settings.TestFilter == null || Regex.IsMatch(x.Name, Settings.TestFilter))
                .ToList();
        }

        static async Task RunTests(ConcurrentQueue<BrowserTest> queue, ConcurrentBag<BrowserTestResult> results)
        {
            IPage? page = null;
            var console = new StringBuilder();
            while (queue.TryDequeue(out var test))
            {
                try
                {
                    if (page != null && test.OwnPage)
                    {
                        await page.CloseAsync();
                        page = null;
                    }
                    if (page == null)
                    {
                        page = await OpenTestPage();
                        page.Console += (_, message) => { if (message.Type == "error") lock (console) console.AppendLine(message.Text); };
                        page.PageError += (_, error) => { lock (console) console.AppendLine(error); };
                    }
                    lock (console) console.Clear();
                    var row = page.Locator("table.unit-test-view tbody tr").Nth(test.Row);
                    await row.GetByRole(AriaRole.Button).ClickAsync();
                    // the page has the same time limit and reports it, so this one only ends a page that hangs
                    await row.And(page.Locator(".test-state-done")).WaitForAsync(new() { Timeout = test.Timeout + 30_000 });
                    var classes = await row.GetAttributeAsync("class") ?? "";
                    var result = classes.Contains("test-success") ? "passed" : classes.Contains("test-unsupported") ? "skipped" : "failed";
                    var duration = double.TryParse((await row.Locator(".test-duration").InnerTextAsync()).Replace("ms", "").Trim(), out var ms) ? ms : 0;
                    var text = (await row.Locator(".test-state").InnerTextAsync()).Trim();
                    if (result == "failed") lock (console) text += $"\n{console}";
                    results.Add(new(test.Name, result, duration, text));
                    if (result == "failed" || test.OwnPage)
                    {
                        // Transformers.js 4.3.2 fails every later model on a page after one failed to load, so the next test gets a new page
                        await page.CloseAsync();
                        page = null;
                    }
                }
                catch (Exception ex)
                {
                    lock (console) results.Add(new(test.Name, "failed", 0, $"{ex.Message}\n{console}"));
                    // the state of the page is unknown now
                    if (page != null) await page.CloseAsync();
                    page = null;
                }
            }
            if (page != null) await page.CloseAsync();
        }

        static void Report(List<BrowserTestResult> results, int count, TimeSpan time)
        {
            int Count(string result) => results.Count(x => x.Result == result);
            foreach (var result in results) TestContext.Progress.WriteLine($"{result.Result,-7} {result.Duration,8:0} ms  {result.Name}{(result.Result == "passed" ? "" : "  " + result.Message.Split('\n')[0])}");
            TestContext.Progress.WriteLine($"{Count("passed")} passed, {Count("failed")} failed, {Count("skipped")} skipped in {time.TotalSeconds:0} s");
            if (Settings.TestResults != null)
            {
                var json = JsonSerializer.Serialize(new { passed = Count("passed"), failed = Count("failed"), skipped = Count("skipped"), seconds = Math.Round(time.TotalSeconds, 1), tests = results }, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(Settings.TestResults, json);
            }
            Assert.That(results, Has.Count.EqualTo(count), "Some tests did not run");
            var failed = results.Where(x => x.Result == "failed").ToList();
            Assert.That(failed, Is.Empty, string.Join("\n\n", failed.Select(x => $"{x.Name}: {x.Message}")));
        }
    }
}
