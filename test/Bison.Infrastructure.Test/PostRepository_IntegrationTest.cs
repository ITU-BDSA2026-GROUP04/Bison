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
using Xunit;


public class PostRepositoryIntegrationTest : IDisposable
//Test that the repostory and database integration works as intented
{
    private readonly SqliteConnection _connection;
    private readonly BisonDBContext _context;
    private readonly PostRepository _repository;
    public PostRepositoryIntegrationTest()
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
    public void GetAllObservations()
    //Test all stored observatiosn get retrieved correctly
    {   
            //Act
            _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")},
            new Observation { PostId = 2, Author = new Author{UserName = "Test Username2"}, 
                              Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"}, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2022-08-01 08:30:00")},
            new Observation { PostId = 3, Author = new Author{UserName = "Test Username3"}, 
                              Taxon = new Taxon{TaxonId = 3, dwc_TaxonID = "TESTID3"}, Text = "Test observation3", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")});
            _context.SaveChanges();
    
            var repository = new PostRepository(_context);
            var observations = repository.GetAllObservations(1);
            var observation1 = observations.ElementAt(0);
            var observation2 = observations.ElementAt(1);
            var observation3 = observations.ElementAt(2);
            
            //Assert

            //Check observation1 is correct
            Assert.NotNull(observation1);
            Assert.Equal(1, observation1.PostId);
            Assert.Equal("Test Username1", observation1.Author.UserName);
            Assert.Equal(1, observation1.Taxon.TaxonId);
            Assert.Equal("TESTID1", observation1.Taxon.dwc_TaxonID);
            Assert.Equal("Test observation1", observation1.Text);
            Assert.Equal(DateTime.Parse("2021-08-01 08:30:00"), observation1.TimeStamp);

            //Check observation2 is correct
            Assert.NotNull(observation2);
            Assert.Equal(2, observation2.PostId);
            Assert.Equal("Test Username2", observation2.Author.UserName);
            Assert.Equal(2, observation2.Taxon.TaxonId);
            Assert.Equal("TESTID2", observation2.Taxon.dwc_TaxonID);
            Assert.Equal("Test observation2", observation2.Text);
            Assert.Equal(DateTime.Parse("2022-08-01 08:30:00"), observation2.TimeStamp);

            //Check observation3 is correct
            Assert.NotNull(observation3);
            Assert.Equal(3, observation3.PostId);
            Assert.Equal("Test Username3", observation3.Author.UserName);
            Assert.Equal(3, observation3.Taxon.TaxonId);
            Assert.Equal("TESTID3", observation3.Taxon.dwc_TaxonID);
            Assert.Equal("Test observation3", observation3.Text);
            Assert.Equal(DateTime.Parse("2023-08-01 08:30:00"), observation3.TimeStamp);
        

    }

    [Fact]
    public void createAndRetrieveObservation()
    //Test that the createObservation creates and stores an observation correctly
    {
        //Arrange
        var text = "Test text";
        var authorName = "Test author";
        var taxonId = 1;

         _context.Taxons.AddRange(
            new Taxon { TaxonId = 2, dwc_TaxonID = "TESTID"}
        );

        var repository = new PostRepository(_context);



        //Act
        repository.createObservation(text, authorName,2);

        var observations = repository.GetAllObservations(1);
        var observation = observations.ElementAt(0);

        //Assert
        Assert.Equal(1,observation.PostId);
        Assert.Equal("Test text", observation.Text);
        Assert.Equal("Test author", observation.Author.UserName);
        Assert.Equal(1, observation.Author.Id);
        Assert.Equal(2, observation.Taxon.TaxonId);
        Assert.Null(observation.ImageURL);
    
    }

    [Fact]
    public void createAndRetrieveComment()
    //Test that the createComment creates and stores a comment correctly
    {   
        //Arrange
        var observationId = "1";
        var text = "test comment";
        var authorName = "Test comment author";
        var repository = new PostRepository(_context);

        //Make observation and author that comment uses
        _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")}
        );

        _context.Authors.AddRange(
            new Author { Id = 2, UserName = "Test comment author"}
        );

        
        _context.SaveChanges();
        

        //Act
        repository.createComment(1,text,authorName);

        var observations = repository.GetAllObservations(1);
        var observation = observations.ElementAt(0);
        var comment = observation.Comments.ElementAt(0);

        //Assert
        //Check the observation is correct
        Assert.NotNull(observation);
        Assert.Equal(1, observation.PostId);
        Assert.Equal("Test Username1", observation.Author.UserName);
        Assert.Equal(1, observation.Taxon.TaxonId);
        Assert.Equal("TESTID1", observation.Taxon.dwc_TaxonID);
        Assert.Equal("Test observation1", observation.Text);
        Assert.Equal(DateTime.Parse("2021-08-01 08:30:00"), observation.TimeStamp);

        //Check the comment is correct
        Assert.Equal("test comment", comment.Text);
        Assert.Equal("Test comment author", comment.Author.UserName);
        Assert.Equal(2, comment.Author.Id);
    
    }

   [Fact]
    public void createAndRetrieveProposal()
    //Test that the createProposal creates and stores a proposal correctly
    {   
        //Arrange
        var observationId = "1";
        var text = "test proposal";
        var authorName = "Test proposal author";
        var repository = new PostRepository(_context);

        //make observation and author that proposal uses
        _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")}
        );

        _context.Authors.AddRange(
            new Author { Id = 2, UserName = "Test proposal author"}
        );

        _context.Taxons.Add(new Taxon { TaxonId = 2, dwc_TaxonID = "TESTID2" });

        _context.SaveChanges();

        //Act
        repository.createProposal(1,text,authorName,2);

        var observations = repository.GetAllObservations(1);
        var observation = observations.ElementAt(0);
        var proposal = observation.Proposals.ElementAt(0);

        //Assert
        //Check the observation is correct
        Assert.NotNull(observation);
        Assert.Equal(1, observation.PostId);
        Assert.Equal("Test Username1", observation.Author.UserName);
        Assert.Equal(1, observation.Taxon.TaxonId);
        Assert.Equal("TESTID1", observation.Taxon.dwc_TaxonID);
        Assert.Equal("Test observation1", observation.Text);
        Assert.Equal(DateTime.Parse("2021-08-01 08:30:00"), observation.TimeStamp);

        //Check the proposal is correct
        Assert.Equal("test proposal", proposal.Text);
        Assert.Equal("Test proposal author", proposal.Author.UserName);
        Assert.Equal(2, proposal.Author.Id);
        Assert.Equal(2, _context.Proposals.AsNoTracking().Single().TaxonId);
    
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(99999)]
    public void CreateProposal_InvalidTaxonDoesNotStoreOrGiveXP(int taxonId)
    {
        //Arrange
        var author = new Author { UserName = "author", XP = 10 };
        var observation = new Observation
        {
            Author = author,
            Text = "Test observation",
            Taxon = new Taxon { TaxonId = 1, dwc_TaxonID = "TESTID1" }
        };
        _context.Observations.Add(observation);
        _context.SaveChanges();
        var repository = new PostRepository(_context);

        //Act
        var exception = Assert.Throws<ArgumentException>(() =>
            repository.createProposal(observation.PostId, "Test proposal", "author", taxonId));

        //Assert
        Assert.Equal("taxonId", exception.ParamName);
        Assert.Empty(_context.Proposals);
        Assert.Equal(10, author.XP);

        //A later save must not persist a reward from the rejected proposal.
        _context.SaveChanges();
        _context.ChangeTracker.Clear();
        Assert.Empty(_context.Proposals);
        Assert.Equal(10, _context.Authors.Single().XP);
    }

    [Fact]
    public void returnsEmptyListWhenNoValues()
    {
        var repository = new PostRepository(_context);
        var observations = repository.GetAllObservations();
        var observationsByAuthor = repository.GetByAuthor("test");

        Assert.Empty(observations);
        Assert.Empty(observationsByAuthor);
    }

    [Fact]
    public void returnsNullWhenNoValue()
    {
        var repository = new PostRepository(_context);
        var observationById = repository.GetById(1);
        var taxonById = repository.GetTaxonById(1);

        Assert.Null(observationById);
        Assert.Null(taxonById);
    }

    [Fact]
    public void correctCommentsAreRetrieved()
    {   
        //Arrange
        //Make observations and different comments on the observations
        _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")},
            new Observation { PostId = 2, Author = new Author{UserName = "Test Username2"}, 
                              Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"}, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2022-08-01 08:30:00")},
            new Observation { PostId = 3, Author = new Author{UserName = "Test Username3"}, 
                              Taxon = new Taxon{TaxonId = 3, dwc_TaxonID = "TESTID3"}, Text = "Test observation3", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")});

        _context.Comments.AddRange(
        new Comment { PostId = 4, ObservationId = 1, Author = new Author{UserName = "Test Username4"}, 
                            Text = "Test comment 1", 
                            TimeStamp = DateTime.Parse("2023-08-01 08:30:00")},
        new Comment { PostId = 5, ObservationId = 2, Author = new Author{UserName = "Test Username5"}, 
                            Text = "Test comment 2", TimeStamp = DateTime.Parse("2023-08-01 09:30:00")},
        new Comment { PostId = 6, ObservationId = 1, Author = new Author{UserName = "Test Username6"}, 
                            Text = "Test comment 3", TimeStamp = DateTime.Parse("2023-08-01 10:30:00")});
        
        _context.SaveChanges();

        var repository = new PostRepository(_context);

        //Act
        var observations = repository.GetAllObservations();
        var observation1 = observations.ElementAt(0);
        var firstCommentTo1 = observation1.Comments.ElementAt(0);
        var secondCommentTo1 = observation1.Comments.ElementAt(1);

        var observation2 = observations.ElementAt(1);
        var commentTo2 = observation2.Comments.ElementAt(0);

        var observation3 = observations.ElementAt(2);

        //Assert
        //test comments to observation 1

        //firstComment
        Assert.Equal(2,observation1.Comments.Count()); //amount of comments should be 2
        Assert.Equal(1,firstCommentTo1.ObservationId);
        Assert.Equal(4,firstCommentTo1.PostId);
        Assert.Equal("Test comment 1",firstCommentTo1.Text);
        Assert.Equal("Test Username4",firstCommentTo1.Author.UserName);
        Assert.Equal(DateTime.Parse("2023-08-01 08:30:00"),firstCommentTo1.TimeStamp);

        //Second comment
        Assert.Equal(1,secondCommentTo1.ObservationId);
        Assert.Equal(6,secondCommentTo1.PostId);
        Assert.Equal("Test comment 3",secondCommentTo1.Text);
        Assert.Equal("Test Username6",secondCommentTo1.Author.UserName);
        Assert.Equal(DateTime.Parse("2023-08-01 10:30:00"),secondCommentTo1.TimeStamp);

        //Test comment to observation 2
        Assert.Equal(2,observation1.Comments.Count()); //amount of comments should be 2
        Assert.Equal(2,commentTo2.ObservationId);
        Assert.Equal(5,commentTo2.PostId);
        Assert.Equal("Test comment 2",commentTo2.Text);
        Assert.Equal("Test Username5",commentTo2.Author.UserName);
        Assert.Equal(DateTime.Parse("2023-08-01 09:30:00"),commentTo2.TimeStamp);

        
        //test comments to observation 3
        Assert.Empty(observation3.Comments); //amount of comments should be 0

    }

    [Fact]
    public void correctProposalsAreRetrieved()
    {   
        //Arrange
        //Make observations and different proposals on the observations
        _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")},
            new Observation { PostId = 2, Author = new Author{UserName = "Test Username2"}, 
                              Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"}, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2022-08-01 08:30:00")},
            new Observation { PostId = 3, Author = new Author{UserName = "Test Username3"}, 
                              Taxon = new Taxon{TaxonId = 3, dwc_TaxonID = "TESTID3"}, Text = "Test observation3", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")});

        _context.Proposals.AddRange(
           
        new Proposal { PostId = 4, ObservationId = 1, Author = new Author{UserName = "Test Username4"}, 
                            Text = "Test proposal 1", Taxon = new Taxon{TaxonId = 4, dwc_TaxonID = "TaxonId4"},
                            TimeStamp = DateTime.Parse("2023-08-01 08:30:00")},
        new Proposal { PostId = 5, ObservationId = 2, Author = new Author{UserName = "Test Username5"}, 
                            Text = "Test proposal 2", Taxon = new Taxon{TaxonId = 5, dwc_TaxonID = "TaxonId5"},
                            TimeStamp = DateTime.Parse("2023-08-01 09:30:00")},
        new Proposal { PostId = 6, ObservationId = 1, Author = new Author{UserName = "Test Username6"}, 
                            Text = "Test proposal 3", Taxon = new Taxon{TaxonId = 6, dwc_TaxonID = "TaxonId6"},
                            TimeStamp = DateTime.Parse("2023-08-01 10:30:00")});
        
        _context.SaveChanges();

        var repository = new PostRepository(_context);

        //Act
        var observations = repository.GetAllObservations();
        var observation1 = observations.ElementAt(0);
        var firstProposalTo1 = observation1.Proposals.ElementAt(0);
        var secondProposalTo1 = observation1.Proposals.ElementAt(1);

        var observation2 = observations.ElementAt(1);
        var ProposalTo2 = observation2.Proposals.ElementAt(0);

        var observation3 = observations.ElementAt(2);

        //Assert

        //test proposals to observation 1
        //First proposal
        Assert.Equal(2,observation1.Proposals.Count()); //amount of proposals should be 2
        Assert.Equal(1,firstProposalTo1.ObservationId);
        Assert.Equal(4,firstProposalTo1.PostId);
        Assert.Equal("Test proposal 1",firstProposalTo1.Text);
        Assert.Equal("Test Username4",firstProposalTo1.Author.UserName);
        Assert.Equal(4,firstProposalTo1.Taxon.TaxonId);
        Assert.Equal("TaxonId4",firstProposalTo1.Taxon.dwc_TaxonID);
        Assert.Equal(DateTime.Parse("2023-08-01 08:30:00"),firstProposalTo1.TimeStamp);

        //Second proposal
        Assert.Equal(1,secondProposalTo1.ObservationId);
        Assert.Equal(6,secondProposalTo1.PostId);
        Assert.Equal("Test proposal 3",secondProposalTo1.Text);
        Assert.Equal("Test Username6",secondProposalTo1.Author.UserName);
        Assert.Equal(6,secondProposalTo1.Taxon.TaxonId);
        Assert.Equal("TaxonId6",secondProposalTo1.Taxon.dwc_TaxonID);
        Assert.Equal(DateTime.Parse("2023-08-01 10:30:00"),secondProposalTo1.TimeStamp);

        //Test proposal to observation 2
        Assert.Equal(2,observation1.Proposals.Count()); //amount of proposals should be 2
        Assert.Equal(2,ProposalTo2.ObservationId);
        Assert.Equal(5,ProposalTo2.PostId);
        Assert.Equal("Test proposal 2",ProposalTo2.Text);
        Assert.Equal("Test Username5",ProposalTo2.Author.UserName);
        Assert.Equal(5,ProposalTo2.Taxon.TaxonId);
        Assert.Equal("TaxonId5",ProposalTo2.Taxon.dwc_TaxonID);
        Assert.Equal(DateTime.Parse("2023-08-01 09:30:00"),ProposalTo2.TimeStamp);

        
        //test proposals to observation 3
        Assert.Empty(observation3.Comments); //amount of proposals should be 0

    }

    [Fact]
    public void GetByAuthorFiltersCorrectly()
    //Test that if there are multiple observations with different authors it retrieves the correct one with correct data
    {      
        //Arrange
        //Create Authors
        var a1 = new Author() { Id = 1, UserName = "Author1", Email = "author1@mail.com", Posts = new List<Post>() };
        var a2 = new Author() { Id = 2, UserName = "Author2", Email = "author2@mail.com", Posts = new List<Post>() };
        var a3 = new Author() { Id = 3, UserName = "Author3", Email = "author3@mail.com", Posts = new List<Post>() };

        //Create Observations
        var o1 = new Observation { PostId = 1, Author = a1, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, 
                              Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")};
        var o2 = new Observation { PostId = 2, Author = a3, 
                              Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"}, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2022-08-01 08:30:00")};
        var o3 = new Observation { PostId = 3, Author = a1, 
                              Taxon = new Taxon{TaxonId = 3, dwc_TaxonID = "TESTID3"}, Text = "Test observation3", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")};

        //Add posts to Author
        a1.Posts.Add(o1); a1.Posts.Add(o3);
        a3.Posts.Add(o2);

        //Store in database
        _context.Authors.AddRange(new List<Author>(){a1,a2,a3});
        _context.Observations.AddRange(new List<Observation>(){o1,o2,o3});

        _context.SaveChanges();

        var repository = new PostRepository(_context);

        //Act
        var obsByAuthor1 = repository.GetByAuthor("Author1");
        var obsByAuthor2 = repository.GetByAuthor("Author2");
        var obsByAuthor3 = repository.GetByAuthor("Author3");

        //Assert
        //Check Author1 has correct observations
        Assert.Equal(2,obsByAuthor1.Count()); //Author1 should have 2 observations
        Assert.Same(o1,obsByAuthor1.ElementAt(0)); //First observation should be o1
            //Check o1 is correct
            Assert.Equal(1,obsByAuthor1.ElementAt(0).PostId);
            Assert.Same(a1,obsByAuthor1.ElementAt(0).Author);
            Assert.Equal("Author1",obsByAuthor1.ElementAt(0).Author.UserName);
            Assert.Equal("author1@mail.com",obsByAuthor1.ElementAt(0).Author.Email);
            Assert.Equal(1,obsByAuthor1.ElementAt(0).Taxon.TaxonId);
            Assert.Equal("TESTID1",obsByAuthor1.ElementAt(0).Taxon.dwc_TaxonID);
            Assert.Equal("Test observation1",obsByAuthor1.ElementAt(0).Text);
            Assert.Equal(DateTime.Parse("2021-08-01 08:30:00"),obsByAuthor1.ElementAt(0).TimeStamp);
        Assert.Same(o3,obsByAuthor1.ElementAt(1)); //Second observation should be o3
            //Check o3 is correct
            Assert.Equal(3,obsByAuthor1.ElementAt(1).PostId);
            Assert.Same(a1,obsByAuthor1.ElementAt(1).Author);
            Assert.Equal("Author1",obsByAuthor1.ElementAt(1).Author.UserName);
            Assert.Equal("author1@mail.com",obsByAuthor1.ElementAt(1).Author.Email);
            Assert.Equal(3,obsByAuthor1.ElementAt(1).Taxon.TaxonId);
            Assert.Equal("TESTID3",obsByAuthor1.ElementAt(1).Taxon.dwc_TaxonID);
            Assert.Equal("Test observation3",obsByAuthor1.ElementAt(1).Text);
            Assert.Equal(DateTime.Parse("2023-08-01 08:30:00"),obsByAuthor1.ElementAt(1).TimeStamp);

        //Check Author2 has correct observations
        Assert.Equal(0,obsByAuthor2.Count()); //Author2 should have 0 observations
       
       //Check Author3 has correct observations
        Assert.Equal(1,obsByAuthor3.Count()); //Author3 should have 1 observations
        Assert.Same(o2,obsByAuthor3.ElementAt(0)); //First observation should be o1
            //Chech that o2 is correct
            Assert.Equal(2,obsByAuthor3.ElementAt(0).PostId);
            Assert.Same(a3,obsByAuthor3.ElementAt(0).Author);
            Assert.Equal("Author3",obsByAuthor3.ElementAt(0).Author.UserName);
            Assert.Equal("author3@mail.com",obsByAuthor3.ElementAt(0).Author.Email);
            Assert.Equal(2,obsByAuthor3.ElementAt(0).Taxon.TaxonId);
            Assert.Equal("TESTID2",obsByAuthor3.ElementAt(0).Taxon.dwc_TaxonID);
            Assert.Equal("Test observation2",obsByAuthor3.ElementAt(0).Text);
            Assert.Equal(DateTime.Parse("2022-08-01 08:30:00"),obsByAuthor3.ElementAt(0).TimeStamp);
    }

    [Fact]
    public void GetByIdFiltersCorrectly()
    //Test that GetById returns the correct observation when there are multiple
    {
       //Arrange
       //make observation
       var o1 = new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")};
        var o2 = new Observation { PostId = 2, Author = new Author{UserName = "Test Username2"}, 
                              Taxon = new Taxon{TaxonId = 2, dwc_TaxonID = "TESTID2"}, Text = "Test observation2", 
                              TimeStamp = DateTime.Parse("2022-08-01 08:30:00")};
       //Add observations
       _context.Observations.AddRange(new List<Observation>(){o1,o2}); 

       _context.SaveChanges();
       
       var repository = new PostRepository(_context);
       //Act
       var observation1 = repository.GetById(1);
       var observation2 = repository.GetById(2);
       
       //Assert
       
       //Check GetById(1) returns correct observation
       Assert.Same(o1,observation1);
       Assert.Equal(1,observation1.PostId);
       Assert.Equal("Test Username1",observation1.Author.UserName);
       Assert.Equal(1,observation1.Taxon.TaxonId);
       Assert.Equal("TESTID1",observation1.Taxon.dwc_TaxonID);
       Assert.Equal(DateTime.Parse("2021-08-01 08:30:00"),observation1.TimeStamp);
       
       //Check that GetById(2) returns correct observation
       Assert.Same(o2,observation2);
       Assert.Equal(2,observation2.PostId);
       Assert.Equal("Test Username2",observation2.Author.UserName);
       Assert.Equal(2,observation2.Taxon.TaxonId);
       Assert.Equal("TESTID2",observation2.Taxon.dwc_TaxonID);
       Assert.Equal(DateTime.Parse("2022-08-01 08:30:00"),observation2.TimeStamp);
    }

    [Fact]
    public void GetTaxonByIdReturnCorrectTaxon()
    //Test that GetTaxonById returns the correct Taxon
    {
        //Arrange

        //Create taxons
        var t1 = new Taxon(){TaxonId = 1, dwc_TaxonID = "TaxonID1"};
        var t2 = new Taxon(){TaxonId = 2, dwc_TaxonID = "TaxonID2"};
        var t3 = new Taxon(){TaxonId = 3, dwc_TaxonID = "TaxonID3"};

        //store taxons
        _context.Taxons.AddRange(new List<Taxon>(){t1,t2,t3});

        _context.SaveChanges();
       
        var repository = new PostRepository(_context);

        //Act
        var taxon1 = repository.GetTaxonById(1);
        var taxon2 = repository.GetTaxonById(2);
        var taxon3 = repository.GetTaxonById(3);

        //Assert
        //check taxon1 is correct
        Assert.Same(t1,taxon1);
        Assert.Equal(1,taxon1.TaxonId);
        Assert.Equal("TaxonID1",taxon1.dwc_TaxonID);

        //check taxon2 is correct
        Assert.Same(t2,taxon2);
        Assert.Equal(2,taxon2.TaxonId);
        Assert.Equal("TaxonID2",taxon2.dwc_TaxonID);

        //check taxon3 is correct
        Assert.Same(t3,taxon3);
        Assert.Equal(3,taxon3.TaxonId);
        Assert.Equal("TaxonID3",taxon3.dwc_TaxonID);
    }


    [Fact]
    public void PaginationIsCorrect()
    //Chech that in page1 it retrieved the first 32 obserations and on page 2 the rest
    {   
        //Arrange
        for(int i = 1; i <= 40; i++){
            //Make observations and store
            _context.Observations.Add(new Observation { PostId = i, Author = new Author{UserName = "Test Username" + i}, 
                              Taxon = new Taxon{TaxonId = i, dwc_TaxonID = "TESTID" + i}, Text = "Test observation" + i});
        }

        _context.SaveChanges();
       
        var repository = new PostRepository(_context);

        //Act
        var observationsPage1 = repository.GetAllObservations(1);
        var observationsPage2 = repository.GetAllObservations(2);

        //Assert
        //check the first page is correct
        Assert.Equal(32,observationsPage1.Count()); //check it only returns 32 observations
        var counter = 0;
        foreach(var o in observationsPage1)
        {   
            counter++;
            Assert.Equal(counter,o.PostId);
            Assert.Equal("Test Username" + counter ,o.Author.UserName);
            Assert.Equal(counter,o.Taxon.TaxonId);
            Assert.Equal("TESTID" + counter, o.Taxon.dwc_TaxonID);
            Assert.Equal("Test observation" + counter, o.Text);
        }

        //Chech that second page is correct
        Assert.Equal(8,observationsPage2.Count()); //check that the second page has the rest of the observations
        counter = 32;
        foreach(var o in observationsPage2)
        {   
            counter++;
            Assert.Equal(counter,o.PostId);
            Assert.Equal("Test Username" + counter ,o.Author.UserName);
            Assert.Equal(counter,o.Taxon.TaxonId);
            Assert.Equal("TESTID" + counter, o.Taxon.dwc_TaxonID);
            Assert.Equal("Test observation" + counter, o.Text);
        }
    }

    [Fact]

    public void createObservationGives10XP()
    //Test that creating an observation gives 10 XP
    {
        //Arrange
        var text = "Test text";
        var authorName = "Test author";
        var taxonId = 1;

         _context.Taxons.AddRange(
            new Taxon { TaxonId = 2, dwc_TaxonID = "TESTID"}
        );

        var repository = new PostRepository(_context);

        //Act

        repository.createObservation(text, authorName,2);


        var observations = repository.GetAllObservations(1);
        var observation = observations.ElementAt(0);

        //Assert
        Assert.Equal(1,observation.Author.Posts.Count());
        Assert.Equal(10,observation.Author.XP);
    
    }

    [Fact]
    public void createCommentGives5XP()
    //Test that creating a comment gives 5 XP
    {  
        //Arrange
        var observationId = "1";
        var text = "test comment";
        var authorName = "Test comment author";
        var repository = new PostRepository(_context);

        //Make observation and author that comment uses
        _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")}
        );

        _context.Authors.AddRange(
            new Author { Id = 2, UserName = "Test comment author"}
        );

        
        _context.SaveChanges();
        

        //Act
        repository.createComment(1,text,authorName);

        var observations = repository.GetAllObservations(1);
        var observation = observations.ElementAt(0);
        //Assert
        Assert.Equal(1,observation.Comments.ElementAt(0).Author.Posts.Count());
        Assert.Equal(5,observation.Comments.ElementAt(0).Author.XP);
    
    }

    [Fact]
    public void createProposalsGives5XP()
    //Test that creating a proposal gives 5 XP
    {  
        //Arrange
        var observationId = "1";
        var text = "test proposal";
        var authorName = "Test proposal author";
        var repository = new PostRepository(_context);

        //make observation and author that proposal uses
        _context.Observations.Add(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username1"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID1"}, Text = "Test observation1", 
                              TimeStamp = DateTime.Parse("2021-08-01 08:30:00")}
        );

        _context.Authors.Add(
            new Author { Id = 2, UserName = "Test proposal author"}
        );

        _context.SaveChanges();

        //Act
        repository.createProposal(1,text,authorName,1);

        var observations = repository.GetAllObservations(1);
        var observation = observations.ElementAt(0);
        var proposal = observation.Proposals.ElementAt(0);

        //Assert
        Assert.Equal(1,proposal.Author.Posts.Count());
        Assert.Equal(5,proposal.Author.XP);
    
    }

    [Fact]

    public void LevelsAreCorrect()
    //Test that Levels are correct according to the XP-levels
    {
        //Arrange
        var text = "Test text";
        var userName = "Test author";
        var taxonId = 1;

        //make author
        var author = new Author { UserName = userName, Email = userName,};
        _context.Authors.Add(author);
        //make taxon
        var taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TaxonID"};
        

        _context.SaveChanges();

        var repository = new PostRepository(_context);

        //Act

        var XP_NoPosts = author.XP;
        var Level_NoPosts = author.Level;

        repository.createObservation(text, userName,taxonId);

        var XP_1observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_1observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);

        var XP_2observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_2observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);

        var XP_4observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_4observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);

        var XP_5observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_5observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);

        var XP_8observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_8observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);

        var XP_10observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_10observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);

        var XP_13observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_13observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);

        var XP_15observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_15observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        repository.createObservation(text, userName,taxonId);
        repository.createObservation(text, userName,taxonId);

        var XP_17observation = repository.GetAllObservations().ElementAt(0).Author.XP;
        var Level_17observation = repository.GetAllObservations().ElementAt(0).Author.Level;

        //Assert

        //With no posts
        Assert.Equal(0,XP_NoPosts);
        Assert.Equal("New Birdie", Level_NoPosts);
        //After one observation
        Assert.Equal(10,XP_1observation);
        Assert.Equal("New Birdie", Level_1observation);
        //After two observations
        Assert.Equal(20,XP_2observation);
        Assert.Equal("Yabow", Level_2observation);
        //After four observations
        Assert.Equal(40,XP_4observation);
        Assert.Equal("Yabow", Level_4observation);
        //After five observations
        Assert.Equal(50,XP_5observation);
        Assert.Equal("Birder", Level_5observation);
        //After eight observations
        Assert.Equal(80,XP_8observation);
        Assert.Equal("Birder", Level_8observation);
        //After ten observations
        Assert.Equal(100,XP_10observation);
        Assert.Equal("Twitcher", Level_10observation);
        //After thirdteen observations
        Assert.Equal(130,XP_13observation);
        Assert.Equal("Twitcher", Level_13observation);
        //After fifteen observations
        Assert.Equal(150,XP_15observation);
        Assert.Equal("PrOrnithologist", Level_15observation);
        //After seventeen observations
        Assert.Equal(170,XP_17observation);
        Assert.Equal("PrOrnithologist", Level_17observation);
        
    }

    [Fact]
    public void CreateCommentAuthorIsNull()
    //test that you cannot create a comment with an author that does not exist
    {   
        //Arrange
        var repository = new PostRepository(_context);

        //Act & Assert
        var exception = Assert.Throws<Exception>(()=>repository.createComment(1, "comment","author"));

        Assert.Contains("Author: 'author' not found.",exception.Message);

    }

    [Fact]
    public void CreateComment_ObservationIsNull()
    //test that you cannot create a comment with an observation that does not exist
    {   
        //Arrange
        _context.Authors.Add(new Author{UserName = "author"});
        _context.SaveChanges();

        var repository = new PostRepository(_context);

        //Act & Assert
        var exception = Assert.Throws<Exception>(()=>repository.createComment(1, "comment","author"));

        Assert.Contains("Observation: '1' not found.",exception.Message);

    }

    [Fact]
    public void CreateProposal_AuthorIsNull()
    //test that you cannot create a comment with an author that does not exist
    {   
        //Arrange
        var repository = new PostRepository(_context);

        //Act & Assert
        var exception = Assert.Throws<Exception>(()=>repository.createProposal(1, "comment","author",1));

        Assert.Contains("Author: 'author' not found.",exception.Message);

    }

    [Fact]
    public void CreateProposal_ObservationIsNull()
    //test that you cannot create a proposal with an observation that does not exist
    {   
        //Arrange
        _context.Authors.Add(new Author{UserName = "author"});
        _context.SaveChanges();

        var repository = new PostRepository(_context);

        //Act & Assert
        var exception = Assert.Throws<Exception>(()=>repository.createProposal(1, "comment","author",1));

        Assert.Contains("Observation: '1' not found.",exception.Message);

    }

    [Fact]
    public void GetAllTaxons_returnCorrect()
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
        var repository = new PostRepository(_context);

        //Act
        var taxons = repository.GetAllTaxons();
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

}
