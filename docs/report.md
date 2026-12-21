::: flushleft
***Bison* Project Report**

**ITU BDSA 2026 Group 14**

Filip Sejer Jacobsen ([`fija@itu.dk`](mailto:fija@itu.dk),
[`@filipsejer`](https://github.com/filipsejer))\
Mikkel Vincent Hedegaard ([`mivh@itu.dk`](mailto:mivh@itu.dk),
[`@IntVincent0`](https://github.com/IntVincent0))\
Hannibal Marcellus Munk ([`hmun@itu.dk`](mailto:hmun@itu.dk),
[`@Honningbolden`](https://github.com/Honningbolden))\
Simon Grynnerup Skouboe ([`sgsk@itu.dk`](mailto:sgsk@itu.dk),
[`@SimonGSK`](https://github.com/SimonGSK))\
Daniel Mortensen Kyhl ([`daky@itu.dk`](mailto:daky@itu.dk),
[`@DanielKyhl`](https://github.com/DanielKyhl))

21/12/2026 • Group : 14 • <https://github.com/ITU-BDSA2026-GROUP14>

------------------------------------------------------------------------
:::

# Design and Architecture of *Bison*

## Domain model

<figure id="fig:domain-mode2" data-latex-placement="h">
<img src="./assets/domain_model2.png" style="width:80.0%" />
<figcaption><em>Bison</em> domain model: which concepts exist in
<em>Bison</em> and how they are related. For IdentityUser, only the
properties that Bison uses are shown.</figcaption>
</figure>

Figure  [1](#fig:domain-mode2){reference-type="ref"
reference="fig:domain-mode2"} shows the domain model of *Bison*.
`Author` inherits from ASP.NET Core Identity's `IdentityUser`.
`Observation`, `Comment` and `Proposal` are all subclasses of the
abstract class, `Post`. `Comments`, `Proposals` and their optional
`Image` attachment belong to exactly one `Observation`. When an
`Observation` is deleted, their respective `Comments` and `Proposals` as
well as `Images` are deleted as well. Therefore, they are illustrated as
compositions of `Observation`. A post has `0..1` authors because users
can optionally delete their profiles without deleting their posts.
`Taxa` form a hierarchy through the parent/children association, which
the verified Dafny filter uses to find observations by taxon species.

## Architecture -- In the small

We organized *Bison* as an onion architecture with four layers, as shown
in Figure [2](#fig:onion-architecture-diagram){reference-type="ref"
reference="fig:onion-architecture-diagram"} below. This means that any
element can only have dependencies from nested layers or its own layer,
never layers that are outside. For example, consider the *Service
Layer*. According to the onion architecture, elements within the
*Service Layer* are not allowed to depend on elements within its outer
layer, *UI layer and tests*.

<figure id="fig:onion-architecture-diagram" data-latex-placement="H">
<img src="./assets/onion-architecture-diagram-w-arrows.png"
style="width:70.0%" />
<figcaption>Onion architecture of <em>Bison</em>. Dashed arrows show one
of the dependency chains, all of which point inward</figcaption>
</figure>

In the middle is the domain core, which is the .NET project
`Bison.Core`. This is where we keep our core classes, such as `Post`,
`Observation` and `Taxon`, together with the interfaces for our
repositories and services, our DTOs (data transfer objects) and the
Dafny verified filter. Since `Bison.Core` exists in the innermost layer,
it doesn't reference code in any of the other layers.\

The next two layers are both in `Bison.Infrastructure`, in separate
folders:

- The *Repository layer* is responsible for reading and writing data to
  our database. `PostRepository` implements `IPostRepository` from the
  core and uses `BisonDBContext` to read and write to our database using
  `EF Core`. When it reads data, it return DTOs with only the relevant
  fields that a page displays, such as the text, the date, and the
  author's user name. They don't return the raw entities, which EF Core
  uses to map objects to database tables. The only exceptions are the
  two methods the Dafny filter uses, because the filter needs the EF
  Core entities to follow the taxon hierarchy. `SoundRepository`
  retrieves bird sounds from the Xeno-Canto API, which we use in our
  custom feature.

- The *Service layer* sits between the *Repository layer* and the
  outermost layer, *UI layer and tests*. `PostService` checks input
  before it reaches the repository, for example whether a comment has
  text as required, and combines repository calls, such as each step in
  the *Forget Me*-feature. `FilterService` uses our Dafny-verified
  filter to find observations by taxon species.

The outermost layer, the *UI layer and tests*, is the user interface of
our web application, found in `Bison.Razor`. It contains our Razor
Pages, the shared layout `_Layout.cshtml` and `Program.cs`, which starts
the web application and sets up dependency injection. We also categorize
our two test projects within this layer, `Bison.Razor.Tests` and
`Bison.Infrastructure.Tests`, because they depend on the inner layers
but nothing is dependent on the tests by definition.\

## Architecture of the deployed application

`Bison` is a client-server application where users can post bird
observations, leave comments and proposals to help identify the right
species for an bird observation. Figure
[3](#fig:deployment-diagram){reference-type="ref"
reference="fig:deployment-diagram"} shows where the client and the
server run and how they communicate.\

The server is our Razor Pages application, which is deployed on Azure
App Service. When we merge something into `main`, a GitHub Actions
workflow builds and deploys it automatically. All our data is saved in a
SQLite database. SQLite doesn't run as a separate server, but stores
everything in a single file, `bison.db`, therefore we have drawn it
inside the Azure App Service in the diagram below.

<figure id="fig:deployment-diagram" data-latex-placement="H">
<img src="./assets/deployment_diagram.png" style="width:70.0%" />
<figcaption>Deployment diagram of <em>Bison</em>, showing how the
client, server and external services communicate</figcaption>
</figure>

The client is the user's web browser, which renders the HTML from the
server. The client and the server communicate over HTTPS.\

Users can create an account with their email and password or by
third-party authorization through GitHub. Our custom feature uses the
Xeno-Canto API to fetch available bird sounds for taxon species which
can be played back on our website.

## User activities

The state machine diagram in
Figure [4](#fig:user-journey){reference-type="ref"
reference="fig:user-journey"} shows the different states a user can be
in while using our application, and available actions at each step. The
diagram is not extensive and only shows the paths which users are most
likely to take.

<figure id="fig:user-journey" data-latex-placement="H">
<img src="./assets/Activity%20Diagram.jpg" />
<figcaption>State machine of a user’s journey through
<em>Bison</em></figcaption>
</figure>

### Unauthenticated user

The landing page renders the public timeline
(Figure [5](#fig:index){reference-type="ref" reference="fig:index"}) as
a list of observations, with the newest observations first. Using
pagination, the public timeline only renders 32 observations at a time.
Users can filter observations by taxon species.

<figure id="fig:index" data-latex-placement="H">
<img src="./assets/Public%20Observation.png" style="width:80.0%" />
<figcaption>The <em>Bison</em> front page as seen by an unauthenticated
user</figcaption>
</figure>

Unauthenticated users can't post observations, comments, or proposals.
However, they can still open observations to read their comments and
proposals, (Figure [6](#fig:observation-visitor){reference-type="ref"
reference="fig:observation-visitor"}) and open an author's page to see
all the observations they have posted.

<figure id="fig:observation-visitor" data-latex-placement="H">
<img src="./assets/Unauthenticated%20Observation.png" style="width:80.0%" />
<figcaption>An observation as seen by an unauthenticated
user</figcaption>
</figure>

From the front page, an unauthenticated user can navigate to the login
or registration page to create a profile.

<figure id="fig:register" data-latex-placement="H">
<img src="./assets/_Identity_Account_Register.png" style="width:80.0%" />
<figcaption>The <em>Bison</em> registration page</figcaption>
</figure>

The account creation page is found on the URL
`"/Identity/Account/Register"`
(Figure [7](#fig:register){reference-type="ref"
reference="fig:register"}). Users can sign up with one of two methods:
email and password, or third-party authorization with GitHub. With
GitHub, the user must first authorize *Bison* OAuth app on GitHub and
then enter their email. If the user cancels our authorization request on
GitHub, they are redirected to our login page. With either sign up
method, the user must verify their account using the confirmation link.
The confirmation link would normally be sent to the user in an email,
but since our application does not yet have an email server, the
confirmation link is rendered directly on our website. This is not safe
practice, and with more time we would setup an email server for proper
account verification.

If registration is unsuccessful, e.g. if the provided email is already
taken or the password is invalid, the user will get an error message.
See Figure [8](#fig:register-error){reference-type="ref"
reference="fig:register-error"}.

<figure id="fig:register-error" data-latex-placement="H">
<img src="./assets/Registration_error.png" style="width:80.0%" />
<figcaption>Registration error: the email is already taken</figcaption>
</figure>

Using our sign in page on URL `"/Identity/Account/Login"`, users can
sign into their accounts using the same method they used to create their
accounts (email and password, or GitHub). If the sign-in fails for any
reason, an error is displayed to show the user that their attempt was
unsuccessful (Figure [9](#fig:login-error){reference-type="ref"
reference="fig:login-error"}).

<figure id="fig:login-error" data-latex-placement="H">
<img src="./assets/image.png" />
<figcaption>The “Invalid login attempt” error</figcaption>
</figure>

### Authenticated user

After a successful login, users are redirected to the front page where
they have more actions available. Unlike unauthenticated users,
authenticated users can create posts (observations, comments,
proposals). To create an observation, the user must click `Create Post`
and use the form to post their observation to other users. Observations
are displayed on the public timeline along with other observations
(Figure [\[fig:create-observation\]](#fig:create-observation){reference-type="ref"
reference="fig:create-observation"}). [\<Insert image of the public
timeline?\>]{.mark}

![Writing a New
Observation](./assets/Writting%20Observation.png){#fig:placeholder width="100%"}

When an authenticated user opens their own observations, they see an
option to delete them, which is not visible on other users' observations
(Figure [11](#fig:my-observations){reference-type="ref"
reference="fig:my-observations"}).

<figure id="fig:my-observations" data-latex-placement="H">
<img src="./assets/My%20observations.png" style="width:80.0%" />
<figcaption>The My Observations page</figcaption>
</figure>

Authenticated users can also post comments and proposals on observations
after opening the page for a specific observation. The page for
observations is found at URL `"/ob/{ObservationId}"`
(Figure [12](#fig:write-comment){reference-type="ref"
reference="fig:write-comment"}).

<figure id="fig:write-comment" data-latex-placement="H">
<img src="./assets/Writting%20Comments%20and%20proposals.png" style="width:80.0%" />
<figcaption>Writing comments and proposals as an authenticated
user</figcaption>
</figure>

On the `"/AboutMe"` page, authenticated users can see information about
their account. This information is not available to other users. On this
page, they can also see all the observations, comments, and proposals
they have posted. (Figure [13](#fig:about-me){reference-type="ref"
reference="fig:about-me"}).

<figure id="fig:about-me" data-latex-placement="H">
<img src="./assets/About%20me.png" style="width:80.0%" />
<figcaption>The About Me page</figcaption>
</figure>

On the `"/AboutMe"` page, users can also delete their accounts using the
*Forget Me*-feature. When a user clicks the button labeled \"Forget
Me\", they are presented with two options: they can delete their account
and also have their observations removed, or delete their account and
keep their observations on our site under an anonymized username,
\"Deleted user\" (Figure [14](#fig:forget-me){reference-type="ref"
reference="fig:forget-me"}). The user's comments and proposals are
always deleted.

<figure id="fig:forget-me" data-latex-placement="H">
<img src="./assets/Forget%20Me.png" style="width:75.0%" />
<figcaption>The Forget Me option: delete the observations or keep them
anonymized</figcaption>
</figure>

Finally, authenticated users can sign out of their accounts from any
page. This ends their session and returns them to the front page as an
unauthenticated user.

## Sequence of functionality/calls through *Bison*

The landing page of *Bison* is public and all observations are visible
to visitors, whether or not they are authenticated. Figure
[15](#fig:sequence-diagram){reference-type="ref"
reference="fig:sequence-diagram"} shows what happens when an
unauthenticated user opens the landing page.\

When a client sends a GET request to the root endpoint, `"/"` ASP.NET
Core calls `OnGet` in `PublicModel`, the page model for our landing
page. Authenticated users have a cookie to confirm their authentication
status. When ASP.NET Core finds this cookie, it treats the visitor as an
authenticated user, which will render more actions available on the
page.\

On initial load, the landing page fetches the 32 newest observations
from the database, as well as the taxon data used for the filtering
menu. This menu allows users to filter observations based on their
taxon.

The page depends on the database for two things: all taxa for the
\"Filter by taxon\" menu, and the 32 newest observations. `PublicModel`
asks for them one at a time. The call for the newest observations go
through `PostService` and `PostRepository`, where EF Core turns our LINQ
queries into SQL and sends them to `bison.db`. On the way back, the rows
are turned into DTOs, so the page never works directly with our database
models. The call for the taxa go through `TaxonRepository`.

<figure id="fig:sequence-diagram" data-latex-placement="H">
<img src="./assets/sequence-diagram.png" style="width:100.0%" />
<figcaption>Sequence diagram of <em>Bison</em>, showing what happens
when an unauthenticated user opens the front page</figcaption>
</figure>

ASP.NET Core then builds the HTML and sends it to the client, where the
browser renders it. Since the user is unauthenticated, the page has
links to register and login, but no `Create Post` form. Afterwards, the
browser requests the files that the HTML links to. The stylesheet,
favicon and logo are static files which ASP.NET Core returns directly.
Observation images are stored in the database, so the browser must
request each one from `OnGetPictureAsync` in `ObModel`, which is fetched
through `PostService` and `ImageRepository`. Since this follows the same
path as above, the diagram collapses it into the *'Get picture from
bison.db'*-frame.

# Own feature

In week 13, we added bird sounds to *Bison*. On observation cards and
proposal cards we now feature an audio player. Users can hear the sound
of declared species. The recordings come from Xeno-Canto's API, which is
an open collection of bird sounds.

#### Implementation:

This feature touches all three layers of our onion architecture:

- **Core:** a new `SoundDTO` holds the taxon species name, a link to the
  recording's page and the URL of the audio file.

- **Infrastructure:** `SoundRepository` (behind the interface
  `ISoundRepository`) requests the Xeno-Canto API for recordings of a
  species and returns the first one. If there are no available sounds,
  which is the case for superspecies, or the answer is not a valid JSON,
  it returns `null`. `PostService.GetTaxonSound()` passes the call on,
  so the UI only talks to the service layer and has no \"knowledge\" of
  the Xeno-Canto API.

- **Razor:** `Public.cshtml`, `Ob.cshtml` and `UserTimeline.cshtml` show
  an `<audio>` element under each observation and proposal cards where
  the declared species has audio available in the Xeno-Canto API.

  Each time the page loads, observations and their sounds are loaded
  using `LoadObservation()`. This method calls `LoadSounds()`. It
  receives the taxon IDs of the observation and its proposals, looks up
  each taxon's scientific name, and calls `GetTaxonSound()` through
  `PostService.cs`, which in turn asks the sound repository for a
  recording from Xeno-Canto API. If a sound is returned, the taxon ID is
  added to the set.

  In the HTML, an if-check calls a function called `HasSound()` for each
  taxon that is shown. The actual sound is retrieved by a handler called
  `OnGetSoundAsync()`, which looks up the taxon's scientific name, calls
  `GetTaxonSound`() again, and redirects the HTML audio element to the
  audio URL.

  The handler looks up the taxon, asks the service for a sound and
  redirects the browser to the audio file, or returns 404 if none are
  found. When an observation page loads, the server asks Xeno-Canto
  whether each taxon shown on the page has a recording. Therefore the
  browser must wait for these answers before the page renders. The
  element uses `preload="none"`, so the audio file itself is only
  fetched when someone presses play. Since the observation page calls
  the Xeno-Canto API once for every taxon it shows, one call after
  another, and then again when a sound is played, it can slow down the
  user experience. It could be made faster by caching the results in
  memory and reusing them, or by making the calls in parallel.

`Program.cs` registers `SoundRepository` with `AddHttpClient()`, which
gives it an `HttpClient` that identifies our app with an honest
User-Agent. The API key is stored safely using `dotnet user-secrets` in
development environments, or as a secret variable on Azure for our
production environment. In this way, the key is never committed to Git.

#### Development process

We developed the feature on the branch `animal-sound-feature`. This
branch lived on 20-27 November, which is longer than our branches
usually live. That is because the Xeno-Canto API returned an anti-bot
HTML page instead of JSON. With Claude, we identified that .NET's
`HttpClient` does not have a `User-Agent` header by default. This meant
that Xeno-Canto API could not identify our application and treated it as
a bot. We solved it by adding a `User-Agent` header to identify our
application on requests to the API. As a fallback, if the API call is
unsuccessful or does not return a valid JSON, our SoundRepository will
return null to make sure the page still works.

We later added tests for the feature. End-to-end tests open an
observation in a browser and check that a proposal for a species has an
audio player, while a proposal for a group does not. The unit tests for
`PostService` replace `SoundRepository` with a fake that returns a
prepared answer. No test contacts the Xeno-Canto API, so our CI pipeline
does not need an API key and therefore cann't fail if Xeno-Canto is
unavailable.

#### CI/CD

`dotnet-build-and-test.yaml` runs on every pull request and pushes to
`main`. It verifies our Dafny filter and translates it to C#, builds the
solution, installs the Playwright browsers, and runs all tests.

# Process

## Build, test, release, and deployment

<figure id="fig:build-test" data-latex-placement="H">
<img src="./assets/build-test.png" style="width:80.0%" />
<figcaption>Build, test, release and deployment activity
diagram</figcaption>
</figure>

Figure [16](#fig:build-test){reference-type="ref"
reference="fig:build-test"} shows our three GitHub Actions workflows for
building, testing, releasing and deploying *Bison*.

- **Build and test**\
  The workflow `dotnet-build-and-test.yaml` runs on every pull request
  and every push to the `main` branch. The workflow verifies the Dafny
  specification of the taxon filter and translates it to `C#`. If the
  Dafny proof fails, the build will also fail. The test suite will
  always test the verified code. It then restores and builds the
  solution, installs the Playwright browsers and runs our tests. If the
  workflow fails, the developer pushes a fix to the pull request, which
  runs the workflow again. As a rule, a pull request is only merged if
  the workflow passes, unless this is a known that another developer is
  working on. Pull request are always reviewed by a randomly selected
  team member before merging.

- **Deploy**\
  Every push to the main branch, including merged pull requests, starts
  the build-and-test workflow. At the same time, it runs
  `main_bdsagroup14bison.yml`, which was created when we connected the
  Web App to GitHub. The `build` job builds the web app for Release
  configuration, publishes it to a folder with `dotnet publish` and
  uploads that folder as an artifact. An artifact is a file or folder
  that GitHub stores for other jobs to use later. This is necessary
  because each job runs on its own virtual machine. If the `build` job
  is successful, the `deploy` job downloads the artifact and deploys it
  to the production slot of our Azure Web App. The deployment can also
  be started manually from GitHub.

- **Release**\
  Pushing a version tag such as `v1.0.0` starts `release.yaml`. It
  verifies the Dafny code, builds the solution and runs our tests. It
  then publishes the application in Release configuration for Windows,
  MacOS, and Linux, zips each version, and creates a GitHub release with
  the zip files and generated release notes.

## Team work

[Delete this description before hand-in: Show a screenshot of your
project board right before hand-in. Briefly describe which tasks are
still unresolved, i.e., which features are missing from your
applications or which functionality is incomplete. Briefly describe and
illustrate the flow of activities that happen from the new creation of
an issue (task description), over development, etc. until a feature is
finally merged into the main branch of your repository]{.mark}

<figure id="fig:Project board" data-latex-placement="H">
<img src="./assets/project-board.png" style="width:80.0%" />
<figcaption>State of our project board in GitHub on December 19,
2026</figcaption>
</figure>

The image above shows the state of our project board on December 19,
2026. Where we had 22 open issues (18 todos and 4 in-progress) and 45
closed issues.

### Explanation of issues

Our project meets all the requirements stated in the weekly project
specifications handouts. The current issues in Todo are bugs and
improvements that we consider nice-to-have. Some are code polish and
cleanup, others are related to CI/CD, and some are accessibility of UI
improvements. For example:

- Issue #135 asks for repeated code snippets to be refactored into
  reusable components, *partials*, for easy maintenance. For example,
  all Posts (observations, comments, and proposals) look alike and are
  rendered on across multiple pages. So, currently, if we wish to change
  the styling on the cards, we we'd have to change code in multiple
  files.

- Issue #142 asks that Azure runs the test suite before deploying out
  application, and to cancel deployment if tests fail. It was not a
  project requirement, but we would want to address this if the project
  has more users.

- Issue #121 asks for our login and registration pages to have similar
  styling as the rest of our website.

On December 17, 2026, we created 17 issues after reflecting on what we
would improve with more time. We also asked Claude to study our code
base and identify flaws. It found an empty test and a redundant
Playwright example test, which provides false positives and should be
removed. It also found that timestamps are shown in the server's time
and always in US-date formatting, regardless of the user's location. We
didn't identify this, since we've only deployed to servers in our own
timezone. With everything Claude identified, we only created issues in
GitHub for the issues we could understand and see how they would improve
our application from a user or developer perspective.

### Collaboration process

During our collaboration process, we always worked together as a group
on location. In the beginning of our project, we created issues for
every change we needed in our code. But since we always worked in the
same location, we naturally discussed new implementations, fixes or
refactors as a group and agreed on acceptance criteria before
proceeding. Eventually we started to experience it as an overhead to
write these down each time, as issues in our project board each time. As
a result, eventually, we only created issues when all developers were
busy and unable to handle the task immediately.

We have created a flowchart in FigJam, which illustrates our process,
from discovering a potential issue to merging a pull request. The
flowchart is attached as a PDF on the last page of this report.

### Flowchart: Identifying an issue to merging a pull request

When a group member identifies a change needed to our code, they bring
it up for discussion with the rest of the team, and the team agrees on
acceptance criteria. If there's a developer who's not already working on
an issue, they're assigned the task immediately, without the issue being
added to GitHub. If all developers are busy, we add the issue to our
project board. Sometimes the issue is assigned to a developer on
creation.

When developers are assigned an issue, they create a new branch to make
their changes. Once the developer has made the necessary changes to meet
the issue's acceptance criteria, they open a pull-request to the main
branch.

When a new pull-request is created, a developer from our team is
automatically assigned to review it. We set this on GitHub using an
organization rule which assigns the developer who has reviewed the least
pull-requests. This ensures even opportunity for all developers to
understand parts of the codebase they have not necessarily worked on
themselves.

The reviewer studies the changes in the branch and approves the pull
request if they do not notice anything concerning. If something is
concerning, they leave a comment, either to ask for an explanation or to
request changes. Generally, our group has not used comments very much
because we have always worked together in the same location, so feedback
was usually given in-person and verbally.

When the pull request is merged, the branch is deleted.

### Our three workflows

We also have three workflows that run for each new pull-request: 1.
**.NET Build and Test:** This builds our application in a container and
runs our test suite. If there are build errors or failures in our test
suite, the workflow fails and the developers know what branch contains
breaking changes. 2. **PR Labeler:** This workflow automatically assigns
labels to the pull-request according to the file changes. For example,
if the pull-request has changes to any file in `./test/*`, the
pull-request will be labeled \"Tests\". Unfortunately, this workflow is
now outdated because it has not been updated to support our current
folder structure, and we have not been aware of this flaw. In
retrospect, we think this has gone unnoticed because the automatic
labeling of pull-requests have not provided value in our collaboration
process. Potentally it could be useful as pull requests scales and
filtering becomes more important. 3. **Request team review:** This
workflow was intended to automatically assign a random team member to
review the pull request. However, while creating this workflow, we
discovered that we could achieve a better result with an organizational
rule, and decided to retire the workflow.

Workflows PR Labeler and Request team review are both outdated workflows
that we forgot to update or delete. In retrospect, we think they have
gone unnoticed because they both pass even if the workflow does not work
as intended. We have learned, that it would be useful to set up
guardrails to make us aware when workflows are broken. This could be
achieved by throwing Exceptions inside the workflow, when it does not
work as intended.

<figure id="fig:Three workflows" data-latex-placement="H">
<img src="./assets/three-workflows.png" style="width:80.0%" />
<figcaption>If all three workflows pass, we know all our tests pass and
it is safe to merge.</figcaption>
</figure>

### Git Branching Strategy

Our group used a trunk-based git branching strategy, where `main` is our
only long-lived branch and always reflects the latest changes. For each
task, we created a short-lived branch from `main`, and merged it back
through a pull request once it could build and pass our test suite. We
aimed to merge each branch within a day of creating it. Of our 83 merged
pull requests, 68 (82%) were merged within 24 hours of the first commit
on the branch, and 75 (90%) within 48 hours.

We did not always reach this goal. Some larger features, such as image
uploads, the "forget me" feature and importing bird sounds, lived on
their own branches for several days. They touched many parts of a
relatively small codebase, so merging them prematurely would break the
codebase and risk confusion for the other developers. The downside was
that these branches drifted further from `main`, which made merge
conflicts more likely and potentially more complex. In hindsight, we
could have split these features into smaller parts and merged them one
at a time.

### Reflections on team work

Although teamwork went well, in retrospect there are a few things we can
improve for the future. Our group is very social and likes to work
physically together on the project. This makes it easy to coordinate,
communicate, and understand and review each other's work. This has been
an effective way for us to work, but it also gave us little incentive to
update our diary, leave written comments on pull requests, label pull
requests, and experiment with the popular management tools for software
development in larger teams. Among other things, this is clear from how
we worked issues. In the future, this is something we want to improve,
so it'll be easier for us to operate in larger team structures.

After reflecting on this, we have some ideas of things we want to
implement that would could encourage us to track our progress. For
example, we talked about setting up a workflow that connects a GitHub
pull request to an issue, so that you cannot create a pull request
without a connected issue. This would give a strong reminder to create
issues before making a pull request. We also have not been disciplined
about updating our project diary. We think this is also due to our
social collaboration process, because all team members knew what each
other have been working on. However, we understand this is not
acceptable in a corporate environment. But, this has given us the idea
to create a GitHub Actions workflow that would require us to update the
diary, before the workflow can pass and the pull request can be merged.
We have partly automated this process, by telling our LLM agents to
update our LLM-usage-log.md automatically, when we interacted with it.
However, this doesn't give a holistic view of our progress, only our LLM
usage.

## How to make *Bison* work locally

Git and .NET 8 SDK are required to run the project locally. Run
`dotnet --version` to confirm the right version of .NET.

1.  Clone the project from GitHub with this command:\
    `git clone https://github.com/ITU-BDSA2026-GROUP14/Bison.git`

2.  To build the project, run `dotnet build` from the project root using
    the terminal. The command should return a successful build message
    and no errors.

3.  Set up the GitHub login settings. *Bison* reads a GitHub OAuth
    client ID and secret during startup. If they are missing, every page
    will return an HTTP 500 error. If you do not want to set up real
    credentials, it is possible to provide dummy values, but then GitHub
    login will not work. Login with email and password will still work.

    Set up the variable in the terminal session that you want to run the
    app from.

    If you are on MacOS or Linux, run these commands:

    `export Authentication__GitHub__ClientId=dummy` and

    `export Authentication__GitHub__ClientSecret=dummy` (macOS/Linux)

    If you're on Windows, run this in Powershell:

    `$env:Authentication__GitHub__ClientId="dummy"` and

    `$env:Authentication__GitHub__ClientSecret="dummy"` (PowerShell).

4.  Start the app from the same terminal. Run this command from the
    project root: `cd src/Bison.Razor && dotnet run`
    or`dotnet run --project src/Bison.Razor`

    If the build was successful and credentials have been set, you
    should now see this:`Now listening on: http://localhost:5273`. Open
    the URL in your browser. You should now see the front page, titled
    Bison, and a section named \"Public Timeline\".

    If the browser shows HTTP 500, the variables from step 3 are not set
    in this terminal. Stop the app with `CTRL+C`, set up the variables,
    and run the app again.

    On the first start, the database is created and automatically filled
    with sample data. This data is stored in a file called `bison.db` in
    your system's temp folder. You can delete this file to reset the
    application's data.

5.  Creating an account enables you to leave comments and proposals on
    observations. To create an account, click register and fill out the
    registration form. On the next page, there is a link labeled
    *\"Click here to confirm your account\"*. You must click this to
    confirm your account, before you are able to create posts yourself.
    You will then be redirected to the front page, where you must click
    Login in the navigation bar, to sign in to your account.

    If you reload the page or return to the front page before confirming
    your account, you will not be able to log in to your account. You
    have to reset the application completely, by deleting `bison.db`
    from your system's temp folder.

## How to run test suite locally

[delete this description before hand-in: List all necessary steps that
examiners have to perform to execute your test suites. Here, you can
assume that we already cloned your repository in the step above. Briefly
describe what kinds of tests you have in your test suites and what they
are testing.]{.mark}

We assume .NET 8.0 is installed. To run our end-to-end (E2E) tests,
install Playwright with a PowerShell script.

#### For Windows users:

1.  Install PowerShell, if it is not already installed (check with
    [`pwsh --version`]{style="color: darkgreen"}):\
    [`winget install Microsoft.PowerShell`]{style="color: darkgreen"}

2.  Build the solution file by running this from the project root
    folder: [`dotnet build Bison.sln`]{style="color: darkgreen"}

3.  Install the Playwright browsers:
    [`pwsh test/Bison.Razor.Tests/bin/Debug/net8.0/playwright.ps1 install`]{style="color: darkgreen"}

4.  Run the tests: [`dotnet test Bison.sln`]{style="color: darkgreen"}

#### For MacOS / Linux users:

1.  Install PowerShell, if it is not already installed (check with
    [`pwsh --version`]{style="color: darkgreen"}), by following
    Microsoft's guide, according to your OS:
    <https://learn.microsoft.com/powershell/scripting/install/installing-powershell>

2.  Build the solution file, by running this from the project root
    folder: [`dotnet build Bison.sln`]{style="color: darkgreen"}

3.  Install the Playwright browsers and the system libraries they need:
    [`pwsh test/Bison.Razor.Tests/bin/Debug/net8.0/playwright.ps1 install --with-deps`]{style="color: darkgreen"}

4.  Run the tests:\
    [` dotnet test Bison.sln`]{style="color: darkgreen"}

The tests create their own database and use their own GitHub settings,
so nothing has to be configured. They need internet access, because the
pages look up bird sounds on Xeno-Canto, and the end-to-end tests use
port 5123 (this port must be available). One of our end-to-end tests,
the GitHub login test, is skipped. Another test,
`AudioPlayerAppearsForSpeciesWithAudio`, needs a Xeno-Canto API key in
the environment variable `XenoCanto__ApiKey`, which can be set using
`dotnet user-secrets`. Without this API key, the test fails. To run only
the tests that don't need Playwright, run
`dotnet test test/Bison.Infrastructure.Tests`.

The solution file, `Bison.sln`, groups our test projects in a solution
folder called `./test`. We have two `xUnit` test projects, both located
in `./test`: `Bison.Razor.Tests` and `Bison.Infrastructure.Tests`.

### How our test suite is set up

Each test project has its own setup, and what that setup prepares
depends on the layer being tested. We used three `xUnit` and `.NET`
features to set up the database and start the application before the
tests run. The following sections show which project uses which.

::: description
is a .NET interface containing the method `Dispose()`. It is typically
used to clean up resources and close connections when an object is no
longer needed. If an `xUnit` test class implements `IDisposable`,
`xUnit` automatically calls `Dispose()` after each test has run. We used
this to create a small in-memory database for each test and remove it
once the test is done, ensuring the tests can run independently from
each other.

is a class from ASP.NET Core made for testing web applications. It
starts the whole application, including its services and endpoints,
inside the test process. Its method `CreateClient()` returns an
`HttpClient` that sends requests directly to the application, which
makes it well suited for integration tests of pages and endpoints. It
can also replace services in our tests. Our `BisonFactory` extends it
for the Razor integration tests, and the tests in a class share on
factory through xUnit's `IClassFicture<T>`. We did not replace any
services. `BisonFacotry` points the application at a seeded SQLite file
through the `BISONDBPATH` environment variable. The application runs
inside the test process without a real network address, so a real
browser can't connect to it, which is why we did not use it for our
Playwright end-to-end tests.

is an xUnit interface that lets one shared object, called a fixture, be
used across several test classes. The fixture is created once before the
first test and disposed of only after the last test in the collection
has finished. This means expensive setups does not have to be repeated
for each test, such as creating a database or starting the program. Our
end-to-end tests share one fixture, `BisonFixture`, in the same way.
:::

### Bison.Razor.Tests

The Razor test project tests our frontend and user interface. It
contains two types of tests: end-to-end (E2E) tests and integration
tests.

E2E

:   The E2E tests use Playwright to test the user interface. Playwright
    operates through HTML elements on the page like a user would. These
    tests cover key user functionality such as registration, logging in
    and out, account deletion, and creating and deleting posts
    (observations, comments, and proposals), as well as images, audio
    players and the species filter. The GitHub login text is skipped,
    because we have no secure way to test it, and the audio tests only
    check that a player appears, not that they play the sound.

    Before the tests run, a fixture class called `BisonFixture` starts
    the *Bison* application as a separate process on
    `http://localhost:5123` with a seeded temporary database, and it
    shuts the application down again when all tests have finished.
    `BisonFixture` implements `IAsyncLifetime`, an xUnit interface that
    works like `IDisposable` but lets setup and cleanup run
    asynchronously through the methods `InitializeAsync()` and
    `DisposeAsync()`.

Integration

:   The integration tests request our Razor pages over HTTP and check
    the HTML that comes back, using `BisonFactory` and its seeded test
    data. They run the pages, services and database together but without
    a browser, which makes them quicker than the E2E tests. If an E2E
    test fails while the matching integration test passes, the error
    lies in what is only added by the browser, such as JavaScript or
    styling.

### Bison.Infrastructure.Tests

The infrastructure test project contains two types of tests: unit tests
and integration tests.

Integration tests

:   use a class called `TestDatabase`, which implements `IDisposable`,
    to test the repositories and services against a real database. When
    a test class uses it, `TestDatabase` creates a new `BisonDBContext`
    connected to an in-memory SQLite database instead of a regular
    database file. The database exists only in the computer's memory and
    is deleted when `Dispose()` is called. This suits a small project
    like ours because no local database has to be installed or
    maintained, and because `Bison` also uses SQLite, the in-memory
    database behaves like the real one. Since xUnit creates a new
    instance of the test class for every test, each test gets its own
    fresh database, so all tests run independently from each other.

Unit tests

:   check `PostService` and `AuthorService` on their own, using fake
    repositories instead of a database. These tests check which
    repository methods the services call, with which arguments, and in
    which order. `FilterUnitTest` checks that the verified Dafny filter
    returns the observations of a taxon and its sub-taxa. The service
    unit tests are in one file for both services, but splitting them
    into different files would provide easier maintenance, which we
    would do if we had more time.

# Ethics

## License

We chose to release *Bison* under the MIT License. The license text is
in the file `LICENSE` in the root of our repository.

The MIT License is a short, permissive open source license. Anyone may
use, copy, change, merge, publish, distribute, sub-license and sell
copies of the software, for free and for any purpose. The only condition
is that the copyright notice and license text are included in all copies
or substantial parts of the software. Under this license, the software
is provided "as is", without warranty, and the authors cannot be held
liable for any damage it causes.

We chose the MIT License for three reasons:

- Our main frameworks, .NET, ASP.NET Core and Entity Framework Core, are
  released under the MIT License. Our other dependencies, such as xUnit
  and Playwright, use permissive licenses like Apache 2.0, which allow
  us to release our code under MIT.

- The license is short and easy to understand, both for us and for
  anyone who wants to reuse our code.

- As a student project, we want others to be free to learn from and
  reuse *Bison*. A copyleft license such as GPL would require anyone who
  shares a changed version to release it under GPL, which we did not
  think was necessary.

The license only covers our source code. Content that users upload, such
as pictures, has its own Creative Commons License chosen by the
uploader. The bird sounds from Xeno-Canto keep the licenses chosen by
their uploaders, and our application only links to them.

## LLMs, ChatGPT, CoPilot, and others

We mainly used Claude (Anthropic), most often through Claude Code, and
GitHub Copilot, which helped us diagnose two real problems. GitHub
Copilot automatically reviewed some of our pull requests. We did not
know how to turn this off, but also did not find it very useful and
after 27 pull-requests it ran out of tokens. We logged all our usage in
`documents/llm-usage-log.md`. Each entry has a date, name of the
developer, and a description of what the LLM was used for. We automated
this by adding a `CLAUDE.md` and `AGENTS.md` files, which coding agents
read at the start of a session. Our logging rules are described in
`AGENTS.md`. Mikkel Heddegaard (GitHub: IntVincent0, email: mivh@itu.dk)
does not appear in these files, since he does not give Claude Code
access to his local computer, which is where our logging is set up.

#### When and how we used LLMs

As a group, we chose to prioritize learning over grades, so we wanted to
thoroughly understand everything we implemented. Therefore, we mainly
used LLMs for explanations and feedback, and not to generate code for
new features. However, we have a few commits which are co-authored by
Claude, which can be seen in the git history. In these cases, the code
was reviewed and adapted before committing.

Typical uses were:

- When a new concept seemed unfamiliar to us, such as a new library,
  professional vocabulary, or new types of test, we asked Clade what it
  was used for, and why. The point was to understand the motivation
  behind using the library or test. Some examples are, how does
  Playwright work, how the onion architecture differs from clean
  architecture, the difference between end-to-end and integration tests,
  and how to unit test Razor pages.

- When we implemented new features, our usual approach was to build our
  own solutions first and sometimes ask Claude for feedback. Mainly, we
  were curious to learn if our solution followed best practices, and how
  other companies would handle it, and why. This helped us understand
  the trade-offs of our implementation, by reflecting on the drawbacks
  Claude pointed out. Similarly, understanding the motivation behind
  Claude's examples of what it considers \"best practice\", helped us
  understand the consequences our code could have from a business
  perspective. We did not always refactor to what Claude considered best
  practice, but the feedback often led us to improve our solutions.

- LLMs helped us diagnose errors more effectively, such as compile
  errors after refactorings, a failing GitHub actions workflow, and the
  Xeno-Canto API returning an anti-bot HTML page instead of the JSON we
  expected. It also helped when a breaking change had been merged in
  `main` by mistake, and when a VS Code extension, C# Doctor, updated
  and started to require .NET 10 even though our project targets .NET 8.
  Claude helped us find the causes quickly, so we could spend our time
  on the project instead of dependency problems.

- We use Claude to help us plan the implementation of bigger features,
  such as pictures and licenses, the *'forget me'*-feature, taxon
  filtering and bird sounds. It was helpful to spare with when
  considering multiple paths to the same end result. We also asked it to
  review branches before merging, for example to confirm that our
  pagination functionality kept the chosen taxon filter.

- Sometimes, GitHub Copilot was used to automatically generate commit
  messages.

- Some team members are dyslexic, and use AI to correct grammar and
  spelling. For this report, a draft was written first and AI was asked
  to fix grammatical errors without changing the words.

#### How we validated the generated code

We rarely copied generated code into our project, since our approach
often was to build our own solutions first, and ask for feedback. In the
times where we copied LLM-generated code into our project, we always
made sure to study the code first, to try to understand it, and to
reflect on whether it fit the scope of our solution. With all code
changes, generated or hand-made, we built and ran the application
locally, tried the feature by hand, and ran our test suite. Most changes
went through a pull request, where our GitHub Actions workflows would
build the solution, verify the Dafny code and run the tests. A randomly
selected team member would also review the pull request. Some problems
only showed up after deployment to Azure, so we also checked new
features on the live site.

#### How helpful was it?

The LLM was mostly for explaining error messages, as well as unfamiliar
technologies, vocabulary, or technical concepts. It often found the
cause of a problem much faster than searching the web, because it was
able to study our entire codebase in seconds and identify problems that
were specific to our setup. It was not as reliable when generating
larger pieces of code, which often did not match our design patterns. As
an example, we asked it to generate unit tests for our service, but it
generated tests that used the real repository and a database, which are
not actually unit tests, but integration tests. We only caught this,
because we studied the code and questioned the result. Long answers
could also be hard to follow, and we got better results when we asked
for short, step-by-step explanations of specific lines.

#### Did it speed up development?

Overall, LLMs sped up our development, mostly by shortening debugging
time and the time it took to learn new tools. The increase in speed was
less significant when it generated code, since the act of studying it
and adapting it to our architecture was time consuming. This reinforced
our approach of building our own solutions first, then asking for
feedback to learn how we can improve it. It was important to us to
understand our codebase, since our goal was to learn during this
project, and we feel responsible for it.\
\

[TODO:]{.mark}

- [Correct grammar]{.mark}

- [Write 2.2 \"Team Work\" paragraph and include a screenshot of our
  project board]{.mark}

- [Remove paragraph descriptions before hand-in]{.mark}

- [Add report to /docs/. Add images to docs/images/. Add diagrams to
  /docs/diagrams/]{.mark}

# Flowchart: From issue to merge {#app:flow}

::: landscape
<figure id="fig:flowchart" data-latex-placement="p">
<embed src="./assets/bdsa-flowchart.pdf" style="height:80.0%" />
<figcaption>Flowchart of the process from discovering a new issue to
merging a pull request</figcaption>
</figure>
:::
