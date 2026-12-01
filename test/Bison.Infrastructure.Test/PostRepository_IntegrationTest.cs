namespace Bison.Infrastructure.Test;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Bison.Infrastructure.Repositories;
using Models;
using Bison.Infrastructure.Services;
using System.Reflection;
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

        _context.SaveChanges();

        //Act
        repository.createProposal(1,text,authorName);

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




}