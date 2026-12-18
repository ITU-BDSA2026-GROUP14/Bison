using Bison.Core.DTOs;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Tests;

// Integration tests for PostService, using a real PostRepository on the test database (see TestDatabase).
public class ServiceIntegrationTest : TestDatabase
{
    // Creates the service with a real PostRepository. Unless a test passes its own sound repository,
    // it gets a FakeSoundRepository instead of the real one.
    private PostService CreateService(ISoundRepository? sounds = null) => new PostService(
        new PostRepository(Context), sounds ?? new FakeSoundRepository());


    // Test that GetObservation returns the text and the author's user name of a seeded observation.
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

    // Test that GetObservation returns null for an id that does not exist.
    [Fact]
    public async Task GetObservationNotFoundTest()
    {
        var service = CreateService();
        Assert.Null(await service.GetObservation(999));
    }

    // Test that the first page of GetObservations contains the 3 seeded observations.
    [Fact]
    public async Task GetObservationsTest()
    {
        var service = CreateService();

        var observations = await service.GetObservations(1);

        Assert.Equal(3, observations.Count);
    }

    // Test that GetObservationsByAuthor only returns that author's observations:
    // Anton (author 2) has 2 observations, the bear and the pelican.
    [Fact]
    public async Task GetObservsationsByAuthorTest()
    {
        var service = CreateService();

        var observations = await service.GetObservationsByAuthor("2", 1);

        Assert.Equal(2, observations.Count);
        Assert.All(observations, o => Assert.Equal("Anton", o.UserName));
    }

    // Test that a known user (found by email) can create an observation without a picture:
    // Petra's new observation is listed under her, and has no image.
    [Fact]
    public async Task CreateObservationTest()
    {
        var service = CreateService();

        await service.CreateObservation("petra@gmail.com", "A new heron", null, null, null);

        var created = Assert.Single(await service.GetObservationsByAuthor("1", 1), o => o.Text == "A new heron");
        Assert.Null(created.ImageId);
    }

    // Test that an email with no author cannot create an observation:
    // the service throws InvalidOperationException, and nothing is saved.
    [Fact]
    public async Task CreateObservationByUnknownUserTest()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateObservation("new@example.com", "My first bird", null, null, null));

        var observations = await service.GetObservations(1);
        Assert.DoesNotContain(observations, o => o.Text == "My first bird");
    }

    // Test that an observation with a picture is saved with its license,
    // and that the picture can be read back with the same bytes and content type.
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

    // Test that GetImage returns null for an id that does not exist.
    [Fact]
    public async Task GetImageNotFoundTest()
    {
        var service = CreateService();
        Assert.Null(await service.GetImage(999));
    }

    // Test that the author can delete their own observation:
    // Anton deletes his pelican (observation 3), and it is gone afterwards.
    [Fact]
    public async Task DeleteObservationTest()
    {
        var service = CreateService();

        var deleted = await service.DeleteObservation(3, "anton@gmail.com");
        Assert.True(deleted);
        Assert.Null(await service.GetObservation(3));
    }

    // Test that GetCommentsForObservation returns both comments on the heron (observation 1).
    [Fact]
    public async Task GetCommentsForObservationTest()
    {
        var service = CreateService();
        var comments = await service.GetCommentsForObservation(1, 1);
        Assert.Equal(2, comments.Count);
        Assert.Contains(comments, c => c.Text == "Great spot!");
    }

    // Test that a comment is saved on the right observation, credited to the right author,
    // and with spaces trimmed from the start and end of its text.
    [Fact]
    public async Task CreateCommentTest()
    {
        var service = CreateService();
        var id = await service.CreateComment("anton@gmail.com", 1, " Nice bird ");
        var created = Assert.Single(await service.GetCommentsForObservation(1, 1), c => c.Id == id);
        Assert.Equal("Nice bird", created.Text);
        Assert.Equal("2", created.UserId);
    }

    // Test that commenting with an email that has no author creates a new author with that email.
    // (Unlike CreateObservation, which throws for an unknown email.)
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

    // Test that a comment that is empty or only spaces is rejected with an ArgumentException.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateCommentWihtoutTextTest(string text)
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateComment("anton@gmail.com", 1, text));
    }

    // Test that the first page of GetProposals contains the 2 seeded proposals.
    [Fact]
    public async Task GetProposalsTest()
    {
        var service = CreateService();
        var proposals = await service.GetProposals(1);
        Assert.Equal(2, proposals.Count);
    }

    // Test that GetProposalsForObservation returns the bear's (observation 2) only proposal,
    // with its text and its taxon id.
    [Fact]
    public async Task GetProposalsForObservationTest()
    {
        var service = CreateService();
        var proposals = await service.GetProposalsForObservation(2, 1);

        var proposal = Assert.Single(proposals);
        Assert.Equal("Maybe a pelican?", proposal.Text);
        Assert.Equal("test-pelikaner", proposal.TaxonId);
    }

    // Test that a proposal is saved on the right observation with its taxon,
    // and with spaces trimmed from the start and end of its text.
    [Fact]
    public async Task CreateProposalTest()
    {
        var service = CreateService();
        var id = await service.CreateProposal("anton@gmail.com", 1, "test-fiskehejre", "  Long Legs  ");

        var created = Assert.Single(await service.GetProposalsForObservation(1, 1), p => p.Id == id);
        Assert.Equal("test-fiskehejre", created.TaxonId);
        Assert.Equal("Long Legs", created.Text);
    }

    // Test that a proposal can be made without a text (null), and is then saved with an empty text.
    [Fact]
    public async Task CreateProposalWithoutTextTest()
    {
        var service = CreateService();
        var id = await service.CreateProposal("anton@gmail.com", 1, "test-fiskehejre", null);
        var created = Assert.Single(await service.GetProposalsForObservation(1, 1), p => p.Id == id);
        Assert.Equal("", created.Text); // The explanation is optional, so it can be empty
    }

    // Test that a proposal whose taxon id is empty or only spaces is rejected with an ArgumentException.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateProposalWithoutTaxonTest(string taxonId)
    {
        var service = CreateService();
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateProposal("anton@gmail.com", 1, taxonId, "Hmm"));
    }

    // Test that GetAuthor returns the user name and email of a seeded author (Petra, author 1).
    [Fact]
    public async Task GetAuthorTest()
    {
        var service = CreateService();
        var author = await service.GetAuthor("1");
        Assert.NotNull(author);
        Assert.Equal("Petra", author.UserName);
        Assert.Equal("petra@gmail.com", author.Email);
    }

    // Test that GetAuthor returns null for an id that does not exist.
    [Fact]
    public async Task GetAuthorNotFoundTest()
    {
        var service = CreateService();
        Assert.Null(await service.GetAuthor("999"));
    }

    // Test that GetTaxon finds a taxon by its id and returns its name and its parent's id:
    // Fiskehejre's parent is Hejrer (test-hejrer).
    [Fact]
    public async Task GetTaxonTest()
    {
        var service = CreateService();
        var taxon = await service.GetTaxon("test-fiskehejre");
        Assert.NotNull(taxon);
        Assert.Equal("Fiskehejre", taxon.TaxonName);
        Assert.Equal("test-hejrer", taxon.ParentTaxonId);
    }

    // Test that GetTaxa returns all 3 seeded taxa in alphabetical order.
    // Assert.Equal compares the sequences item by item, so the order matters.
    [Fact]
    public async Task GetTaxaTest()
    {
        var service = CreateService();
        var taxa = await service.GetTaxa();
        Assert.Equal(new[] { "Fiskehejre", "Hejrer", "Pelikaner" }, taxa.Select(t => t.TaxonName));

    }

    // Test that GetUserData collects everything an author has posted:
    // Petra (author 1) has 1 observation (the heron), 1 comment (5) and 1 proposal ("Maybe a pelican?").
    [Fact]
    public async Task GetUserDataTest()
    {
        var service = CreateService();
        var data = await service.GetUserData("1");
        Assert.Equal("A heron", Assert.Single(data.Observations).Text);
        Assert.Equal(5, Assert.Single(data.Comments).Id);
        Assert.Equal("Maybe a pelican?", Assert.Single(data.Proposals).Text);
    }

    // Test that ForgetAuthor with keepObservations: true keeps the author's observations without an author,
    // and removes their comments and proposals: the heron still exists, but no data is linked to Petra anymore.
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

    // Test that ForgetAuthor with keepObservations: false deletes the author's observations,
    // comments and proposals: Petra's heron is gone, and she has no comments or proposals left.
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

    // Test that a user cannot delete someone else's observation:
    // Anton tries to delete Petra's heron, the service returns false, and the heron is still there.
    [Fact]
    public async Task DeleteObservationByWrongUserTest()
    {
        var service = CreateService();
        var deleted = await service.DeleteObservation(1, "anton@gmail.com");
        Assert.False(deleted);
        Assert.NotNull(await service.GetObservation(1));
    }

    // Test that GetCommentsByAuthor returns each author's only comment:
    // Petra (author 1) wrote comment 5, and Anton (author 2) wrote comment 4.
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

    // Test that commenting on an observation that does not exist throws an ArgumentException
    // that names the observationId parameter.
    [Fact]
    public async Task CreateCommentOnNonexistingObservationTest()
    {
        var service = CreateService();
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateComment("anton@gmail.com", 999, "Does this observation exist?"));

        Assert.Equal("observationId", ex.ParamName);
    }

    // Test that a proposal with an unknown taxon or on an unknown observation throws an ArgumentException
    // that names the parameter that is wrong (taxonId or observationId).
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