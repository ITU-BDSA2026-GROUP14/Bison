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
    public AuthorDTO? Author { get; set; }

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
        Observations = await _postService.GetObservationsByAuthor(userId, page);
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
}