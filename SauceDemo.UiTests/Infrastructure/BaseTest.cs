using SauceDemo.UiTests.Configuration;
using SauceDemo.UiTests.Pages;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using System.Text.RegularExpressions;

namespace SauceDemo.UiTests.Infrastructure
{
    public class BaseTest : PageTest
    {
        private bool _tracingStarted;

        protected LoginPage LoginPage { get; private set; } = null!;
        protected ProductsPage ProductsPage { get; private set; } = null!;
        protected CartPage CartPage { get; private set; } = null!;

        public override BrowserNewContextOptions ContextOptions()
        {
            return new BrowserNewContextOptions
            {
                BaseURL = TestSettings.BaseUrl,
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
                Locale = "en-us"
            };
        }

        [SetUp]
        public async Task NavigateToLoginPage()
        {
            Playwright.Selectors.SetTestIdAttribute("data-test");

            LoginPage = new LoginPage(Page);
            ProductsPage = new ProductsPage(Page);
            CartPage = new CartPage(Page);

            await Context.Tracing.StartAsync(new()
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
            _tracingStarted = true;

            await Page.GotoAsync("/");
        }

        [TearDown]
        public async Task CollectDiagnosticsAsync()
        {
            if (!_tracingStarted)
            {
                return;
            }

            var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
            if (!failed)
            {
                await Context.Tracing.StopAsync();
                return;
            }

            var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts");
            Directory.CreateDirectory(directory);

            var test = TestContext.CurrentContext.Test;
            var baseName = Regex.Replace($"{test.MethodName ?? test.Name}-{test.ID}", @"[^A-Za-z0-9._-]", "_");
            var screenshotPath = Path.Combine(directory, $"{baseName}.png");
            var tracePath = Path.Combine(directory, $"{baseName}-trace.zip");

            try
            {
                await Page.ScreenshotAsync(new() { Path = screenshotPath, FullPage = true });
                TestContext.AddTestAttachment(screenshotPath, "Screenshot on failure");
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Could not capture screenshot: {ex.Message}");
            }

            try
            {
                await Context.Tracing.StopAsync(new() { Path = tracePath });
                TestContext.AddTestAttachment(tracePath, "Playwright trace");
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Could not save trace: {ex.Message}");
            }
        }
    }
}