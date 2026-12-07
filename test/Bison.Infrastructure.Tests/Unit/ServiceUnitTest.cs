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
}