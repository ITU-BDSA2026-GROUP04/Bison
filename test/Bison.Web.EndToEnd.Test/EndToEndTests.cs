using System.Diagnostics;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using PlaywrightTests;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.Repositories;
using Deque.AxeCore.Playwright;
using Deque.AxeCore.Commons;
namespace PlayWrightTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class EndToEndTests : PageTest
{
    private Process _serverProcess;
    private string _testDbPath = ""; 
    private string _testEmail;

    [SetUp]
    public async Task Init()
    {
        _testDbPath = Path.Combine(Path.GetTempPath(), $"bison_test_{Guid.NewGuid():N}.db"); // sets our test database path
        _serverProcess = await MyEndToEndUtil.StartServer(_testDbPath);
        _testEmail = $"test_{Guid.NewGuid():N}@example.com"; // Fix!!
    }

    [TearDown]
    public async Task Cleanup()
    {
        if (_serverProcess != null)
        {
            _serverProcess.Kill(entireProcessTree: true);
            await _serverProcess.WaitForExitAsync(); 
            _serverProcess.Dispose();
        }

        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        File.Delete(_testDbPath);
    }

    private BisonDBContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite($"Data Source={_testDbPath}") // same file as server process uses
            .Options;
        return new BisonDBContext(options);
        
    }

    [Test]
    public async Task CompleteUserJourneySimulation()
    {
        await RegisterNewUser();
        await UserCanLogOut();
        await UserCanLogIn();
        await UserCanPostObservation();
        await UserCanSeeTheSeededExampleData();
        await UserCanCommentOnObservation("Cool Bird", "New Birdie");
        await UserGetsXP();
        await UserCanCommentOnObservation("Coolest Bird!", "Yabow");
        await UserLevelsUp();
    }

    
    public async Task RegisterNewUser()
    {
        // Navigation: Opens Register page
        await Page.GotoAsync($"{MyEndToEndUtil.BaseURL}/Identity/Account/Register");    // Same as: "http://localhost:5273/Identity/Account/Register"

        // Register with email and password
        await Page.GetByLabel("Email").FillAsync(_testEmail);
        await Page.GetByLabel("Password", new() {Exact = true }).FillAsync("test123");
        await Page.GetByLabel("Confirm Password").FillAsync("test123");

        // Press register button
        await Page.GetByRole(AriaRole.Button, new() { Name = "Register" }).ClickAsync();

        // After registering the user is logged in and is sent to the public timeline
        await Expect(Page).ToHaveURLAsync($"{MyEndToEndUtil.BaseURL}/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = $"Logout [{_testEmail}]" })).ToBeVisibleAsync(); // Checks that the user can now see a Logout button
        await CheckForAccesibilityViolations();

        await using (var db = CreateDbContext())
        {
            Assert.That(await db.Users.AnyAsync(u => u.Email == _testEmail), Is.True); 
        }
    }

    public async Task UserCanLogOut()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = $"Logout [{_testEmail}]" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync($"{MyEndToEndUtil.BaseURL}/Identity/Account/Logout");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Click here to Logout" }).ClickAsync();
        await Expect(Page.GetByText("You have successfully logged")).ToBeVisibleAsync();
    }

     public async Task UserCanLogIn()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync($"{MyEndToEndUtil.BaseURL}/Identity/Account/Login");

        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync(_testEmail);
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("test123");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();

        await Expect(Page).ToHaveURLAsync($"{MyEndToEndUtil.BaseURL}/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = $"Logout [{_testEmail}]" })).ToBeVisibleAsync();
    }

    public async Task UserCanPostObservation()
    {
        // User is already logged in. Now we check if the Observations form show up
        await Expect(Page.Locator("form")).ToBeVisibleAsync(); // Maybe put in test before this one

        // Create an observation on a "TestBird" with selected taxon as "Brun sule" (41) and share it
        await Page.Locator("#Text").FillAsync("TestBird");
        await Page.Locator("#TaxonId").SelectOptionAsync(new[] { "41" });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Share" }).ClickAsync();

        // Go to "My Observations"-page
        await Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" }).ClickAsync();

        // Check that the observation is stored in "My Observations"
        await Expect(Page.Locator("#messagelist")).ToContainTextAsync(_testEmail);
        await Expect(Page.Locator("#messagelist")).ToContainTextAsync("TestBird");
        await Expect(Page.Locator("#messagelist")).ToContainTextAsync("Brun sule");

        await CheckForAccesibilityViolations();

        // Checks that it is actually stored in the database as well
        await using (var db = CreateDbContext())
        {
            var obs = await db.Observations.Include(o => o.Author)
                .SingleAsync(o => o.Text == "TestBird");
            Assert.That(obs.Author.Email, Is.EqualTo(_testEmail));
            Assert.That(obs.TaxonId, Is.EqualTo(41));
        }

    }
    public async Task UserCanSeeTheSeededExampleData()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Public Observations" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Grey heron standing still in" })).ToBeVisibleAsync();

    }

    public async Task UserCanCommentOnObservation(string commentText, string expectedLevel)
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Public Observations" }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Grey heron standing still in" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync($"{MyEndToEndUtil.BaseURL}/ob/1");

        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Comment..." }).FillAsync(commentText);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Comment" }).ClickAsync();

        var locatorComment = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = commentText });
        await Expect(locatorComment).ToContainTextAsync($"{_testEmail} ({expectedLevel})");

        await using (var db = CreateDbContext())
        {
            var com = await db.Comments.Include(com => com.Author)
                .SingleAsync(com => com.Text == commentText);
            Assert.That(com.Author.Email, Is.EqualTo(_testEmail));
            Assert.That(com.ObservationId , Is.EqualTo(1));
        }
    }

    public async Task UserGetsXP()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "About Me" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync($"{MyEndToEndUtil.BaseURL}/aboutme");

        await Expect(Page.GetByRole(AriaRole.Rowgroup)).ToContainTextAsync(_testEmail); // Check that the Personal Information matches the email
        await Expect(Page.Locator("body")).ToContainTextAsync("My Observations (1)"); // Check that there is exactly 1 observation
        await Expect(Page.Locator("body")).ToContainTextAsync("My Comments (1)");

        await Expect(Page.Locator("span")).ToContainTextAsync("15 / 20 XP"); // Check that the User XP = 15 
        await Page.GetByRole(AriaRole.Cell, new() { Name = "New Birdie" }).ClickAsync();
        
    }

    public async Task UserLevelsUp()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "About Me" }).ClickAsync();
        
        await Expect(Page.Locator("span")).ToContainTextAsync("20 / 50 XP");
        await Page.GetByRole(AriaRole.Cell, new() { Name = "Yabow" }).ClickAsync();

    }

    private async Task CheckForAccesibilityViolations()
    {
        var options = new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions
            {
                Type = "tag",
                Values = new List<string> {"wcag2a", "wcag2aa"}
            }
        };

        var results = await Page.RunAxe(options);
        Assert.That(results.Violations, Is.Empty,
            string.Join("\n", results.Violations.Select(v => $"{v.Id}: {v.Help}")));
    }


}