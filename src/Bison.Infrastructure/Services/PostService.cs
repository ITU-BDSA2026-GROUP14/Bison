using Bison.Core.DTOs;
using Bison.Infrastructure.Repositories;
using Bison.Core.Models;

namespace Bison.Infrastructure.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _repository;
    private readonly ISoundRepository _soundRepository;

    public PostService(IPostRepository repository, ISoundRepository soundRepository)
    {
        _repository = repository;
        _soundRepository = soundRepository;
    }

    public Task<ObservationDTO?> GetObservation(int observationId) => _repository.GetObservation(observationId);
    public Task<List<ObservationDTO>> GetObservations(int page) => _repository.GetObservations(page);
    public Task<List<ObservationDTO>> GetObservationsByAuthor(string id, int page) => _repository.GetObservationsByAuthor(id, page);
    public Task<List<CommentDTO>> GetCommentsForObservation(int observationId, int page) => _repository.GetCommentsForObservation(observationId, page);
    public Task<List<CommentDTO>> GetCommentsByAuthor(string id, int page) => _repository.GetCommentsByAuthor(id, page);
    public Task<List<ProposalDTO>> GetProposals(int page) => _repository.GetProposals(page);
    public Task<List<ProposalDTO>> GetProposalsForObservation(int observationId, int page) => _repository.GetProposalsForObservation(observationId, page);
    public Task<AuthorDTO?> GetAuthor(string id) => _repository.GetAuthor(id);
    public Task<TaxonDTO?> GetTaxon(string taxonId) => _repository.GetTaxon(taxonId);
    public Task<List<TaxonDTO>> GetTaxa() => _repository.GetTaxa();
    public Task<ImageDTO?> GetImage(int imageId) => _repository.GetImage(imageId);
    public async Task CreateObservation(string authorEmail, string text, byte[]? picture, string? pictureContentType, string? license, string? taxonId = null)
    {
        var dto = await _repository.GetAuthorByEmail(authorEmail)
            ?? throw new InvalidOperationException("Author does not exist");

        var author = new Author { Id = dto.Id };
        await _repository.CreateObservation(dto.Id, text, picture, pictureContentType, license, taxonId);
    }

    // delets a single observation from there observation id
    public Task<bool> DeleteObservation(int observationId, string authorEmail) =>
    _repository.DeleteObservation(observationId, authorEmail);

    // Creates a comment on an observation for the logged-in user
    public async Task<int> CreateComment(string authorEmail, int observationId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("A comment must have text", nameof(text));

        var userId = await GetOrCreateAuthorId(authorEmail);
        return await _repository.CreateComment(userId, observationId, text.Trim());
    }

    // Creates a proposal for which taxon an observation shows. The explanation text is optional.
    public async Task<int> CreateProposal(string authorEmail, int observationId, string taxonId, string? text)
    {
        if (string.IsNullOrWhiteSpace(taxonId))
            throw new ArgumentException("A proposal must have a taxon", nameof(taxonId));

        var userId = await GetOrCreateAuthorId(authorEmail);
        return await _repository.CreateProposal(userId, observationId, taxonId, text?.Trim() ?? "");
    }

    // retrives user data for a user
    public async Task<UserDataDTO> GetUserData(string userId)
    {
        var observations = await _repository.GetAllObservationsByAuthor(userId);
        var comments = await _repository.GetAllCommentsByAuthor(userId);
        var proposals = await _repository.GetAllProposalsByAuthor(userId);
        return new UserDataDTO(observations, comments, proposals);
    }

    // Finds the Author with this email, or creates one the first time the user posts something
    private async Task<string> GetOrCreateAuthorId(string email)
    {
        var author = await _repository.GetAuthorByEmail(email);
        return author?.Id ?? await _repository.CreateAuthor(email, email);
    }

    // retrives the spesefic sound for a taxon
    public async Task<SoundDTO?> GetTaxonSound(string scienName)
    {
        return await _soundRepository.GetTaxonSound(scienName);
    }

    // deletes an author along with its comments and proposals
    // Observation can be kept
    public async Task ForgetAuthor(string userId, bool keepObservations)
    {
        if (keepObservations)
        {
            // Keep all posts online, shown as "deleted user"
            await _repository.DetachPostsFromAuthor(userId);
        }
        else
        {
            // Hide all posts in the app. The rows stay in the database (soft delete)
            await _repository.DeleteCommentsByAuthor(userId);
            await _repository.DeleteProposalsByAuthor(userId);
            await _repository.DeleteObservationsByAuthor(userId);
        }
    }
}
