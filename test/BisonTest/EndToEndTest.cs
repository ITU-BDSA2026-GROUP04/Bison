using Microsoft.AspNetCore.Mvc.Testing;
using System.Diagnostics;
using CsvTest;
using System.Net;
using System.Net.Http.Json;
using HelpFunctions;
using System.Net.Http.Headers;

//Both E2E classes are in this collection, so they run sequentially instead of parallel
//This ensured that access to the test database does not overlap
[Collection("EndToEndTest")]

public class EndToEndTest: IClassFixture<WebApplicationFactory<ProgramDB>>
{
    private readonly WebApplicationFactory<ProgramDB> _fixture;
    public EndToEndTest(
        WebApplicationFactory<ProgramDB> fixture)
    {
        _fixture = fixture;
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

        //Use observe command in program
        var exitCode = CLIapp.CLIapp.buildRoot(client,"observe Test Observation TestLocation".Split(' '));
       
        
        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);

        //Check that the output in terminal is correct when confirming the observation stored
        Assert.Contains("Observation: \"Test Observation\" recorded at TestLocation", output.ToString());

       
    }

    [Fact]
    public async Task ReadObservations()
    {
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        
        //Store observation manually
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        HttpResponseMessage response1 = await client.PostAsJsonAsync("observation", new Observation(1, "TestUser",timestamp, "Test Observation", "TestLocation"));
        output = new StringWriter();
        Console.SetOut(output);

        //Read observations in the database
        var exitCode = CLIapp.CLIapp.buildRoot(client,"read".Split(' '));

        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);
        
        //Check that the program returns the correct observation
        Assert.Contains("TestUser", output.ToString());
        Assert.Contains("Test Observation at TestLocation", output.ToString());
    }
    
    [Fact]
    public async Task ProposalInvalidTaxonID()
    //Tests that if a proposal is made with invalid taxon id, the program outputs that
    {
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        //Store observation with id 1, otherwise program would output that there exists no observation
        await client.PostAsJsonAsync("observation", new Observation(1, "TestUser",DateTimeOffset.UtcNow.ToUnixTimeSeconds(), "Test Observation", "TestLocation"));
        //Make proposal observations in the database
        var exitCode = CLIapp.CLIapp.buildRoot(client,"propose TaxonID 1".Split(' '));

        //Retrieve stored comments
        IEnumerable<Comment> comments = await client.GetFromJsonAsync<IEnumerable<Comment>>($"comments?id={1}");

        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);
    
        
        //Check that the program says no such taxonID exists
        Assert.Contains("There exists no Taxon with this id", output.ToString());

        //Check that it was not stored in the database
        Assert.True(comments.Count() == 0);
        

      
    }

    [Fact]
    public async Task ProposalInvalidObservationID()
    //Test that if observation id does not exist, then the program outputs that message
    {
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);
        
        //Make proposal observations in the database
        var exitCode = CLIapp.CLIapp.buildRoot(client,"propose MSTSNM:Arter:cb487af6-7074-427a-a7cb-b20900a28376 1".Split(' '));

        //Retrieve proposals from database
        IEnumerable<Proposal> proposals = await client.GetFromJsonAsync<IEnumerable<Proposal>>($"proposals?id={1}");

        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);
        
        //Check that the program says no such taxonID exists
        Assert.Contains("There exists no observation with this ", output.ToString());

        //Check that the proposal was not stored
        Assert.True(proposals.Count() == 0);
        
    }
}

