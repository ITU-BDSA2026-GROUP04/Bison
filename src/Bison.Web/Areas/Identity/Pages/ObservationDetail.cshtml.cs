using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using System.ComponentModel.DataAnnotations;
using Models;

namespace Bison.Web.Pages;

public class ObservationDetailModel : PageModel
{
    private readonly IObservationService _service;
    public ObservationDetailViewModel Observations { get; set; }

    public List<Taxon> Taxons { get; set; } = new List<Taxon>(); //For proposal dropdown

    //Adding Bind properties: coupling data with the UI for flow
    [BindProperty]
    [Required]
    [StringLength(154)]
    public string comment {get; set;} = string.Empty; //the comment text

    [BindProperty]
    [Required]
    [StringLength(154)]
    public string proposal {get; set;} = string.Empty; //the proposal text

    [BindProperty]
    public int ProposalTaxonId {get; set;} //taxon id for proposal, so able to select in dropdown

    public ObservationDetailModel(IObservationService service)
    {
        _service = service;
    }

    public ActionResult OnGet(int id, int page = 1)
    {
        Taxons = _service.GetAllTaxons(); //Taxons for proposal
        Observations = _service.GetObservationDetailsById(id, page);
        return Page();
    }

    //Comment handler:
    public ActionResult OnPostComment(int id)
    {
        ModelState.Remove(nameof(proposal));  

        if (!ModelState.IsValid) //Check: Did the comment break a rule?
        {
            Taxons = _service.GetAllTaxons();
            Observations = _service.GetObservationDetailsById(id); //"if it broke a rule, reload page"
            return Page();
        }

        if (User.Identity == null || !User.Identity.IsAuthenticated)
        {
            return RedirectToPage(new {id});
        }
        _service.createComment(id, comment, User.Identity.Name!);
        return RedirectToPage(new {id});
    }


    //Proposal Handler:
    public ActionResult OnPostProposal(int id)
    {
        ModelState.Remove(nameof(comment));  

        Taxons = _service.GetAllTaxons();
        if (!Taxons.Any(t => t.TaxonId == ProposalTaxonId))
        {
            ModelState.AddModelError(nameof(ProposalTaxonId), "Select a valid taxon.");
        }

        if (!ModelState.IsValid) //Check: Did the proposal break a rule?
        {
            Observations = _service.GetObservationDetailsById(id); //"if it broke a rule, reload page"
            return Page();
        }

        if (User.Identity == null || !User.Identity.IsAuthenticated)
        {
            return RedirectToPage(new {id});
        }
        _service.createProposal(id, proposal, User.Identity.Name!, ProposalTaxonId);
        return RedirectToPage(new {id});
    }

}
