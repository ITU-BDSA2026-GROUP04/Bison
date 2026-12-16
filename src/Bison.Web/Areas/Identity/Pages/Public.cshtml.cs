using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using System.ComponentModel.DataAnnotations;
using Models;

namespace Bison.Web.Pages;

public class PublicModel : PageModel
{
    private readonly IObservationService _service;
    public List<ObservationViewModel> Observations { get; set; } = new(); //added the new() 
    public List<Taxon> Taxons {get; set;} = new(); //

    //Bind properties to connect HTML form inputs with PageModel 
    [BindProperty]
    [Required]
    [StringLength(154)]
    public string Text {get; set; } = string.Empty;

    [BindProperty]
    [StringLength(1500)]
    public string? ImageURL{get; set; }
    
    [BindProperty]
    public int TaxonId {get; set;} 


    public PublicModel(IObservationService service)
    {
        _service = service;
    }

    public ActionResult OnGet([FromQuery] int page = 1)
    {
        Taxons = _service.GetAllTaxons();
        Observations = _service.GetObservations(page);
        return Page();
    }
 
    //New; cause noting was working once clicked share -> might be because this was missing
    public ActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Taxons = _service.GetAllTaxons();
            Observations = _service.GetObservations(1); //Reloading the timeline
            return Page();
        }

        var authorName = User.Identity?.Name; //This is what the user writes
        
        if (string.IsNullOrEmpty(authorName)) //Extra precaution
        {
            return RedirectToPage(); 
        }

        if (!string.IsNullOrWhiteSpace(ImageURL))
        {
            //ImageURL validation; including ensuring the ImageURL is either http or https - 
            if (!Uri.TryCreate(ImageURL, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                ModelState.AddModelError(nameof(ImageURL), "Image URL must start with http:// or https://");
                Taxons = _service.GetAllTaxons();
                Observations = _service.GetObservations(1); //Reloading the timeline
                return Page();
            }
        }
        

        _service.createObservation(Text, authorName, TaxonId, ImageURL);
        return RedirectToPage();

    }

}
