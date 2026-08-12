using OtechFlow.E2ETests.Helpers;

namespace OtechFlow.E2ETests.Tests;

[TestFixture]
public class ApprovalFlowTests : OtechTestBase
{
    [SetUp]
    public async Task SetUp() => await LoginAsync(TestConfig.Users.Approver);

    [Test]
    public async Task RequestDetail_Approver_SeesActionPanel()
    {
        await Page.GotoAsync(Url("/approval-queue"));
        await WaitForBlazorAsync();

        // Click the first Review button
        await Page.Locator("a.btn-primary", new() { HasTextString = "Review" }).First.ClickAsync();
        await WaitForBlazorAsync();

        // Action panel should be visible
        await Expect(Page.Locator(".card-header.bg-primary.text-white")).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Take Action")).ToBeVisibleAsync();
    }

    [Test]
    public async Task RequestDetail_Requester_DoesNotSeeActionPanel()
    {
        await Page.GotoAsync(Url("/account/logout"));
        await LoginAsync(TestConfig.Users.Requester);

        await Page.GotoAsync(Url("/my-requests"));
        await WaitForBlazorAsync();

        // Click the first request
        await Page.Locator("a.btn.btn-sm.btn-outline-secondary", new() { HasTextString = "View" }).First.ClickAsync();
        await WaitForBlazorAsync();

        await Expect(Page.Locator("text=Take Action")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task ApprovalFlow_Reject_WithoutComment_ShowsError()
    {
        await Page.GotoAsync(Url("/approval-queue"));
        await WaitForBlazorAsync();

        await Page.Locator("a.btn-primary", new() { HasTextString = "Review" }).First.ClickAsync();
        await WaitForBlazorAsync();

        // Wait for the interactive component to be fully loaded
        await Page.Locator("button", new() { HasTextString = "Submit Action" }).WaitForAsync();

        // Select Reject from the action dropdown
        var actionSelect = Page.Locator("select.form-select").First;
        await actionSelect.SelectOptionAsync("Rejected");
        await WaitForBlazorAsync();

        // Submit without a comment
        await Page.Locator("button", new() { HasTextString = "Submit Action" }).ClickAsync();
        await WaitForBlazorAsync();

        // Should show a validation error (comment required for reject)
        await Expect(Page.Locator(".alert-danger")).ToBeVisibleAsync();
        await Expect(Page.Locator(".alert-danger")).ToContainTextAsync("comment is required");
    }

    [Test]
    public async Task ApprovalFlow_RequestMoreInfo_RequiresComment()
    {
        await Page.GotoAsync(Url("/approval-queue"));
        await WaitForBlazorAsync();

        await Page.Locator("a.btn-primary", new() { HasTextString = "Review" }).First.ClickAsync();
        await WaitForBlazorAsync();

        await Page.Locator("button", new() { HasTextString = "Submit Action" }).WaitForAsync();

        var actionSelect = Page.Locator("select.form-select").First;
        await actionSelect.SelectOptionAsync("Needs More Information");
        await WaitForBlazorAsync();

        await Page.Locator("button", new() { HasTextString = "Submit Action" }).ClickAsync();
        await WaitForBlazorAsync();

        await Expect(Page.Locator(".alert-danger")).ToBeVisibleAsync();
        await Expect(Page.Locator(".alert-danger")).ToContainTextAsync("comment is required");
    }

    [Test]
    public async Task ApprovalFlow_Approve_UpdatesStatusAndRecordsHistory()
    {
        // Submit a fresh request as requester so there's always something to approve
        var uniqueTitle = $"E2E Approve Test {DateTime.Now:HHmmss}";
        await Page.GotoAsync(Url("/account/logout"));
        await LoginAsync(TestConfig.Users.Requester);
        await Page.GotoAsync(Url("/submit-request"));
        await WaitForBlazorAsync();
        await Page.FillAsync("input[placeholder*='itle']", uniqueTitle);
        await Page.SelectOptionAsync("select", new[] { new Microsoft.Playwright.SelectOptionValue { Index = 1 } });
        await Page.FillAsync("textarea", "Automated E2E test request for approval flow verification.");
        await Page.ClickAsync("button[type='submit']");
        await Page.WaitForSelectorAsync(".alert-success", new() { Timeout = 10_000 });

        // Switch back to approver
        await Page.GotoAsync(Url("/account/logout"));
        await LoginAsync(TestConfig.Users.Approver);

        await Page.GotoAsync(Url("/approval-queue"));
        await WaitForBlazorAsync();

        // Find the freshly submitted request row
        var reviewBtn = Page.Locator("tr")
            .Filter(new() { HasText = uniqueTitle })
            .Locator("a.btn-primary");
        await reviewBtn.ClickAsync(new() { Timeout = 15_000 });
        await WaitForBlazorAsync();

        await Page.Locator("button", new() { HasTextString = "Submit Action" }).WaitForAsync();

        // Select Approve
        var actionSelect = Page.Locator("select.form-select").First;
        await actionSelect.SelectOptionAsync("Approved");

        // Add optional comment
        await Page.Locator("textarea").Last.FillAsync("Reviewed and approved via Playwright E2E test.");

        // Submit
        await Page.Locator("button", new() { HasTextString = "Submit Action" }).ClickAsync();
        await WaitForBlazorAsync();

        // Success message should appear
        await Expect(Page.Locator(".alert-success")).ToBeVisibleAsync(new() { Timeout = 10_000 });

        // Status badge should now show Approved
        await Expect(Page.Locator(".badge.bg-success").First).ToBeVisibleAsync();

        // Approval history should contain the Approved action
        await Expect(Page.Locator("text=Approved").Last).ToBeVisibleAsync();
    }
}
