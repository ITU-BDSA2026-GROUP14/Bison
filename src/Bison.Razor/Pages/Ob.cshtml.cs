using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Core.DTOs;
using Bison.Infrastructure.Services;
using Bison.Core.Interfaces;

namespace Bison.Razor.Initial.Pages;

public class ObModel : PageModel
{
    private readonly IPostService _postService;
    
    public ObservationDTO Observation { get; set; } = null!;
    public List<CommentDTO> Comments { get; set; } = new();
    public List<ProposalDTO> Proposals { get; set; } = new();
    public List<TaxonDTO> Taxa { get; set; } = new();

    // Filled in from the comment box
    [BindProperty] public string? CommentText { get; set; }

    // Filled in from the proposal box
    [BindProperty] public string? ProposalTaxonId { get; set; }
    [BindProperty] public string? ProposalText { get; set; }

    // Set containng only taxons that has sound from the xenos Database
    public HashSet<string> TaxaWithSound { get; } = new();

    public ObModel(IPostService postService)
    {
        _postService = postService;
    }

    public async Task<ActionResult> OnGet(int? id, int page = 1)
    {
        if (id is null) { return Redirect("/"); }
        if (!await LoadObservation(id.Value, page)) return NotFound();
        return Page();
    }

    // Runs when the comment form is posted (asp-page-handler="Comment")
    public async Task<ActionResult> OnPostCommentAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true) return Challenge();
        if (!await LoadObservation(id)) return NotFound();

        // Throw error if nothing written
        if (string.IsNullOrWhiteSpace(CommentText))
        {
            ModelState.AddModelError(nameof(CommentText), "Write a comment before posting.");
            return Page();
        }

        await _postService.CreateComment(User.Identity.Name!, id, CommentText);
        return RedirectToPage(new { id });
    }

    // Runs when the proposal form is posted (asp-page-handler="Proposal")
    public async Task<ActionResult> OnPostProposalAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true) return Challenge();
        if (!await LoadObservation(id)) return NotFound();

        if (ProposalTaxonId is null || Taxa.All(t => t.TaxonId != ProposalTaxonId))
        {
            ModelState.AddModelError(nameof(ProposalTaxonId), "You must select a species.");
            return Page();
        }

        await _postService.CreateProposal(User.Identity.Name!, id, ProposalTaxonId, ProposalText);
        return RedirectToPage(new { id });
    }

    public bool HasSound(string? taxonId) => !string.IsNullOrWhiteSpace(Taxa.FirstOrDefault(t => t.TaxonId == taxonId)?.TaxonScienName);
    // The name to show for a taxon id, e.g. in the list of proposals
    public string TaxonName(string? taxonId) =>
        Taxa.FirstOrDefault(t => t.TaxonId == taxonId)?.TaxonName ?? taxonId ?? "";

    // Loads everything the page shows. Returns false if the observation doesn't exist.
    private async Task<bool> LoadObservation(int id, int page = 1)
    {
        var observation = await _postService.GetObservation(id);
        if (observation is null) return false;

        Observation = observation;
        Comments = await _postService.GetCommentsForObservation(id, page);
        Proposals = await _postService.GetProposalsForObservation(id, page);
        Taxa = await _postService.GetTaxa();
        
        await LoadSounds(Proposals.Select(p => p.TaxonId).Append(Observation.TaxonId));
        return true;
    }

    private async Task LoadSounds(IEnumerable<string?> taxonIds)
    {
        foreach (var id in taxonIds.OfType<string>().Distinct())
        {
            var sci = Taxa.FirstOrDefault(t => t.TaxonId == id)?.TaxonScienName;
            if (!string.IsNullOrWhiteSpace(sci) && await _postService.GetTaxonSound(sci) is not null)
                TaxaWithSound.Add(id);
        }
    }

    public async Task<ActionResult> OnGetPictureAsync(int id)
    {
        var picture = await _postService.GetImage(id);
        if (picture is null) return NotFound();
        return File(picture.Data, picture.ContentType);
    }
    public async Task<IActionResult> OnGetSoundAsync(string taxonId)
    {
        var taxon = await _postService.GetTaxon(taxonId);
        if (taxon is null || string.IsNullOrWhiteSpace(taxon.TaxonScienName))
        {
            return NotFound();
        }

        var sound = await _postService.GetTaxonSound(taxon.TaxonScienName);
        if (sound is null) return NotFound();

        return Redirect(sound.FileUrl);
    }
}