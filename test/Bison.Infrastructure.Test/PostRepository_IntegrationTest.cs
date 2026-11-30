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

    public void createAndRetrieveObservation()
    //Test that the createObservation creates and stores an observation correctly
    {
        //Arrange
        var text = "Test text";
        var authorName = "Test author";
        var taxonId = 1;
        var repository = new PostRepository(_context);

        //Act
        repository.createObservation(text, authorName,1);

        var observations = repository.GetAllObservations(1);
        var observation = observations.ElementAt(0);

        //Assert
        Assert.Equal(1,observation.PostId);
        Assert.Equal("Test text", observation.Text);
        Assert.Equal("Test author", observation.Author.UserName);
        Assert.Equal(1, observation.Author.Id);
        Assert.Equal(1, observation.TaxonId);
        Assert.Null(observation.ImageURL);
    
    }
}