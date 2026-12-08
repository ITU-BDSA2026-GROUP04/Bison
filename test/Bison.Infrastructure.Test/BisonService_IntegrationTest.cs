namespace Bison.Infrastructure.Test;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Bison.Infrastructure.Repositories;
using Models;
using Bison.Infrastructure.Services;
using System.Reflection;
using System.Net;
using Microsoft.VisualBasic;
using System.Runtime.Intrinsics.X86;
using System.Xml.XPath;
using System.Xml;
using System.ComponentModel.Design;
using System.ComponentModel;
using Xunit;

public class BisonServiceIntegrationTest : IDisposable
//Test that the BisonService and Repository integration works as intended
{
    private readonly SqliteConnection _connection;
    private readonly BisonDBContext _context;

    public BisonServiceIntegrationTest()
    //Runs before every test is run
    {   
        //Arrange
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>().UseSqlite(_connection).Options;
        _context = new BisonDBContext(options);

        _context.Database.EnsureCreated();
    }

    public void Dispose()
    //Runs after every test is run
    {
        //Ensures the database is disposed, so we start fresh in every test
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public void GetAllObservaions_returnsAllObservations()
    {   
        //Arrange

        //create Taxons
        var t1 = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"};
        var t2 = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"};
        var t3 = new Taxon{TaxonId = 3, dwc_TaxonID = "TESTID3"};


        _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"},
                              Taxon = t1, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")},
            new Observation { PostId = 2, Author = new Author{UserName = "Test Username2", XP = 30}, 
                              Taxon = t2, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2022-08-01 08:30:00")}, 
            new Observation { PostId = 3, Author = new Author{UserName = "Test Username3", XP = 100}, 
                              Taxon = t3, Text = "Test observation3", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")});
            _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observations = service.GetObservations();

        var observation1 = observations.ElementAt(0);
        var observation2 = observations.ElementAt(1);
        var observation3 = observations.ElementAt(2);

        //Assert
        //Check amount of observations returned is 3
        Assert.Equal(3,observations.Count());
        //Check observation1 is correct
        Assert.Equal("Test Username1",observation1.Author);
        Assert.Equal("Test observation1",observation1.Message);
        Assert.Equal("01/08/2021 08:30:00",observation1.Timestamp);
        Assert.Same(t1,observation1.Taxon);
        Assert.Equal(1,observation1.TaxonId);
        Assert.Equal(null,observation1.ImageURL);
        Assert.Equal("New Birdie",observation1.Level);
        Assert.Equal(1,observation1.PostId);

        //Check observation2 is correct
        Assert.Equal("Test Username2",observation2.Author);
        Assert.Equal("Test observation2",observation2.Message);
        Assert.Equal("01/08/2022 08:30:00",observation2.Timestamp);
        Assert.Same(t2,observation2.Taxon);
        Assert.Equal(2,observation2.TaxonId);
        Assert.Equal(null,observation2.ImageURL);
        Assert.Equal("Yabow",observation2.Level);
        Assert.Equal(2,observation2.PostId);

        //Check observation3 is correct
        Assert.Equal("Test Username3",observation3.Author);
        Assert.Equal("Test observation3",observation3.Message);
        Assert.Equal("01/08/2023 08:30:00",observation3.Timestamp);
        Assert.Same(t3,observation3.Taxon);
        Assert.Equal(3,observation3.TaxonId);
        Assert.Equal(null,observation3.ImageURL);
        Assert.Equal("Twitcher",observation3.Level);
        Assert.Equal(3,observation3.PostId);
    }

    [Fact]
    public void GetObservations_returnOnlyObservations()
    //Test that GetObservations only return observations, when there are also stored comments and proposal in db
    {
        //Arrange
        //Make observations
        var o1 = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};
        
        var o2 = new Observation { PostId = 2, Author = new Author{UserName = "Test Username2"}, 
                              Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"}, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2023-08-02 08:30:00")};

        //make comments
        var c1 = new Comment{PostId = 3, ObservationId = 1, Author = new Author{UserName = "Test Username3"}, Text = "comment",};
        var c2 = new Comment{PostId = 4, ObservationId = 2, Author = new Author{UserName = "Test Username4"}, Text = "comment",};
        
        //make proposals
        var p1 = new Proposal{PostId = 5, ObservationId = 1, Author = new Author{UserName = "Test Username5"}, Text = "proposal", Taxon = new Taxon{TaxonId = 3, dwc_TaxonID = "ID"}};
        var p2 = new Proposal{PostId = 6, ObservationId = 2, Author = new Author{UserName = "Test Username6"}, Text = "proposal", Taxon = new Taxon{TaxonId = 4, dwc_TaxonID = "ID"}};
        
        _context.Observations.Add(o1); _context.Observations.Add(o2);
        _context.Comments.Add(c1); _context.Comments.Add(c2);
        _context.Proposals.Add(p1); _context.Proposals.Add(p2);
        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observations = service.GetObservations();

        //Check that there are only two in the list
        Assert.Equal(2, observations.Count());

        //Check that it is observations
        Assert.Same("Test observation1",observations.ElementAt(0).Message); //Check that message fits, since we do not store the observation-object
        Assert.Same("Test observation2",observations.ElementAt(1).Message);
    }

    [Fact]

    public void GetObservations_returnsEmptyList()
    //Test that if there are no observations it just return an empty one and does not crash
    {   
        //Arrange
        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observations = service.GetObservations();

        //Assert
        Assert.Empty(observations);

        
    }

    [Fact]
    public void GetObservationFromAuthor_returnsCorrectObservations()
    //Test that observations from an Author is retrieved correctly, even with other authors and observations in the database
    {
        //create Taxons
        var t1 = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"};
        var t2 = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"};
        var t3 = new Taxon{TaxonId = 3, dwc_TaxonID = "TESTID3"};

        //create Authors
        var a1 = new Author{UserName = "Test Username1", XP = 20};
        var a2 = new Author{UserName = "Test Username2"};


        _context.Observations.AddRange(
            new Observation { PostId = 1, Author = a1,
                              Taxon = t1, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")},
            new Observation { PostId = 2, Author = a2, 
                              Taxon = t2, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2022-08-01 08:30:00")}, 
            new Observation { PostId = 3, Author = a1, 
                              Taxon = t3, Text = "Test observation3", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")});
            _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observations = service.GetObservationsFromAuthor("Test Username1");

        var observation1 = observations.ElementAt(0);
        var observation2 = observations.ElementAt(1);

        //Assert
        //Check amount of observations returned is 3
        Assert.Equal(2,observations.Count());
        //Check observation1 is correct
        Assert.Equal("Test Username1",observation1.Author);
        Assert.Equal("Test observation1",observation1.Message);
        Assert.Equal("01/08/2021 08:30:00",observation1.Timestamp);
        Assert.Same(t1,observation1.Taxon);
        Assert.Equal(1,observation1.TaxonId);
        Assert.Equal(null,observation1.ImageURL);
        Assert.Equal("Yabow",observation1.Level);
        Assert.Equal(1,observation1.PostId);

        //Check observation2 is correct
        Assert.Equal("Test Username1",observation2.Author);
        Assert.Equal("Test observation3",observation2.Message);
        Assert.Equal("01/08/2023 08:30:00",observation2.Timestamp);
        Assert.Same(t3,observation2.Taxon);
        Assert.Equal(3,observation2.TaxonId);
        Assert.Equal(null,observation2.ImageURL);
        Assert.Equal("Yabow",observation2.Level);
        Assert.Equal(3,observation2.PostId);

    }

    [Fact]
    public void GetObservationsFromAuthor_returnsEmptyListWhenAuthorDoesNotExist()
    //Test that if there are no author it just return an empty one and does not crash
    {   
        //Arrange
        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observations = service.GetObservationsFromAuthor("Test Username");

        //Assert
        Assert.Empty(observations);

        
    }

    [Fact]
    public void GetObservations_returnsEmptyListWhenNoPosts()
    //Test that if author has no Posts it returns empty list and does not crash
    {   
        //Arrange
        var a1 = new Author{UserName = "Test Username", XP = 20};

        _context.Authors.Add(a1);
        
        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observations = service.GetObservationsFromAuthor("Test Username");

        //Assert
        Assert.Empty(observations);

        
    }

    [Fact]
    public void GetObservations_returnsEmptyListWhenNoObservations()
    //Test that if author has no observations, but do have comment and proposals it returns empty list
    {   
        //Arrange
        var a = new Author{UserName = "Test Username", XP = 20};

        _context.Authors.Add(a);
        var o = new Observation{PostId = 1, Author = new Author{UserName = "u"}, Text = "obs", Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "ID"}};
        var c = new Comment{PostId = 2, ObservationId = 1, Author = a, Text = "comment",};
        var p = new Proposal{PostId = 3, ObservationId = 1, Author = a, Text = "proposal", Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "ID"}};
        
        _context.Observations.Add(o);
        _context.Comments.Add(c);
        _context.Proposals.Add(p);
        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observations = service.GetObservationsFromAuthor("Test Username");

        //Assert
        //Check there are no observations
        Assert.Empty(observations);

        //Check author does have post and comment
        Assert.Equal(2, a.Posts.Count);
        Assert.Contains(a.Posts, p => p.PostId == c.PostId);
        Assert.Contains(a.Posts, p => p.PostId == p.PostId);

        
    }

    [Fact]
    public void GetObservationDetailsById_returnCorrectData()
    //test that the correct data from the observation with comments and proposals
    {
        //Arrange

        //Make observation
        var o = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};

        //make comment
        var c = new Comment{PostId = 2, ObservationId = 1, Author = new Author{UserName = "Test Username2"}, Text = "comment",};
        
        //make proposal
        var p = new Proposal{PostId = 3, ObservationId = 1, Author = new Author{UserName = "Test Username3"}, Text = "proposal", Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "ID"}};
        
        _context.Observations.Add(o);
        _context.Comments.Add(c);
        _context.Proposals.Add(p);
        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

       //Act
       var observation = service.GetObservationDetailsById(1);
       var comment = observation.Comment.ElementAt(0);
       var proposal = observation.Proposals.ElementAt(0);

       //Assert

       //Check that observation has one comment and one proposal
       Assert.Equal(1,observation.Comment.Count());
       Assert.Equal(1,observation.Proposals.Count());

       //Check that observation data is correct
       Assert.Equal("Test Username1", observation.Author);
       Assert.Equal("Test observation1", observation.Message);
       Assert.Equal("01/08/2023 08:30:00", observation.Timestamp);
       Assert.Same(c,comment);
       Assert.Same(p,proposal);
       Assert.Equal("New Birdie", observation.Level);
       Assert.Equal(null, observation.ImageURL);

       //Check that comment data is correct
       Assert.Equal(2, comment.PostId);
       Assert.Equal(1, comment.ObservationId);
       Assert.Equal("Test Username2", comment.Author.UserName);
       Assert.Equal(2, comment.Author.Id);
       Assert.Equal("comment", comment.Text);

       //Check that proposal data is correct
       Assert.Equal(3, proposal.PostId);
       Assert.Equal(1, proposal.ObservationId);
       Assert.Equal("Test Username3", proposal.Author.UserName);
       Assert.Equal(3, proposal.Author.Id);
       Assert.Equal("proposal", proposal.Text);
       Assert.Equal(2, proposal.Taxon.TaxonId);
       Assert.Equal("ID", proposal.Taxon.dwc_TaxonID);
    }

    [Fact]
    public void GetObservationDetailsById_NoObservationReturnsNull()
    //test that if there are no observation it retirns null
    {
        //Arrange
        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observation = service.GetObservationDetailsById(1);

        //Assert
        Assert.Null(observation);
        
    }

    [Fact]
    public void GetObservationDetailsById_WrongIdReturnsNull()
    //test that if there we try and get an observation with a comment id it returns null and does not crash
    {
        //Arrange
        //Make observations
        var o = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1",};

        //make comments
        var c = new Comment{PostId = 2, ObservationId = 1, Author = new Author{UserName = "Test Username3"}, Text = "comment",};
        
        _context.Observations.Add(o);
        _context.Comments.Add(c);

        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var observation = service.GetObservationDetailsById(2);

        //Assert
        Assert.Null(observation);
        
    }

    [Fact]
    public void GetObservationDetailsById_ReturnIfNoCommentAndProposals()
    //Test that if observations with no comment and proposals exists it still returns correct data 
    {
        //Arrange

        //Make observation
        var o = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};

        
        _context.Observations.Add(o);
        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

       //Act
       var observation = service.GetObservationDetailsById(1);

       //Assert

       //Check that observation has no comments and proposals
       Assert.Empty(observation.Comment);
       Assert.Empty(observation.Proposals);

       //Check that observation data is correct
       Assert.Equal("Test Username1", observation.Author);
       Assert.Equal("Test observation1", observation.Message);
       Assert.Equal("01/08/2023 08:30:00", observation.Timestamp);
       Assert.Equal("New Birdie", observation.Level);
       Assert.Equal(null, observation.ImageURL);
        
    }

    [Fact]
    public void GetObservationDetailsById_ReturnIfNoObservationWithThatIdExists()
    //Test that if observations exists, but none with the input id it returns null 
    {
        //Arrange

        //Make observation
        var o = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};

        
        _context.Observations.Add(o);
        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

       //Act
       var observation = service.GetObservationDetailsById(2);

       //Assert
       Assert.Null(observation);
        
    }

    [Fact]
    public void GetObservationDetailsById_returnCorrectDataWithMultiplePostsStored()
    //test that the correct data from the observation with comments and proposals when multiple posts exists
    {
        //Arrange

        //Make observations
        var o1 = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};
        
        var o2 = new Observation { PostId = 2, Author = new Author{UserName = "Test Username2"}, 
                              Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"}, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2023-08-02 08:30:00")};

        //make comments
        var c1 = new Comment{PostId = 3, ObservationId = 1, Author = new Author{UserName = "Test Username3"}, Text = "comment",};
        var c2 = new Comment{PostId = 4, ObservationId = 2, Author = new Author{UserName = "Test Username4"}, Text = "comment",};
        
        //make proposals
        var p1 = new Proposal{PostId = 5, ObservationId = 1, Author = new Author{UserName = "Test Username5"}, Text = "proposal", Taxon = new Taxon{TaxonId = 3, dwc_TaxonID = "ID"}};
        var p2 = new Proposal{PostId = 6, ObservationId = 2, Author = new Author{UserName = "Test Username6"}, Text = "proposal", Taxon = new Taxon{TaxonId = 4, dwc_TaxonID = "ID"}};
        
        _context.Observations.Add(o1); _context.Observations.Add(o2);
        _context.Comments.Add(c1); _context.Comments.Add(c2);
        _context.Proposals.Add(p1); _context.Proposals.Add(p2);
        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

       //Act
       var observation = service.GetObservationDetailsById(1);
       var comment = observation.Comment.ElementAt(0);
       var proposal = observation.Proposals.ElementAt(0);

       //Assert

       //Check that observation has one comment and one proposal
       Assert.Equal(1,observation.Comment.Count());
       Assert.Equal(1,observation.Proposals.Count());

       //Check that observation data is correct
       Assert.Equal("Test Username1", observation.Author);
       Assert.Equal("Test observation1", observation.Message);
       Assert.Equal("01/08/2023 08:30:00", observation.Timestamp);
       Assert.Same(c1,comment);
       Assert.Same(p1,proposal);
       Assert.Equal("New Birdie", observation.Level);
       Assert.Equal(null, observation.ImageURL);
    }



    [Fact]
    public void GetFilteredObservations_ReturnsCorrectObservations()
    //Test that the correct observations gets returned when filtering by a taxon
    {
        //Arrange

        //Build Taxon hierarchy
        var t1 = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName = "root"};
        var t2 = new Taxon{TaxonId = 2, dwc_TaxonID = "ID2", VernacularName = "child", Parent = t1};
        var t3 = new Taxon{TaxonId = 3, dwc_TaxonID = "ID3", VernacularName = "child", Parent = t1};
        var t4 = new Taxon{TaxonId = 4, dwc_TaxonID = "ID4", VernacularName = "grandchild", Parent = t3};
        var t5 = new Taxon{TaxonId = 5, dwc_TaxonID = "ID5", VernacularName = "distinct"};
        var t6 = new Taxon{TaxonId = 6, dwc_TaxonID = "ID6", VernacularName = "grand-grandchild", Parent = t4};

        _context.Taxons.AddRange(new List<Taxon>{t1,t2,t3,t4,t5,t6});
        
        //Make observations with every taxon
        var o1 = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = t1, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};
        
        var o2 = new Observation { PostId = 2, Author = new Author{UserName = "Test Username2"}, 
                              Taxon = t2, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2023-08-02 08:30:00")};

        var o3 = new Observation { PostId = 3, Author = new Author{UserName = "Test Username3"}, 
                              Taxon = t3, Text = "Test observation3", 
                              TimeStamp = DateTime.Parse("2023-08-03 08:30:00")};
        
        var o4 = new Observation { PostId = 4, Author = new Author{UserName = "Test Username4"}, 
                              Taxon = t4, Text = "Test observation4", 
                              TimeStamp = DateTime.Parse("2023-08-04 08:30:00")};

        var o5 = new Observation { PostId = 5, Author = new Author{UserName = "Test Username5"}, 
                              Taxon = t5, Text = "Test observation5", 
                              TimeStamp = DateTime.Parse("2023-08-05 08:30:00")};
        
        var o6 = new Observation { PostId = 6, Author = new Author{UserName = "Test Username6"}, 
                              Taxon = t6, Text = "Test observation6", 
                              TimeStamp = DateTime.Parse("2023-08-06 08:30:00")};
        
        _context.Observations.AddRange(new List<Observation>{o1,o2,o3,o4,o5,o6});

        _context.SaveChanges();
        var service = new ObservationService(new PostRepository(_context));
        
        //Act
        var observations = service.GetFilteredObservations(1);

        var observation1 = observations.ElementAt(0);
        var observation2 = observations.ElementAt(1);
        var observation3 = observations.ElementAt(2);
        var observation4 = observations.ElementAt(3);
        var observation5 = observations.ElementAt(4);

        //Check that three observations get returned
        Assert.Equal(5,observations.Count());

        //Check that the observatiosn have the correct taxon
        Assert.Same(t1,observation1.Taxon);
        Assert.Same(t2,observation2.Taxon);
        Assert.Same(t3,observation3.Taxon);
        Assert.Same(t4,observation4.Taxon);
        Assert.Same(t6,observation5.Taxon);
    }

    [Fact]
    public void GetFilteredObservations_returnsEmptyListIfTaxonIsNull()
    //Test that the correct observations gets returned when filtering by a taxon
    {
        //Arrange
        var service = new ObservationService(new PostRepository(_context));
        
        //Act
        var observations = service.GetFilteredObservations(1);

        //Check that three observations get returned
        Assert.Empty(observations);
    }

    [Fact]
    public void createObservation_returnsCorrectObservation()
    {
        //Arrange
        var service = new ObservationService(new PostRepository(_context));

        var text = "observation";
        var user = "user";
        var taxonId = 1;
        var imageURL = "https://fastly.picsum.photos/id/237/200/300.jpg?hmac=TmmQSbShHz9CdQm0NkEjx1Dyh_Y984R9LpNrpvH2D_U";
        //Act
        service.createObservation(text,user,taxonId,imageURL);

        var observation = service.GetObservationDetailsById(1);

        //Assert
        //Check that observation data is correct
        Assert.Equal(user, observation.Author);
        Assert.Equal(text, observation.Message);
        Assert.Empty(observation.Comment);
        Assert.Empty(observation.Proposals);
        Assert.Equal("New Birdie", observation.Level);
        Assert.Equal(imageURL, observation.ImageURL);

    }

    [Fact]
    public void createComment_storesCorrectComment()
    //test that createComment stores the correct comment
    {
        //Arrange

        //Make observation for the comment
        var o = new Observation { PostId = 1, Author = new Author{UserName = "user", XP = 10}, 
                              Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};
        
        var service = new ObservationService(new PostRepository(_context));

        _context.Observations.Add(o);
        _context.SaveChanges();
        var text = "comment";
        var user = "user";
        var postId = 1;
        
        //Act
        service.createComment(postId, text,user);

        var observation = service.GetObservationDetailsById(1);
        var comment = observation.Comment.ElementAt(0);

        //Assert
        //Check that comment data is correct
        Assert.Equal(2, comment.PostId);
        Assert.Equal(text, comment.Text);
        Assert.Equal(1, observation.Comment.Count());
        Assert.Empty(observation.Proposals);
        Assert.Equal("New Birdie", comment.Author.Level);
        Assert.Equal(15, comment.Author.XP);

    }

    [Fact]
    public void createProposal_storesCorrectProposal()
    //test that createProposal stores the correct proposal
    {
        //Arrange

        //Make observation for the comment
        var o = new Observation { PostId = 1, Author = new Author{UserName = "user", XP = 10}, 
                              Text = "Test observation1", 
                              Taxon = new Taxon { TaxonId = 1, dwc_TaxonID = "ID1" },
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};
        
        var service = new ObservationService(new PostRepository(_context));

        _context.Observations.Add(o);
        _context.SaveChanges();
        
        var text = "comment";
        var user = "user";
        var postId = 1;
        var taxonid = 1;
        
        //Act
        service.createProposal(postId, text,user, taxonid);

        var observation = service.GetObservationDetailsById(1);
        var proposal = observation.Proposals.ElementAt(0);

        //Assert
        //Check that comment data is correct
        Assert.Equal(2, proposal.PostId);
        Assert.Equal(text, proposal.Text);
        Assert.Equal(1, observation.Proposals.Count());
        Assert.Empty(observation.Comment);
        Assert.Equal("New Birdie", proposal.Author.Level);
        Assert.Equal(15, proposal.Author.XP);
        Assert.Equal(taxonid, proposal.TaxonId);

    }

    [Fact]
    public void GetAllTaxons_returnCorrect()
    //Testing that the GetAllTaxons retrieve the correct data
    {
        //Arrange
        //make taxons
        var t1 = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName = "name1"};
        var t2 = new Taxon{TaxonId = 2, dwc_TaxonID = "ID2", VernacularName = null};
        var t3 = new Taxon{TaxonId = 3, dwc_TaxonID = "ID3", VernacularName = "name3"};
        var t4 = new Taxon{TaxonId = 4, dwc_TaxonID = "ID4", VernacularName = null};
        var t5 = new Taxon{TaxonId = 5, dwc_TaxonID = "ID5", VernacularName = "name5"};

        _context.Taxons.AddRange(new List<Taxon>{t1,t2,t3,t4,t5});

        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var taxons = service.GetAllTaxons();

        //Act
        var taxon1 = taxons.ElementAt(0);
        var taxon2 = taxons.ElementAt(1);
        var taxon3 = taxons.ElementAt(2);

        //Assert
        Assert.Equal(3,taxons.Count());

        //Check taxon with id 1 is there with correct data
        Assert.Equal(1,taxon1.TaxonId);
        Assert.Equal("ID1",taxon1.dwc_TaxonID);
        Assert.Equal("name1",taxon1.VernacularName);

        //Check taxon with id 3 is there with correct data
        Assert.Equal(3,taxon2.TaxonId);
        Assert.Equal("ID3",taxon2.dwc_TaxonID);
        Assert.Equal("name3",taxon2.VernacularName);

        //Check taxon with id 5 is there with correct data
        Assert.Equal(5,taxon3.TaxonId);
        Assert.Equal("ID5",taxon3.dwc_TaxonID);
        Assert.Equal("name5",taxon3.VernacularName);
    }

    [Fact]
    public void GetTaxonByName_returnsCorrect()
    //Testing that the GetAllTaxons retrieve the correct data
    {
        //Arrange
        //make taxons
        var t1 = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName = "name1"};

        _context.Taxons.Add(t1);

        _context.SaveChanges();

        var service = new ObservationService(new PostRepository(_context));

        //Act
        var taxonName = service.GetTaxonName(1);

        //Assert

        //Check taxon with id 1 is there with correct data
        Assert.Equal("name1",taxonName);
    }

    
}
