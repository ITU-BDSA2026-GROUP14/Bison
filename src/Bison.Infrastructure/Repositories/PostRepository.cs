using Bison.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Bison.Core.DTOs;
using Bison.Core.Models;
using System.Net;

namespace Bison.Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private const string timestampFormat = "MM/dd/yy H:mm:ss";
    private readonly BisonDBContext _context;
    private const int pageSize = 32;

    public PostRepository(BisonDBContext context)
    {
        _context = context;

    }

    // Retrieve an Observation from its id
    public async Task<ObservationDTO?> GetObservation(int observationId)
    {
        var obs = await _context.Observations
        .Include(o => o.Author)
        .Include(o => o.Image)
        .Include(o => o.Taxon)
        .FirstOrDefaultAsync(o => o.PostId == observationId);

        if (obs is null) return null;

        return new ObservationDTO(
            obs.PostId,
            obs.Text,
            obs.TimeStamp.ToString(timestampFormat),
            obs.AuthorId,
            obs.Author?.UserName,
            obs.ImageId,
            obs.Image != null ? obs.Image.License : null,
            obs.Taxon?.VernacularName ?? obs.Taxon?.ScienName
            );
    }

    // Retrieves a page Observations from the database
    public async Task<List<ObservationDTO>> GetObservations(int page = 1)
    {
        return await _context.Observations
        .OrderByDescending(o => o.TimeStamp)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(o => new ObservationDTO(
            o.PostId,
            o.Text,
            o.TimeStamp.ToString(timestampFormat),
            o.AuthorId,
            o.Author != null ? o.Author.UserName : null,
            o.ImageId,
            o.Image != null ? o.Image.License : null,
            o.Taxon != null ? o.Taxon.VernacularName ?? o.Taxon.ScienName : null
        ))
        .ToListAsync();
    }

    // Retrieves all Observations (newest first) as entities with their Taxon and its Parent chain loaded,
    // so the verified Dafny filter can call isSubTaxon on them. No paging: filtering has to happen first.
    public async Task<List<Observation>> GetObservationsWithTaxa()
    {
        // Loading all taxa first lets EF Core link every Parent/Children navigation in memory,
        // so we don't need a recursive Include for the taxon hierarchy.
        await _context.Taxons.ToListAsync();

        return await _context.Observations
        .Include(o => o.Author)
        .Include(o => o.Image)
        .Include(o => o.Taxon)
        .OrderByDescending(o => o.TimeStamp)
        .ToListAsync();
    }

    // Retrieves a Taxon entity (with its Parent chain loaded) from its dwc_TaxonID
    public async Task<Taxon?> GetTaxonEntity(string taxonId)
    {
        await _context.Taxons.ToListAsync();
        return await _context.Taxons.FirstOrDefaultAsync(t => t.dwc_TaxonID == taxonId);
    }

    // Retrieves all Observations from a specific Author by Id
    public async Task<List<ObservationDTO>> GetObservationsByAuthor(string id, int page)
    {
        return await _context.Observations
        .OrderByDescending(o => o.TimeStamp)
        .Where(o => o.AuthorId == id)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(o => new ObservationDTO(
            o.PostId,
            o.Text,
            o.TimeStamp.ToString(timestampFormat),
            o.AuthorId,
            o.Author != null ? o.Author.UserName : null,
            o.ImageId,
            o.Image != null ? o.Image.License : null,
            o.Taxon != null ? o.Taxon.VernacularName ?? o.Taxon.ScienName : null
        ))
        .ToListAsync();
    }

    // Retrieves a page of Comments for a specific Observation
    public async Task<List<CommentDTO>> GetCommentsForObservation(int observationId, int page = 1)
    {
        var comments = await _context.Comments
        .Include(o => o.Author)
        .OrderByDescending(c => c.TimeStamp)
        .Where(c => c.Observation.PostId == observationId)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        return comments.Select(c => new CommentDTO(
            c.PostId,
            c.TimeStamp.ToString(timestampFormat),
            c.Text,
            c.Author?.Id,
            c.Author?.UserName
        ))
        .ToList();
    }

    // Retrieves a page of Comments by a specific Author
    public async Task<List<CommentDTO>> GetCommentsByAuthor(string id, int page = 1)
    {
        var comments = await _context.Comments
        .Include(o => o.Author)
        .OrderByDescending(c => c.TimeStamp)
        .Where(c => c.AuthorId == id)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        return comments.Select(c => new CommentDTO(
            c.PostId,
            c.TimeStamp.ToString(timestampFormat),
            c.Text,
            c.Author?.Id,
            c.Author?.UserName
        ))
        .ToList();
    }

    // Retrieves a page of proposals
    public async Task<List<ProposalDTO>> GetProposals(int page)
    {
        var proposals = await _context.Proposals
        .Include(o => o.Author)
        .Include(p => p.Taxon)
        .OrderByDescending(p => p.TimeStamp)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        return proposals.Select(p => new ProposalDTO(
            p.PostId,
            p.Text,
            p.TimeStamp.ToString(timestampFormat),
            p.Author?.Id,
            p.Author?.UserName,
            p.Taxon.dwc_TaxonID
        ))
        .ToList();
    }

    // Retrieves a page of Proposals for a specific Observation
    public async Task<List<ProposalDTO>> GetProposalsForObservation(int observationId, int page = 1)
    {
        var proposals = await _context.Proposals
        .Include(o => o.Author)
        .Include(p => p.Taxon)
        .OrderByDescending(p => p.TimeStamp)
        .Where(p => p.Observation.PostId == observationId)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        return proposals.Select(p => new ProposalDTO(
            p.PostId,
            p.Text,
            p.TimeStamp.ToString(timestampFormat),
            p.Author?.Id,
            p.Author?.UserName,
            p.Taxon.dwc_TaxonID
        ))
        .ToList();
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

    // Retrieves Taxon from its id
    public async Task<TaxonDTO?> GetTaxon(string taxonId)
    {
        var taxon = await _context.Taxons
        .Include(t => t.Parent)
        .FirstOrDefaultAsync(t => t.dwc_TaxonID == taxonId);
        if (taxon is null) return null;
        return new TaxonDTO(
            taxon.dwc_TaxonID,
            taxon.ScienName,
            taxon.VernacularName,
            taxon.Parent?.dwc_TaxonID,
            taxon.ScienName
        );
    }

    // Writes a observation into the databaser
    public async Task CreateObservation(string authorId, string text, byte[]? picture, string? pictureContentType, string? license, string? taxonId = null)
    {
        var author = await _context.Authors.FindAsync(authorId)
            ?? throw new InvalidOperationException($"No author with id {authorId}"); // if user dosnt exist something went very wong, stop the program
        
        var observation = new Observation
        {
            Text = text,
            TimeStamp = DateTime.Now,
            Author = author
        };

        // create image if its filled in
        if (picture != null)
        {
            observation.Image = new Image { Data = picture, ContentType = pictureContentType!, License = license };
        }
        if (taxonId != null)
        {
            observation.Taxon = await _context.Taxons.FirstOrDefaultAsync(t=> t.dwc_TaxonID == taxonId)
            ?? throw new ArgumentException($"No taxon with id {taxonId}", nameof(taxonId));
        }
        _context.Observations.Add(observation);
        await _context.SaveChangesAsync();
    }


    // retrives a image from its Id
    public async Task<ImageDTO?> GetImage(int imageId)
    {
        var image = await _context.Images.FindAsync(imageId);
        if (image is null) return null;
        return new ImageDTO(image.ImageId, image.Data, image.ContentType);
    }

    // Retrieves all Taxa, sorted by name, e.g. for choosing one in a proposal
    public async Task<List<TaxonDTO>> GetTaxa()
    {
        var taxa = await _context.Taxons
        .Include(t => t.Parent)
        .OrderBy(t => t.VernacularName ?? t.ScienName)
        .ToListAsync();

        return taxa.Select(t => new TaxonDTO(
            t.dwc_TaxonID,
            t.ScienName,
            t.VernacularName,
            t.Parent?.dwc_TaxonID,
            t.ScienName
        ))
        .ToList();
    }

    // Creates a new Comment on an Observation and returns its id
    public async Task<int> CreateComment(string userId, int observationId, string text)
    {
        var author = await _context.Authors.FindAsync(userId)
            ?? throw new ArgumentException($"No author with id {userId}", nameof(userId));
        var observation = await _context.Observations.FirstOrDefaultAsync(o => o.PostId == observationId)
            ?? throw new ArgumentException($"No observation with id {observationId}", nameof(observationId));

        var comment = new Comment
        {
            Text = text,
            TimeStamp = DateTime.Now,
            Author = author,
            Observation = observation
        };
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment.PostId;
    }

    // Creates a new Proposal (a suggested Taxon) on an Observation and returns its id
    public async Task<int> CreateProposal(string userId, int observationId, string taxonId, string text)
    {
        var author = await _context.Authors.FindAsync(userId)
            ?? throw new ArgumentException($"No author with id {userId}", nameof(userId));
        var observation = await _context.Observations.FirstOrDefaultAsync(o => o.PostId == observationId)
            ?? throw new ArgumentException($"No observation with id {observationId}", nameof(observationId));
        var taxon = await _context.Taxons.FirstOrDefaultAsync(t => t.dwc_TaxonID == taxonId)
            ?? throw new ArgumentException($"No taxon with id {taxonId}", nameof(taxonId));

        var proposal = new Proposal
        {
            Text = text,
            TimeStamp = DateTime.Now,
            Author = author,
            Observation = observation,
            Taxon = taxon
        };
        _context.Proposals.Add(proposal);
        await _context.SaveChangesAsync();
        return proposal.PostId;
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

    // Gets all observations from a author
    public async Task<List<ObservationDTO>> GetAllObservationsByAuthor(string id)
    {
        return await _context.Observations
        .OrderByDescending(o => o.TimeStamp)
        .Where(o => o.AuthorId == id)
        .Select(o => new ObservationDTO(
            o.PostId,
            o.Text,
            o.TimeStamp.ToString(timestampFormat),
            o.AuthorId,
            o.Author != null ? o.Author.UserName : null,
            o.ImageId,
            o.Image != null ? o.Image.License : null,
            o.Taxon != null ? o.Taxon.VernacularName ?? o.Taxon.ScienName : null
        ))
        .ToListAsync();
    }

    // get all coments from a author
    public async Task<List<CommentDTO>> GetAllCommentsByAuthor(string id)
    {
        return await _context.Comments
        .OrderByDescending(c => c.TimeStamp)
        .Where(c => c.AuthorId == id)
        .Select(c => new CommentDTO(
            c.PostId,
            c.TimeStamp.ToString(timestampFormat),
            c.Text,
            c.AuthorId,
            c.Author != null ? c.Author.UserName : null
        ))
        .ToListAsync();
    }

    // gets all proposals made from author
    public async Task<List<ProposalDTO>> GetAllProposalsByAuthor(string id)
    {
        return await _context.Proposals
        .OrderByDescending(p => p.TimeStamp)
        .Where(p => p.AuthorId == id)
        .Select(p => new ProposalDTO(
            p.PostId,
            p.Text,
            p.TimeStamp.ToString(timestampFormat),
            p.AuthorId,
            p.Author != null ? p.Author.UserName : null,
            p.Taxon.dwc_TaxonID
        ))
        .ToListAsync();
    }

    // deletes all comments made by a spesefic autohor
    public async Task DeleteCommentsByAuthor(string userId)
    {
        var comments = await _context.Comments
            .Where(c => c.AuthorId == userId)
            .ToListAsync();

        foreach (var comment in comments)
        {
            comment.IsDeleted = true;
            comment.AuthorId = null;
        }
        await _context.SaveChangesAsync();
    }

    // delets all proposals made a author
    public async Task DeleteProposalsByAuthor(string userId)
    {
        var proposals = await _context.Proposals
            .Where(c => c.AuthorId == userId)
            .ToListAsync();

        foreach (var proposal in proposals)
        {
            proposal.IsDeleted = true;
            proposal.AuthorId = null;
        }
        await _context.SaveChangesAsync();
    }

    public async Task DeleteObservationsByAuthor(string userId)
    {
        var observations = await _context.Observations
            .Where(c => c.AuthorId == userId)
            .ToListAsync();

        foreach (var observation in observations)
        {
            observation.IsDeleted = true;
            observation.AuthorId = null;
        }
        await _context.SaveChangesAsync();
    }

    public async Task DetachPostsFromAuthor(string userId)
    {
        // Posts holds observations, comments and proposals, since they all inherit from Post
        var posts = await _context.Posts
            .Where(p => p.AuthorId == userId)
            .ToListAsync();

        foreach (var post in posts)
        {
            post.AuthorId = null;
        }
        await _context.SaveChangesAsync();
    }

    // Deltes a spesefic observation
    public async Task<bool> DeleteObservation(int observationId, string authorEmail)
    {
        var observation = await _context.Observations
            .Include(o => o.Author)
            .Include(o => o.Image)
            .Include(o => o.Comments)
            .Include(o => o.Proposals)
            .FirstOrDefaultAsync(o => o.PostId == observationId);

        // Author is null for observations kept by a forgotten user
        if (observation is null || observation.Author?.Email != authorEmail)
            return false;

        if (observation.Image is not null)
            _context.Images.Remove(observation.Image);

        _context.Observations.Remove(observation);
        await _context.SaveChangesAsync();
        return true;
    }
}



