using System.Data.Common;
using System.Text.RegularExpressions;
using Bison.Core.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Xunit;

namespace Bison.Razor.Tests;

// All E2E tests share one BisonFixture (the app is started once) and run one at a time.
[CollectionDefinition("E2E")]
public class UICollection : ICollectionFixture<BisonFixture> { }


[Collection("E2E")]
[Trait("Category", "E2E")]
public class FrontPageTests : PageTest
{
    private readonly BisonFixture _app;

    public FrontPageTests(BisonFixture app)
    {
        _app = app;
    }

    // ----Helper Methods----
    private async Task RegisterTestAccount(string email, string password)
    {
        await Page.GotoAsync(_app.BaseUrl + "/Identity/Account/Register");
        await Page.GetByRole(AriaRole.Link, new() { Name = "register" }).ClickAsync();

        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password", new() { Exact = true }).FillAsync(password);
        await Page.GetByLabel("Confirm password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "register" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Register confirmation" })).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your account" }).ClickAsync();
    }

    private async Task LogInTestAccount(string email, string password)
    {
        await Page.GotoAsync(_app.BaseUrl + "/Identity/Account/Login");

        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
    }

    // Test that the front page has "Bison" in its title and shows the register, Login and Public Observations
    // links to a visitor who is not logged in.
    [Fact]
    public async Task FrontPage()
    {
        await Page.GotoAsync(_app.BaseUrl);

        await Expect(Page).ToHaveTitleAsync(new Regex("Bison"));
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "register" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Login" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Public Observations" })).ToBeVisibleAsync();
    }

    // Test that the public timeline shows the author names of the seeded observations (Petra and Anton).
    [Theory]
    [InlineData("Petra")]
    [InlineData("Anton")]
    public async Task PublicObservationsUsersTest(string name)
    {
        await Page.GotoAsync(_app.BaseUrl);
        await Expect(Page.Locator("#messagelist")).ToContainTextAsync(name);
    }

    // Test that the public timeline shows the texts of the seeded observations (a heron, a bear and a pelican).
    [Theory]
    [InlineData("A heron")]
    [InlineData("A bear")]
    [InlineData("A pelican")]
    public async Task PublicObservationsTest(string ObservationText)
    {
        await Page.GotoAsync(_app.BaseUrl);
        await Expect(Page.Locator("#messagelist")).ToContainTextAsync(ObservationText);
    }

    // Test that the "Comments & proposals" link on the heron observation opens its page,
    // which shows the seeded comment "Great spot!".    
    [Fact]
    public async Task PublicObservationsCommentsTest()
    {
        await Page.GotoAsync(_app.BaseUrl);

        await Page.Locator("#messagelist")
                .GetByRole(AriaRole.Listitem)
                .Filter(new() { HasText = "A heron" })
                .GetByRole(AriaRole.Link, new() { Name = "Comments & proposals" })
                .ClickAsync();

        await Expect(Page.GetByText("Great spot!")).ToBeVisibleAsync();
    }

    // Playwright's template test: opens playwright.dev, clicks "Get started" and expects the Installation heading.
    // It does not test Bison and needs internet access.
    [Fact]
    public async Task GetStartedLink()
    {
        await Page.GotoAsync("https://playwright.dev");

        // Click the get started link.
        await Page.GetByRole(AriaRole.Link, new() { Name = "Get started" }).ClickAsync();

        // Expects page to have a heading with the name of Installation.
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Installation" })).ToBeVisibleAsync();
    }

    // Test that the register link on the front page opens the Register page.
    [Fact]
    public async Task RegisterButtonTest()
    {
        await Page.GotoAsync(_app.BaseUrl);

        await Page.GetByRole(AriaRole.Link, new() { Name = "register" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Register", Exact = true })).ToBeVisibleAsync();
    }

    // Test that a new user can register with an email and a password, and confirm the account
    // with the confirmation link that is shown after registering.
    [Fact]
    public async Task CanUserRegisterAccountTest()
    {
        // Unique email so registration never collides with an existing account.
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";

        await Page.GotoAsync(_app.BaseUrl);
        await Page.GetByRole(AriaRole.Link, new() { Name = "register" }).ClickAsync();

        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password", new() { Exact = true }).FillAsync(password);
        await Page.GetByLabel("Confirm password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "register" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Register confirmation" })).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your account" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Confirm email" })).ToBeVisibleAsync();
        await Expect(Page.GetByText("Thank you for confirming your email")).ToBeVisibleAsync();
    }

    // Test that a registered and confirmed user can log in, and then sees the front page
    // with a "Logout [email]" link.
    [Fact]
    public async Task CanUserLogInTest()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";

        await RegisterTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl + "/Identity/Account/Login");

        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Bison" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = " Logout [" + email + "]" })).ToBeVisibleAsync();
    }

    // Test that a user can log in with GitHub.
    // Skipped for now: it needs a secure way to test the real GitHub login.
    [Fact(Skip = "Not implemented: needs a secure way to test the GitHub login")]
    public async Task CanUserLogInOAuthTest()
    {

    }

    // Test that a logged-in user can log out through the logout confirmation page,
    // and afterwards no longer sees the "My Observations" link.
    [Fact]
    public async Task CanUserLogOut()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);
        await Page.GetByRole(AriaRole.Link, new() { Name = "Logout [" + email + "]" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Log Out" })).ToBeVisibleAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Click here to Logout", Exact = true }).ClickAsync();

        await Expect(Page.GetByText("You have successfully logged out of the application.")).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Public Observations" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Bison" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Public Observations" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" })).Not.ToBeVisibleAsync();
    }

    // Test that a logged-in user can create a post with a text, and that it appears on the public timeline,
    // also after reloading the page.
    [Fact]
    public async Task CanUserMakeObservation()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationText = Guid.NewGuid().ToString();

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);
        await Page.GetByText("Create post", new() { Exact = true }).ClickAsync();

        var observationInput = Page.Locator("textarea[name='Text']");
        await observationInput.FillAsync(observationText);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        var postedObservation = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText });
        await Expect(postedObservation).ToBeVisibleAsync();

        await Page.ReloadAsync();
        await Expect(postedObservation).ToBeVisibleAsync();
    }

    // Test that a user's own observation is shown on the About Me page,
    // and that the page says "My observations (1)".
    [Fact]
    public async Task AboutMeShowsUserObservations()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationText = Guid.NewGuid().ToString();

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        // Post an observation
        await Page.GotoAsync(_app.BaseUrl);
        await Page.GetByText("Create post", new() { Exact = true }).ClickAsync();

        var observationInput = Page.Locator("textarea[name='Text']");
        await observationInput.FillAsync(observationText);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        var postedObservation = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText });
        await Expect(postedObservation).ToBeVisibleAsync();

        await Page.ReloadAsync();
        await Expect(postedObservation).ToBeVisibleAsync();

        // Navigate to /AboutMe
        await Page.Locator("a[href='/AboutMe']").ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "About Me", Exact = true })).ToBeVisibleAsync();

        // Confirm user's observation is displayed
        await Expect(postedObservation).ToBeVisibleAsync();

        // Confirm other observations are not displayed
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "My observations (1)", Exact = true })).ToBeVisibleAsync();
    }

    // Test that a user can post an observation with a picture (jpeg, jpg or png) and the license CC BY,
    // and that the picture is shown at its real width (77 px), also after reloading the page.
    [Theory]
    [InlineData("heron.jpeg")]
    [InlineData("heron.jpg")]
    [InlineData("heron.png")]
    public async Task CanUserUploadImage(string fileName)
    {
        var imagePath = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);

        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationText = Guid.NewGuid().ToString();

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);

        // Create post
        await Page.GetByText("Create post", new() { Exact = true }).ClickAsync();

        var observationInput = Page.Locator("textarea[name='Text']");
        await observationInput.FillAsync(observationText);

        // Upload image
        await Page.Locator("input[name='Picture']").SetInputFilesAsync(imagePath);
        await Page.Locator("#license-select").SelectOptionAsync("CC BY");

        // Post observation
        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        var postedObservation = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText });

        await Expect(postedObservation).ToBeVisibleAsync();
        await Page.ReloadAsync();
        await Expect(postedObservation).ToBeVisibleAsync();

        var picture = postedObservation.GetByRole(AriaRole.Img, new() { Name = "Picture of the observation" });
        await Expect(picture).ToBeVisibleAsync();
        await Expect(picture).ToHaveJSPropertyAsync("naturalWidth", 77); // The width of the uploaded image
    }

    // Test that a post with a picture cannot be submitted without choosing a license:
    // the license select is marked invalid, the typed text is kept, and nothing is saved.
    [Fact]
    public async Task LicenseRequiredForImage()
    {
        var imagePath = Path.Combine(AppContext.BaseDirectory, "TestData", "heron.jpg");

        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationText = Guid.NewGuid().ToString();

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);

        // Create post
        await Page.GetByText("Create post", new() { Exact = true }).ClickAsync();

        var observationInput = Page.Locator("textarea[name='Text']");
        await observationInput.FillAsync(observationText);

        // Upload image
        await Page.Locator("input[name='Picture']").SetInputFilesAsync(imagePath);

        // License selector only appears if a picture is uploaded
        var license = Page.Locator("#license-select");
        await Expect(license).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        // #license-select:invalid matches the select while it is required but empty, which is what stops the form from being submitted.        
        await Expect(Page.Locator("#license-select:invalid")).ToBeVisibleAsync();
        await Expect(observationInput).ToHaveValueAsync(observationText);

        // Confirm nothing is saved
        await Page.GotoAsync(_app.BaseUrl);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Public Timeline" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText })).ToHaveCountAsync(0);
    }

    // Test that a user can delete their own observation on the My Observations page (after accepting
    // the confirm dialog), and that it stays gone after reloading the page.
    [Fact]
    public async Task DeletedObservationDisappears()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationText = $"Observation to delete {Guid.NewGuid()}";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);
        await Page.GetByText("Create post", new() { Exact = true }).ClickAsync();

        var observationInput = Page.Locator("textarea[name='Text']");
        await observationInput.FillAsync(observationText);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        var postedObservation = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText });
        await Expect(postedObservation).ToBeVisibleAsync();

        await Page.ReloadAsync();
        await Expect(postedObservation).ToBeVisibleAsync();

        // Then delete the observation
        var publicTimelineUrl = Page.Url;

        await Page.GetByText("My Observations", new() { Exact = true }).ClickAsync();

        var myObservationsUrl = Page.Url;

        Assert.NotEqual(publicTimelineUrl, myObservationsUrl);

        await Expect(postedObservation).ToHaveCountAsync(1);

        // Page.Dialog is an event that fires when a dialog opens, and '+=' means our function will run when the event happens. This is how we accept the dialog.
        Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

        await postedObservation
            .GetByRole(AriaRole.Button, new() { Name = "Delete" })
            .ClickAsync();

        var emptyMessage = Page.GetByText("There are no observations so far.");

        await Expect(emptyMessage).ToBeVisibleAsync();
        await Expect(postedObservation).ToHaveCountAsync(0);

        await Page.ReloadAsync();

        await Expect(emptyMessage).ToBeVisibleAsync();
        await Expect(postedObservation).ToHaveCountAsync(0);
    }

    // Test that "Forget me" with "Delete them too" removes the user's observations:
    // the user ends up on the front page, where the observation is no longer shown.
    [Fact]
    public async Task DeleteObservationsOnForgetMe()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationText = $"Observation to delete {Guid.NewGuid()}";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);

        // Create an observation
        await Page.GetByText("Create post", new() { Exact = true }).ClickAsync();

        var observationInput = Page.Locator("textarea[name='Text']");
        await observationInput.FillAsync(observationText);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        var postedObservation = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText });
        await Expect(postedObservation).ToBeVisibleAsync();

        await Page.ReloadAsync();
        await Expect(postedObservation).ToBeVisibleAsync();

        // Comment on another user's observation
        var commentText = $"Comment to forget {Guid.NewGuid()}";
        await Page.GotoAsync(_app.BaseUrl + "/ob/1");
        await Page.Locator("#CommentText").FillAsync(commentText);
        await Page.Locator("#CommentText").PressAsync("Enter");

        var postedComment = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = commentText });
        await Expect(postedComment).ToBeVisibleAsync();

        // Navigate to About Me
        await Page.Locator("a[href='/AboutMe']").ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "About Me", Exact = true })).ToBeVisibleAsync();

        await Page.Locator("button[name='askForget']").ClickAsync();
        await Page.Locator("button[id='forgetMeDeleteObservations']").ClickAsync();

        // Confirm observation is deleted
        await Expect(Page).ToHaveURLAsync(_app.BaseUrl);

        await Expect(postedObservation).ToHaveCountAsync(0);

        // Confirm the comment is not shown anymore
        await Page.GotoAsync(_app.BaseUrl + "/ob/1");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Comments", Exact = true })).ToBeVisibleAsync();
        await Expect(postedComment).ToHaveCountAsync(0);
    }

    // Test that "Forget me" with "Keep my observations online" keeps the observation on the timeline,
    // but shows it as written by a "deleted user".
    [Fact]
    public async Task KeepObservationsOnForgetMe()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationText = $"Observation to delete {Guid.NewGuid()}";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);

        // Create an observation
        await Page.GetByText("Create post", new() { Exact = true }).ClickAsync();

        var observationInput = Page.Locator("textarea[name='Text']");
        await observationInput.FillAsync(observationText);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        var postedObservation = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = observationText });
        await Expect(postedObservation).ToBeVisibleAsync();

        await Page.ReloadAsync();
        await Expect(postedObservation).ToBeVisibleAsync();

        // Comment on another user's observation
        var commentText = $"Comment to forget {Guid.NewGuid()}";
        await Page.GotoAsync(_app.BaseUrl + "/ob/1");
        await Page.Locator("#CommentText").FillAsync(commentText);
        await Page.Locator("#CommentText").PressAsync("Enter");

        var postedComment = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = commentText });
        await Expect(postedComment).ToBeVisibleAsync();

        // Navigate to About Me
        await Page.Locator("a[href='/AboutMe']").ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "About Me", Exact = true })).ToBeVisibleAsync();

        await Page.Locator("button[name='askForget']").ClickAsync();
        await Page.Locator("button[id='forgetMekeepObservations']").ClickAsync();

        // Confirm observation is kept, but shows "deleted user"
        await Expect(Page).ToHaveURLAsync(_app.BaseUrl);
        await Expect(postedObservation).ToBeVisibleAsync();
        await Expect(postedObservation.GetByText("deleted user")).ToBeVisibleAsync();

        // Confirm the comment is kept, but shows "deleted user"
        await Page.GotoAsync(_app.BaseUrl + "/ob/1");
        await Expect(postedComment).ToBeVisibleAsync();
        await Expect(postedComment.GetByText("deleted user")).ToBeVisibleAsync();
    }

    // Test that a logged-in user does not see a Delete button on another user's observation (Petra's heron).
    [Fact]
    public async Task NoDeleteButtonOnOtherUsersPosts()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl + "/1");
        var messagelist = Page.Locator("#messagelist");
        var deleteButton = messagelist
            .GetByRole(AriaRole.Listitem)
            .Filter(new() { HasText = "A heron" })
            .GetByRole(AriaRole.Button, new() { Name = "Delete", Exact = true });

        await Expect(messagelist).ToContainTextAsync("A heron");
        await Expect(deleteButton).ToHaveCountAsync(0);
    }

    // Test that a logged-in user can write a comment on an observation (the heron),
    // and that it is shown, also after reloading the page.
    [Fact]
    public async Task CanUserMakeComment()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var commentText = $"Test comment {Guid.NewGuid()}";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);
        await Page.Locator("#messagelist")
            .GetByRole(AriaRole.Listitem)
            .Filter(new() { HasText = "A heron" })
            .GetByRole(AriaRole.Link, new() { Name = "Comments & proposals" })
            .ClickAsync();

        var commentInput = Page.Locator("#CommentText");
        await commentInput.FillAsync(commentText);
        await commentInput.PressAsync("Enter");

        var postedComment = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = commentText });
        await Expect(postedComment).ToBeVisibleAsync();

        await Page.ReloadAsync();
        await Expect(postedComment).ToBeVisibleAsync();
    }

    // Test that submitting an empty comment shows the error "Write a comment before posting."
    // and does not add a comment, also after reloading the page.
    [Fact]
    public async Task UserCantPostCommentWithoutText()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var observationUrl = _app.BaseUrl + "/ob/1";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(observationUrl);

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Comments", Exact = true })).ToBeVisibleAsync();

        var items = Page.GetByRole(AriaRole.Listitem);
        var countBefore = await items.CountAsync();

        await Page.Locator("#CommentText").PressAsync("Enter");

        var error = Page.GetByText("Write a comment before posting.", new() { Exact = true });
        await Expect(error).ToBeVisibleAsync();
        await Expect(items).ToHaveCountAsync(countBefore);

        await Page.GotoAsync(observationUrl);
        await Expect(items).ToHaveCountAsync(countBefore);
    }

    // Test that a logged-in user can propose a species (Pelikaner) with a text for an observation,
    // and that the proposal is shown, also after reloading the page.
    [Fact]
    public async Task CanUserMakeProposal()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var proposalText = $"Test comment {Guid.NewGuid()}";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);
        await Page.Locator("#messagelist")
            .GetByRole(AriaRole.Listitem)
            .Filter(new() { HasText = "A heron" })
            .GetByRole(AriaRole.Link, new() { Name = "Comments & proposals" })
            .ClickAsync();

        var proposalInput = Page.Locator("#ProposalText");
        await proposalInput.FillAsync(proposalText);
        await Page.Locator("#ProposalTaxonId")
            .SelectOptionAsync(new SelectOptionValue { Label = "Pelikaner" });
        await proposalInput.PressAsync("Enter");

        var postedProposal = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = proposalText });
        await Expect(postedProposal).ToBeVisibleAsync();

        await Page.ReloadAsync();
        await Expect(postedProposal).ToBeVisibleAsync();
    }

    // Test that a proposal without a chosen species shows the error "You must select a species."
    // and is not saved, also after reloading the page.
    [Fact]
    public async Task UserCantMakeProposalWithoutSelectingSpecies()
    {
        var email = $"test{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        var proposalText = $"Test comment {Guid.NewGuid()}";

        await RegisterTestAccount(email, password);
        await LogInTestAccount(email, password);

        await Page.GotoAsync(_app.BaseUrl);
        await Page.Locator("#messagelist")
            .GetByRole(AriaRole.Listitem)
            .Filter(new() { HasText = "A heron" })
            .GetByRole(AriaRole.Link, new() { Name = "Comments & proposals" })
            .ClickAsync();

        var observationUrl = Page.Url;

        var proposalInput = Page.Locator("#ProposalText");
        await proposalInput.FillAsync(proposalText);
        await proposalInput.PressAsync("Enter");

        // Confirm the proposal was not saved.
        var postedProposal = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = proposalText });
        await Expect(Page.GetByText("You must select a species.")).ToBeVisibleAsync();
        await Expect(postedProposal).ToHaveCountAsync(0);

        await Page.GotoAsync(observationUrl);
        await Expect(postedProposal).ToHaveCountAsync(0);
    }

    // Test that a visitor who is not logged in does not see the "Create post" button on the public timeline.
    [Fact]
    public async Task AnonymousUserCantMakeObservation()
    {
        await Page.GotoAsync(_app.BaseUrl);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Public Timeline" })).ToBeVisibleAsync();
        await Expect(Page.GetByText("Create post", new() { Exact = true })).ToHaveCountAsync(0);
    }

    // Test that a visitor who is not logged in does not get the comment and proposal boxes
    // (#post-comment-box and #post-proposal-box) on an observation page.
    [Fact]
    public async Task AnonymousUserCantMakeCommentOrProposal()
    {
        await Page.GotoAsync(_app.BaseUrl);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Public Timeline" })).ToBeVisibleAsync();

        await Page.Locator("#messagelist")
            .GetByRole(AriaRole.Listitem)
            .Filter(new() { HasText = "A heron" })
            .GetByRole(AriaRole.Link, new() { Name = "Comments & proposals" })
            .ClickAsync();

        await Expect(Page.Locator("#post-comment-box")).ToHaveCountAsync(0);
        await Expect(Page.Locator("#post-proposal-box")).ToHaveCountAsync(0);
    }

    // Test that observation 1 shows an audio player next to a proposal for a species with a scientific name.
    // The test does not play the sound.
    [Fact]
    public async Task AudioPlayerAppearsForSpeciesWithAudio()
    {
        await Page.GotoAsync(_app.BaseUrl + "/ob/1");


        var audioPlayer = Page.Locator("audio");
        await Expect(audioPlayer).ToBeVisibleAsync();
    }

    // Test that observation 2 shows its proposal (Pelikaner) but no audio player,
    // because that species has no scientific name.
    [Fact]
    public async Task AudioPlayerDoesNotAppearForSpeciesWithoutAudio()
    {
        await Page.GotoAsync(_app.BaseUrl + "/ob/2");

        await Expect(Page.GetByText("Pelikaner")).ToBeVisibleAsync();

        var audioPlayer = Page.Locator("audio");
        await Expect(audioPlayer).Not.ToBeVisibleAsync();
    }

    // Test that filtering the public timeline on the taxon Pelikaner shows only the pelican observation.
    [Fact]
    public async Task FilterBySpecies()
    {
        await Page.GotoAsync(_app.BaseUrl);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Public Timeline" })).ToBeVisibleAsync();

        // Filter species
        await Page.GetByLabel("Filter by taxon").SelectOptionAsync(new SelectOptionValue { Label = "Pelikaner" });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Filter", Exact = true }).ClickAsync();

        var posts = Page.Locator("#messagelist").GetByRole(AriaRole.Listitem);
        await Expect(posts).ToHaveCountAsync(1);
        await Expect(posts).ToContainTextAsync("A pelican");
    }
}