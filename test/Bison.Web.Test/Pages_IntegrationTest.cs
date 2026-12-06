using System.Net;
using Microsoft.VisualBasic;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Bison.Infrastructure.Repositories;
using Models;
using AngleSharp.Html.Dom;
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
using System.Xml;
using System.Security.Cryptography.X509Certificates;
using AngleSharp.Html.Parser;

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
    public async Task Public_AuthenticatedUserCanPostObservation()
    //tes that an authenticated user can post an observation and that the data on the page is then correct after posting
    {
        //Arrange
        _context.Authors.Add(new Author{UserName = "Test user"});
        var t = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="TaxonName"};
        _context.Taxons.Add(t);
        _context.SaveChanges();

        var client = createAuthenticatedClient();

        var publicPage = await client.GetAsync("/ob");
        var html = await publicPage.Content.ReadAsStringAsync();
        //parse document so we can get the token
        var doc = await new HtmlParser().ParseDocumentAsync(html);
        //Get token, since it is required to send with it in the POST
        var token = doc.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;
        
        //Act
        //make form for the observation
        var observationForm = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "__RequestVerificationToken", token },
            { "Text", "Test observation" },
            { "TaxonId", t.TaxonId.ToString() }
        });

        //Send the POST-request
        var postObs = await client.PostAsync("/ob", observationForm);

        //Send GET-request again and check the observation is on the page
        var publicAfterPost = await client.GetAsync("/ob");
        var htmlAfterPost = await publicAfterPost.Content.ReadAsStringAsync();

        //Get the observation from the database
        var obs = _context.Observations.ElementAt(0);

        //Check status code of all get and post requests
        Assert.Equal(HttpStatusCode.OK, publicPage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, postObs.StatusCode);
        Assert.Equal(HttpStatusCode.OK, publicAfterPost.StatusCode);

        //Check that the form is on the page
        Assert.NotNull(doc.QuerySelector(".observationbox"));

        //Check the observation is posted on the page
        Assert.DoesNotContain("Test observation", html); //Check it is not on the page before posting
        Assert.Contains("Test observation", htmlAfterPost); //checked that it now is htmlAfterPost posting

        //Check the observation is stored
        Assert.Equal(1, obs.PostId); //Check id
        Assert.Equal("Test observation", obs.Text); //Check text
        Assert.Same(t, obs.Taxon); //Check taxon


    }

    [Fact]
    public async Task Public_NotAuthenticatedUserCannotPostObservation()
    {
        //Arrange
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = true, HandleCookies = true });

        //Act
        var publicPage = await client.GetAsync("/ob");
        var html = await publicPage.Content.ReadAsStringAsync();
        //parse document so we can get the token
        var form = await new HtmlParser().ParseDocumentAsync(html);

        //Check that the form with class observationBox does not exist on the page
        Assert.Null(form.QuerySelector(".observationbox"));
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
        var client = createAuthenticatedClient();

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
    public async Task FilteredObservations_GETsuccessNotAuthenticatedUser()
    //Test that filteredobservations page can be accessed logged out and have correct data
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

    [Fact]
    public async Task FilteredObservations_GETsuccessAuthenticatedUser()
    //Test that filteredobservations page can be accessed logged in and have correct data
    {
        //Arrange
        var t = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="TaxonName"};
        _context.Add(t);

        _context.SaveChanges();

        var client = createAuthenticatedClient();

        //Act
        var response = await client.GetAsync("/obs/taxons/1");
        var html = await response.Content.ReadAsStringAsync();

        //Assert
        //Check status code is OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        //Check that the GET-request contains the observation data
        Assert.Contains("Observations filtered by TaxonName", html);

        //Check that there are no redicrection to Login page
        //This ensures the user is logged in
        Assert.DoesNotContain("/Identity/Account/Login", html);
    }

    [Fact]
    public async Task UserTimeline_GETsuccessNotAuthenticateduser()
    //Test that usertimeline page can be access logged out and have the correct data
    {
        //Arrange
        //make Author
        var a = new Author{UserName = "Test author"};
        //make observation
        var o = new Observation{Author = a, Text = "Test Text", Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="Test TaxonName1"}};
        
        
        _context.Authors.Add(a);
        _context.Observations.Add(o);

        _context.SaveChanges();

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = true, HandleCookies = true });
        
        //Act
        var response = await client.GetAsync("/obs/Test author");
        var html = await response.Content.ReadAsStringAsync();

        //Assert
        //Check status code is OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        //Check that the GET-request contains the  Test author's"observation data
        Assert.Contains(a.UserName + "'s Observations", html);
        Assert.Contains(o.Text, html);
        Assert.Contains(o.Taxon.VernacularName ,html);
        
    }

    [Fact]
    public async Task UserTimeline_GETsuccessAuthenticateduser()
    //Test that usertimeline page can be access logged out and have the correct data
    {
        //Arrange
        //make Author
        var a = new Author{UserName = "Test author"};
        //make observation
        var o = new Observation{Author = a, Text = "Test Text", Taxon = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="Test TaxonName1"}};
        
        
        _context.Authors.Add(a);
        _context.Observations.Add(o);

        _context.SaveChanges();

        var client = createAuthenticatedClient();
        
        //Act
        var response = await client.GetAsync("/obs/Test author");
        var html = await response.Content.ReadAsStringAsync();

        //Assert
        //Check status code is OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        //Check that the GET-request contains the  Test author's"observation data
        Assert.Contains(a.UserName + "'s Observations", html);
        Assert.Contains(o.Text, html);
        Assert.Contains(o.Taxon.VernacularName ,html);

        //Check that there are no redicrection to Login page
        //This ensures the user is logged in
        Assert.DoesNotContain("/Identity/Account/Login", html);
        
    }

    [Fact]
    public async Task ObservationDetails_AuthenticatedUserCanPostComment()
    //tes that an authenticated user can post a comment and that the data on the page is then correct after posting
    {
        //Arrange
        var a = new Author{UserName = "Test user"};
        _context.Authors.Add(a);
        var t = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="TaxonName"};
        _context.Taxons.Add(t);
        var o = new Observation{Author = a, Text = "Test observation", Taxon = t};
        _context.Observations.Add(o);
        _context.SaveChanges();

    
        var client = createAuthenticatedClient();

        var publicPage = await client.GetAsync($"/ob/{o.PostId}");
        var html = await publicPage.Content.ReadAsStringAsync();
        //parse document so we can get the token
        var doc = await new HtmlParser().ParseDocumentAsync(html);
        //Get token, since it is required to send with it in the POST
        var token = doc.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;
        
        //Act
        //make form for the observation
        var commentForm = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "__RequestVerificationToken", token },
            { "comment", "Test comment" },
        });

        //Send the POST-request
        var postComment = await client.PostAsync($"/ob/{o.PostId}?handler=Comment", commentForm);

        //Send GET-request again and check the comment is on the page
        var publicAfterPost = await client.GetAsync($"/ob/{o.PostId}");
        var htmlAfterPost = await publicAfterPost.Content.ReadAsStringAsync();

        //Get the observation from the database
        var comment = _context.Comments.ElementAt(0);

        //Assert
        //Check status code of all get and post requests
        Assert.Equal(HttpStatusCode.OK, publicPage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, postComment.StatusCode);
        Assert.Equal(HttpStatusCode.OK, publicAfterPost.StatusCode);

        //Check that the form is on the page
        Assert.NotNull(doc.QuerySelector(".observationbox"));

        //Check the comment is posted on the page
        Assert.DoesNotContain("Test comment", html); //Check it is not on the page before posting
        Assert.Contains("Test comment", htmlAfterPost); //checked that it now is htmlAfterPost posting

        //Check the comment is stored
        Assert.Equal(2, comment.PostId); //Check id
        Assert.Equal("Test comment", comment.Text); //Check text


    }

    [Fact]
    public async Task ObservationDetails_AuthenticatedUserCanPostProposal()
    //tes that an authenticated user can post a proposal and that the data on the page is then correct after posting
    {
        //Arrange
        var a = new Author{UserName = "Test user"};
        _context.Authors.Add(a);
        var t = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="TaxonName"};
        _context.Taxons.Add(t);
        var proposedTaxon = new Taxon{TaxonId = 2, dwc_TaxonID = "ID2", VernacularName="Another taxon"};
        _context.Taxons.Add(proposedTaxon);
        var o = new Observation{Author = a, Text = "Test observation", Taxon = t};
        _context.Observations.Add(o);
        _context.SaveChanges();

    
        var client = createAuthenticatedClient();

        var publicPage = await client.GetAsync($"/ob/{o.PostId}");
        var html = await publicPage.Content.ReadAsStringAsync();
        //parse document so we can get the token
        var doc = await new HtmlParser().ParseDocumentAsync(html);
        //Get token, since it is required to send with it in the POST
        var token = doc.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;
        
        //Act
        //make form for the observation
        var proposalForm = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "__RequestVerificationToken", token },
            { "proposal", "Test proposal" },
            { "ProposalTaxonId", "2"}
        });

        //Send the POST-request
        var postProposal = await client.PostAsync($"/ob/{o.PostId}?handler=Proposal", proposalForm);

        //Send GET-request again and check the comment is on the page
        var publicAfterPost = await client.GetAsync($"/ob/{o.PostId}");
        var htmlAfterPost = await publicAfterPost.Content.ReadAsStringAsync();

        //Get the observation from the database
        var proposal = _context.Proposals.ElementAt(0);

        //Assert
        //Check status code of all get and post requests
        Assert.Equal(HttpStatusCode.OK, publicPage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, postProposal.StatusCode);
        Assert.Equal(HttpStatusCode.OK, publicAfterPost.StatusCode);

        //Check that the form is on the page
        Assert.NotNull(doc.QuerySelector(".observationbox"));

        //Check the comment is posted on the page
        Assert.DoesNotContain("Test proposal", html); //Check it is not on the page before posting
        Assert.Contains("Test proposal", htmlAfterPost); //checked that it now is htmlAfterPost posting

        //Check the comment is stored
        Assert.Equal(2, proposal.PostId); //Check id
        Assert.Equal("Test proposal", proposal.Text); //Check text
        Assert.Equal(proposedTaxon.TaxonId, _context.Proposals.AsNoTracking().Single().TaxonId);
        Assert.Equal(5, _context.Authors.AsNoTracking().Single().XP);

        //The selected taxon must appear in the proposal, not just in the dropdown.
        var afterPost = await new HtmlParser().ParseDocumentAsync(htmlAfterPost);
        var taxonLink = afterPost.QuerySelector("ul.observations li a[href='/obs/taxons/2']");
        Assert.NotNull(taxonLink);
        Assert.Equal("Another taxon", taxonLink.TextContent.Trim());

        //The proposal and its taxon are also visible when signed out.
        using var anonymousClient = _factory.CreateClient();
        var anonymousResponse = await anonymousClient.GetAsync($"/ob/{o.PostId}");
        Assert.Equal(HttpStatusCode.OK, anonymousResponse.StatusCode);
        var anonymousPage = await new HtmlParser().ParseDocumentAsync(await anonymousResponse.Content.ReadAsStringAsync());
        Assert.Equal("Another taxon", anonymousPage.QuerySelector("ul.observations li a[href='/obs/taxons/2']")?.TextContent.Trim());


    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("99999")]
    [InlineData("not-a-number")]
    public async Task ObservationDetails_InvalidProposalTaxonDoesNotStoreOrGiveXP(string taxonId)
    {
        //Arrange
        var author = new Author { UserName = "Test user", XP = 10 };
        var taxon = new Taxon { TaxonId = 1, dwc_TaxonID = "ID1", VernacularName = "TaxonName" };
        var observation = new Observation { Author = author, Text = "Test observation", Taxon = taxon };
        _context.Observations.Add(observation);
        _context.SaveChanges();

        using var client = createAuthenticatedClient();
        var response = await client.GetAsync($"/ob/{observation.PostId}");
        var doc = await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());
        var token = doc.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;

        //Act
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "__RequestVerificationToken", token },
            { "proposal", "Keep this proposal text" },
            { "ProposalTaxonId", taxonId }
        });
        var postResponse = await client.PostAsync($"/ob/{observation.PostId}?handler=Proposal", form);
        var page = await new HtmlParser().ParseDocumentAsync(await postResponse.Content.ReadAsStringAsync());

        //Assert
        Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);
        Assert.Empty(_context.Proposals);
        Assert.Equal(10, _context.Authors.AsNoTracking().Single().XP);
        Assert.Equal("Keep this proposal text", page.QuerySelector("#proposal")?.GetAttribute("value"));
        Assert.NotEmpty(page.QuerySelector("[data-valmsg-for='ProposalTaxonId']")?.TextContent ?? "");
        Assert.NotNull(page.QuerySelector("#ProposalTaxonId option[value='1']"));
    }

    [Fact]
    public async Task ObservationDetail_NotAuthenticatedUserCannotPostCommentAndProposal()
    {
        //Arrange
        //Arrange
        var a = new Author{UserName = "Test user"};
        _context.Authors.Add(a);
        var t = new Taxon{TaxonId = 1, dwc_TaxonID = "ID1", VernacularName="TaxonName"};
        _context.Taxons.Add(t);
        var o = new Observation{Author = a, Text = "Test observation", Taxon = t};
        _context.Observations.Add(o);
        _context.SaveChanges();

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = true, HandleCookies = true });

        //Act
        var publicPage = await client.GetAsync("/ob/1");
        var html = await publicPage.Content.ReadAsStringAsync();
        //parse document so we can get the token
        var form = await new HtmlParser().ParseDocumentAsync(html);

        //Check that the form with class observationBox does not exist on the page
        Assert.Null(form.QuerySelector(".observationbox"));
    }

    [Fact]
    public async Task Register_RegisteredUserGetsStoredInDatabase()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

        var registerPage = await client.GetAsync("/Identity/Account/Register");
        var html = await registerPage.Content.ReadAsStringAsync();
        //parse document so we can get the token
        var doc = await new HtmlParser().ParseDocumentAsync(html);
        //Get token, since it is required to send with it in the POST
        var token = doc.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;

        //Act
        //make form for the observation
        var registerForm = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "__RequestVerificationToken", token },
            { "Input.Email", "test@mail.com" },
            { "Input.Password", "123456"},
            { "Input.ConfirmPassword", "123456"}
        });

        //Send the POST-request
        var postProposal = await client.PostAsync("/Identity/Account/Register", registerForm);

        //Get user from database
        var user = _context.Authors.ElementAt(0);

        //Check it redirects to public-page
        Assert.Equal("/", postProposal.Headers.Location?.OriginalString);

        //Check the user is now in the database
        Assert.Equal("test@mail.com", user.UserName);
        Assert.Equal("test@mail.com", user.Email);   
    }

    public HttpClient createAuthenticatedClient()
        {
        return _factory.WithWebHostBuilder(builder =>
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
    
    }
}
