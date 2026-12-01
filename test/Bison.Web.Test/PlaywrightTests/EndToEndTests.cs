using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
namespace PlayWrightTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class EndToEndTests : PageTest
{
    private Process _serverProcess;
    private string _email;

    [SetUp]
    public async Task Init()
    {
        _serverProcess = await MyEndToEndUtil.StartServer();
        _email = $"test_{Guid.NewGuid():N}@example.com"; // Fix!!
    }

    [TearDown]
    public async Task Cleanup()
    {
        _serverProcess?.Kill();
        _serverProcess?.Dispose();
    }

    [Test]
    public async Task RegisterNewUser()
    {
        // Opens page
        await Page.GotoAsync("http://localhost:5273/Identity/Account/Register");

        // Register with email and password
        await Page.GetByPlaceholder("name@example.com").FillAsync(_email);
        await Page.GetByPlaceholder("Password", new() {Exact = true }).FillAsync("test123");
        await Page.GetByPlaceholder("Confirm Password").FillAsync("test123");

        // Press register button
        await Page.GetByRole(AriaRole.Button, new() { Name = "Register" }).ClickAsync();

        // Expects the URL to contain intro.
        await Expect(Page).ToHaveURLAsync(new Regex("./Public"));
        
    }

}