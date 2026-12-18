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

public class BisonIntegrationTest : IClassFixture<BisonFactory>
{
    private readonly BisonFactory _factory;
    private readonly HttpClient _client;

    public BisonIntegrationTest(BisonFactory factory)
    {
        // Arrange
        _factory = factory;
        _client = factory.CreateClient();
    }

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

    [Fact]
    public async Task ObPage_ShowsObservationWithCommentsAndProposal()
    {
        var html = await _client.GetStringAsync("/ob/2");

        Assert.Contains("A bear", html);
        Assert.Contains("Anton", html);
        Assert.Contains("Nice bear photo", html); // The comment
        Assert.Contains("Brown bear", html); // The proposal
    }

    [Fact]
    public async Task ObPage_WithoutCommentsOrProposals_SaysSo()
    {
        var html = await _client.GetStringAsync("/ob/3");

        Assert.Contains("A pigeon", html);
        Assert.Contains("There are no comments so far", html);
        Assert.Contains("There are no proposals so far", html);
    }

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

    /**
        A test to make sure only a single user's (author's) observations are listed on /{author} endpoint. Confirms the existence of Petra's entry, as well as the absence of Anton's entry
    */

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

    /**
        Test that the timestamp is formatted correctly.
    */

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

    /**
        Test that the comments correctly filters comments by the specified observation ID.
        This test creates a list of comments with different IDs and checks that only the comment with the matching ID is printed.
    */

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