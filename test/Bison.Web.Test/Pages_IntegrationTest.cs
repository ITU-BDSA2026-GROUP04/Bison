using System.Net;
using Microsoft.VisualBasic;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Bison.Infrastructure.Repositories;
using Models;
using System.Reflection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Xml.XPath;

namespace Bison.Web.Test;

public class PagesIntegrationsTest : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly SqliteConnection _connection;
    private readonly BisonDBContext _context;
    
    public PagesIntegrationsTest(
        WebApplicationFactory<Program> fixture)
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<BisonDBContext>().UseSqlite(_connection).Options;
            _context = new BisonDBContext(options);

            _context.Database.EnsureCreated();
            
            //make a new WebHost so we do not get the seeded database, thereby only using an empty in-memory database
            _factory = fixture.WithWebHostBuilder(builder =>
             {
                 builder.UseEnvironment("Testing");

                 builder.ConfigureServices(services =>
                {
                
                var descriptor = services.SingleOrDefault(  
                    d => d.ServiceType == typeof(DbContextOptions<BisonDBContext>));
                    if (descriptor != null) services.Remove(descriptor);
                    services.AddDbContext<BisonDBContext>(o => o.UseSqlite(_connection)
                );
        });
    });


    }
    
    

        

    public void Dispose()
    //Runs after every test is run
    {
        //Ensures the database is disposed, so we start fresh in every test
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task Public_GETsuccess()
    //Can GET from /ob (public_page) when the user is both logged in and out
    {   
        //Arrange
        var o = new Observation{Author = new Author{UserName = "author"}, Text = "Text", Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="TaxonName"}};
        _context.Add(o);

        _context.SaveChanges();

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = true, HandleCookies = true });

        //Act
        var response = await client.GetAsync("/ob?");
        var html = await response.Content.ReadAsStringAsync();

        //Assert
        //Check status code is OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        //Check that the GET-request contains the observation data
        Assert.Contains("author", html);
        Assert.Contains("Text", html);
        Assert.Contains("TaxonName", html);
        
    }

    [Fact]
    public async Task AboutMe_CannotAccessWhenNotAuthorized()
    //Test that aboutme page cannot be accessed unless you are authorized
    {   
        //Arrange
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

        //Act
        var response = await client.GetAsync("/aboutme");

        //Assert
        Assert.Contains("/Identity/Account/Login", response.Headers.Location?.OriginalString); //Check that it gets redirected to the login

    }

    [Fact]
    public async Task AboutMe_CanAccessWhenAuthorized()
    //Test that aboutme page cannot be accessed unless you are authorized
    {   _context.Authors.Add(new Author{UserName = "Test user", XP = 30});
        _context.SaveChanges();
        //Arrange
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = "TestScheme";
                        options.DefaultChallengeScheme = "TestScheme";
                    })
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                        "TestScheme", options => { });
            });
        })
        .CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = true,
        });

        //Act
        var response = await client.GetAsync("/aboutme");
        var html = await response.Content.ReadAsStringAsync();

        //Assert
        //Check status code is OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        //Check the info from user is on the page
        Assert.Contains("Test user", html); //username
        Assert.Contains("30", html); //XP
        Assert.Contains("Yabow", html); //Level

    }

    [Fact]
    public async Task FilteredObservations_GETsuccess()
    //Test that filteredobservations page can be accessed loggin ind and out and have correct data
    {
        //Arrange
        var t = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="TaxonName"};
        _context.Add(t);

        _context.SaveChanges();

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = true, HandleCookies = true });

        //Act
        var response = await client.GetAsync("/obs/taxons/1");
        var html = await response.Content.ReadAsStringAsync();

        //Assert
        //Check status code is OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        //Check that the GET-request contains the observation data
        Assert.Contains("Observations filtered by TaxonName", html);
    }


    //Used for tests with authenticated users
    public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[] { new Claim(ClaimTypes.Name, "Test user") };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "TestScheme");

        var result = AuthenticateResult.Success(ticket);

        return Task.FromResult(result);
    }

    

    
}}