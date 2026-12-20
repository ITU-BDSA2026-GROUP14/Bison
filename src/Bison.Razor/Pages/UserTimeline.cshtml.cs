using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Core.DTOs;
using Bison.Infrastructure.Services;
using Bison.Core.Interfaces;

namespace Bison.Razor.Initial.Pages;

public class UserTimelineModel : PageModel
{
    public int CurrentPage { get; set; }
    private readonly IPostService _postService;
    private readonly IAuthorService _authorService;
    
    public List<ObservationDTO> Observations { get; set; } = new();

    // All taxa, for choosing which taxon to filter the timeline by
    public List<TaxonDTO> Taxa { get; set; } = new();

    public AuthorDTO? Author { get; set; }
    public HashSet<string> TaxaWithSound { get; } = new();

    public UserTimelineModel(IPostService postService, IAuthorService authorService)
    {
        _postService = postService;
        _authorService = authorService;

    }

    public async Task<ActionResult> OnGet(string userId, [FromQuery] int page = 1)
    {
        if (page < 1) page = 1;
        CurrentPage = page;
        Author = await _authorService.GetAuthor(userId);
        if (Author is null) return NotFound();   // optional, for an unknown user ID

        Taxa = await _postService.GetTaxa();
        Observations = await _postService.GetObservationsByAuthor(userId, page);
        await LoadSounds(Observations.Select(o => o.TaxonId));
        return Page();
    }

    public async Task<ActionResult> OnPostDeleteAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true) return Challenge();

        var deleted = await _postService.DeleteObservation(id, User.Identity!.Name!);
        if (!deleted)
            TempData["ErrorMessage"] = "You can only delete your own observations.";

        return RedirectToPage();
    }

    // checks if a taxa has sound
    public bool HasSound(string? taxonId) =>
        !string.IsNullOrEmpty(taxonId) && TaxaWithSound.Contains(taxonId);

    // loads the sound from the xenos database
    private async Task LoadSounds(IEnumerable<string?> taxonIds)
    {
        foreach (var id in taxonIds.OfType<string>().Distinct())
        {
            var sci = Taxa.FirstOrDefault(t => t.TaxonId == id)?.TaxonScienName;
            if (!string.IsNullOrWhiteSpace(sci) && await _postService.GetTaxonSound(sci) is not null)
                TaxaWithSound.Add(id);
        }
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