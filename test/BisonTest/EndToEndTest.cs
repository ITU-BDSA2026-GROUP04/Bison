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
        //Arrange
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        //Act
        //Use observe command in program
        var exitCode = CLIapp.CLIapp.buildRoot(client,"observe Test Observation TestLocation".Split(' '));
       
        //Assert
        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);

        //Check that the output in terminal is correct when confirming the observation stored
        Assert.Contains("Observation: \"Test Observation\" recorded at TestLocation", output.ToString());

       
    }

    [Fact]
    public async Task ReadObservations()
    {   
        //Arrange
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        //Act
        //Store observation manually
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        HttpResponseMessage response1 = await client.PostAsJsonAsync("observation", new Observation(1, "TestUser",timestamp, "Test Observation", "TestLocation"));
        output = new StringWriter();
        Console.SetOut(output);

        //Read observations in the database
        var exitCode = CLIapp.CLIapp.buildRoot(client,"read".Split(' '));

        //Assert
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
        //Arrange
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        //Act
        //Store observation with id 1, otherwise program would output that there exists no observation
        await client.PostAsJsonAsync("observation", new Observation(1, "TestUser",DateTimeOffset.UtcNow.ToUnixTimeSeconds(), "Test Observation", "TestLocation"));
        //Make proposal observations in the database
        var exitCode = CLIapp.CLIapp.buildRoot(client,"propose TaxonID 1".Split(' '));

        //Retrieve stored proposals
        IEnumerable<Proposal> proposals = await client.GetFromJsonAsync<IEnumerable<Proposal>>($"proposals?id={1}");

        //Assert
        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);
    
        
        //Check that the program says no such taxonID exists
        Assert.Contains("There exists no Taxon with this id", output.ToString());

        //Check that it was not stored in the database
        Assert.Empty(proposals);
        

      
    }

    [Fact]
    public async Task ProposalInvalidObservationID()
    //Test that if observation id does not exist, then the program outputs that message
    {   
        //Arrange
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
        
        //Check that the program says no such observation exists
        Assert.Contains("There exists no observation with this ", output.ToString());

        //Check that the proposal was not stored
        Assert.Empty(proposals);
        
    }

    [Fact]
    public async Task commentInvalidObservationID()
    //Test that if observation id does not exist, then the program outputs that message
    {   
        //Arrange
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);
        
        //Make comment observations in the database
        var exitCode = CLIapp.CLIapp.buildRoot(client,new string[]{"comment", "saw one too", "1"});

        //Retrieve comments from database
        IEnumerable<Comment> comments = await client.GetFromJsonAsync<IEnumerable<Comment>>($"comments?id={1}");

        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);
        
        //Check that the program says no such observation exists
        Assert.Contains("There exists no observation with this ", output.ToString());

        //Check that the proposal was not stored
        Assert.Empty(comments);
        
    }

    [Fact]
    public async Task observationsWithLocationFilteredCorrectly()
    //Getting observation with a specific location only gets observations with that location 
    {
        //Arrange
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);
        
        //Act
        //Make observations with different locations in the database
        await client.PostAsJsonAsync("observation", new Observation(1, "User1",DateTimeOffset.UtcNow.ToUnixTimeSeconds(), "Observation1", "Location0"));
        await client.PostAsJsonAsync("observation", new Observation(1, "User2",DateTimeOffset.UtcNow.ToUnixTimeSeconds(), "Observation2", "Location2"));
        await client.PostAsJsonAsync("observation", new Observation(1, "User3",DateTimeOffset.UtcNow.ToUnixTimeSeconds(), "Observation3", "Location0"));
        await client.PostAsJsonAsync("observation", new Observation(1, "User4",DateTimeOffset.UtcNow.ToUnixTimeSeconds(), "Observation4", "Location4"));
        await client.PostAsJsonAsync("observation", new Observation(1, "User5",DateTimeOffset.UtcNow.ToUnixTimeSeconds(), "Observation5", "Location0"));

        //Make location command to filter by Location0
        var exitCode = CLIapp.CLIapp.buildRoot(client,new string[]{"location", "Location0"});

        //Assert
        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);
        
        //Check that the program prints observation with Location 0
        Assert.Contains("Observation1", output.ToString());
        Assert.Contains("Observation3", output.ToString());
        Assert.Contains("Observation5", output.ToString());

        //Check that the program prints users to observation with Location0
        Assert.Contains("User1", output.ToString());
        Assert.Contains("User3", output.ToString());
        Assert.Contains("User5", output.ToString());

        //Check that the program prints Location0
        Assert.Contains("Location0",output.ToString());

        //Check that observations without Location0 is not printed
        Assert.DoesNotContain("Observation2",output.ToString());
        Assert.DoesNotContain("Observation4",output.ToString());

        //Check that the users to observations without Location0
        Assert.DoesNotContain("User2",output.ToString());
        Assert.DoesNotContain("User4",output.ToString());

        //Check that the other locations are not printed
        Assert.DoesNotContain("Location2",output.ToString());
        Assert.DoesNotContain("Location4",output.ToString());

       
        
    }

    [Fact]
    public async Task observationsWithNoSuchLocation()
    //Trying to get observations where no one has this location results in a message that says so
    {
        //Arrange
        //Reset all databases 
        HelpFunction.resetDatabases();

        //Make HTTP client
        HttpClient client = _fixture.CreateClient(); 

        //Make stringwriter so we can read the output of the program
        var output = new StringWriter();
        Console.SetOut(output);

        //Make location command to filter by Location0
        var exitCode = CLIapp.CLIapp.buildRoot(client,new string[]{"location", "TestLocation"});

        //Assert
        //Check that exit code is 0, it means the run succeeded
        Assert.True(exitCode == 0);

        //Check that no observations with this location is printed correctly
        Assert.Contains("There exists no observation with this location", output.ToString());
    }

}

