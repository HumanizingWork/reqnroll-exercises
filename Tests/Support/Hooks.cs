using Microsoft.Playwright;
using Reqnroll;

namespace ReqnrollExercises.Support;

[Binding]
public class Hooks
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;
    
    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Headless = false  // Set true for CI/faster execution
        });
    }
    
    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        if (_browser != null)
            await _browser.CloseAsync();
        _playwright?.Dispose();
    }
    
    public static IBrowser Browser => _browser!;
}