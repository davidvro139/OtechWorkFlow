using OtechFlow.E2ETests.Helpers;

namespace OtechFlow.E2ETests.Tests;

[TestFixture]
public class DashboardTests : OtechTestBase
{
    [SetUp]
    public async Task SetUp() => await LoginAsync(TestConfig.Users.Admin);

    [Test]
    public async Task Dashboard_ShowsFiveStatCards()
    {
        await WaitForBlazorAsync();
        var cards = Page.Locator(".stat-card");
        Assert.That(await cards.CountAsync(), Is.EqualTo(5));
    }

    [Test]
    public async Task Dashboard_StatCards_HaveNumericValues()
    {
        await WaitForBlazorAsync();

        var values = await Page.Locator(".stat-value").AllInnerTextsAsync();
        Assert.That(values, Is.Not.Empty);

        foreach (var val in values)
            Assert.That(val.Trim(), Does.Match(@"[\d.]+"));
    }

    [Test]
    public async Task Dashboard_ShowsStatusBreakdown()
    {
        await WaitForBlazorAsync();
        await Expect(Page.Locator(".progress").First).ToBeVisibleAsync();
    }

    [Test]
    public async Task Dashboard_ShowsDepartmentTable_ForAdmin()
    {
        await WaitForBlazorAsync();

        // Department breakdown table is visible for admin/manager
        await Expect(Page.Locator("text=Requests by Department")).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Information Technology")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Dashboard_ShowsRecentActivity()
    {
        await WaitForBlazorAsync();
        await Expect(Page.Locator("text=Recent Activity")).ToBeVisibleAsync();

        // At least one request row should be visible
        var rows = Page.Locator("table tbody tr");
        Assert.That(await rows.CountAsync(), Is.GreaterThan(0));
    }

    [Test]
    public async Task Dashboard_Requester_DoesNotSeeDepartmentTable()
    {
        await Page.GotoAsync($"{TestConfig.BaseUrl}/account/logout");
        await LoginAsync(TestConfig.Users.Requester);
        await WaitForBlazorAsync();

        await Expect(Page.Locator("text=Requests by Department")).ToHaveCountAsync(0);
    }
}
