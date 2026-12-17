using System.Diagnostics;

namespace PlaywrightTests;

public static class MyEndToEndUtil
{
    public const string BaseURL = "http://localhost:5273";

    public static async Task<Process> StartServer(string dbPath) 
    {
        var process = new Process();                    // Week 3, slide 23

        process.StartInfo.FileName = "dotnet";
        process.StartInfo.Arguments = $"run --project src/Bison.Web --urls {BaseURL}";    // Tells dotnet what to run
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.WorkingDirectory = "../../../../../";              // If test folders are adjusted, this needs to be adjusted to reach repo root
        
        process.StartInfo.Environment["ConnectionStrings__BisonDbConnection"] = $"Data Source={dbPath}"; 
        process.Start();

        await WaitForServerIsUp();
        return process;
    }

    private static async Task WaitForServerIsUp() // Ask server for front page.. Evt. add for loop where it waits for some time before exception
    {
        
        using var client = new HttpClient(); 
        for (var i = 0; i < 60; i++) 
        {
            try {
                var response = await client.GetAsync(BaseURL);
                if (response.IsSuccessStatusCode) return;
            }
            catch (HttpRequestException)
            {
                // Server not listening yet, tries again after the delay below should print??
            }
            await Task.Delay(1000);
        }
        throw new Exception("Bison did not start within 60 seconds");

    }
}