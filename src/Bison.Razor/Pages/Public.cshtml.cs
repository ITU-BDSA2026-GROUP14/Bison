using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Core.DTOs;
using Bison.Infrastructure.Services;
using Bison.Core.Interfaces;
using Bison.Core.Models;

namespace Bison.Razor.Initial.Pages;

public class PublicModel : PageModel
{

    public int CurrentPage { get; set; }

    [BindProperty] public string Text { get; set; } = null!;

    [BindProperty] public IFormFile? Picture { get; set; }

    [BindProperty] public string? License { get; set; }

    [BindProperty] public string? TaxonId { get; set; }

    private readonly IPostService _postService;
    private readonly IFilterService _filterService;
    public List<ObservationDTO> Observations { get; set; } = null!;

    // All taxa, for choosing which taxon to filter the timeline by
    public List<TaxonDTO> Taxa { get; set; } = new();

    // The dwc_TaxonID of the taxon the timeline is filtered by, or null when not filtering
    public string? SelectedTaxon { get; set; }

    // Set that only holds taxons with sound conected from the xenos database
    public HashSet<string> TaxaWithSound { get; } = new();

    public PublicModel(IPostService postService, IFilterService filterService)
    {
        _postService = postService;
        _filterService = filterService;
    }

    public async Task<ActionResult> OnGet([FromQuery] int page = 1, [FromQuery] string? taxon = null)
    {
        if (page < 1) page = 1;
        CurrentPage = page;
        Taxa = await _postService.GetTaxa();

        if (string.IsNullOrWhiteSpace(taxon))
        {
            Observations = await _postService.GetObservations(page);
        }
        else
        {
            // The taxon itself and all its subtaxa, filtered by the verified Dafny code
            SelectedTaxon = taxon;
            Observations = await _filterService.GetObservationsByTaxon(taxon, page);
        }
        // loads taxon sounds into hasset
        await LoadSounds(Observations.Select(o => o.TaxonId));
        return Page();
    }

    // loads the sound from the database
    private async Task LoadSounds(IEnumerable<string?> taxonIds)
    {
        foreach (var id in taxonIds.OfType<string>().Distinct())
        {
            var sci = Taxa.FirstOrDefault(t => t.TaxonId == id)?.TaxonScienName;
            if (!string.IsNullOrWhiteSpace(sci) && await _postService.GetTaxonSound(sci) is not null)
                TaxaWithSound.Add(id);
        }
    }

    // checks if a taxa has sound
    public bool HasSound(string? taxonId) =>
        !string.IsNullOrEmpty(taxonId) && TaxaWithSound.Contains(taxonId);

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
    public async Task<ActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated != true) return Challenge();
        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (Picture != null && (!allowedTypes.Contains(Picture.ContentType) || Picture.Length > 5 * 1024 * 1024))


        {
            TempData["ErrorMessage"] = "Invalid picture. Please upload a valid image file (JPEG, PNG, GIF, or WebP) under 5MB.";
            return RedirectToPage("/Public", new { page = 1 });
        }
        if (Picture != null && (License is null || !Licenses.CreativeCommons.ContainsKey(License)))
        {
            TempData["ErrorMessage"] = "Choose a license for your picture";
            return RedirectToPage("/Public", new { page = 1 });
        }

        if (string.IsNullOrWhiteSpace(Text))
        {
            TempData["ErrorMessage"] = "Write what you spotted";
            return RedirectToPage("/Public", new { page = 1 });
        }

        if (TaxonId != null && await _postService.GetTaxon(TaxonId) is null)
        {
            TempData["ErrorMessage"] = "The chosen taxon does not exist";
            return RedirectToPage("/Public", new { page = 1 });
        }

        if (Picture != null)
        {
            using var memoryStream = new MemoryStream();
            await Picture.CopyToAsync(memoryStream);
            var pictureBytes = memoryStream.ToArray();
            var pictureContentType = Picture.ContentType;

            await _postService.CreateObservation(User.Identity!.Name!, Text, pictureBytes, pictureContentType, License, TaxonId);
        }
        else
        {
            await _postService.CreateObservation(User.Identity!.Name!, Text, null, null, null, TaxonId);
        }
        return RedirectToPage("/Public", new { page = 1 });
    }
}