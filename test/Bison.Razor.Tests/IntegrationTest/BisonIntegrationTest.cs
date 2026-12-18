using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NuGet.Frameworks;
using Bison.Razor;
using Bison.Core;
using Bison.Infrastructure;
using Bison.Core.DTOs;

// Integration tests that request Bison's pages over HTTP and check the returned HTML.
// They rely on the data that BisonFactory seeds:
// Observation 1: "A heron" by Petra (author 1), with the comment "Great spot on the heron!"
// Observation 2: "A bear" by Anton, with the comment "Nice bear photo" and the proposal "Brown bear"
// Observation 3: "A pigeon", with no comments or proposals
public class BisonIntegrationTest : IClassFixture<BisonFactory>
{
    private readonly BisonFactory _factory;
    private readonly HttpClient _client;

    // Shared setup: all tests in this class use the same app (BisonFactory) and an HTTP client for it.
    public BisonIntegrationTest(BisonFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // Test that the front page lists all three seeded observations.
    [Fact]
    public async Task GetAllObservations()
    {
        // Act
        var html = await _client.GetStringAsync("/");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("A heron", html);
        Assert.Contains("A bear", html);
        Assert.Contains("A pigeon", html);
    }

    // Test that an observation page (/ob/2, the bear) shows the observation, its author,
    // its comment and its proposal.
    [Fact]
    public async Task ObPage_ShowsObservationWithCommentsAndProposal()
    {
        // Act
        var html = await _client.GetStringAsync("/ob/2");

        // Assert
        Assert.Contains("A bear", html);
        Assert.Contains("Anton", html);
        Assert.Contains("Nice bear photo", html); // The comment
        Assert.Contains("Brown bear", html); // The proposal
    }

    // Test that an observation page without comments or proposals (/ob/3, the pigeon)
    // says that there are none.
    [Fact]
    public async Task ObPage_WithoutCommentsOrProposals_SaysSo()
    {
        // Act
        var html = await _client.GetStringAsync("/ob/3");

        // Assert
        Assert.Contains("A pigeon", html);
        Assert.Contains("There are no comments so far", html);
        Assert.Contains("There are no proposals so far", html);
    }

    // Test that /ob/ without an id ends up on the public timeline with all observations.
    [Fact]
    public async Task ObPage_WithoutId_ShowsAllObservations()
    {
        // Act
        // /ob/ should redirect to /; the client follows redirects automatically.
        // The test only checks the page it ends up on, not that a redirect happened.
        var html = await _client.GetStringAsync("/ob/");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("Public Timeline", html);
        Assert.Contains("A heron", html);
        Assert.Contains("A bear", html);
        Assert.Contains("A pigeon", html);
    }

    // Test that /{authorId} only lists that author's observations:
    // /1 (Petra) shows the heron, but not the bear or the pigeon, which other users posted.
    [Fact]
    public async Task Observations_ShowAuthorObservationsOnly()
    {
        // Act
        var html = await _client.GetStringAsync("/1");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("A heron", html);
        Assert.DoesNotContain("A bear", html);
        Assert.DoesNotContain("A pigeon", html);
    }

    // Test that the heron's page (/ob/1) shows the seeded timestamp as "01/01/70 0:00:00".
    // The seeded timestamp is 0, which is the Unix epoch (1 January 1970).
    // Note: because day and month are both 01, this test cannot catch them being swapped.
    [Fact]
    public async Task ObservationPage_ShowFormattedTimestamp()
    {
        // Act
        var html = await _client.GetStringAsync("/ob/1");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("Great spot on the heron!", html);
        Assert.Contains("01/01/70 0:00:00", html);
    }

    // Test that an observation page only shows its own comments:
    // the heron's page (/ob/1) shows "Great spot on the heron!" but not the bear's comment "Nice bear photo".
    [Fact]
    public async Task ObservationPage_ShowOnlyItsOwnComments()
    {
        // Act
        var html = await _client.GetStringAsync("/ob/1");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("Great spot on the heron!", html);
        Assert.DoesNotContain("Nice bear photo", html);
    }
}