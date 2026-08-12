using OtechFlow.E2ETests.Helpers;

namespace OtechFlow.E2ETests.Tests;

[TestFixture]
public class NavigationTests : OtechTestBase
{
    [Test]
    public async Task Admin_SeesAllNavSections()
    {
        await LoginAsync(TestConfig.Users.Admin);
        await WaitForBlazorAsync();

        var nav = Page.Locator(".sidebar-nav");
        await Expect(nav).ToContainTextAsync("Dashboard");
        await Expect(nav).ToContainTextAsync("Submit Request");
        await Expect(nav).ToContainTextAsync("My Requests");
        await Expect(nav).ToContainTextAsync("Approval Queue");
        await Expect(nav).ToContainTextAsync("All Requests");
        await Expect(nav).ToContainTextAsync("Reports");
        await Expect(nav).ToContainTextAsync("Administration");
        await Expect(nav).ToContainTextAsync("Request Types");
        await Expect(nav).ToContainTextAsync("Departments");
        await Expect(nav).ToContainTextAsync("Users");
    }

    [Test]
    public async Task Requester_DoesNotSeeApprovalQueue()
    {
        await LoginAsync(TestConfig.Users.Requester);
        await WaitForBlazorAsync();

        var nav = Page.Locator(".sidebar-nav");
        await Expect(nav).ToContainTextAsync("Submit Request");
        await Expect(nav).ToContainTextAsync("My Requests");
        await Expect(nav.Locator("text=Approval Queue")).ToHaveCountAsync(0);
        await Expect(nav.Locator("text=Administration")).ToHaveCountAsync(0);
        await Expect(nav.Locator("text=Reports")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Approver_SeesApprovalQueue_NotAdminPanel()
    {
        await LoginAsync(TestConfig.Users.Approver);
        await WaitForBlazorAsync();

        var nav = Page.Locator(".sidebar-nav");
        await Expect(nav).ToContainTextAsync("Approval Queue");
        await Expect(nav.Locator("text=Administration")).ToHaveCountAsync(0);
        await Expect(nav.Locator("text=Users")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Manager_SeesReportsAndAllRequests_NotAdminPanel()
    {
        await LoginAsync(TestConfig.Users.Manager);
        await WaitForBlazorAsync();

        var nav = Page.Locator(".sidebar-nav");
        await Expect(nav).ToContainTextAsync("Reports");
        await Expect(nav).ToContainTextAsync("All Requests");
        await Expect(nav.Locator("text=Administration")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task UserCard_ShowsLoggedInUsersName()
    {
        await LoginAsync(TestConfig.Users.Admin);
        await WaitForBlazorAsync();

        await Expect(Page.Locator(".user-name")).ToContainTextAsync("Robert Kimball");
        await Expect(Page.Locator(".user-role")).ToContainTextAsync("Admin");
    }

    [Test]
    public async Task AdminPage_BlocksRequester()
    {
        await LoginAsync(TestConfig.Users.Requester);

        // Cookie auth returns 403 for authenticated users without the required role.
        // GotoAsync throws on non-2xx responses, so we catch and assert the page
        // does not contain admin content.
        try
        {
            await Page.GotoAsync(Url("/admin/users"));
        }
        catch (Microsoft.Playwright.PlaywrightException) { }

        await Expect(Page.Locator("h4", new() { HasTextString = "Users" })).Not.ToBeVisibleAsync();
    }
}
