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

// BisonFactory, which starts the app with the test data, is defined in its own file.
public class BisonUnitTest : IClassFixture<BisonFactory>
{
    private readonly BisonFactory _factory;
    private readonly HttpClient _client;

    public BisonUnitTest(BisonFactory factory)
    {
        // Arrange
        _factory = factory;
        _client = factory.CreateClient();
    }

    // Test that the home page returns a non-empty response and contains the expected observation texts.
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

    // Test that the observation page for observation 2 shows the observation text, its author,
    // its comment and its proposal.
    [Fact]
    public async Task ObPage_ShowsObservationWithCommentsAndProposal()
    {
        var html = await _client.GetStringAsync("/ob/2");

        Assert.Contains("A bear", html);
        Assert.Contains("Anton", html);
        Assert.Contains("Nice bear photo", html); // The comment
        Assert.Contains("Brown bear", html); // The proposal
    }

    // Test that the observation page for an observation without comments or proposals displays the appropriate message.
    [Fact]
    public async Task ObPage_WithoutCommentsOrProposals_SaysSo()
    {
        var html = await _client.GetStringAsync("/ob/3");

        Assert.Contains("A pigeon", html);
        Assert.Contains("There are no comments so far", html);
        Assert.Contains("There are no proposals so far", html);
    }

    // Test that the observation page without an ID redirects to the home page, which shows all observations.
    [Fact]
    public async Task ObPage_WithoutId_ShowsAllObservations()
    {
        // /ob/ redirects to /; the client follows the redirect automatically
        var html = await _client.GetStringAsync("/ob/");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("Public Timeline", html);
        Assert.Contains("A heron", html);
        Assert.Contains("A bear", html);
        Assert.Contains("A pigeon", html);
    }

    // Test that only a single author's observations are listed on the /{authorId} page.
    // Author 1 is Petra: her heron observation is shown, while Anton's bear and pigeon observations are not.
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

    // Test that a date is shown in the page's date format, MM/dd/yy H:mm:ss.
    // The seeded data uses the epoch date (1 January 1970 00:00:00), which must be shown as 01/01/70 0:00:00.
    [Fact]
    public async Task UnixTimestampTest()
    {
        // Act
        var html = await _client.GetStringAsync("/ob/1");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("Great spot on the heron!", html);
        Assert.Contains("01/01/70 0:00:00", html);
    }

    // Test that the observation page only shows the comments that belong to that observation.
    // Observation 1 (the heron) shows its own comment, but not the comment written under observation 2 (the bear).
    [Fact]
    public async Task CommentsMatchingIdTest()
    {
        // Act
        var html = await _client.GetStringAsync("/ob/1");

        // Assert
        Assert.NotEmpty(html);
        Assert.Contains("Great spot on the heron!", html);
        Assert.DoesNotContain("Nice bear photo", html);
    }
}
