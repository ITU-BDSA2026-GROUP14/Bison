using Bison.Core.DTOs;

namespace Bison.Infrastructure.Repositories;
/// <summary>
/// Repository for reading bird sounds from the Xenos wepsite.
/// </summary>
/// <remarks>
/// The Reads sound data through the wepsites API
/// </remarks>
public interface ISoundRepository
{
    /// <summary> Gets a specific <see cref="SoundDTO"/> from a taxon id</summary>
    /// <remarks>Can return null</remarks>
    /// <param name="taxon">The <see cref="TaxonDTO"/> unique ID</param>
    /// <returns>The a soundDTO</returns>
    Task<SoundDTO?> GetTaxonSound(string taxonId);
}