namespace Bison.Infrastructure.Test;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Bison.Infrastructure.Repositories;
using Models;
using Bison.Infrastructure.Services;


public class PostRepositoryIntegrationTest : IDisposable
//Test that the repostory and database integration works as intented
{
    private readonly SqliteConnection _connection;
    private readonly BisonDBContext _context;

    public PostRepositoryIntegrationTest()
    //Runs before every test is run
    {   
        //Arrange
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>().UseSqlite(_connection).Options;
        _context = new BisonDBContext(options);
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
    //Test a stored observation gets retrieved correctly
    {   
            _context.Database.EnsureCreated();
            _context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID"}, Text = "Test observation", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")});
            _context.SaveChanges();
    
            var repository = new PostRepository(_context);
            var observations = repository.GetAllObservations(1);
            var observation = observations.ElementAt(0);
            
            Assert.NotNull(observation);
            Assert.Equal("Test Username", observation.Author.UserName);
            Assert.Equal(1, observation.Taxon.TaxonId);
            Assert.Equal("TESTID", observation.Taxon.dwc_TaxonID);
            Assert.Equal(DateTime.Parse("2023-08-01 08:30:00"), observation.TimeStamp);
        

    }
}