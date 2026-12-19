using Bison.Core.DTOs;
using Bison.Infrastructure.Repositories;
using Bison.Core.Models;
using Bison.Core.Interfaces;


namespace Bison.Infrastructure.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    private readonly ISoundRepository _soundRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IImageRepository _imageRepository;
    private readonly ITaxonRepository _taxonRepository;


    public PostService(
        IPostRepository postRepository, 
        IAuthorRepository authorRepository, 
        ISoundRepository soundRepository,
        IImageRepository imageRepository,
        ITaxonRepository taxonRepository
        )
    {
        _postRepository = postRepository;
        _soundRepository = soundRepository;
        _authorRepository = authorRepository;
        _imageRepository = imageRepository;
        _taxonRepository = taxonRepository;
    }

    public Task<ObservationDTO?> GetObservation(int observationId) => _postRepository.GetObservation(observationId);
    public Task<List<ObservationDTO>> GetObservations(int page) => _postRepository.GetObservations(page);
    public Task<List<ObservationDTO>> GetObservationsByAuthor(string id, int page) => _postRepository.GetObservationsByAuthor(id, page);
    public Task<List<CommentDTO>> GetCommentsForObservation(int observationId, int page) => _postRepository.GetCommentsForObservation(observationId, page);
    public Task<List<CommentDTO>> GetCommentsByAuthor(string id, int page) => _postRepository.GetCommentsByAuthor(id, page);
    public Task<List<ProposalDTO>> GetProposals(int page) => _postRepository.GetProposals(page);
    public Task<List<ProposalDTO>> GetProposalsForObservation(int observationId, int page) => _postRepository.GetProposalsForObservation(observationId, page);

    // public Task<AuthorDTO?> GetAuthor(string id) => _postRepository.GetAuthor(id);

    public Task<TaxonDTO?> GetTaxon(string taxonId) => _taxonRepository.GetTaxon(taxonId);
    public Task<List<TaxonDTO>> GetTaxa() => _taxonRepository.GetTaxa();
    public Task<ImageDTO?> GetImage(int imageId) => _imageRepository.GetImage(imageId);
    public async Task CreateObservation(string authorEmail, string text, byte[]? picture, string? pictureContentType, string? license, string? taxonId = null)
    {
        var dto = await _authorRepository.GetAuthorByEmail(authorEmail)
            ?? throw new InvalidOperationException("Author does not exist");

        var author = new Author { Id = dto.Id };
        await _postRepository.CreateObservation(dto.Id, text, picture, pictureContentType, license);
        await _postRepository.CreateObservation(dto.Id, text, picture, pictureContentType, license, taxonId);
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
        var dto = await _authorRepository.GetAuthorByEmail(authorEmail)
            ?? throw new InvalidOperationException("Author does not exist");

        var author = new Author { Id = dto.Id };
        await _postRepository.CreateObservation(dto.Id, text, picture, pictureContentType, license);
        await _repository.CreateObservation(dto.Id, text, picture, pictureContentType, license, taxonId);
    }

    // delets a single observation from there observation id
    public Task<bool> DeleteObservation(int observationId, string authorEmail) =>
    _postRepository.DeleteObservation(observationId, authorEmail);

    // Creates a comment on an observation for the logged-in user
    public async Task<int> CreateComment(string authorEmail, int observationId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("A comment must have text", nameof(text));

        var userId = await GetOrCreateAuthorId(authorEmail);
        return await _postRepository.CreateComment(userId, observationId, text.Trim());
    }

    // Creates a proposal for which taxon an observation shows. The explanation text is optional.
    public async Task<int> CreateProposal(string authorEmail, int observationId, string taxonId, string? text)
    {
        if (string.IsNullOrWhiteSpace(taxonId))
            throw new ArgumentException("A proposal must have a taxon", nameof(taxonId));

        var userId = await GetOrCreateAuthorId(authorEmail);
        return await _postRepository.CreateProposal(userId, observationId, taxonId, text?.Trim() ?? "");
    }

    // retrives the spesefic sound for a taxon
    public async Task<SoundDTO?> GetTaxonSound(string scienName)
    {
        return await _soundRepository.GetTaxonSound(scienName);
    }

    // Finds the Author with this email, or creates one the first time the user posts something
    private async Task<string> GetOrCreateAuthorId(string email)
    {
        var author = await _authorRepository.GetAuthorByEmail(email);
        return author?.Id ?? await _authorRepository.CreateAuthor(email, email);
    }
}
