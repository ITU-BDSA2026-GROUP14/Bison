using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Services;
using Xunit;

namespace Bison.Infrastructure.Tests;

public class ServiceUnitTest
{
    private readonly FakePostRepository _repository = new();
    private readonly FakeSoundRepository _sounds = new();
    private readonly PostService _service;

    public ServiceUnitTest()
    {
        _service = new PostService(_repository, _sounds);
    }

    private static readonly ObservationDTO Heron = new(1, "A heron", "2026-01-01", "1", "Petra", null, null);
    private static readonly CommentDTO GreatSpot = new(4, "2026-01-01", "Great spot!", "2", "Anton");
    private static readonly ProposalDTO MaybePelican = new(6, "Maybe a pelican?", "2026-01-01", "1", "Petra", "test-pelikaner");
    private static readonly AuthorDTO Anton = new("2", "Anton", "anton@gmail.com");
    private static readonly TaxonDTO Fiskehejre = new("test-fiskehejre", "Ardea cinerea", "Fiskehejre", "test-hejrer");
    private static readonly ImageDTO HeronPicture = new(1, new byte[] {1,2,3}, "image/png");
    
    [Fact]
    public async Task GetObservationTest()
    {
        _repository.ObservationToReturn = Heron;
        var result = await _service.GetObservation(1);
        Assert.Same(Heron, result);
        Assert.Equal(new[] {"GetObservation(1)"}, _repository.calls);
    }

    [Fact]
    public async Task GetObservationsTest()
    {
        _repository.ObservationsToReturn = new List<ObservationDTO> {Heron};
        var result = await _service.GetObservations(2);
        Assert.Same(_repository.ObservationsToReturn, result);
        Assert.Equal(new[] {"GetObservations(2)"}, _repository.Calls);
    }

    [Fact]
    public async Task GetCommentsForObservationTest()
    {
        _repository.CommentsToReturn = new List<CommentDTO> {GreatSpot};
        var result = await _service.GetCommentsForObservation(1, 1);
        Assert.Same(_repository.CommentsToReturn, result);
        Assert.Equal(new[] {"GetCommentsForObservation(1, 1)"}, _repository.Calls);
        }

    [Fact]
    public async Task GetCommentsByAuthorTest()
    {
        _repository.CommentsToReturn = new List<CommentDTO> {GreatSpot};
        var result = await _service.GetCommentsByAuthor("2", 1);
        Assert.Same(_repository.CommentsToReturn, result);
        Assert.Equal(new[] {"GetCommentsByAuthor(2, 1)" }, _repository.Calls);
    }

    [Fact]
    public async Task GetProposalsTest()
    {
        _repository.ProposalsToReturn = new List<ProposalDTO> {MaybePelican};
        var result = await _service.GetProposals(1);
        Assert.Same(_repository.ProposalsToReturn, result);
        Assert.Equal(new[] {"GetProposals(1)"}, _repository.Calls);
    }

    [Fact]
    public async Task GetProposalsForObservationTest()
    {
        _repository.ProposalsToReturn = new List<ProposalDTO> {MaybePelican};
        var result = await _service.GetProposalsForObservation(2,1);
        Assert.Same(_repository.ProposalsToReturn, result);
        Assert.Equal(new[] {"GetProposalsForObservation(2, 1)"}, _repository.Calls);
    }

    [Fact]
    public async Task GetAuthorTest()
    {
        _repository.AuthorToReturn = Anton;
        var result = await _service.GetAuthor("2");
        Assert.Same(Anton, result);
        Assert.Equal(new[] {"GetAuthor(2)"}, _repository.Calls);
    }

    [Fact]
    public async Task GetTaxonTest()
    {
        _repository.TaxonToReturn = Fiskehejre;
        var result = await _service.GetTaxon("test-fiskehejre");
        Assert.Same(Fiskehejre, result);
        Assert.Equal(new[] {"GetTaxon(test-fiskehejre)"}, _repository.Calls);
    }

    [Fact]
    public async Task GetTaxaTest()
    {
        _repository.TaxaToReturn = new List<TaxonDTO> {Fiskehejre};
        var result = await _service.GetTaxa();
        Assert.Same(_repository.TaxaToReturn, result);
        Assert.Equal(new[] {"GetTaxa()"}, _repository.Calls);
    }

    [Fact]
    public async Task GetImageTest()
    {
        _repository.ImageToReturn = HeronPicture;
        var result = await _service.GetImage(1);
        Assert.Same(HeronPicture, result);
        Assert.Equal(new[] {"GetImage(1)"}, _repository.Calls);
    }

    [Fact]
    public async Task CreateObservationTest()
    {
        var picture = new byte[] {1, 2, 3};
        await _service.CreateObservation("petra@gmail.com", "A heron", picture, "image/png", "CC BY 4.0");
        Assert.Equal(new[] {"CreateObservation(petra@gmail.com, A heron, image/png, CC BY 4.0)"}, _repository.Calls);
        Assert.Same(picture, _repository.SavedPicture);

    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteObservationTest(bool deleted)
    {
        _repository.DeleteResult = deleted;
        var result = await _service.DeleteObservation(3, "anton@gmail.com");
        Assert.Equal(deleted, result);
        Assert.Equal(new[] {"DeleteObservation(3, anton@gmail.com)"}, _repository.Calls);
    }

    [Fact]
    public async Task CreateCommentTest()
    {
        _repository.AuthorToReturn = Anton;
        _repository.NewPostId = 42;

        var id = await _service.CreateComment("anton@gmail.com", 1, " Nice bird ");
        Assert.Equal(42, id);
        Assert.Equal(new[] {"GetAuthorByEmail(anton@gmail.com)", "CreateComment(2, 1, Nice bird)"}, _repository.Calls);
    }

    [Fact]
    public async Task CreateCommentByNewUserTest()
    {
        _repository.AuthorToReturn = null;
        _repository.NewAuthorId = "3";

        await _service.CreateComment("new@example.com", 1, "Hello");
        Assert.Equal(new[] {"GetAuthorByEmail(new@example.com)",
        "CreateAuthor(new@emample.com, new@example.com)", "CreateComment(3, 1, Hello)"}, _repository.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task CreateCommentWithoutTextTest(string text)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateComment("anton@gmail.com", 1, text));

        Assert.Empty(_repository.Calls);
    }

    [Fact]
    public async Task CreateProposalTest()
    {
        _repository.AuthorToReturn = Anton;
        _repository.NewPostId = 43;

        var id = await _service.CreateProposal("anton@gmail.com", 1, "test-fiskehejre", " Long legs ");
        Assert.Equal(43, id);
        Assert.Equal(new[] {"GetAuthorByEmail(anton@gmail.com)", "CreateProposal(2, 1, test-fiskehejre, Long legs)"}, _repository.Calls);
    }

    [Fact]
    public async Task CreateProposalWithoutTextTest()
    {
        _repository.AuthorToReturn = Anton;
        await _service.CreateProposal("anton@gmail.com", 1, "test-fiskehejre", null);
        Assert.Equal(new[] {"GetAuthorByEmail(anton@gmail.com)", "CreateProposal(2, 1, test-fiskehejre, "}, _repository.Calls);

    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task CreateProposalWithoutTaxonTest(string taxonId)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateProposal("anton@gmail.com", 1, taxonId, "Hmm"));
        Assert.Empty(_repository.Calls);
    }

    [Fact]
    public async Task GetUserDataTest()
    {
        _repository.ObservationsToReturn = new List<ObservationDTO> {Heron};
        _repository.CommentsToReturn = new List<CommentDTO> {GreatSpot};
        _repository.ProposalsToReturn = new List<ProposalDTO> {MaybePelican};

        var data = await _service.GetUserData("1");

        Assert.Same(_repository.ObservationsToReturn, data.Observations);
        Assert.Same(_repository.CommentsToReturn, data.Comments);
        Assert.Same(_repository.ProposalsToReturn, data.Proposals);
        Assert.Equal(new[] {"GetAllObservationsByAuthor(1)", "GetAllCommentsByAuthor(1)", "GetAllProposalsByAuthor(1)"}, _repository.Calls);
    }

    [Fact]
    public async Task ForgetAuthorKeepingObservationsTest()
    {
        await _service.ForgetAuthor("1", keepObservations: true);
        Assert.Equal(new[] {"DeleteCommentsByAuthor(1)", "DeleteProposalsByAuthor(1)", "DeleteAuthor(1)"}, _repository.Calls);

    }

    [Fact]
    public async Task ForgetAuthorDeletingObservationsTest()
    {
        await _service.ForgetAuthor("1", keepObservations: false);

        Assert.Equal(new[] {"DeleteCommentsByAuthor(1)", "DeleteProposalsByAuthor(1)", "DeleteObservationsByAuthor(1)"}, _repository.Calls);
    }

    [Fact]
    public async Task GetTaxonSoundReturnsSoundTest()
    {
        var sound = new SoundDTO("Ardea cinerea", "https://xeno-canto.org/1", "https://xeno-canto.org/1/download");
        _sounds.SoundToReturn = sound;
        var result = await _service.GetTaxonSound("Ardea cinerea");
        Assert.Same(sound, result);
        Assert.Equal("Ardea cinerea", _sounds.AskedFor);
    }

    [Fact]
    public async Task GetTaxonSoundReturnsNullTest()
    {
        _sounds.SoundToReturn = null;
        var result = await _service.GetTaxonSound("Ardea cinerea");
        Assert.Null(result);
    }
}