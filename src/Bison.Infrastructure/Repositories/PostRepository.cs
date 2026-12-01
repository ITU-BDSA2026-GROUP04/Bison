//BisonService calls methods from here, to fetch data from the database.
//This is the repository layer, which is responsible for interacting with the database and returning data to the service layer.
//This is the only class where we should use to update the database.
//using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Bison.Infrastructure.Repositories;

public class PostRepository : IPostRepository //IAggregateRoot
{
    private readonly BisonDBContext _context;
    //private readonly DbSet<T> _dbSet;

    public PostRepository(BisonDBContext context)
    {
        _context = context;
        //_dbSet = context.Set<T>();
    }


public IEnumerable<Post> GetAll(int page = 1)
    //New getObservations method from DBFacade.cs, but now using the DbContext and DbSet instead of raw SQL queries.
    {
        int pagesize = 32;
        int offset = (page - 1) * pagesize;

        return _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Taxon)
            .OrderBy(p => p.PostId)
            .Skip(offset)
            .Take(pagesize)
            .ToList();
    }

public IEnumerable<Observation> GetByAuthor(string author, int page = 1)
    //New getObservationsFromAuthor method from DBFacade.cs, but now using the DbContext and DbSet instead of raw SQL queries.
    {
        int pagesize = 32;
        int offset = (page - 1) * pagesize;

        return _context.Observations
            .Include(p => p.Author)
            .Include(p => p.Taxon)
            .Where(p => p.Author.UserName == author)
            .Skip(offset)
            .Take(32)
            .ToList();
    }

    //New observation creation feature
    public void createObservation(string text, string authorName, int taxonId, string? imageURL = null)
    {
        //Find author by name in the database, if not found, throw an exception
        var author = _context.Authors.FirstOrDefault(a => a.UserName == authorName || a.Email == authorName); //Newly added a.Email for more flexible search
        if (author == null) //Or do something else?? like create perhaps
        {
            author = new Author
            {
                UserName = authorName,
                Email = authorName,
                //Name = authorName
            };
            _context.Authors.Add(author);

            _context.SaveChanges();

            //throw new Exception($"Author: '{authorName}' not found.");
        }
        author.XP += 10; //10xp for creating observation

        var taxon = _context.Taxons.Find(taxonId);
        
        //Create new observation and add it to the database
        var observation = new Observation
        {
            Text = text,
            Author = author,
            TimeStamp = DateTime.UtcNow,  //Adding timestamp as in Post.cs its just set to standard 01/01/0001 00:00:00
            Taxon = taxon,
            ImageURL = imageURL
        };

        //Add the observation to the database and save changes
        _context.Observations.Add(observation);
        _context.SaveChanges();
    }

    //New comment creation feature
    public void createComment(int observationId, string text, string authorName)
    {
        //Find author by name in the database, if not found, throw an exception
        var author = _context.Authors.FirstOrDefault(a => a.UserName == authorName || a.Email == authorName);
        if (author == null)
        {
            throw new Exception($"Author: '{authorName}' not found.");
        }

        //Find the post by id in the database, if not found, throw an exception
        var observation = _context.Observations.Find(observationId);
        if (observation == null)
        {
            throw new Exception($"Observation: '{observationId}' not found."); //Obsrvation instead of post, since comments are only for observations
        }
        author.XP += 5;
        //Create new comment and add it to the database
        var comment = new Comment
        {
            Text = text,
            Author = author,
            Observation = observation,
            TimeStamp = DateTime.UtcNow
        };

        //Add the comment to the database and save changes
        _context.Comments.Add(comment);
        _context.SaveChanges();

        //Not finished: actually able to commit a comment is not accessible yet
    }


    //New proposal creation feature
    public void createProposal(int observationId, string text, string authorName, int taxonId)
    {
        //Find author by name in the database, if not found, throw an exception
        var author = _context.Authors.FirstOrDefault(a => a.UserName == authorName || a.Email == authorName);
        if (author == null)
        {
            throw new Exception($"Author: '{authorName}' not found.");
        }

        //Find the post by id in the database, if not found, throw an exception
        var observation = _context.Observations.Find(observationId);
        if (observation == null)
        {
            throw new Exception($"Observation: '{observationId}' not found."); //Obsrvation instead of post, since comments are only for observations
        }
        
        //Able to add taxon to proposal -> No longer default Årefodede
        var taxon = _context.Taxons.Find(observation.TaxonId);

        author.XP += 5;
        //Create new proposal and add it to the database
        var proposal = new Proposal
        {
            Text = text,
            Author = author,
            Observation = observation,
            Taxon = taxon,
            TimeStamp = DateTime.UtcNow
        };

        //Add the proposal to the database and save changes
        _context.Proposals.Add(proposal);
        _context.SaveChanges();
        }

        //Adding taxons to propose
        public Taxon? GetTaxonById(int id)
        {
            return _context.Taxons.Find(id);
        }

        public IEnumerable<Taxon> GetAllTaxons()
        {
            return _context.Taxons
            .Where(t => t.VernacularName != null && t.VernacularName.Trim() != "")
            .OrderBy(t => t.VernacularName).ToList();
        }


public Post? GetById(int id)
{
    return _context.Observations
        .Include(p => p.Author)
        .Include(p => p.Taxon)
        .Include(p => p.Comments)
            .ThenInclude(c => c.Author)
        .Include(p => p.Proposals)
            .ThenInclude(pr => pr.Author)
        .Include(p => p.Proposals)
            .ThenInclude(pr => pr.Taxon)
        .FirstOrDefault(p => p.PostId == id);
}

public IEnumerable<Observation> GetAllObservations(int page = 1){
        int pagesize = 32;
        int offset = (page - 1) * pagesize;

        return _context.Observations
            .Include(p => p.Author)
            .Include(p => p.Taxon)
            .OrderBy(p => p.PostId)
            .Skip(offset)
            .Take(pagesize)
            .ToList();
    }
}

    /*
    public async Task<T> GetObservations(int page = 1) => await ... ; //Consider using Observation instead of T 
    public async Task<T> GetObservationsFromAuthor(string author, int page = 1) => await ... ;
    public async Task<T> GetObservationDetailsById(int id, int page = 1) => await ... ;

    public async Task<T> UnixTimeStampToDateTimeString(double unixTimeStamp) => await ... ;
    */
