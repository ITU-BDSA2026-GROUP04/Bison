//Generic Interface for the Post Repository
using Models;

namespace Bison.Infrastructure.Repositories;

public interface IPostRepository
{
    IEnumerable<Post> GetAll(int page = 1);
    IEnumerable<Observation> GetByAuthor(string author, int page = 1);

    IEnumerable<Observation> GetAllObservations(int page = 1);

    IEnumerable<Taxon> GetAllTaxons()
    {
        return _context.Taxons.OrderBy(t => t.VernacularName).ToList();
    }
    
    // Task GetObservations(int page = 1); //Consider using Observation instead of T 
    // Task GetObservationsFromAuthor(string author, int page = 1);
    // Task GetObservationDetailsById(int id, int page = 1);
    // Task<T> UnixTimeStampToDateTimeString(double unixTimeStamp);

    Post GetById(int id);

    Taxon? GetTaxonById(int id);

    //Added creation method for future observation, comment and proposal creation
    void createObservation(string text, string authorName, int taxonId, string? imageURL = null);
    void createComment(int postId, string text, string authorName); //Or observationId instead of postId?
    void createProposal(int postId, string text, string authorName, int taxonId); //Or observationId instead of postId?

    //Task<int> ObservationAsync(ObservationDTO dto); //DTO for new observation creation
}
