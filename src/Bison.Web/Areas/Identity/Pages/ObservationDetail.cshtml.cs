using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Models;

namespace Bison.Web.Pages;

public class ObservationDetailModel : PageModel
{
    private readonly IObservationService _service;
    public ObservationDetailViewModel Observations { get; set; }

    public List<Taxon> Taxons { get; set; } = new List<Taxon>(); //For proposal dropdown

    //Adding Bind properties: coupling data with the UI for flow
    [BindProperty]
    public string comment {get; set;} = string.Empty; //the comment text

    [BindProperty]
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
        if (User.Identity == null || !User.Identity.IsAuthenticated) // String.IsNullOrEmpty //Or WhiteSpace?? 
        {
            return RedirectToPage(new {id});
        }
        _service.createComment(id, comment, User.Identity.Name!);
        return RedirectToPage(new {id});
    }


    //Proposal Handler:
    public ActionResult OnPostProposal(int id)
    {
         if (User.Identity == null || !User.Identity.IsAuthenticated) //String.IsNullOrEmpty //Or WhiteSpace?? 
        {
            return RedirectToPage(new {id});
        }
        _service.createProposal(id, proposal, User.Identity.Name!, ProposalTaxonId);
        return RedirectToPage(new {id});
    }

}
