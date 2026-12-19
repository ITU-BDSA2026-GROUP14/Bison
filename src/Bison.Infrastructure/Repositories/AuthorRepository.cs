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

    public AuthorRepository(BisonDBContext context)
    {
        _context = context;
    }

    // Retrieves an Author from a id
    public async Task<AuthorDTO?> GetAuthor(string id)
    {
        var author = await _context.Authors
        .FirstOrDefaultAsync(a => a.Id == id);

        if (author is null) return null;

        return new AuthorDTO(
            author.Id,
            author.UserName,
            author.Email
        );
    }

    // Retrieves an Author from their email, or null if none exists
    public async Task<AuthorDTO?> GetAuthorByEmail(string email)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(a => a.Email == email);
        if (author is null) return null;

        return new AuthorDTO(author.Id, author.UserName, author.Email);
    }

    // Creates a new Author and returns its id
    public async Task<string> CreateAuthor(string userName, string email)
    {
        var author = new Author { UserName = userName, Email = email };
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author.Id;
    }
}