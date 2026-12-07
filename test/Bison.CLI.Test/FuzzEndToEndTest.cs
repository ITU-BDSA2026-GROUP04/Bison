using Microsoft.AspNetCore.Mvc.Testing;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using HelpFunctions;
using System.Net.Http.Headers;
using Microsoft.Net.Http.Headers;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Diagnostics;

//Both E2E classes are in this collection, so they run sequentially instead of parallel
//This ensured that access to the test database does not overlap
[Collection("EndToEndTest")]

public class FuzzEndToEndTest : IClassFixture<WebApplicationFactory<ProgramDB>>

{
    private readonly WebApplicationFactory<ProgramDB> _fixture;

    private static Random random = new Random();
    private List<Observation> expectedObservationsStored = new List<Observation>();
    private List<Comment> expectedCommentsStored = new List<Comment>();

    private List<Proposal> expectedProposalsStored = new List<Proposal>();
    private HashSet<int> observationIdsThatExist = new HashSet<int>();

    private List<Comment> actualStoredComments = new List<Comment>();
    private List<Proposal> actualStoredProposals = new List<Proposal>();

    Tree tree = new Tree();
    
    public FuzzEndToEndTest(
        WebApplicationFactory<ProgramDB> fixture)
    {
        _fixture = fixture;
    }

     [Fact]
    public async Task FuzzEndToEnd()

    {   
        //Arrange + Act
        HelpFunction.resetDatabases();

        HttpClient client = _fixture.CreateClient();

        await generateAndPostObservations(client);
        await generateAndPostComments(client);
        await generateAndPostProposals(client);

        IEnumerable<Observation>? actualStoredObservations = await client.GetFromJsonAsync<IEnumerable<Observation>>("observations");
        //retrieve all stored comments and proposals and put them in the actualStored-lists
        await setAllStoredComments(client);
        await setAllStoredProposals(client);

        //Sort both expected and actual comment- and proposals-lists by id and then author so we can easily compare
        await sortObservations((List<Observation>) actualStoredObservations);
        await sortComments();
        await sortProposals();

        //Assert
        //Check that the number of expected and actual stored posts are correcnt
        Assert.Equal(expectedObservationsStored.Count(), actualStoredObservations.Count());
        Assert.Equal(expectedCommentsStored.Count(), actualStoredComments.Count());
        Assert.Equal(expectedProposalsStored.Count(), actualStoredProposals.Count());


        for(int i = 0; i <actualStoredObservations.Count(); i++)
        {   
            //Check that every expected observation matches the actual observation
            Assert.Equivalent(expectedObservationsStored.ElementAt(i),actualStoredObservations.ElementAt(i));
        }
        for(int i = 0; i < actualStoredComments.Count(); i++)
        {   
            //Check that every expected comment matches the actual comment
            Assert.Equivalent(expectedCommentsStored.ElementAt(i), actualStoredComments.ElementAt(i));
        }

        for(int i = 0; i < actualStoredProposals.Count(); i++)
        {   
            //Check that every expected comment matches the actual comment
            Assert.Equivalent(expectedProposalsStored.ElementAt(i), actualStoredProposals.ElementAt(i));
        }

    }


    private List<string> Authors()
    {
        return new List<string> { "Anna", "Bo", "Carl", "David", "Elisa", "Fiona", "Gustav", "Helge", "Irina", "Justin" };
    }

    private List<string> Locations()
    {
        return new List<string> { "ITU", "DRByen", "Amagerbro", "Kastrup", "Amager-fællede", "Kalvebod-fællede", "Christianshavn", "Sydhavn", "Amager-strand", "Øresund" };
    }

    private List<string> TaxonIds()
    //Create a list of both valid and invalid taxonIds
    {
        tree.create();
        //Add the valid taxon ids to a list
        var TaxonIds = new List<string>(tree.taxonMap.Keys);
        for(int i = 1; i <= 20; i++)
        {
            //Add 20 invalid taxonIds to the list
            TaxonIds.Add("TaxonId" + i);
        }

        return TaxonIds;
    }


    public static string RandomString()
    //From https://stackoverflow.com/questions/1344221/how-can-i-generate-random-alphanumeric-strings
    {
        var length = random.Next(1000);
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private async Task generateAndPostObservations(HttpClient client)
    {
        //Make random observations with id starting from 1 (since this is how the id works normally too)
        for (int i = 1; i <= 25; i++)
        {
            Observation obs = new Observation(i,
            Authors().ElementAt(random.Next(10)), //random author
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(), //random timestamp
            RandomString(), //random message
            Locations().ElementAt(random.Next(10))); //random location

            await client.PostAsJsonAsync("observation", obs);
            expectedObservationsStored.Add(obs);
            observationIdsThatExist.Add(i);
        }

    }

    private async Task generateAndPostComments(HttpClient client)
    {
        //Make random comments with id from 1-5 to ensure some are valid
        for (int i = 1; i <= 5; i++)
        {
            Comment com = new Comment(i,
            Authors().ElementAt(random.Next(0,Authors().Count())), //random author , //random timestamp
            RandomString(), //random message
            DateTimeOffset.UtcNow.ToUnixTimeSeconds()); //random timestamp

            await client.PostAsJsonAsync("comment", com);
            expectedCommentsStored.Add(com); //store since we know observations with id 1-5 exist
        }

        //Make the rest of random comment with random id's
        for (int i = 6; i <= 25; i++)
        {
            int obsId = random.Next(0,50);
            Comment com = new Comment(obsId,
            Authors().ElementAt(random.Next(0,Authors().Count())), //random author , //random timestamp
            RandomString(), //random message
            DateTimeOffset.UtcNow.ToUnixTimeSeconds()); //random timestamp

            await client.PostAsJsonAsync("comment", com);
            if (observationIdsThatExist.Contains(obsId))
            {
                expectedCommentsStored.Add(com);
            }
        }
    }

    private async Task generateAndPostProposals(HttpClient client)
    {
        tree.create();
        //Make random proposals with id from 1-5 to ensure some are valid
        for(int i = 1; i <=5; i++)
        {   
            var ValidTaxonId = tree.taxonMap.Keys.ElementAt(random.Next(tree.taxonMap.Keys.Count()));
            Proposal pro = new Proposal(i,
            Authors().ElementAt(random.Next(10)), //random author
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(), //timestamp
            ValidTaxonId); //Random taxonId

            await client.PostAsJsonAsync("proposal", pro);
            expectedProposalsStored.Add(pro); //store since we know observations with id 1-5 exist and taxonId is valid
        }

        //Make the rest of random comment with random id's
        for(int i = 6; i <= 25; i++)
        {
            int obsId = random.Next(50);
            var TaxonId = TaxonIds().ElementAt(random.Next(TaxonIds().Count()));
            Proposal pro = new Proposal(obsId,
            Authors().ElementAt(random.Next(10)), //random author
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(), //timestamp
            TaxonId); //Random taxonId

            await client.PostAsJsonAsync("proposal", pro);
            if(observationIdsThatExist.Contains(obsId) && tree.exists(TaxonId)){
                expectedProposalsStored.Add(pro); 
            }
        }
    }

   
    private async Task setAllStoredComments(HttpClient client)
    {
        List<Comment> comments = new List<Comment>();

        for(int i = 0; i < 50; i++)
        {   
            var responseComments = await client.GetFromJsonAsync<IEnumerable<Comment>>($"comments?id={i}");
            comments.AddRange(responseComments);
        }

        foreach(var c in comments)
        {
            actualStoredComments.Add(c);
        }

    
    }

    private async Task setAllStoredProposals(HttpClient client)
    {
        List<Proposal> proposals = new List<Proposal>();

        for(int i = 0; i < 50; i++)
        {   
            IEnumerable<Proposal> responseProposals = await client.GetFromJsonAsync<IEnumerable<Proposal>>($"proposals?id={i}");
            proposals.AddRange(responseProposals);
        }

        foreach(var p in proposals)
        {
            actualStoredProposals.Add(p);
        }

    
    }

    private async Task sortComments()
    {
        actualStoredComments.Sort((a, b) => {var r = a.ObservationId.CompareTo(b.ObservationId);
                                            if(r==0) r = a.Author.CompareTo(b.Author);
                                            if(r==0) r = a.Message.CompareTo(b.Message);
                                            if(r==0) r = a.Timestamp.CompareTo(b.Timestamp);
                                            return r;});
        expectedCommentsStored.Sort((a, b) => {var r = a.ObservationId.CompareTo(b.ObservationId);
                                            if(r==0) r = a.Author.CompareTo(b.Author);
                                            if(r==0) r = a.Message.CompareTo(b.Message);
                                            if(r==0) r = a.Timestamp.CompareTo(b.Timestamp);
                                            return r;});
    }

    private async Task sortProposals()
    {
        actualStoredProposals.Sort((a, b) => {var r = a.ObservationId.CompareTo(b.ObservationId);
                                            if(r==0) r = a.Author.CompareTo(b.Author);
                                            if(r==0) r = a.TaxonId.CompareTo(b.TaxonId);
                                            if(r==0) r = a.Timestamp.CompareTo(b.Timestamp);
                                            return r;});
        expectedProposalsStored.Sort((a, b) => {var r = a.ObservationId.CompareTo(b.ObservationId);
                                            if(r==0) r = a.Author.CompareTo(b.Author);
                                            if(r==0) r = a.TaxonId.CompareTo(b.TaxonId);
                                            if(r==0) r = a.Timestamp.CompareTo(b.Timestamp);
                                            return r;});
    }

    private async Task sortObservations(List<Observation> list)
    {
        list.Sort((a, b) => {var r = a.Id.CompareTo(b.Id);
                                            if(r==0) r = a.Author.CompareTo(b.Author);
                                            if(r==0) r = a.Message.CompareTo(b.Message);
                                            if(r==0) r = a.Timestamp.CompareTo(b.Timestamp);
                                            return r;});
        expectedObservationsStored.Sort((a, b) => {var r = a.Id.CompareTo(b.Id);
                                            if(r==0) r = a.Author.CompareTo(b.Author);
                                            if(r==0) r = a.Message.CompareTo(b.Message);
                                            if(r==0) r = a.Timestamp.CompareTo(b.Timestamp);
                                            return r;});
    }

    





}

