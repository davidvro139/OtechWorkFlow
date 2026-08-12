using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace OtechFlow.E2ETests.Helpers;

/// <summary>
/// Base class for all OtechFlow E2E tests.
/// Browser is configured via playwright.runsettings (channel = chrome).
/// </summary>
public class OtechTestBase : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        ViewportSize = new ViewportSize { Width = 1280, Height = 800 }
    };

    /// <summary>Navigates to login and signs in with the given credentials.</summary>
    protected async Task LoginAsync(string email, string password = TestConfig.Users.Password)
    {
        await Page.GotoAsync(Url("/login"));
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await Page.FillAsync("input[name='email']", email);
        await Page.FillAsync("input[name='password']", password);
        await Page.ClickAsync("button[type='submit']");
        await Page.WaitForURLAsync("**/{dashboard,my-requests}", new() { Timeout = 10_000 });
    }

    /// <summary>Waits for Blazor interactive components to settle after navigation.</summary>
    protected async Task WaitForBlazorAsync() =>
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10_000 });

    protected string Url(string path) => $"{TestConfig.BaseUrl}{path}";
}
