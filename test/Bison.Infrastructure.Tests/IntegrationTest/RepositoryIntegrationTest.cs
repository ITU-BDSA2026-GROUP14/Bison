using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Bison.Infrastructure.Tests;

// Integration tests for the repositories (PostRepository, AuthorRepository, TaxonRepository)
// against a real database (see TestDatabase).
public class RepositoryIntegrationTest : TestDatabase
{
    // Test that a new author can be created and read back with the same user name and email.
    [Fact]
    public async Task CreateAuthor()
    {
        // Arrange
        var authors = new AuthorRepository(Context);

        var name = Guid.NewGuid().ToString();
        var email = $"{Guid.NewGuid()}@example.com";

        // Act
        var id = await authors.CreateAuthor(name, email);
        Context.ChangeTracker.Clear();
        var author = await authors.GetAuthor(id);

        // Assert
        Assert.NotNull(author);
        Assert.Equal(name, author.UserName);
        Assert.Equal(email, author.Email);
    }

    // Test that GetAuthor returns the right user name for each seeded author.
    [Theory]
    [InlineData("1", "Petra")]
    [InlineData("2", "Anton")]
    public async Task GetAuthorTest(string authorId, string expectedName)
    {
        // Arrange
        var authors = new AuthorRepository(Context);

        // Act
        var actual = await authors.GetAuthor(authorId);

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(expectedName, actual.UserName);
    }

    // Test that GetTaxon finds a taxon by its Darwin Core taxon id and returns its Danish vernacular name.
    [Theory]
    [InlineData("test-hejrer", "Hejrer")]
    [InlineData("test-fiskehejre", "Fiskehejre")]
    [InlineData("test-pelikaner", "Pelikaner")]
    public async Task GetTaxonTest(string dwcTaxonId, string expectedVernacularName)
    {
        // Arrange
        var taxa = new TaxonRepository(Context);

        // Act
        var actual = await taxa.GetTaxon(dwcTaxonId);

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(dwcTaxonId, actual.TaxonId);
        Assert.Equal(expectedVernacularName, actual.TaxonName);
    }

    // Test that a new observation with a picture is saved with its text, author, picture data and license.
    [Fact]
    public async Task CreateObservation()
    {
        var authors = new AuthorRepository(Context);
        var posts = new PostRepository(Context);

        // Create author
        var email = $"{Guid.NewGuid()}@bison.com";
        var id = await authors.CreateAuthor(Guid.NewGuid().ToString(), email);

        // Post observation
        var text = Guid.NewGuid().ToString();
        byte[] picBytes = [1, 2, 3];
        var license = "CC BY 4.0";
        await posts.CreateObservation(id, text, picBytes, "image/png", license);
        Context.ChangeTracker.Clear();

        // Retrieve observation
        var observation = await Context.Observations
            .Include(o => o.Author)
            .Include(o => o.Image)
            .SingleAsync(o => o.Text == text);

        // Assert
        Assert.Equal(text, observation.Text);
        Assert.Equal(email, observation.Author?.Email);
        Assert.Equal(picBytes, observation.Image?.Data);
        Assert.Equal(license, observation.Image?.License);
    }

    // Test that the author of an observation can delete it:
    // Petra deletes her heron (observation 1), the method returns true, and the observation is gone.
    [Fact]
    public async Task DeleteObservation_RightUserReturnsTrue()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();
        var beforeDelete = await posts.GetObservation(1);

        // Act
        var isDeleted = await posts.DeleteObservation(1, "petra@gmail.com");
        var afterDelete = await posts.GetObservation(1);

        // Assert
        Assert.True(isDeleted);
        Assert.NotNull(beforeDelete);
        Assert.Null(afterDelete);
    }

    // Test that someone who is not the author cannot delete an observation:
    // with an unknown email the method returns false (it does not throw), and the heron is still there.
    [Fact]
    public async Task DeleteObservation_WrongEmailReturnsFalse()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();
        var beforeDelete = await posts.GetObservation(1);

        // Act
        var isDeleted = await posts.DeleteObservation(1, "incorrect@email.com");
        Context.ChangeTracker.Clear();
        var afterDelete = await posts.GetObservation(1);

        // Assert
        Assert.False(isDeleted);
        Assert.NotNull(beforeDelete);
        Assert.NotNull(afterDelete);
    }

    // Test that deleting an observation also deletes its comments:
    // the heron (observation 1) has comments before Petra deletes it, and none afterwards.
    [Fact]
    public async Task DeleteObservation_DeletesComments()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var observationBeforeDelete = await posts.GetObservation(1);
        var commentsBeforeDelete = await posts.GetCommentsForObservation(1, 1);

        // Act
        var isDeleted = await posts.DeleteObservation(1, "petra@gmail.com");
        Context.ChangeTracker.Clear();

        var observationAfterDelete = await posts.GetObservation(1);
        var commentsAfterDelete = await posts.GetCommentsForObservation(1, 1);

        // Assert
        Assert.True(isDeleted);
        Assert.NotNull(observationBeforeDelete);
        Assert.NotEmpty(commentsBeforeDelete);
        Assert.Null(observationAfterDelete);
        Assert.Empty(commentsAfterDelete);
    }

    // Test that deleting an observation also deletes its proposals:
    // the bear (observation 2) has a proposal before Anton deletes it, and none afterwards.
    [Fact]
    public async Task DeleteObservation_DeletesProposals()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var observationBeforeDelete = await posts.GetObservation(2);
        var proposalsBeforeDelete = await posts.GetProposalsForObservation(2, 1);

        // Act
        var isDeleted = await posts.DeleteObservation(2, "anton@gmail.com");
        Context.ChangeTracker.Clear();

        var observationAfterDelete = await posts.GetObservation(2);
        var proposalsAfterDelete = await posts.GetProposalsForObservation(2, 1);

        // Assert
        Assert.True(isDeleted);
        Assert.NotNull(observationBeforeDelete);
        Assert.NotEmpty(proposalsBeforeDelete);
        Assert.Null(observationAfterDelete);
        Assert.Empty(proposalsAfterDelete);
    }

    // Test that GetObservations splits the observations into pages.
    [Fact]
    public async Task GetObservations_Pagination()
    {
        // Arrange
        var authors = new AuthorRepository(Context);
        var posts = new PostRepository(Context);

        var email = $"{Guid.NewGuid()}@gmail.com";
        var id = await authors.CreateAuthor(Guid.NewGuid().ToString(), email);

        // The seed data has 3 observations; add 30 more to get 33 in total.
        // The page size is 32, so page 1 should have 32 observations and page 2 should have 1.
        // If the page size changes, these numbers must change too.
        for (int i = 0; i < 30; i++)
        {
            await posts.CreateObservation(id, Guid.NewGuid().ToString(), null, null, null);
        }

        // Act
        var p1 = await posts.GetObservations(1);
        var p2 = await posts.GetObservations(2);

        // Assert
        Assert.Equal(32, p1.Count);
        Assert.Single(p2);
    }

    // Test that GetObservationsWithTaxa includes each observation's taxon:
    // the heron (observation 1) comes with its taxon, Fiskehejre.
    [Fact]
    public async Task GetObservationsWithTaxa_IncludesTaxon()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        // Act
        var observations = await posts.GetObservationsWithTaxa();

        // Assert
        var heron = observations.Single(o => o.PostId == 1);
        Assert.Equal("Fiskehejre", heron.Taxon?.VernacularName);
    }

    // Test that GetObservationsWithTaxa also includes the parent of each taxon:
    // the heron's taxon (Fiskehejre) comes with its parent, Hejrer.
    [Fact]
    public async Task GetObservationsWithTaxa_IncludesTaxonParent()
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Delete the bear, whose taxon is Hejrer. Otherwise EF Core could load Hejrer through the bear
        // and fill in heron.Taxon.Parent by itself, so the test would pass even if the query never includes Parent.
        await posts.DeleteObservation(2, "anton@gmail.com");
        Context.ChangeTracker.Clear();

        // Act
        var observations = await posts.GetObservationsWithTaxa();

        // Assert
        var heron = observations.Single(o => o.PostId == 1);
        Assert.Equal("Hejrer", heron.Taxon?.Parent?.VernacularName);
    }

    // Test that GetObservation returns the author's user name and the picture's license:
    // a new observation by Petra (author 1) with a CC BY 4.0 picture comes back with "Petra" and "CC BY 4.0".
    [Fact]
    public async Task GetObservation_ReturnsUsernameAndLicense()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        // Post observation
        var text = Guid.NewGuid().ToString();
        var authorId = "1";
        byte[] picBytes = [1, 2, 3];
        var license = "CC BY 4.0";
        await posts.CreateObservation(authorId, text, picBytes, "image/png", license);
        Context.ChangeTracker.Clear();

        var id = (await Context.Observations.SingleAsync(o => o.Text == text)).PostId;

        // Act
        var observation = await posts.GetObservation(id);

        // Assert
        Assert.Equal("Petra", observation?.UserName);
        Assert.Equal(license, observation?.License);
    }
    
    // Test that the chosen taxon is saved with the observation
    [Fact]
    public async Task CreateObservation_SavesTaxon()
    {
        var repository = new PostRepository(Context);
        await repository.CreateObservation("1", "Heron with taxon", null, null, null, "test-fiskehejre");
        Context.ChangeTracker.Clear();
        var observation = await Context.Observations.Include(o => o.Taxon).SingleAsync(o => o.Text == "Heron with taxon");
        Assert.Equal("test-fiskehejre", observation.Taxon?.dwc_TaxonID);
    }

    // Test that an unknown taxon id throws an exception and nothing is saved
    [Fact]
    public async Task CreateObservation_UnknownTaxonThrows()
    {
        var repository = new PostRepository(Context);
        await Assert.ThrowsAsync<ArgumentException>(() => repository.CreateObservation("1", "Unknown taxon", null, null, null, "not-a-taxon"));
        Assert.False(await Context.Observations.AnyAsync(o => o.Text == "Unknown taxon"));
    }

    // Test that GetObservation returns the right text for each seeded observation.
    [Theory]
    [InlineData(1, "A heron")]
    [InlineData(2, "A bear")]
    [InlineData(3, "A pelican")]
    public async Task GetObservationTest(int postId, string expectedText)
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Act
        var obs = await posts.GetObservation(postId);

        // Assert
        Assert.NotNull(obs);
        Assert.Equal(expectedText, obs.Text);
    }

    // Test that the first page of GetObservations contains all three seeded observations, with their ids and texts.
    [Fact]
    public async Task GetObservationsTest()
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Act
        var actual = await posts.GetObservations(1);

        // Assert
        Assert.NotNull(actual);

        Assert.Contains(actual, o => o.Id == 1);
        Assert.Contains(actual, o => o.Id == 2);
        Assert.Contains(actual, o => o.Id == 3);

        Assert.Contains(actual, o => o.Text == "A heron");
        Assert.Contains(actual, o => o.Text == "A bear");
        Assert.Contains(actual, o => o.Text == "A pelican");
    }

    // Test that GetObservationsByAuthor returns the author's observations:
    // Petra (author 1) has the heron, and Anton (author 2) has the bear and the pelican.
    [Theory]
    [InlineData("1", 1, "A heron")]
    [InlineData("2", 2, "A bear")]
    [InlineData("2", 3, "A pelican")]
    public async Task GetObservationsByAuthorTest(string authorId, int expectedPostId, string expectedText)
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Act
        var actual = await posts.GetObservationsByAuthor(authorId, 1);

        // Assert
        Assert.NotNull(actual);
        Assert.Contains(actual, o => o.Id == expectedPostId && o.Text == expectedText);
    }

    // Test that DetachObservationsFromAuthor removes the link between an author and their observations:
    // Petra (author 1) has observations before, none are listed under her afterwards,
    // and the observations themselves still exist without an author.
    [Fact]
    public async Task DetachObservationsFromAuthor()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var beforeDetach = await posts.GetAllObservationsByAuthor("1");

        // Act
        await posts.DetachObservationsFromAuthor("1");
        Context.ChangeTracker.Clear();

        var afterDetach = await posts.GetAllObservationsByAuthor("1");

        // Assert
        Assert.NotEmpty(beforeDetach);
        Assert.Empty(afterDetach);

        // Before the detach, every observation is linked to an author.
        Assert.All(beforeDetach, before => Assert.NotNull(before.UserId));

        // After the detach, the same observations still exist, but without an author.
        foreach (var before in beforeDetach)
        {
            var after = await posts.GetObservation(before.Id);
            Assert.NotNull(after);
            Assert.Null(after.UserId);
        }
    }

    // Test that GetCommentsForObservation returns both comments on the heron (observation 1).
    [Theory]
    [InlineData(1, "Great spot!")]
    [InlineData(1, "Thanks! I spotted it by the lake just after sunrise.")]
    public async Task GetCommentsForObservationTest(int observationId, string expectedText)
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Act
        var actual = await posts.GetCommentsForObservation(observationId, 1);

        // Assert
        Assert.NotNull(actual);
        Assert.Contains(actual, c => c.Text == expectedText);
    }

    // Test that GetCommentsByAuthor returns the author's comments:
    // Petra (author 1) wrote comment 5, and Anton (author 2) wrote comment 4.
    [Theory]
    [InlineData("1", 5, "Thanks! I spotted it by the lake just after sunrise.")]
    [InlineData("2", 4, "Great spot!")]
    public async Task GetCommentsByAuthorTest(string authorId, int expectedPostId, string expectedText)
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Act
        var actual = await posts.GetCommentsByAuthor(authorId, 1);

        // Assert
        Assert.NotNull(actual);
        Assert.Contains(actual, c => c.Id == expectedPostId && c.Text == expectedText);
    }

    // Test that DeleteCommentsByAuthor removes all of an author's comments:
    // Petra (author 1) has comments before, and none afterwards.
    [Fact]
    public async Task DeleteCommentsByAuthor()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var beforeDelete = await posts.GetAllCommentsByAuthor("1");

        // Act
        await posts.DeleteCommentsByAuthor("1");
        Context.ChangeTracker.Clear();

        var afterDelete = await posts.GetAllCommentsByAuthor("1");

        // Assert
        Assert.NotEmpty(beforeDelete);
        Assert.Empty(afterDelete);
    }

    // Test that the first page of GetProposals contains both seeded proposals, with their ids and texts.
    [Theory]
    [InlineData(6, "Maybe a pelican?")]
    [InlineData(7, "WTFFFF IS THAT HOLY SHITTTTT")]
    public async Task GetProposalsTest(int expectedPostId, string expectedText)
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Act
        var actual = await posts.GetProposals(1);

        // Assert
        Assert.NotNull(actual);
        Assert.Contains(actual, p => p.Id == expectedPostId && p.Text == expectedText);
    }

    // Test that GetProposalsForObservation returns the proposals on an observation:
    // proposal 6 is on the bear (observation 2), and proposal 7 is on the pelican (observation 3).
    [Theory]
    [InlineData(2, 6, "Maybe a pelican?")]
    [InlineData(3, 7, "WTFFFF IS THAT HOLY SHITTTTT")]
    public async Task GetProposalsForObservationTest(int observationId, int expectedPostId, string expectedText)
    {
        // Arrange
        var posts = new PostRepository(Context);

        // Act
        var actual = await posts.GetProposalsForObservation(observationId, 1);

        // Assert
        Assert.NotNull(actual);
        Assert.Contains(actual, p => p.Id == expectedPostId && p.Text == expectedText);
    }

    // Test that DeleteProposalsByAuthor removes all of an author's proposals:
    // Petra (author 1) has proposals before, and none afterwards.
    [Fact]
    public async Task DeleteProposalsByAuthor()
    {
        // Arrange
        var posts = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var beforeDelete = await posts.GetAllProposalsByAuthor("1");

        // Act
        await posts.DeleteProposalsByAuthor("1");
        Context.ChangeTracker.Clear();

        var afterDelete = await posts.GetAllProposalsByAuthor("1");

        // Assert
        Assert.NotEmpty(beforeDelete);
        Assert.Empty(afterDelete);
    }
}