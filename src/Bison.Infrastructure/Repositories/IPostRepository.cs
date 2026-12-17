//Generic Interface for the Post Repository
using Models;

namespace Bison.Infrastructure.Repositories;

public interface IPostRepository
{
    IEnumerable<Observation> GetByAuthor(string author, int page = 1);

    IEnumerable<Observation> GetAllObservations(int page = 1);

    IEnumerable<Taxon> GetAllTaxons();

    Post GetById(int id);

    Taxon? GetTaxonById(int? id);

    //Methods for creating new observation, comment and proposals
    void createObservation(string text, string authorName, int taxonId, string? imageURL = null);
    void createComment(int postId, string text, string authorName); 
    void createProposal(int postId, string text, string authorName, int taxonId); 

}
