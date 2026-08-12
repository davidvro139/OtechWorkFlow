using OtechFlow.E2ETests.Helpers;

namespace OtechFlow.E2ETests.Tests;

[TestFixture]
public class ApprovalQueueTests : OtechTestBase
{
    [SetUp]
    public async Task SetUp()
    {
        await LoginAsync(TestConfig.Users.Approver);
        await Page.GotoAsync(Url("/approval-queue"));
        await WaitForBlazorAsync();
    }

    [Test]
    public async Task ApprovalQueue_ShowsPendingRequests()
    {
        var rows = Page.Locator("table tbody tr");
        Assert.That(await rows.CountAsync(), Is.GreaterThan(0));
    }

    [Test]
    public async Task ApprovalQueue_ShowsPendingBadge()
    {
        var badge = Page.Locator(".badge.bg-primary.fs-6");
        await Expect(badge).ToBeVisibleAsync();

        var text = await badge.InnerTextAsync();
        Assert.That(int.TryParse(text.Replace("pending", "").Trim(), out _), Is.True,
            "Badge should contain a number");
    }

    [Test]
    public async Task ApprovalQueue_ColumnHeaders_AreClickable()
    {
        var headers = Page.Locator("th.sort-header");
        Assert.That(await headers.CountAsync(), Is.GreaterThan(0));
    }

    [Test]
    public async Task ApprovalQueue_ClickTitle_SortsAscending()
    {
        var titleHeader = Page.Locator("th.sort-header", new() { HasTextString = "Title" });
        await titleHeader.ClickAsync();
        await WaitForBlazorAsync();

        // Active sort header should show the up chevron
        await Expect(titleHeader).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sort-active"));
        await Expect(titleHeader.Locator("i")).ToHaveClassAsync(
            new System.Text.RegularExpressions.Regex("bi-chevron-up"));
    }

    [Test]
    public async Task ApprovalQueue_ClickTitleTwice_ReversesSort()
    {
        var titleHeader = Page.Locator("th.sort-header", new() { HasTextString = "Title" });
        await titleHeader.ClickAsync();
        await WaitForBlazorAsync();
        await titleHeader.ClickAsync();
        await WaitForBlazorAsync();

        await Expect(titleHeader.Locator("i")).ToHaveClassAsync(
            new System.Text.RegularExpressions.Regex("bi-chevron-down"));
    }

    [Test]
    public async Task ApprovalQueue_ClickPriority_SortsByPriority()
    {
        var priorityHeader = Page.Locator("th.sort-header", new() { HasTextString = "Priority" });
        await priorityHeader.ClickAsync();
        await WaitForBlazorAsync();

        await Expect(priorityHeader).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sort-active"));
    }

    [Test]
    public async Task ApprovalQueue_ReviewButton_NavigatesToRequestDetail()
    {
        var firstReviewBtn = Page.Locator("a.btn-primary", new() { HasTextString = "Review" }).First;
        await firstReviewBtn.ClickAsync();

        await Page.WaitForURLAsync("**/request/**");
        await Expect(Page.Locator("h4")).ToBeVisibleAsync();
    }
}
