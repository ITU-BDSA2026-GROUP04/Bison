using Microsoft.AspNetCore.Mvc.Testing;
using System.Diagnostics;
using CsvTest;
using System.Net;
using System.Net.Http.Json;
using HelpFunctions;
using System.Net.Http.Headers;



public class EndToEndTest: IClassFixture<WebApplicationFactory<ProgramDB>>
{
    private readonly WebApplicationFactory<ProgramDB> _fixture;
    public EndToEndTest(
        WebApplicationFactory<ProgramDB> fixture)
    {
        _fixture = fixture;
    }

    public HttpClient makeHTTPClient()
    {
       
       HttpClient client = _fixture.CreateClient(); 

       return client;
    }




    [Fact]
    //Add an observation and check that the terminal output is correct
    public  async Task ObserveAndCheckOutput()
    {   
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        //Make taxon tree, since it is used in buildRoot
        Tree tree = new Tree();
        tree.create();

        //Use observe command in program
        var exitCode = CLIapp.CLIapp.buildRoot(client,"observe Test Observation TestLocation".Split(' '), tree);
       
        
        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);

        //Check that the output in terminal is correct when confirming the observation stored
        Assert.Contains("Observation: \"Test Observation\" recorded at TestLocation", output.ToString());

       
    }

    public async Task ReadObservations()
    {
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        //Make taxon tree, since it is used in buildRoot
        Tree tree = new Tree();
        tree.create();
        
        //Store observation manually
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        HttpResponseMessage response1 = await client.PostAsJsonAsync("observation", new Observation(1, "TestUser",timestamp, "Test Observation", "TestLocation"));
        output = new StringWriter();
        Console.SetOut(output);

        //Read observations in the database
        var exitCode = CLIapp.CLIapp.buildRoot(client,"read".Split(' '), tree);

        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);
        
        //Check that the program returns the correct observation
        Assert.Contains("TestUser", output.ToString());
        Assert.Contains("Test Observation at TestLocation", output.ToString());
    }
}

