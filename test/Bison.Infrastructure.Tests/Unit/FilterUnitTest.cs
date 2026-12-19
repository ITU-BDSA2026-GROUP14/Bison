using Bison.Razor;
using Bison.Infrastructure;
using Bison.Core.Filtering;
using Bison.Core.Models;
using Bison.Infrastructure.Data;
using Bison.Core.Interfaces;
public class FilterUnitTest
{
    // Test that filtering on a taxon returns the observations of that taxon and of the taxa below it,
    // but not observations of other taxa: filtering on Hejrer returns the observation of Hejrer itself
    // and the observation of Ardea (a taxon under Hejrer), but not the pelican.
    [Fact]
    public void FilterObservationsReturnsTaxonAndSubtaxa()
    {
        // Arrange
        // Hejrer has one child taxon, Ardea. Ardea needs no vernacular name for this test.
        // Pelikaner is not related to Hejrer.
        var hejrer = new Taxon { TaxonId = 2, VernacularName = "Hejrer" };
        var ardea = new Taxon { TaxonId = 8, Parent = hejrer };
        var pelikaner = new Taxon { TaxonId = 4, VernacularName = "Pelikaner" };

        var heron = new Observation { Text = "En hejre", Taxon = ardea };            // Child taxon of Hejrer
        var someHeron = new Observation { Text = "Endnu en hejre", Taxon = hejrer }; // Hejrer itself
        var pelican = new Observation { Text = "En eller anden pelikan", Taxon = pelikaner };
        var observations = new[] { heron, someHeron, pelican };

        // Act
        // FilterObservations is written in Dafny. The compiled C# puts top-level Dafny functions
        // in a class named __default, which is why it is called this way.
        var result = Bison.Core.Filtering.__default.FilterObservations(hejrer, observations);

        // Assert
        Assert.Equal(2, result.Length);
        Assert.Contains(heron, result);
        Assert.Contains(someHeron, result);
        Assert.DoesNotContain(pelican, result);
    }
}