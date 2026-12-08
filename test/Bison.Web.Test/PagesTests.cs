using Microsoft.AspNetCore.Mvc.Testing;

namespace Bison.Web.Test;

// Starts the real web app in memory and sends GET requests to it.
// It uses its own temporary database so the real bison.db is not touched.
public class PagesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PagesTests(WebApplicationFactory<Program> factory)
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"bison-test-{Guid.NewGuid()}.db");

        _client = factory
            .WithWebHostBuilder(builder =>
                builder.UseSetting("ConnectionStrings:BisonDbConnection", $"Data Source={dbPath}"))
            .CreateClient();
    }

    [Fact]
    public async Task PublicTimeline_Shows_Observations()
    {
        // Act
        var response = await _client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Contains("Public Observations", html);
        Assert.Contains("Grey heron standing still in the reeds at the lake.", html);
    }

    [Fact]
    public async Task UserTimeline_Shows_Only_That_Authors_Observations()
    {
        // Act
        var response = await _client.GetAsync("/obs/Roger Histand");
        var html = await response.Content.ReadAsStringAsync();

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Contains("Grey heron standing still in the reeds at the lake.", html);           // Roger's
        Assert.DoesNotContain("Flock of about 40 cormorants drying their wings on the pier.", html); // Luanna's
    }
}
