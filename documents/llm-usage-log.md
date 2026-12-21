21-09-2026 Daniel Kyhl:
Claude was used as an assistant for understanding and building the TaxonTree, used mostly for understanding the structure of the tree as well as the syntax of C#.

30-09-2026 Hannibal Marcellus Munk, Simon Skouboe, Filip Sejr:
Claude was used to teach us the best practices of making unit tests for Razor Pages, and taught us to use the Microsoft.AspNetCore.Mvc.Testing package for arranging the setup for our unit tests.

07-10-2026 Filip Sejer:
Claude was used to plan and guide assignment 1.b for Week 6. It helped us understand what DbInitializer.cs requires from the data model, and helped structure the new files DTOs, IPostRepository, and PostRepository without the BisonDBContext structure.

07-10-2026 Hannibal Marcellus Munk:
Implemented EFCore into project as BisonContext.cs, which is refactored from DbFacade.cs.
After refactor, I used Claude AI to learn how Program.cs would need to be modified to support BisonContext.cs instead of the former DbFacade.cs

09-10-2026 Simon Skouboe:
Claude was used to guide assignment 1.a for Week 7. It explained how to specify and verify the Dafny FilterBy function with {:extern} Taxon and Observation classes, wrap it in a second module and generate C# code that can be called from Bison.Razor, and it reviewed our unit test for the filter.

09-10-2026 Hannibal Marcellus Munk (Claude Code):
- Purpose: Debugged a "cannot convert IEnumerable<ObservationDTO> to ObservationDTO" compile error in PostRepository.GetObservation.
- Reason: To understand why the method returned a sequence instead of a single DTO and how to fix it, and to choose how to handle a not-found observation (null vs. exception).

21-10-2026 Hannibal Marcellus Munk (Claude Code):
- Purpose: Reviewed the DTO/PostRepository refactor across the repo (build errors, pages, DbInitializer, tests) and listed what was still missing; advised on showing author names in Public.cshtml and diagnosed post-merge build errors caused by renamed model properties and explained the remaining compiler warnings.
- Reason: To catch leftover references to the old data model before merging and to choose how to load authors for a list of observations.

30-10-2026 Daniel Kyhl:
Claude was used to diagnose the build errors after starting ASP.NET Core Identity on the feat-identity branch. It helped us see that BisonDBContext was missing the Identity using directive, that ApplicationUser and AppDbContext didn't exist, and that the Identity package versions didn't match .NET 8.

11-11-2026 Hannibal Marcellus Munk:
Claude was used to assess whether the project follows the onion architecture after the Week 11 refactor, and to teach us what the onion architecture is. It helped us see which dependencies already point the right way and where the interfaces, services and tests still deviate from the pattern.

13-11-2026 Hannibal Marcellus Munk:
Claude was used to explain how to fix the CS8602 warning in _LoginPartial.cshtml, and how to run and log in to the app locally with GitHub OAuth.

13-11-2026 Simon Skouboe:
Claude was used to diagnose a "SQLite Error 19: FOREIGN KEY constraint failed" when posting a new observation. It helped us see that the local bison.db was created by EnsureCreated with the old schema (Posts.AuthorId as an integer referencing the Authors table), which no longer matches the Identity-based Author model.

20-11-2026 Daniel Kyhl:
Claude was used to guide the implementation of the Pictures, Licenses and "about me" (GDPR) features: uploading pictures and storing them in their own Image table, choosing and showing a Creative Commons license for each picture, and an About me page that lists a user's account data and all their observations, comments and proposals. It also helped us fix build and merge errors after the onion refactor and work through the review feedback on the Pictures PR.
20-11-2026 Simon Skouboe:
Claude was used to diagnose a "SQLite Error 1: no such column: i.License" when opening the public timeline. It helped us see that the local bison.db had been created by EnsureCreated before the AddImageLicense migration, so its Images table had no License column, and that removing the old database lets the app recreate it with the current schema.

20-11-2026 Hannibal Marcellus Munk:
Claude was used to research bird sound sources (Xeno-canto, Macaulay Library, GBIF) for a "hear the taxon" feature and to check how well they would cover our Pelecaniformes taxa. It then set the scientific names for the 22 species and subspecies in DbInitializer.cs.

20-11-2026 Hannibal Marcellus Munk:
Claude was used to diagnose why GitHub Desktop could not fetch the Bison repo ("mmap failed: Operation canceled"). It helped us identify the likely causes: the repo lives in an iCloud-synced Desktop folder, the disk is nearly full, and there are leftover tmp_pack files in .git.

25-11-2026 Hannibal:
Copilot was used to diagnose why the Xeno-canto API returned an HTML "Something went wrong!" page instead of JSON. It identified the response as an Anubis anti-bot proof-of-work challenge served by the reverse proxy in front of xeno-canto.org, which .NET's HttpClient cannot solve, and recommended contacting Xeno-canto or using an approved API access method.
20-11-2026 Simon Skouboe:
Claude was used to explain how to design the "Forget me" feature and whether its logic belongs in PostService or PostRepository. It helped us understand the split: the service decides what forgetting means, the repository changes the data (soft delete and detaching observations), and the page model signs the user out.

27-11-2026 Filip Jacobsen:
Claude was used to review the repository changes since the Dafny taxon filter (assignment 1.a/1.b) was first written and to guide us step by step through implementing the filter feature. It helped us see that the verified filter and generated C# already existed, and helped us add the filter service, the taxon selector on the public timeline and Dafny verification and compilation in the GitHub workflow.

27-11-2026 Filip Jacobsen:
Claude was used to diagnose a "cannot lock ref ORIG_HEAD ... Operation timed out" error when running git pull. It helped us see that the file was an iCloud placeholder (dataless) because the repo lives in the iCloud-synced Desktop folder, and that removing it lets git recreate it.

04-12-2026 Hannibal:
Claude was used to find which element in Ob.cshtml displays the proposal form validation error. It helped us understand that the asp-validation-for tag helper renders messages added to ModelState in the page model, to compare simpler ways of writing it, and to find why the message disappeared when the element was changed from span to p, and why a changed CSS rule did not seem to take effect. It also explained how a floated input affected the error message layout and how to use hot reload with dotnet watch, traced a duplicated proposals list to a merge, taught how to test the proposal form with Playwright, and suggested which E2E tests are missing.
  
27-11-2026 Filip Jacobsen:
Claude was used to check the merged pagination against the taxon filter. It helped us see that the Previous/Next links dropped the chosen taxon, and helped us fix them to keep the filter.
  
07-12-2026 Simon Skouboe:
Claude was used to find out why the .NET Build and Test workflow failed. It helped us see that DeletedObservationDisappears registered the Playwright dialog handler after clicking Delete, so the confirm() popup was auto-dismissed and the observation was never deleted.

15-12-2026 Hannibal:
Claude was used to diagnose why the VS Code C# Doctor asked for .NET SDK 10.0.400 after a git pull on test-ui. It helped us see that the repo still targets net8.0 and the pull only changed the CI workflow, and that the requirement comes from a newly updated C# Dev Kit extension plus the PATH order of two installed SDKs. Since the project must stay on .NET 8, it also helped us find the Dev Kit setting that selects the SDK for VS Code only, so the terminal can stay on SDK 8, and to understand the follow-up C# Doctor error about the .NET 8 runtime missing from the SDK 10 install. It also explained the warnings in the dotnet build output that followed.

15-12-2026 Hannibal:
Claude was used to plan how to test image upload with Playwright. It helped us see how to send a test image with SetInputFilesAsync with a real image file copied to the test output folder through the csproj. It also helped us write the tests for posting an image without a license.
  
16-12-2026 Hannibal:
Claude was used to explain what a repository integration test is and how to write and debug one with the project's PostRepository and TestDatabase. Claude identified a bug in PostRepository.GetObservation() which didn't load the image on an observation and caused the License to be null. Claude also identified a possibility for a false positive in RepositoryIntegrationTest.GetObservationsWithTaxa_IncludesTaxonParent().

16-12-2026 Filip Jacobsen:
Copilot was used to pin the requested NuGet package versions in the affected project files and validate the solution with restore and build. It also checked the resulting package graph and identified that System.Text.Json 8.0.4 is still reported as vulnerable by the current NuGet audit source.

17-12-2026 Hannibal:
Claude was used to review the Razor pages, layout, CSS, tests and the service and repository code on the html-cleanup branch after main was merged in, and to run the test suites and the app against a scratch database to confirm suspected bugs. It helped us see, for example, that three RepositoryIntegrationTest tests fail on main because CreateObservation now takes an author id, that the merge left the observation box headings unstyled, and that "forget me" leaves the text in the database. It also helped write and sharpen the follow-up GitHub issues for labels, test reliability and code cleanup.

17-12-2026 Hannibal:
Claude was used to compare alternatives to Visual Paradigm for drawing the UML and architecture diagrams in the project report. It helped us weigh draw.io, PlantUML, Mermaid, Lucidchart and StarUML, and understand which suit hand-placed diagrams and which suit diagrams kept as text in the repository.

18-12-2026 Hannibal:
Claude was used to assess whether the tests in BisonUnitTest.cs are unit tests or integration tests. It helped us see that tests running a real SQLite database are integration tests, what unit tests for the Razor page models would look like, and the what the best practices would be for organizing test files in our project.

18-12-2026 Hannibal:
Claude was used to find out why the test-descriptions branch failed in CI after its changes were combined with a newer main. It showed that a renamed test file had been brought back, so two test classes shared one database, and that two expected proposal texts had been updated without updating the test seed data.

21-12-2026 Hannibal:
Claude was used to compare the markdown with the PDF exported from Overleaf and restore what the export had lost (bullet point headers, the list of our three workflows and the Figure 10 reference). It was also used to fix the asset renderings in the markdown for pandoc (rewriting the HTML figures as Markdown images) and to create docs/build-report.sh, which builds the hand-in PDF with the flowchart as its last page.
