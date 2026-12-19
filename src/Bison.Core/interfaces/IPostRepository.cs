using Microsoft.EntityFrameworkCore;
using Bison.Core.DTOs;
using Bison.Core.Models;

namespace Bison.Infrastructure.Repositories;

/// <summary>
/// Repository for reading and writing users in the database.
/// </summary>
/// <remarks>
/// All methods are async. Lookups by ID return <c>null</c> when no user is found
/// instead of throwing.
/// </remarks>

public interface IPostRepository
{
    public const int PageSize = 32;
    /// <summary> Gets a specific <see cref="Observation"/> from a observation ID</summary>
    /// <param name="observationId">The observations unique ID</param>
    /// <returns>The observation as a <see cref="ObservationDTO"/>s</returns>
    Task<ObservationDTO?> GetObservation(int observationId);

    /// <summary>Gets one page of observations, ordered by newest first. </summary>
    /// <param name="page">The zero-based page number.</param>
    /// <returns>
    /// Up to 32 ObservationDTOs for the given page,
    /// or an empty list if the page is past the last observation.
    /// </returns>
    Task<List<ObservationDTO>> GetObservations(int page);

    /// <summary>
    /// Retrieves all <see cref="Observation"/>s (newest first) as entities with their <see cref="Taxon"/> and its Parent chain loaded.
    /// </summary>
    /// <remarks> 
    /// This method is used so that the verified Dafny filter can call isSubTaxon on them.
    /// No paging: filtering has to happen first.
    /// </remarks>
    /// <returns>A list of <see cref="ObservationDTO"/>s </returns>
    Task<List<Observation>> GetObservationsWithTaxa();

    /// <summary>Gives a specific <see cref="Taxon"/> from its id with its chain loaded</summary>
    /// <param name="taxonId">The unique taxon id </param>
    /// <returns> a specific Taxon entity</returns>
    Task<Taxon?> GetTaxonEntity(string taxonId);

    /// <summary>
    /// Gets one page of <see cref="Observation"/>s written by a specific <see cref="Author"/>
    /// </summary>
    /// <param name="id">The Authors unique ID</param>
    /// <param name="page">The zero-based page number.</param>
    /// <returns> 
    /// Up to 32 <see cref="ObservationDTO"/>s for the given page,
    /// or an empty list if the page is past the last observation.
    /// </returns>
    Task<List<ObservationDTO>> GetObservationsByAuthor(string id, int page);

    /// <summary>
    /// Gets one page of <see cref="Comment"/>s written under a specific <see cref="Observation"/>
    /// </summary>
    /// <param name="id">The observations unique ID</param>
    /// <param name="page">The zero-based page number.</param>
    /// <returns> 
    /// Up to 32 <see cref="CommentDTO"/>s for the given page,
    /// or an empty list if the page is past the last comment.
    /// </returns>
    Task<List<CommentDTO>> GetCommentsForObservation(int observationId, int page);

    /// <summary>
    /// Gets one page of <see cref="Comment"/>s written by a specific <see cref="Author"/>
    /// </summary>
    /// <param name="id">The Authors unique ID</param>
    /// <param name="page">The zero-based page number.</param>
    /// <returns> 
    /// Up to 32 <see cref="CommentDTO"/>s for the given page,
    /// or an empty list if the page is past the last observation.
    /// </returns>
    Task<List<CommentDTO>> GetCommentsByAuthor(string id, int page);

    /// <summary>Gets one page of <see cref="Proposal"/>s, ordered by newest first. </summary>
    /// <param name="page">The zero-based page number.</param>
    /// <returns>
    /// Up to 32 <see cref="ObservationDTO"/>s for the given page,
    /// or an empty list if the page is past the last observation.
    /// </returns>
    Task<List<ProposalDTO>> GetProposals(int page);

    /// <summary>
    /// Gets one page of <see cref="Proposal"/>s written under a specific <see cref="Observation"/>
    /// </summary>
    /// <param name="id">The observations unique ID</param>
    /// <param name="page">The zero-based page number.</param>
    /// <returns> 
    /// Up to 32 <see cref="ProposalDTO"/>s for the given page,
    /// or an empty list if the page is past the last comment.
    /// </returns>
    Task<List<ProposalDTO>> GetProposalsForObservation(int observationId, int page);

    /// <summary> Gets a specific <see cref="Author"/></summary>
    /// <param name="id">The Authors unique ID</param>
    /// <returns>The Author entity as a <see cref="AuthorDTO"/>, can return null</returns>
    Task<AuthorDTO?> GetAuthor(string id);

    /// <summary> Gets a specific <see cref="Taxon"/></summary>
    /// <param name="taxonId">The Taxons unique ID</param>
    /// <returns>The Taxon entity as a <see cref="TaxonDTO"/>, can return null</returns>
    Task<TaxonDTO?> GetTaxon(string taxonId);

    /// <summary> Gets a specific <see cref="Image"/></summary>
    /// <param name="imageId">The Images unique ID</param>
    /// <returns>The images entity as a <see cref="ImageDTO"/>, can return null</returns>
    Task<ImageDTO?> GetImage(int imageId);

    /// <summary> Writes a new <see cref="Observation"/> into the database</summary>
    /// <param name="author">The <see cref="Author"/> entity</param>
    /// <param name="text">The observations text</param>
    /// <param name="picture">The data, <see cref="Image"> can be null</param>
    /// <param name="pictureContentType">The images format, can be null</param>
    /// <param name="license">The images license, can be null</param>
    /// <param name="taxonId">The dwc_TaxonID of the observed taxon, can be null</param>
    Task CreateObservation(string authorId, string text, byte[]? picture, string? pictureContentType, string? license, string? taxonId = null);

    /// <summary>Retrieves all <see cref="Taxon"/>s sorted by name</summary>
    /// <remarks> Used for choosing a proposal on the frontpage</remarks>
    /// <returns>A list of Taxon entities as <see cref="ImageDTO"></returns>
    Task<List<TaxonDTO>> GetTaxa();

    /// <summary> Writes a new <see cref="Comment"/> into the database</summary>
    /// <param name="userId">The <see cref="Author">s unique id</param>
    /// <param name="observationId">The <see cref="Observations">s unique id</param>
    /// <param name="text">The comment written by the author</param>
    Task<int> CreateComment(string userId, int observationId, string text);

    /// <summary> Writes a new <see cref="Proposal"/> into the database</summary>
    /// <param name="userId">The <see cref="Author">s unique id</param>
    /// <param name="observationId">The <see cref="Observations">s unique id</param>
    /// <param name="taxonId">The <see cref="Taxon">s unique id</param>
    /// <param name="text">The text written by the author</param>
    Task<int> CreateProposal(string userId, int observationId, string taxonId, string text);

    /// <summary> Gets a specific <see cref="Author"/> from a unique email</summary>
    /// <param name="email">The authors unique email</param>
    /// <returns>The specific <see cref="AuthorDTO"/>, </returns>
    Task<AuthorDTO?> GetAuthorByEmail(string email);

    /// <summary> Writes a new <see cref="Author"/> into the database</summary>
    /// <param name="userName">The <see cref="Author">s username</param>
    /// <param name="email">The authors unique email</param>
    Task<string> CreateAuthor(string userName, string email);


    /// <summary>
    /// Gets all observations of <see cref="Observation"/>s written by a specific <see cref="Author"/>
    /// </summary>
    /// <param name="id">The <see cref="Author"/> unique ID</param>
    /// <returns> A list of <see cref="ObservationDTO"/>s </returns>
    Task<List<ObservationDTO>> GetAllObservationsByAuthor(string id);

    /// <summary>Retrieves all <see cref="Comment"/>s from a <see cref="Author"/> </summary>
    /// <remarks>Used for the creation of <see cref="UserDataDTO"/> </remarks>
    /// <param name="id">The Authors unique ID</param>
    /// <returns> A list of all <see cref="CommentDTO"/>s connected to a user</returns>
    Task<List<CommentDTO>> GetAllCommentsByAuthor(string id);

    /// <summary>Retrieves all <see cref="Proposals"/>s from a <see cref="Author"/> </summary>
    /// <remarks>Used for the creation of <see cref="UserDataDTO"/> </remarks>
    /// <param name="id">The Authors unique ID</param>
    /// <returns> A list of all <see cref="ProposalDTO"/>s connected to a user</returns>
    Task<List<ProposalDTO>> GetAllProposalsByAuthor(string id);

    /// <summary>Deletes all <see cref="Comment"/>s from a user the database</summary>
    /// <remarks> Used for the "forget me" feature</remarks>
    /// <param name="userId">The <see cref="Author"/>s unique ID</param>
    Task DeleteCommentsByAuthor(string userId);

    /// <summary>Deletes all <see cref="Proposal"/>s from a user the database</summary>
    /// <remarks>Used for the "forget me" feature</remarks>
    /// <param name="userId">The <see cref="Author"/>s unique ID</param>
    Task DeleteProposalsByAuthor(string userId);

    /// <summary>Deletes all <see cref="Observation"/>s from a user the database</summary>
    /// <remarks> Used for the "forget me" feature</remarks>
    /// <param name="userId">The <see cref="Author"/>s unique ID</param>
    Task DeleteObservationsByAuthor(string userId);

    /// <summary>Detaches all <see cref="Post"/>s (observations, comments and proposals) from the <see cref="Author"/></summary>
    /// <remarks>
    /// Detaching in this case means the posts stay on the page,
    /// but are shown as "deleted user" instead of the author's name.
    /// Used for the "forget me" feature
    /// </remarks>
    /// <param name="userId">The <see cref="Author"/>s unique ID</param>
    Task DetachPostsFromAuthor(string userId);

    /// <summary>Deletes a specific <see cref="Observation"/> from a user the database</summary>
    /// <remarks> Used for the "forget me" feature</remarks>
    /// <param name="observationId">The observations unique ID</param>
    /// <param name="authorEmail">The <see cref="Author"/>s unique email</param>
    Task<bool> DeleteObservation(int observationId, string authorEmail);
}