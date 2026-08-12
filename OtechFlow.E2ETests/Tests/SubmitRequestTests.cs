using OtechFlow.E2ETests.Helpers;

namespace OtechFlow.E2ETests.Tests;

[TestFixture]
public class SubmitRequestTests : OtechTestBase
{
    [SetUp]
    public async Task SetUp()
    {
        await LoginAsync(TestConfig.Users.Requester);
        await Page.GotoAsync(Url("/submit-request"));
        await WaitForBlazorAsync();
    }

    [Test]
    public async Task SubmitRequest_PageLoads_WithForm()
    {
        await Expect(Page.Locator("h4")).ToContainTextAsync("Submit a Request");
        await Expect(Page.Locator("input[placeholder*='title']").Or(
              Page.Locator("input[placeholder*='Title']"))).ToBeVisibleAsync();
    }

    [Test]
    public async Task SubmitRequest_EmptySubmit_ShowsValidationErrors()
    {
        await Page.ClickAsync("button[type='submit']");
        await WaitForBlazorAsync();

        // Blazor validation messages should appear
        var validationMessages = Page.Locator(".validation-message, [class*='text-danger']");
        Assert.That(await validationMessages.CountAsync(), Is.GreaterThan(0));
    }

    [Test]
    public async Task SubmitRequest_ValidForm_ShowsSuccessMessage()
    {
        // Fill in the form
        await Page.FillAsync("input[placeholder*='itle']", "E2E Test Request — Playwright");
        await Page.SelectOptionAsync("select", new[] { new Microsoft.Playwright.SelectOptionValue { Index = 1 } });

        // Fill description
        await Page.FillAsync("textarea", "This is an automated test request submitted by Playwright. It verifies the full submit flow works correctly.");

        await Page.ClickAsync("button[type='submit']");
        await WaitForBlazorAsync();

        // Success state should show the request number
        var success = Page.Locator(".alert-success");
        await Expect(success).ToBeVisibleAsync(new() { Timeout = 10_000 });
        await Expect(success).ToContainTextAsync("REQ-");
    }

    [Test]
    public async Task SubmitRequest_Success_RequestAppearsInMyRequests()
    {
        var uniqueTitle = $"E2E Playwright Test {DateTime.Now:HHmmss}";

        await Page.FillAsync("input[placeholder*='itle']", uniqueTitle);
        await Page.SelectOptionAsync("select", new[] { new Microsoft.Playwright.SelectOptionValue { Index = 1 } });
        await Page.FillAsync("textarea", "Automated test request for My Requests verification.");

        await Page.ClickAsync("button[type='submit']");
        await Page.WaitForSelectorAsync(".alert-success", new() { Timeout = 10_000 });

        // Navigate to My Requests and verify it's there
        await Page.GotoAsync(Url("/my-requests"));
        await WaitForBlazorAsync();

        await Expect(Page.Locator($"text={uniqueTitle}")).ToBeVisibleAsync();
    }
}
