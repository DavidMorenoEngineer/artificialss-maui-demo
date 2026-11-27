# Artificialss — .NET MAUI Demo

[![CI](https://github.com/DavidMorenoEngineer/artificialss-maui-demo/actions/workflows/ci.yml/badge.svg)](https://github.com/DavidMorenoEngineer/artificialss-maui-demo/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/apps/maui)
[![Platform: Android](https://img.shields.io/badge/Android-3DDC84?logo=android&logoColor=white)](#run-it-locally)

A small UI-only .NET MAUI app for **[Artificialss](https://artificialss.ai)** — *Software & AI Ethical Labs* — built
with **.NET MAUI 10**, **MVVM with CommunityToolkit.Mvvm**, **Shell navigation behind a navigation service**, and
**Microsoft.Extensions dependency injection**. It targets Android for this demo.

The app mirrors the navigation of [artificialss.ai](https://artificialss.ai): Portfolio, Software Solutions,
Legal Advisory and Academy become a mobile bottom tab bar. All copy, tags and statuses come from the public site;
prices appear only where the site publishes them. There is no backend and no credentials — the "Request a quote" form is
validated and submitted to a mock.

Built by [David Moreno](https://github.com/DavidMorenoEngineer).

## Sibling demos

The same app, built natively for each platform:

- **.NET MAUI** — this repo: <https://github.com/DavidMorenoEngineer/artificialss-maui-demo>
- **Flutter** — <https://github.com/DavidMorenoEngineer/artificialss-flutter-demo>
- **iOS (SwiftUI)** — <https://github.com/DavidMorenoEngineer/artificialss-ios-demo>

## What's in here

Five tabs, each matching an entry in the site's main navigation, plus the pages they push:

| Site | App | What it shows |
|------|-----|---------------|
| Home | **Home** tab | Hero *Software & AI Ethical Labs*, the four **Ethical AI Labs** commitments, a featured **Portfolio** carousel, *What we do* tiles, **Who We Are** (headquartered in Turrialba, Costa Rica) and a *Ready to Build?* footer. |
| Portfolio | **Portfolio** tab | Papasar.cr, the LeyReal system, the Lettras system, the CryptoAlly system, the Conservation Platform (Antiquantum.eco, Marca.eco), Linguistic Audit and Data Engineering. |
| Software Solutions | **Software** tab | Powered by AI services, Agentic AI Quick Sessions, the Open-Source Showcase, Engagement Models and On-Course Investigations (R&D). |
| Legal Advisory | **Legal** tab | Advisory calls ($20 / 30 min, $40 / 1 h, free info request), Leyreal.com features, *How We Can Help* practice areas, the six Residency Pathways and the residency guide essentials (requirements, fees, CCSS, deposit, processing times, permanent residency, naturalization). |
| Academy | **Academy** tab | Educators & Students workshops, Context / Coding / Workflow courses, the Inclusive Language workshop (UCR · CIEM 2025) and free resources. |

Pushed pages:

- **Category** — the offerings of one sub-section, with kind, status, tags and (where published) price.
- **Offering detail** — real copy, highlights, tag chips, status badge, a link to the live website or repo, and a
  sticky **Add to project brief** bar.
- **Search** — debounced live search across every product, service, guide and course (name, kind, status, tags,
  copy), with suggestion chips.
- **Request a quote** — the site's *Request a Proposal* form: the **project brief** (items you added from detail
  pages, removable), company and contact fields, project description, *Services Requested* checkboxes, the site's
  budget ranges and timeline. Validation runs on submit; the submit is a mock with the site's confirmation message.
- **Contact** — info@artificialss.ai, headquarters, languages, links to the website, LinkedIn, X and GitHub, shortcuts to
  the quote form and advisory calls, and a small in-memory profile.

### How it maps to a classic store template

| Store concept | Here |
|---------------|------|
| Mega-menu section | Area tab (`SectionPage` + `SectionViewModel`) |
| Product category | Sub-section of an area (`Category`) |
| Product | `Offering` — product, service, guide or course |
| Cart | Project brief (`IProjectBriefService`) |
| Quick order / checkout | Request a quote (`QuoteRequestPage`) |
| Account | Contact & profile (`ContactPage`) |

## Architecture

MVVM, following Microsoft's *Enterprise Application Patterns Using .NET MAUI*:

```
src/ArtificialssDemo/
├── Models/          # Records: MenuSection, Category, Offering, PromoTile, Pillar; SelectableService (observable)
├── Services/        # Interfaces + implementations
│   ├── ICatalogService / MockCatalogService            # site content mirroring the artificialss.ai navigation
│   ├── IProjectBriefService / InMemoryProjectBriefService
│   ├── INavigationService / ShellNavigationService     # keeps Shell and Launcher out of view models
│   └── Routes                                           # route constants
├── ViewModels/      # CommunityToolkit.Mvvm: [ObservableProperty], [RelayCommand]; no UI types
├── Views/           # XAML pages with compiled bindings (x:DataType)
├── Resources/Styles # Brand color tokens (light + dark) and implicit/keyed styles
├── AppShell.xaml    # TabBar = site navigation; pushed routes registered in code-behind
└── MauiProgram.cs   # One place for DI wiring: services → view models → pages
```

- **View models have no MAUI view imports.** Navigation, alerts and opening links go through `INavigationService`,
  so the view models can be unit-tested. Form validation lives in `QuoteRequestViewModel.Validate()`.
- **Navigation** uses Shell. The tabs are `ShellContent` in a `TabBar`. Detail pages are registered routes, resolved
  through DI, and receive parameters via `IQueryAttributable`.
- **DI lifetimes:** tab pages and view models are singletons, so they keep their state between tab switches. Pushed
  pages are transient, so each navigation gets a fresh instance. The project brief is a singleton service.
- **One section page, four tabs.** `PortfolioPage`, `SoftwarePage`, `LegalPage` and `AcademyPage` are one-line
  subclasses of `SectionPage`, each giving its own section key.
- **Compiled bindings** everywhere (`x:DataType`, including on `RelativeSource` bindings) for performance and
  build-time checking.
- **Light and dark themes.** The colors come from the artificialss.ai design system (warm cream background, logo
  brown text, green primary, plum secondary, orange accent, and their dark-mode counterparts). Every style uses
  `AppThemeBinding`, and the app follows the system theme.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Language | C# 14 |
| UI | .NET MAUI 10 (XAML, Shell) |
| MVVM | CommunityToolkit.Mvvm 8.4 (source generators) |
| DI | Microsoft.Extensions.DependencyInjection (built-in) |
| Target | Android 24+ (MAUI is cross-platform; iOS/macOS heads can be added back) |
| CI | GitHub Actions: .NET 10 SDK + `maui-android` workload, `dotnet build -f net10.0-android` |

## What's deliberately left out

There are no environment variables, API keys, analytics, or backend. Content is an in-memory catalog, and the project
brief lives in memory. Replacing `MockCatalogService` with an HTTP client is a one-line change in `MauiProgram.cs`.
The site's Inter / Space Grotesk fonts are not bundled; the app uses the platform font.

## Run it locally

Requires the .NET 10 SDK, the MAUI Android workload and the Android SDK (Android Studio):

```shell
dotnet workload install maui-android

# build
dotnet build src/ArtificialssDemo -f net10.0-android

# start an emulator first, then:
dotnet build src/ArtificialssDemo -t:Run -f net10.0-android -p:EmbedAssembliesIntoApk=true
```

## License

MIT. See [LICENSE](LICENSE).

---

Built with .NET MAUI by **[David Moreno](https://github.com/DavidMorenoEngineer)** for Artificialss.
