using Microsoft.EntityFrameworkCore;
using Bison.Core.DTOs;
using Bison.Core.Models;

namespace Bison.Core.Interfaces;

/// <summary>
/// Repository for reading and writing Images Into the database
/// </summary>
/// <remarks>
/// All methods are async. Lookups by ID return <c>null</c> when no user is found
/// instead of throwing.
/// </remarks>

public interface IImageRepository
{
    /// <summary> Gets a specific <see cref="Image"/></summary>
    /// <param name="imageId">The Images unique ID</param>
    /// <returns>The images entity as a <see cref="ImageDTO"/>, can return null</returns>
    Task<ImageDTO?> GetImage(int imageId);
}