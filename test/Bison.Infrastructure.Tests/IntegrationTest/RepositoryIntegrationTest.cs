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

        // Post observation
        var text = Guid.NewGuid().ToString();
        var email = $"{Guid.NewGuid()}@bison.com";
        byte[] picBytes = [1, 2, 3];
        var license = "CC BY 4.0";
        await repository.CreateObservation(email, text, picBytes, "image/png", license);
        Context.ChangeTracker.Clear();

        // Retrieve observation
        var observation = await Context.Observations
            .Include(o => o.Author)
            .Include(o => o.Image)
            .SingleAsync(o => o.Text == text);

        // Assert
        Assert.Equal(observation.Text, text);
        Assert.Equal(observation.Author.Email, email);
        Assert.Equal(observation.Image.Data, picBytes);
        Assert.Equal(observation.Image.License, license);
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
    public async Task DetachObservationsFromAuthor()
    {
        var repository = new PostRepository(Context);
        Context.ChangeTracker.Clear();

        var beforeDetach = await repository.GetAllObservationsByAuthor("1");

        await repository.DetachObservationsFromAuthor("1");
        Context.ChangeTracker.Clear();

        var afterDetach = await repository.GetAllObservationsByAuthor("1");

        Assert.NotEmpty(beforeDetach);
        Assert.Empty(afterDetach);

        foreach (var before in beforeDetach)
        {
            Assert.NotNull(before.UserId);
        }

        // Confirm comments still exist, but without link to author
        foreach (var after in afterDetach)
        {
            Assert.Null(after.UserId);
        }
    }
}