using Bison.Core.DTOs;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Tests;

public class ServiceIntegrationTest : TestDatabase
{
    private PostService CreateService(ISoundRepository? sounds = null) => new PostService(
        new PostRepository(Context), sounds ?? new FakeSoundRepository());


    [Theory]
    [InlineData(1, "A heron", "Petra")]
    [InlineData(2, "A bear", "Anton")]
    public async Task GetObservationTest(int id, string expectedTest, string expectedUserName)
    {
        var service = CreateService();

        var observation = await service.GetObservation(id);

        Assert.NotNull(observation);
        Assert.Equal(expectedTest, observation.Text);
        Assert.Equal(expectedUserName, observation.UserName);
    }

    [Fact]
    public async Task GetObservationNotFoundTest()
    {
        var service = CreateService();
        Assert.Null(await service.GetObservation(999));
    }

    [Fact]
    public async Task GetObservationsTest()
    {
        var service = CreateService();

        var observations = await service.GetObservations(1);

        Assert.Equal(3, observations.Count);
    }

    [Fact]
    public async Task GetObservsationsByAuthorTest()
    {
        var service = CreateService();

        var observations = await service.GetObservationsByAuthor("2", 1);

        Assert.Equal(2, observations.Count);
        Assert.All(observations, o => Assert.Equal("Anton", o.UserName));
    }

    [Fact]
    public async Task CreateObservationTest()
    {
        var service = CreateService();

        await service.CreateObservation("petra@gmail.com", "A new heron", null, null, null);

        var created = Assert.Single(await service.GetObservationsByAuthor("1", 1), o => o.Text == "A new heron");
        Assert.Null(created.ImageId);
    }

   [Fact]
    public async Task CreateObservationByUnknownUserTest()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateObservation("new@example.com", "My first bird", null, null, null));

        var observations = await service.GetObservations(1);
        Assert.DoesNotContain(observations, o => o.Text == "My first bird");
    }

    [Fact]
    public async Task CreateObservationWithPictureTest()
    {
        var service = CreateService();
        var picture = new byte[] { 1, 2, 3 };

        await service.CreateObservation("petra@gmail.com", "A heron with a picture", picture, "image/png", "CC BY 4.0");

        var created = Assert.Single(await service.GetObservationsByAuthor("1", 1), o => o.Text ==
        "A heron with a picture");
        Assert.Equal("CC BY 4.0", created.License);
        var image = await service.GetImage(Assert.NotNull(created.ImageId));
        Assert.NotNull(image);
        Assert.Equal(picture, image.Data);
        Assert.Equal("image/png", image.ContentType);
    }

    [Fact]
    public async Task GetImageNotFoundTest()
    {
        var service = CreateService();
        Assert.Null(await service.GetImage(999));
    }

    [Fact]
    public async Task DeleteObservationTest()
    {
        var service = CreateService();

        var deleted = await service.DeleteObservation(3, "anton@gmail.com");
        Assert.True(deleted);
        Assert.Null(await service.GetObservation(3));
    }

    [Fact]
    public async Task GetCommentsForObservationTest()
    {
        var service = CreateService();
        var comments = await service.GetCommentsForObservation(1, 1);
        Assert.Equal(2, comments.Count);
        Assert.Contains(comments, c => c.Text == "Great spot!");
    }

    [Fact]
    public async Task CreateCommentTest()
    {
        var service = CreateService();
        var id = await service.CreateComment("anton@gmail.com", 1, " Nice bird ");
        var created = Assert.Single(await service.GetCommentsForObservation(1, 1), c => c.Id == id);
        Assert.Equal("Nice bird", created.Text);
        Assert.Equal("2", created.UserId);
    }

    [Fact]
    public async Task CreateCommentByNewUserTest()
    {
        var service = CreateService();
        var id = await service.CreateComment("new@example.com", 1, "Hello");
        var created = Assert.Single(await service.GetCommentsForObservation(1, 1), c => c.Id == id);
        var author = await service.GetAuthor(created.UserId!);
        Assert.NotNull(author);
        Assert.Equal("new@example.com", author.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateCommentWihtoutTextTest(string text)
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateComment("anton@gmail.com", 1, text));
    }

    [Fact]
    public async Task GetProposalsTest()
    {
        var service = CreateService();
        var proposals = await service.GetProposals(1);
        Assert.Equal(2, proposals.Count);
    }
    
    [Fact]
    public async Task GetProposalsForObservationTest()
    {
        var service = CreateService();
        var proposals = await service.GetProposalsForObservation(2, 1);
    
        var proposal = Assert.Single(proposals);
        Assert.Equal("Maybe a pelican?", proposal.Text);
        Assert.Equal("test-pelikaner", proposal.TaxonId);
    }

    [Fact]
    public async Task CreateProposalTest()
    {
        var service = CreateService();
        var id = await service.CreateProposal("anton@gmail.com", 1, "test-fiskehejre", "  Long Legs  ");

        var created = Assert.Single(await service.GetProposalsForObservation(1, 1), p => p.Id == id);
        Assert.Equal("test-fiskehejre", created.TaxonId);
        Assert.Equal("Long Legs", created.Text);
    }

    [Fact]
    public async Task CreateProposalWithoutTextTest()
    {
        var service = CreateService();
        var id = await service.CreateProposal("anton@gmail.com", 1, "test-fiskehejre", null);
        var created = Assert.Single(await service.GetProposalsForObservation(1, 1), p => p.Id == id);
        Assert.Equal("", created.Text); //The explanation is optonal, so it can be empty
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateProposalWithoutTaxonTest(string taxonId)
    {
        var service = CreateService();
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateProposal("anton@gmail.com", 1, taxonId, "Hmm"));
    }

    [Fact]
    public async Task GetAuthorTest()
    {
        var service = CreateService();
        var author = await service.GetAuthor("1");
        Assert.NotNull(author);
        Assert.Equal("Petra", author.UserName);
        Assert.Equal("petra@gmail.com", author.Email);
    }

    [Fact]
    public async Task GetAuthorNotFoundTest()
    {
        var service = CreateService();
        Assert.Null(await service.GetAuthor("999"));
    }

    [Fact]
    public async Task GetTaxonTest()
    {
        var service = CreateService();
        var taxon = await service.GetTaxon("test-fiskehejre");
        Assert.NotNull(taxon);
        Assert.Equal("Fiskehejre", taxon.TaxonName);
        Assert.Equal("test-hejrer", taxon.ParentTaxonId);
    }

    [Fact]
    public async Task GetTaxaTest()
    {
        var service = CreateService();
        var taxa = await service.GetTaxa();
        Assert.Equal(new[] { "Fiskehejre", "Hejrer", "Pelikaner" }, taxa.Select(t => t.TaxonName));
        
    }

    [Fact]
    public async Task GetUserDataTest()
    {
        var service = CreateService();
        var data = await service.GetUserData("1");
        Assert.Equal("A heron", Assert.Single(data.Observations).Text);
        Assert.Equal(5, Assert.Single(data.Comments).Id);
        Assert.Equal("Maybe a pelican?", Assert.Single(data.Proposals).Text);
    }

    [Fact]
    public async Task ForgetAuthorKeepingObservationsTest()
    {
        var service = CreateService();
        await service.ForgetAuthor("1", keepObservations: true);
        Context.ChangeTracker.Clear();

        // Petra's observation, comment and proposal are still shown, as "deleted user"
        var heron = await service.GetObservation(1);
        Assert.NotNull(heron);
        Assert.Null(heron.UserId);

        var comment = Assert.Single(await service.GetCommentsForObservation(1, 1), c => c.Id == 5);
        Assert.Null(comment.UserId);

        var proposal = Assert.Single(await service.GetProposalsForObservation(2, 1), p => p.Id == 6);
        Assert.Null(proposal.UserId);

        // Nothing is linked to Petra anymore
        var data = await service.GetUserData("1");
        Assert.Empty(data.Observations);
        Assert.Empty(data.Comments);
        Assert.Empty(data.Proposals);
    }

    [Fact]
    public async Task ForgetAuthorDeletingObservationsTest()
    {
        var service = CreateService();
        await service.ForgetAuthor("1", keepObservations: false);
        Context.ChangeTracker.Clear();

        // Petra's observation, comment and proposal are no longer shown
        Assert.Null(await service.GetObservation(1));
        Assert.DoesNotContain(await service.GetCommentsForObservation(1, 1), c => c.Id == 5);
        Assert.DoesNotContain(await service.GetProposalsForObservation(2, 1), p => p.Id == 6);

        // But they are still in the database, marked as deleted and without a link to Petra
        var hiddenPosts = await Context.Posts.IgnoreQueryFilters()
            .Where(p => p.PostId == 1 || p.PostId == 5 || p.PostId == 6)
            .ToListAsync();
        Assert.Equal(3, hiddenPosts.Count);
        Assert.All(hiddenPosts, p => Assert.True(p.IsDeleted));
        Assert.All(hiddenPosts, p => Assert.Null(p.AuthorId));
    }

    [Fact]
    public async Task DeleteObservationByWrongUserTest()
    {
        var service = CreateService();
        var deleted = await service.DeleteObservation(1, "anton@gmail.com");
        Assert.False(deleted);
        Assert.NotNull(await service.GetObservation(1));
    }

    [Theory]
    [InlineData("1", 5)]
    [InlineData("2", 4)]
    public async Task GetCommentsByAuthorTest(string authorId, int ExpectedCommentId)
    {
        var service = CreateService();
        List<CommentDTO> comments = await service.GetCommentsByAuthor(authorId, 1);

        var comment = Assert.Single(comments);
        Assert.Equal(ExpectedCommentId, comment.Id);
        Assert.Equal(authorId, comment.UserId);
    }

    [Fact]
    public async Task CreateCommentOnNonexistingObservationTest()
    {
        var service = CreateService();
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateComment("anton@gmail.com", 999, "Does this observation exist?"));

        Assert.Equal("observationId", ex.ParamName);
    }

    [Theory]
    [InlineData(1, "test-unknown", "taxonId")]
    [InlineData(999, "test-pelikaner", "observationId")]
    public async Task CreateProposalWithUnknownTaxonOrObservationTest(int observationId, string taxonId, string expectedParamName)
    {
        var service = CreateService();
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateProposal("anton@gmail.com", observationId, taxonId, "hmm"));

        Assert.Equal(expectedParamName, ex.ParamName);
    }
}