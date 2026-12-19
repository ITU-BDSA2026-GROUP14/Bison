using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Core.Interfaces;

namespace Bison.Infrastructure.Services;

public class AuthorService : IAuthorService
{
    private readonly IPostRepository _postRepository;
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IPostRepository postRepository, IAuthorRepository authorRepository)
    {
        _postRepository = postRepository;
        _authorRepository = authorRepository;
    }
    
    // gets author from Id
    public Task<AuthorDTO?> GetAuthor(string id) => _authorRepository.GetAuthor(id);

    // Retrieves all data connected to a user
    public async Task<UserDataDTO> GetUserData(string userId)
    {
        var observations = await _postRepository.GetAllObservationsByAuthor(userId);
        var comments = await _postRepository.GetAllCommentsByAuthor(userId);
        var proposals = await _postRepository.GetAllProposalsByAuthor(userId);
        return new UserDataDTO(observations, comments, proposals);
    }
    
    // deletes an author along with its comments and proposals
    // Observation can be kept
    public async Task ForgetAuthor(string userId, bool keepObservations)
    {
        await _postRepository.DeleteCommentsByAuthor(userId); 
        await _postRepository.DeleteProposalsByAuthor(userId);

        if (keepObservations)
            await _postRepository.DetachObservationsFromAuthor(userId); // Keeps observations on site but anonmoys
        else
            await _postRepository.DeleteObservationsByAuthor(userId); // Deltes observations as well
    }
}