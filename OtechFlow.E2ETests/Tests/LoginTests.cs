using Microsoft.Playwright;
using OtechFlow.E2ETests.Helpers;

namespace OtechFlow.E2ETests.Tests;

[TestFixture]
public class LoginTests : OtechTestBase
{
    [Test]
    public async Task ValidLogin_Admin_RedirectsToDashboard()
    {
        await Page.GotoAsync(Url("/login"));
        await Page.FillAsync("input[name='email']", TestConfig.Users.Admin);
        await Page.FillAsync("input[name='password']", TestConfig.Users.Password);
        await Page.ClickAsync("button[type='submit']");

        await Page.WaitForURLAsync("**/dashboard");
        await Expect(Page).ToHaveTitleAsync(new System.Text.RegularExpressions.Regex("Dashboard"));
    }

    [Test]
    public async Task ValidLogin_Requester_RedirectsToMyRequests()
    {
        await Page.GotoAsync(Url("/login"));
        await Page.FillAsync("input[name='email']", TestConfig.Users.Requester);
        await Page.FillAsync("input[name='password']", TestConfig.Users.Password);
        await Page.ClickAsync("button[type='submit']");

        await Page.WaitForURLAsync("**/dashboard");
    }

    [Test]
    public async Task WrongPassword_ShowsErrorMessage()
    {
        await Page.GotoAsync(Url("/login"));
        await Page.FillAsync("input[name='email']", TestConfig.Users.Admin);
        await Page.FillAsync("input[name='password']", "wrongpassword");
        await Page.ClickAsync("button[type='submit']");

        await Expect(Page.Locator(".alert-danger")).ToBeVisibleAsync();
        await Expect(Page.Locator(".alert-danger"))
            .ToContainTextAsync("Invalid email or password");
    }

    [Test]
    public async Task UnauthenticatedVisit_ToProtectedPage_RedirectsToLogin()
    {
        await Page.GotoAsync(Url("/dashboard"));
        await Page.WaitForURLAsync("**/login**");
        await Expect(Page.Locator("input[name='email']")).ToBeVisibleAsync();
    }

    [Test]
    public async Task LoginPage_ShowsDemoAccountHints()
    {
        await Page.GotoAsync(Url("/login"));
        await Expect(Page.Locator(".demo-tag").First).ToBeVisibleAsync();
        await Expect(Page.Locator(".demo-users")).ToContainTextAsync("admin@otech.edu");
    }

    [Test]
    public async Task Logout_RedirectsToLogin()
    {
        await LoginAsync(TestConfig.Users.Admin);
        await Page.GotoAsync(Url("/account/logout"));
        await Page.WaitForURLAsync("**/login");
        await Expect(Page.Locator("input[name='email']")).ToBeVisibleAsync();
    }
}
