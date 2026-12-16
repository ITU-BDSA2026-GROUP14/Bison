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
        Assert.Equal(new[] {"GetObservation(1)"}, _repository.Calls);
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
    public async Task GetObservationsByAuthorTest()
    {
        _repository.ObservationsToReturn = new List<ObservationDTO> {Heron};
        var result = await _service.GetObservationsByAuthor("1", 1);
        Assert.Same(_repository.ObservationsToReturn, result);
        Assert.Equal(new[] {"GetObservationsByAuthor(1, 1)"}, _repository.Calls);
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
        _repository.AuthorToReturn = Anton;
        var picture = new byte[] {1, 2, 3};

        await _service.CreateObservation("anton@gmail.com", "A heron", picture, "image/png", "CC BY 4.0");

        Assert.Equal(new[] {"GetAuthorByEmail(anton@gmail.com)", "CreateObservation(2, A heron, image/png, CC BY 4.0)"}, _repository.Calls);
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
        "CreateAuthor(new@example.com, new@example.com)", "CreateComment(3, 1, Hello)"}, _repository.Calls);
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
        Assert.Equal(new[] {"GetAuthorByEmail(anton@gmail.com)", "CreateProposal(2, 1, test-fiskehejre, )"}, _repository.Calls);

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
        Assert.Equal(new[] {"DeleteCommentsByAuthor(1)", "DeleteProposalsByAuthor(1)", "DetachObservationsFromAuthor(1)"}, _repository.Calls);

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

public class FakePostRepository : IPostRepository
{
    public List<string> Calls { get; } = new();
    public byte[]? SavedPicture { get; private set; }
    public ObservationDTO? ObservationToReturn { get; set; }
    public List<ObservationDTO> ObservationsToReturn { get; set; }
    public List<CommentDTO> CommentsToReturn { get; set; }
    public List<ProposalDTO> ProposalsToReturn { get; set; }
    public AuthorDTO? AuthorToReturn { get; set; }
    public TaxonDTO? TaxonToReturn { get; set; }
    public ImageDTO? ImageToReturn { get; set; }
    public List<TaxonDTO> TaxaToReturn { get; set; }
    public bool DeleteResult { get; set; }
    public string? NewAuthorId { get; set; } = "99";
    public int NewPostId { get; set; } = 99;

     public Task<ObservationDTO?> GetObservation(int observationId) => Remember($"GetObservation({observationId})", ObservationToReturn);
    public Task<List<ObservationDTO>> GetObservations(int page) => Remember($"GetObservations({page})", ObservationsToReturn);
    public Task<List<ObservationDTO>> GetObservationsByAuthor(string id, int page) => Remember($"GetObservationsByAuthor({id}, {page})", ObservationsToReturn);
    public Task<List<ObservationDTO>> GetAllObservationsByAuthor(string id) => Remember($"GetAllObservationsByAuthor({id})", ObservationsToReturn);
    public Task<List<CommentDTO>> GetCommentsForObservation(int observationId, int page) => Remember($"GetCommentsForObservation({observationId}, {page})", CommentsToReturn);
    public Task<List<CommentDTO>> GetCommentsByAuthor(string id, int page) => Remember($"GetCommentsByAuthor({id}, {page})", CommentsToReturn);
    public Task<List<CommentDTO>> GetAllCommentsByAuthor(string id) => Remember($"GetAllCommentsByAuthor({id})", CommentsToReturn);
    public Task<List<ProposalDTO>> GetProposals(int page) => Remember($"GetProposals({page})", ProposalsToReturn);
    public Task<List<ProposalDTO>> GetProposalsForObservation(int observationId, int page) => Remember($"GetProposalsForObservation({observationId}, {page})", ProposalsToReturn);
    public Task<List<ProposalDTO>> GetAllProposalsByAuthor(string id) => Remember($"GetAllProposalsByAuthor({id})", ProposalsToReturn);
    public Task<AuthorDTO?> GetAuthor(string id) => Remember($"GetAuthor({id})", AuthorToReturn);
    public Task<AuthorDTO?> GetAuthorByEmail(string email) => Remember($"GetAuthorByEmail({email})", AuthorToReturn);
    public Task<TaxonDTO?> GetTaxon(string taxonId) => Remember($"GetTaxon({taxonId})", TaxonToReturn);
    public Task<List<TaxonDTO>> GetTaxa() => Remember("GetTaxa()", TaxaToReturn);
    public Task<ImageDTO?> GetImage(int imageId) => Remember($"GetImage({imageId})", ImageToReturn);

    public Task CreateObservation(string authorId, string text, byte[]? picture, string? pictureContentType, string? license)
    {
        SavedPicture = picture;
        return Remember($"CreateObservation({authorId}, {text}, {pictureContentType}, {license})");
    }

    public Task<string> CreateAuthor(string userName, string email) => Remember($"CreateAuthor({userName}, {email})", NewAuthorId);
    public Task<int> CreateComment(string userId, int observationId, string text) => Remember($"CreateComment({userId}, {observationId}, {text})", NewPostId);
    public Task<int> CreateProposal(string userId, int observationId, string taxonId, string text) => Remember($"CreateProposal({userId}, {observationId}, {taxonId}, {text})", NewPostId);
    public Task<bool> DeleteObservation(int observationId, string authorEmail) => Remember($"DeleteObservation({observationId}, {authorEmail})", DeleteResult);
    public Task DeleteCommentsByAuthor(string userId) => Remember($"DeleteCommentsByAuthor({userId})");
    public Task DeleteProposalsByAuthor(string userId) => Remember($"DeleteProposalsByAuthor({userId})");
    public Task DeleteObservationsByAuthor(string userId) => Remember($"DeleteObservationsByAuthor({userId})");
    public Task DetachObservationsFromAuthor(string userId) => Remember($"DetachObservationsFromAuthor({userId})");

    public Task<List<Observation>> GetObservationsWithTaxa() => throw new NotImplementedException();
    public Task<Taxon?> GetTaxonEntity(string taxonId) => throw new NotImplementedException();

    private Task<T> Remember<T>(string call, T result)
    {
        Calls.Add(call);
        return Task.FromResult(result);
    }

    private Task Remember(string call)
    {
        Calls.Add(call);
        return Task.CompletedTask;
    }
}

public class FakeSoundRepository : ISoundRepository
{
    public SoundDTO? SoundToReturn {get; set;}
    public string? AskedFor {get; private set;}
    public Task<SoundDTO?> GetTaxonSound(string scienName)
    {
        AskedFor = scienName;
        return Task.FromResult(SoundToReturn);
    }
}