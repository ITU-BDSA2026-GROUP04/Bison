namespace Bison.Infrastructure.Test;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Bison.Infrastructure.Repositories;
using Models;
using Bison.Infrastructure.Services;

using System.Formats.Asn1;

public class PostRepositoryTest
{


    [Fact]
    public async Task GetObservationsTest()
    //Test that the latest recorded observertion gets stored and retrieved correctly
    {   
        //Arrange
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>().UseSqlite(connection).Options;

       // var tPelecaniformes = new Taxon() { TaxonId = 1, dwc_TaxonID = "MSTSNM:Arter:3e4e67e4-f785-ea11-aa77-501ac539d1ea", VernacularName = "Årefodede", Parent = null };
        //var tPelecanidae = new Taxon() { TaxonId = 1, dwc_TaxonID = "MSTSNM:Arter:025767e4-f785-ea11-aa77-501ac539d1ea", VernacularName = "Pelikaner", Parent = tPelecaniformes };
        //tPelecanidae.Parent?.Children.Add(tPelecanidae);
        
        using (var context = new BisonDBContext(options))
        {
            context.Database.EnsureCreated();
            context.Observations.AddRange(
            new Observation { PostId = 1, Author = new Author{UserName = "Test Username"}, 
                              Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "TESTID"}, Text = "Test observation", 
                              TimeStamp = DateTime.Parse("2023-08-01 08:30:00")});
            context.SaveChanges();
        }

        using (var context = new BisonDBContext(options)){
            var service = new ObservationService(new PostRepository(context));
            var observations = service.GetObservations(1);
            var observation = observations.ElementAt(0);
            
            Assert.NotNull(observation);
            Assert.Equal("Test Username", observation.Author);
            Assert.Equal(1, observation.Taxon.TaxonId);
            Assert.Equal("TESTID", observation.Taxon.dwc_TaxonID);
            Assert.Equal("01.08.2023 08.30.00", observation.Timestamp);
        }
    

        

    }
}