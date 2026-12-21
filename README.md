# Bison

Bison is a web app where people share and discuss wildlife observations. You post what you saw, with a photo, where and when, and others can comment and suggest which species it is. If the species has a recording on [Xeno-canto] (https://xeno-canto.org), you can play its sound right next to observation.

Built by Group 14 for the course *Analysis, Design and Software Architecture (BDSA)* at the IT University of Copenhagen, autumn 2026.

**Live app:** bdsagroup14bison-ghc2fbajd4gwd4dx.germanywestcentral-01.azurewebsites.net

## Report
The report can be found here: docs/2026_itubdsa_group_14_report.pdf
Report was written in Overleaf and exported as markdown. Claude was used to fix rendering of graphic elements and build an export script for pandoc.

## Features

- Browse all public observations, with pagination
- Filter observations by species (the filter is formally verified with Dafny)
- Sign up with email, or log in with GitHub
- Post observations with photos, location and licence
- Comment on observations and suggest which species they show
- Play bird sounds from Xeno-canto
- "About me" page with your data, and a "Forget me" button that deletes it

## Tech stack
| Area | Tools |
|---|---|
| App | ASP.NET Core Razor Pages, .NET 8 |
| Data | Entity Framework Core, SQLite |
| Login | ASP.NET Core Identity, GitHub OAuth |
| Verification | Dafny |
| Tests | xUnit, Playwright |
| CI/CD | GitHub Actions, Azure App Service |

## Project structure

Bison follows an onion architecture, so dependencies always point inward:

```
src/
├── Bison.Core/            # Domain core: models, DTOs, interfaces, Dafny filter
├── Bison.Infrastructure/  # Repositories, services, EF Core database context
└── Bison.Razor/           # Razor Pages UI and startup
test/
├── Bison.Infrastructure.Tests/  # Unit and integration tests
└── Bison.Razor.Tests/           # Integration and end-to-end (Playwright) tests
docs/                      # Project report, with images/ and diagrams/
documents/                 # Group diary and LLM usage log
```

The project report is in `docs/`, together with its images and diagrams. The `documents/` folder holds our group diary (`diary.md`) and our log of how we used LLMs (`llm-usage-log.md`).

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A [GitHub OAuth app](https://github.com/settings/developers) with the callback URL `https://localhost:7102/signin-github`
- A [Xeno-canto API key](https://xeno-canto.org/explore/api) (optional, only needed for sounds)

### 1. Clone the repository

```bash
git clone https://github.com/ITU-BDSA2026-GROUP14/Bison.git
cd Bison
```

### 2. Add your secrets

The secrets are kept out of Git with .NET user secrets:

```bash
cd src/Bison.Razor
dotnet user-secrets set "Authentication:GitHub:ClientId" "<your-client-id>"
dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<your-client-secret>"
dotnet user-secrets set "XenoCanto:ApiKey" "<your-api-key>"
```

### 3. Run the app

```bash
dotnet run --launch-profile https
```

Open <https://localhost:7102>. The SQLite database is created and filled with sample data in the first time your run the app. By default it is stored as `bison.db` in your temp folder. To store it somewhere else, set the `BISONDBPATH` enviroment variable.

## Running the tests

The end-to-end tests need the Playwright browsers, which you install once after building:

```bash
dotnet build
pwsh test/Bison.Razor.Tests/bin/Debug/net8.0/playwright.ps1 install
dotnet test
```

## Continuous integration and deployment

| Workflow | Runs when | What it does |
|---|---|---|
| `dotnet-build-and-test.yaml` | Push or pull request to `main` | Verifies the Dafny code, builds and runs all tests |
| `main_bdsagroup14bison.yml` | Push to `main` | Builds and deploys the app to Azure |
| `release.yaml` | A tag like `v1.0.0` is pushed | Tests, then publishes Windows, macOS and Linux builds as a GitHub release |

## Contributing

We use trunk-based development. Make a short-lived branch from `main`, open a pull request, and merge it once the checks pass and a teammate has approved it. Use the issue template in `.github/ISSUE_TEMPLATE` for new user stories.

## Team

| Name | GitHub |
|---|---|
| Filip Sejer Jacobsen | [@filipsejer](https://github.com/filipsejer) |
| Mikkel Vincent Hedegaard | [@IntVincent0](https://github.com/IntVincent0) |
| Hannibal Marcellus Munk | [@Honningbolden](https://github.com/Honningbolden) |
| Simon Grynnerup Skouboe | [@SimonGSK](https://github.com/SimonGSK) |
| Daniel Mortensen Kyhl | [@DanielKyhl](https://github.com/DanielKyhl) |

## License 

This project is licensed under the MIT License. See [LICENSE](LICENSE).


