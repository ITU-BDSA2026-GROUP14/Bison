using Bison.Core.DTOs;
 
namespace Bison.Core.Interfaces;
 
public interface IPostService
{
    /// <inheritdoc cref="IPostRepository.GetObservation(int)"/>
    Task<ObservationDTO?> GetObservation(int observationId);
 
    /// <inheritdoc cref="IPostRepository.GetObservations(int)"/>
    Task<List<ObservationDTO>> GetObservations(int page);
 
    /// <inheritdoc cref="IPostRepository.GetObservationsByAuthor(string, int)"/>
    Task<List<ObservationDTO>> GetObservationsByAuthor(string id, int page);
 
    /// <inheritdoc cref="IPostRepository.GetCommentsForObservation(int, int)"/>
    Task<List<CommentDTO>> GetCommentsForObservation(int observationId, int page);
 
    /// <inheritdoc cref="IPostRepository.GetCommentsByAuthor(string, int)"/>
    Task<List<CommentDTO>> GetCommentsByAuthor(string id, int page);
 
    /// <inheritdoc cref="IPostRepository.GetProposals(int)"/>
    Task<List<ProposalDTO>> GetProposals(int page);
 
    /// <inheritdoc cref="IPostRepository.GetProposalsForObservation(int, int)"/>
    Task<List<ProposalDTO>> GetProposalsForObservation(int observationId, int page);
 
    /// <inheritdoc cref="IPostRepository.CreateObservation(string, string, byte[], string, string, string)"/>
    Task CreateObservation(string authorEmail, string text, byte[]? picture, string? pictureContentType, string? license, string? taxonId = null);
 
 
    // Task<AuthorDTO?> GetAuthor(string id);
 
    /// <inheritdoc cref="IPostRepository.GetTaxon(string)"/>
    Task<TaxonDTO?> GetTaxon(string taxonId);
 
    /// <inheritdoc cref="IPostRepository.GetImage(int)"/>
    Task<ImageDTO?> GetImage(int imageId);
 
    /// <inheritdoc cref="IPostRepository.GetTaxa"/>
    Task<List<TaxonDTO>> GetTaxa();
 
    /// <inheritdoc cref="IPostRepository.CreateComment(string, int, string)"/>
    Task<int> CreateComment(string authorEmail, int observationId, string text);
 
    /// <inheritdoc cref="IPostRepository.CreateProposal(string, int, string, string)"/>
    Task<int> CreateProposal(string authorEmail, int observationId, string taxonId, string? text);
 
    /// <inheritdoc cref="ISoundRepository.GetTaxonSound(string)"/>
    Task<SoundDTO?> GetTaxonSound(string taxonId);
 
    /// <inheritdoc cref="IPostRepository.DeleteObservation(int, string)"/>
    Task<bool> DeleteObservation(int observationId, string authorEmail);
}