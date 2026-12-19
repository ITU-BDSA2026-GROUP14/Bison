using Bison.Core.DTOs;
using Bison.Core.Models;

namespace Bison.Core.Interfaces;
/// <summary>
/// Repository for reading bird sounds from the Xenos wepsite.
/// </summary>
/// <remarks>
/// The Reads sound data through the wepsites API
/// </remarks>
public interface ITaxonRepository
{
    /// <summary>Retrieves all <see cref="Taxon"/>s sorted by name</summary>
    /// <remarks> Used for choosing a proposal on the frontpage</remarks>
    /// <returns>A list of Taxon entities as <see cref="ImageDTO"></returns>
    Task<List<TaxonDTO>> GetTaxa();

    /// <summary> Gets a specific <see cref="Taxon"/></summary>
    /// <param name="taxonId">The Taxons unique ID</param>
    /// <returns>The Taxon entity as a <see cref="TaxonDTO"/>, can return null</returns>
    Task<TaxonDTO?> GetTaxon(string taxonId);

    /// <summary>Gives a specific <see cref="Taxon"/> from its id with its chain loaded</summary>
    /// <param name="taxonId">The unique taxon id </param>
    /// <returns> a specific Taxon entity</returns>
    Task<Taxon?> GetTaxonEntity(string taxonId);
}