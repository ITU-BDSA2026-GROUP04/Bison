namespace BisonTest;

using System;
using SimpleDB;
using HelpFunctions;
using System.Net; 

[TestClass]
public class UnitTest
{
    //From https://www.nocture.dk/2013/05/21/csharp-unit-testing-classes-with-httpclient-dependence-using-autofixture/
    public class FakeHttpMessageHandler : HttpMessageHandler 
{ 
    private HttpResponseMessage response; 

    public FakeHttpMessageHandler(HttpResponseMessage response) 
    { 
        this.response = response; 
    } 

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) 
    { 
        var responseTask = new TaskCompletionSource<HttpResponseMessage>();
        responseTask.SetResult(response);

        return responseTask.Task;
    } 
}
    // cd test/BisonTest
    // dotnet test
    [Fact]

    public void TestInstanceCalledMultipleTimesStillReturnsSameReference() {
        // Arrange & Act
        var obsDbInstance1 = CSVDatabase<Observation>.Instance;
        var obsDbInstance2 = CSVDatabase<Observation>.Instance;

        // Assert
        Assert.Same(obsDbInstance1, obsDbInstance2);
    }


    [Fact]
    public void TestObservationStoresCorrectData() {
        // Arrange
        int id = 1;
        string Author = "Test Author";
        long Timestamp = 17000;
        string Message = "Test Message";
        string Location = "Test Location";

        // Act
        var observation = new Observation(id, Author, Timestamp, Message, Location);

        // Assert
        Assert.Equal(1, observation.Id);
        Assert.Equal("Test Author", observation.Author);
        Assert.Equal(17000, observation.Timestamp);
        Assert.Equal("Test Message", observation.Message);
        Assert.Equal("Test Location", observation.Location);
    }

    [Fact]
    public void TestCommentStoresCorrectData() {
        // Arrange
        int id = 1;
        string Author = "Test Author";
        long Timestamp = 17000;
        string message = "Test Message";

        // Act
        var comment = new Comment(id, Author, message, Timestamp);

        // Assert
        Assert.Equal(1, comment.ObservationId);
        Assert.Equal("Test Author", comment.Author);
        Assert.Equal(17000, comment.Timestamp);
        Assert.Equal("Test Message", comment.Message);
    }

    [Fact]
    public void TestProposalStoresCorrectData() {
        // Arrange
        int id = 1;
        string Author = "Test Author";
        long Timestamp = 17000;
        string TaxonId = "Test TaxonId";

        // Act
        var proposal = new Proposal(id, Author, Timestamp, TaxonId);

        // Assert
        Assert.Equal(1, proposal.ObservationId);
        Assert.Equal("Test Author", proposal.Author);
        Assert.Equal(17000, proposal.Timestamp);
        Assert.Equal("Test TaxonId", proposal.TaxonId);
    }
   

    [Fact]
    public void TestUnixTimestampCorrectConversion() {
        // Arrange
        long unixTimestamp = 1789553872;

        // Act
        string formatteddate = UserInterface.FormattedUnixTime(unixTimestamp);
        

        // Assert
        Assert.True("09/16/26 10:17:52" == formatteddate);
    }

    [Fact]

    public void TaxonRetrieveSuperTaxon()
    //Test that the taxon stores the correct super-taxon in the tree
    {
       Tree tree = new Tree();
       tree.create();
       
       Taxon taxon = tree.taxonMap["MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea"];
       string superId = tree.taxonMap["MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea"].getSuper().taxonId;

       Assert.Equal("MSTSNM:Arter:7f9ef9f3-f785-ea11-aa77-501ac539d1ea", superId);

    }

    [Fact]
    public void TaxonRetrieveByIDandVernacularName(){
       Tree tree = new Tree();
       tree.create();
       
       Taxon taxon1 = tree.taxonMap["MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea"];
       Taxon taxon2 = tree.taxonMap["Sølvhejre"];

       Assert.Same(taxon1, taxon2);

    }

    

    }



