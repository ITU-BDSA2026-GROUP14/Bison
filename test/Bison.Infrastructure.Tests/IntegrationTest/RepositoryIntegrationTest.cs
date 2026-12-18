using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace Bison.Infrastructure.Tests;

public class RepositoryIntegrationTest : TestDatabase
{
    [Fact]
    public async Task CreateAuthor()
    {
        var repository = new PostRepository(Context);

        var name = Guid.NewGuid().ToString();
        var email = $"{Guid.NewGuid()}@example.com";
        var id = await repository.CreateAuthor(name, email);
        Context.ChangeTracker.Clear();
        var author = await repository.GetAuthor(id);

        Assert.NotNull(author);
        Assert.Equal(author.UserName, name);
        Assert.Equal(author.Email, email);
    }

    [Fact]
    public async Task CreateObservation()
    {
        var repository = new PostRepository(Context);

        // Create author
        var email = $"{Guid.NewGuid()}@bison.com";
        var id = await repository.CreateAuthor(Guid.NewGuid().ToString(), email);

        // Post observation
        var text = Guid.NewGuid().ToString();
        byte[] picBytes = [1, 2, 3];
        var license = "CC BY 4.0";
        await repository.CreateObservation(id, text, picBytes, "image/png", license);
        Context.ChangeTracker.Clear();

        // Retrieve observation
        var observation = await Context.Observations
            .Include(o => o.Author)
            .Include(o => o.Image)
            .SingleAsync(o => o.Text == text);

        // Assert
        Assert.Equal(observation.Text, text);
        Assert.Equal(observation.Author?.Email, email);
        Assert.Equal(observation.Image?.Data, picBytes);
        Assert.Equal(observation.Image?.License, license);
    }

    [Fact]
    public async Task DeleteObservation_RightUserReturnsTrue()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();
        var beforeDelete = await repository.GetObservation(1);

        var isDeleted = await repository.DeleteObservation(1, "petra@gmail.com");

        var afterDelete = await repository.GetObservation(1);

        Assert.True(isDeleted);
        Assert.NotNull(beforeDelete);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task DeleteObservation_IncorrectEmailThrowsError()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();
        var beforeDelete = await repository.GetObservation(1);

        var isDeleted = await repository.DeleteObservation(1, "incorrect@email.com");
        Context.ChangeTracker.Clear();

        var afterDelete = await repository.GetObservation(1);

        Assert.False(isDeleted);
        Assert.NotNull(beforeDelete);
        Assert.NotNull(afterDelete);
    }

    [Fact]
    public async Task DeleteObservation_DeletesComments()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var observationBeforeDelete = await repository.GetObservation(1);
        var commentsBeforeDelete = await repository.GetCommentsForObservation(1);

        var isDeleted = await repository.DeleteObservation(1, "petra@gmail.com");
        Context.ChangeTracker.Clear();

        var observationAfterDelete = await repository.GetObservation(1);
        var commentsAfterDelete = await repository.GetCommentsForObservation(1);

        Assert.True(isDeleted);
        Assert.NotNull(observationBeforeDelete);
        Assert.NotEmpty(commentsBeforeDelete);
        Assert.Null(observationAfterDelete);
        Assert.Empty(commentsAfterDelete);
    }

    [Fact]
    public async Task DeleteObservation_DeletesProposals()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var observationBeforeDelete = await repository.GetObservation(2);
        var proposalsBeforeDelete = await repository.GetProposalsForObservation(2);

        var isDeleted = await repository.DeleteObservation(2, "anton@gmail.com");
        Context.ChangeTracker.Clear();

        var observationAfterDelete = await repository.GetObservation(2);
        var proposalsAfterDelete = await repository.GetProposalsForObservation(2);

        Assert.True(isDeleted);
        Assert.NotNull(observationBeforeDelete);
        Assert.NotEmpty(proposalsBeforeDelete);
        Assert.Null(observationAfterDelete);
        Assert.Empty(proposalsAfterDelete);
    }

    [Fact]
    public async Task DeleteCommentsByAuthor()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var beforeDelete = await repository.GetAllCommentsByAuthor("1");

        await repository.DeleteCommentsByAuthor("1");
        Context.ChangeTracker.Clear();

        var afterDelete = await repository.GetAllCommentsByAuthor("1");

        Assert.NotEmpty(beforeDelete);
        Assert.Empty(afterDelete);
    }

    [Fact]
    public async Task DeletePropsalsByAuthor()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var beforeDelete = await repository.GetAllProposalsByAuthor("1");

        await repository.DeleteProposalsByAuthor("1");
        Context.ChangeTracker.Clear();

        var afterDelete = await repository.GetAllProposalsByAuthor("1");

        Assert.NotEmpty(beforeDelete);
        Assert.Empty(afterDelete);
    }

    [Fact]
    public async Task DetachPostsFromAuthor()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        Assert.NotEmpty(await repository.GetAllObservationsByAuthor("1"));
        Assert.NotEmpty(await repository.GetAllCommentsByAuthor("1"));
        Assert.NotEmpty(await repository.GetAllProposalsByAuthor("1"));

        await repository.DetachPostsFromAuthor("1");
        Context.ChangeTracker.Clear();

        // No posts are linked to the author anymore
        Assert.Empty(await repository.GetAllObservationsByAuthor("1"));
        Assert.Empty(await repository.GetAllCommentsByAuthor("1"));
        Assert.Empty(await repository.GetAllProposalsByAuthor("1"));

        // But they still exist, without an author
        var observation = await repository.GetObservation(1);
        Assert.NotNull(observation);
        Assert.Null(observation.UserId);

        var comment = Assert.Single(await repository.GetCommentsForObservation(1), c => c.Id == 5);
        Assert.Null(comment.UserId);

        var proposal = Assert.Single(await repository.GetProposalsForObservation(2), p => p.Id == 6);
        Assert.Null(proposal.UserId);
    }

    [Fact]
    public async Task GetObservations_Pagination()
    {
        var repository = new PostRepository(Context);

        var email = $"{Guid.NewGuid()}@gmail.com";
        var id = await repository.CreateAuthor(Guid.NewGuid().ToString(), email);

        // Database already has 3 observations.
        // Add 30 observations to test pagination.
        // With pageSize = 32, the second page should have 1 observation
        for (int i = 0; i < 30; i++)
        {
            await repository.CreateObservation(id, Guid.NewGuid().ToString(), null, null, null);
        }

        var p1 = await repository.GetObservations(1);
        var p2 = await repository.GetObservations(2);

        Assert.True(p1.Count() == 32);
        Assert.True(p2.Count() == 1);
    }

    [Fact]
    public async Task GetObservationsWithTaxa_IncludesTaxon()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var observations = await repository.GetObservationsWithTaxa();

        var heron = observations.Single(o => o.PostId == 1);
        Assert.Equal("Fiskehejre", heron.Taxon?.VernacularName);
    }

    [Fact]
    public async Task GetObservationsWithTaxa_IncludesTaxonParent()
    {
        var repository = new PostRepository(Context);
        await repository.DeleteObservation(2, "anton@gmail.com"); // Delete the bear observation. Bear's taxon is Hejrer. Need to remove it to ensure no false positives.
        Context.ChangeTracker.Clear();

        var observations = await repository.GetObservationsWithTaxa();

        var heron = observations.Single(o => o.PostId == 1);
        Assert.Equal("Hejrer", heron.Taxon?.Parent?.VernacularName);
    }

    [Fact]
    public async Task GetObservation_ReturnsUsernameAndLicense()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        // Post observation
        var text = Guid.NewGuid().ToString();
        var authorId = "1";
        byte[] picBytes = [1, 2, 3];
        var license = "CC BY 4.0";
        await repository.CreateObservation(authorId, text, picBytes, "image/png", license);
        Context.ChangeTracker.Clear();

        var id = (await Context.Observations.SingleAsync(o => o.Text == text)).PostId;

        var observation = await repository.GetObservation(id);

        Assert.Equal("Petra", observation?.UserName);
        Assert.Equal(license, observation?.License);
    }

    [Theory]
    [InlineData(1, "A heron")]
    [InlineData(2, "A bear")]
    [InlineData(3, "A pelican")]
    public async Task GetObservationTest(int postId, string expectedText)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var obs = await repository.GetObservation(postId);

        // assert
        Assert.NotNull(obs);
        Assert.Equal(expectedText, obs.Text);
    }

    [Fact]
    public async Task GetObservationsTest()
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetObservations(1);

        // assert
        Assert.NotNull(actual);

        Assert.Contains(actual, o => o.Id == 1);
        Assert.Contains(actual, o => o.Id == 2);
        Assert.Contains(actual, o => o.Id == 3);

        Assert.Contains(actual, o => o.Text == "A heron");
        Assert.Contains(actual, o => o.Text == "A bear");
        Assert.Contains(actual, o => o.Text == "A pelican");
    }

    [Theory]
    [InlineData("1", 1, "A heron")]
    [InlineData("2", 2, "A bear")]
    [InlineData("2", 3, "A pelican")]
    public async Task GetObservationsByAuthorTest(string authorId, int expectedPostId, string expectedText)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetObservationsByAuthor(authorId, 1);

        // assert
        Assert.NotNull(actual);
        Assert.Contains(actual, o => o.Id == expectedPostId && o.Text == expectedText);
    }

    [Theory]
    [InlineData(1, "Great spot!")]
    [InlineData(1, "YOOOOOO SHUT YOUR BITCH ASS UP")]
    public async Task GetCommentsForObservationTest(int observationId, string expectedText)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetCommentsForObservation(observationId, 1);

        // assert
        Assert.NotNull(actual);
        Assert.Contains(actual, c => c.Text == expectedText);
    }

    [Theory]
    [InlineData("1", 5, "YOOOOOO SHUT YOUR BITCH ASS UP")]
    [InlineData("2", 4, "Great spot!")]
    public async Task GetCommentsByAuthorTest(string authorId, int expectedPostId, string expectedText)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetCommentsByAuthor(authorId, 1);

        // assert
        Assert.NotNull(actual);
        Assert.Contains(actual, c => c.Id == expectedPostId && c.Text == expectedText);
    }

    [Theory]
    [InlineData(6, "Maybe a pelican?")]
    [InlineData(7, "WTFFFF IS THAT HOLY SHITTTTT")]
    public async Task GetProposalsTest(int expectedPostId, string expectedText)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetProposals(1);

        // assert
        Assert.NotNull(actual);
        Assert.Contains(actual, p => p.Id == expectedPostId && p.Text == expectedText);
    }

    [Theory]
    [InlineData(2, 6, "Maybe a pelican?")]
    [InlineData(3, 7, "WTFFFF IS THAT HOLY SHITTTTT")]
    public async Task GetProposalsForObservationTest(int observationId, int expectedPostId, string expectedText)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetProposalsForObservation(observationId, 1);

        // assert
        Assert.NotNull(actual);
        Assert.Contains(actual, p => p.Id == expectedPostId && p.Text == expectedText);
    }

    [Theory]
    [InlineData("1", "Petra")]
    [InlineData("2", "Anton")]
    public async Task GetAuthorTest(string authorId, string expectedName)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetAuthor(authorId);

        // assert
        Assert.NotNull(actual);
        Assert.Equal(expectedName, actual.UserName);
    }

    [Theory]
    [InlineData("test-hejrer", "Hejrer")]
    [InlineData("test-fiskehejre", "Fiskehejre")]
    [InlineData("test-pelikaner", "Pelikaner")]
    public async Task GetTaxonTest(string dwcTaxonId, string expectedVernacularName)
    {
        // arrange
        var repository = new PostRepository(Context);

        // act
        var actual = await repository.GetTaxon(dwcTaxonId);

        // assert
        Assert.NotNull(actual);
        Assert.Equal(dwcTaxonId, actual.TaxonId);
        Assert.Equal(expectedVernacularName, actual.TaxonName);
    }
}