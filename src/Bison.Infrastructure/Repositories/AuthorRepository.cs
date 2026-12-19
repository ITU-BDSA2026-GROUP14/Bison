using Bison.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Core.Interfaces;
using System.Net;

namespace Bison.Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private const string timestampFormat = "MM/dd/yy H:mm:ss";
    private readonly BisonDBContext _context;
    private const int pageSize = 32;

    public AuthorRepository(BisonDBContext context)
    {
        _context = context;
    }

    /// <summary> Gets a specific <see cref="Author"/></summary>
    /// <param name="id">The Authors unique ID</param>
    /// <returns>The Author entity as a <see cref="AuthorDTO"/>, can return null</returns>
    Task<AuthorDTO?> GetAuthor(string id);

    /// <summary> Gets a specific <see cref="Author"/> from a unique email</summary>
    /// <param name="email">The authors unique email</param>
    /// <returns>The specific <see cref="AuthorDTO"/>, </returns>
    Task<AuthorDTO?> GetAuthorByEmail(string email);

    /// <summary> Writes a new <see cref="Author"/> into the database</summary>
    /// <param name="userName">The <see cref="Author">s username</param>
    /// <param name="email">The authors unique email</param>
    Task<string> CreateAuthor(string userName, string email);
}