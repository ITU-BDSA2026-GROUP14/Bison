using Bison.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Core.Interfaces;
using System.Net;

namespace Bison.Infrastructure.Repositories;

public class TaxonRepository : ITaxonRepository
{
    private const string timestampFormat = "MM/dd/yy H:mm:ss";
    private readonly BisonDBContext _context;

    public TaxonRepository(BisonDBContext context)
    {
        _context = context;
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

    // Retrieves a Taxon entity (with its Parent chain loaded) from its dwc_TaxonID
    public async Task<Taxon?> GetTaxonEntity(string taxonId)
    {
        // Load all taxa so EF fixes up the full Parent chain (needed by the Dafny isSubTaxon filter)
        await _context.Taxons.ToListAsync();
        return await _context.Taxons.FirstOrDefaultAsync(t => t.dwc_TaxonID == taxonId);
    }
}