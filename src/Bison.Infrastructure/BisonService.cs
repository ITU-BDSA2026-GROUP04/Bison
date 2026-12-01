using System.Collections.Generic;
using System.Globalization;
using Models;
using Bison.Infrastructure.Repositories;
using Microsoft.VisualBasic;

namespace Bison.Infrastructure.Services;
public record ObservationViewModel(string Author, string Message, string Timestamp, Taxon Taxon, int? TaxonId, string? ImageURL, string Level, int PostId);

//public record Comment(string Author, string Message, string Timestamp); Obsolete, now using the Comment class from the Post.cs model instead of a separate record.
public record ObservationDetailViewModel(string Author, string Message, string Timestamp, List<Comment> Comment, List<Proposal> Proposals, string? ImageURL = null, string Level = "");

public interface IObservationService
{
    public List<ObservationViewModel> GetObservations(int page = 1);
    public List<ObservationViewModel> GetObservationsFromAuthor(string author, int page = 1);
    public ObservationDetailViewModel GetObservationDetailsById(int id, int page = 1);

    public List<ObservationViewModel> GetFilteredObservations(int taxonId, int page = 1);
    public string GetTaxonName(int id);

    public List<Taxon> GetAllTaxons();

    //For creating observations, comments and proposals
    public void createObservation(string text, string authorName, int taxonId, string? imageURL = null);
    public void createComment(int postId, string text, string authorName); 
    public void createProposal(int postId, string text, string authorName, int taxonId); 

}
public class ObservationService : IObservationService
{
    private readonly IPostRepository _repository;

    public ObservationService(IPostRepository postRepository)
    {
        _repository = postRepository;
    }
    public List<ObservationViewModel> GetObservations(int page = 1)
    {
        return _repository.GetAllObservations(page)
            .Select(p => new ObservationViewModel(p.Author.UserName, p.Text, p.TimeStamp.ToString(), p.Taxon, p.TaxonId, p.ImageURL, p.Author.Level, p.PostId)).ToList();
    }


    public List<ObservationViewModel> GetObservationsFromAuthor(string author, int page = 1)
    {
        return _repository.GetByAuthor(author, page)
            .Select(p => new ObservationViewModel(p.Author.UserName, p.Text, p.TimeStamp.ToString(), p.Taxon, p.TaxonId, p.ImageURL, p.Author.Level, p.PostId)).ToList();
    }

    public ObservationDetailViewModel GetObservationDetailsById(int id, int page = 1)
    {
        var post = _repository.GetById(id);
        if (post == null) return null;
        
        var observation = post as Observation; //Added since Image wouldn't show when share
        var comments = (post as Observation)?.Comments?.ToList() ?? new List<Comment>(); //if this post is an Observation, get its comments, otherwise return an empty list.
        var proposals = (post as Observation)?.Proposals?.ToList() ?? new List<Proposal>(); 
            return new ObservationDetailViewModel(
                post.Author.UserName, post.Text, post.TimeStamp.ToString("dd/MM/yyyy HH:mm"), comments, proposals, observation?.ImageURL, post.Author.Level);
    }

    public List<ObservationViewModel> GetFilteredObservations(int taxonId, int page = 1)
    {
        var root = _repository.GetTaxonById(taxonId);
        
        if(root == null)
        {
            return new List<ObservationViewModel>();
            //return empty list, so the page will recognize and show "no observations"
        }

        var allObservations = _repository.GetAllObservations(page);

        var observationsArray = allObservations.ToArray();

        var observationSequence = Dafny.Sequence<Observation>.FromArray(observationsArray);


        var filteredObservations = FilterWrapper.__default.getFilteredObservations(root, observationSequence);


       var result = new List<ObservationViewModel> ();
       foreach(var ob in filteredObservations)
        {
            result.Add(new ObservationViewModel(ob.Author.UserName,ob.Text,ob.TimeStamp.ToString(), ob.Taxon, ob.TaxonId, ob.ImageURL, ob.Author.Level, ob.PostId));
        }
        return result;
    }

     public string GetTaxonName(int id)
    {
        return _repository.GetTaxonById(id).VernacularName;
    }

    public List<Taxon> GetAllTaxons()
    {
        return _repository.GetAllTaxons().ToList();
    }

    //For creating observations, comments and proposals
    public void createObservation(string text, string authorName, int taxonId, string? imageURL = null)
    {
        _repository.createObservation(text, authorName, taxonId, imageURL);
    }

    public void createComment(int postId, string text, string authorName)
    {
        _repository.createComment(postId, text, authorName);
    }

    public void createProposal(int postId, string text, string authorName, int taxonId)
    {
        _repository.createProposal(postId, text, authorName, taxonId);
    }


}



    //Obsolete, now using DateTime.ToString() instead of converting to string manually.

    // public static string UnixTimeStampToDateTimeString(double unixTimeStamp)
    // {
    //     // Unix timestamp is seconds past epoch
    //     DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
    //     dateTime = dateTime.AddSeconds(unixTimeStamp);
    //     //using invariantculture, so it says ':' on the page instead of '.'
    //     return dateTime.ToString("MM/dd/yy H:mm:ss", CultureInfo.InvariantCulture); 
    // } 
    

