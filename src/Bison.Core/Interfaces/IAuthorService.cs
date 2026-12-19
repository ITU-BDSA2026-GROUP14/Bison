using Microsoft.EntityFrameworkCore;
using Bison.Core.DTOs;
using Bison.Core.Models;

namespace Bison.Core.Interfaces;

/// <summary>
/// Repository for reading and writing users in the database.
/// </summary>
/// <remarks>
/// All methods are async. Lookups by ID return <c>null</c> when no user is found
/// instead of throwing.
/// </remarks>

public interface IAuthorService
{
    /// <inheritdoc cref="IAuthorRepository.GetAuthor(string)"/>
    Task<AuthorDTO?> GetAuthor(string id);

    /// <summary> Creates a <see cref="UserDataDTO"/></summary>
    /// <param name="userId">The <see cref="Author"/>s unique ID</param>
    /// <returns>A UserDataDTO, comprised of all comments, proposals and observations for said user</returns>
    Task<UserDataDTO> GetUserData(string userId);

    /// <summary> Delets a <see cref="Author"/>from the database with there User data </summary>
    /// <remarks> If chosen a user can keep there observations public but as anonymous</remarks>
    /// <param name="userId">The <see cref="Author"/>s unique ID</param>
    /// <param name="keepObservation">The boolean desicding weather or not the users Observations will be deleted</param>
    Task ForgetAuthor(string userId, bool keepObservations);
}