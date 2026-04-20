# Portfolio ChatBot

> A conversational Windows Forms chatbot that answers questions about me — built with C#, .NET 8, and clean architecture.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-9B4F96?style=flat-square&logo=csharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D7?style=flat-square)
![License](https://img.shields.io/badge/license-MIT-blue?style=flat-square)
![Build](https://github.com/UsmarTayler/PortfolioChatBot/actions/workflows/build.yml/badge.svg)

---

## Overview

**Portfolio ChatBot** is a desktop chatbot that lets recruiters, classmates, or anyone curious have a natural conversation about my background, skills, and projects — instead of scrolling a static CV.

The bot classifies the user's input into one of ten intents (About, Skills, Projects, Contact, Hiring, Help, etc.) and responds with rich, structured answers pulled from a single JSON data file. Everything about "me" lives in `Data/portfolio.json` — so the bot can be repurposed for another developer by editing one file.

## Features

- **Intent-based conversation** — keyword-scored classifier routes input to the correct response handler rather than echoing keywords.
- **JSON-configured content** — edit `Data/portfolio.json` to update bio, skills, projects, and contact info without touching the code.
- **Portfolio-themed UI** — dark navy palette, accent gradients, and quick-action sidebar matching my web portfolio.
- **Quick actions** — one-click buttons for About, Skills, Projects, Contact, Copy Email, Open GitHub, Open LinkedIn.
- **Activity log** — every user input, intent classification, and system event is logged for transparency.
- **Clean architecture** — Models / Services / Forms split with DI-friendly interfaces.
- **XML documentation** — every public API is documented, producing an XML doc file on build.

## Screenshots

**Launch screen** — header identity card, greeting from the bot, and the sidebar of quick actions.

![Greeting screen](docs/screenshots/01-greeting.png)

**Mid-conversation** — the bot answering "show me your projects" and "tell me about yourself" with structured, formatted responses pulled from `portfolio.json`.

![Chat in progress](docs/screenshots/02-conversation.png)

**Live demo** — quick-actions sidebar in motion: one-click buttons for About, Skills, Projects, Contact, plus Copy Email, Open GitHub, and Open LinkedIn.

![Live demo](docs/screenshots/03-demo.gif)

## Tech Stack

| Layer         | Technology                                |
| ------------- | ----------------------------------------- |
| Language      | C# 12                                     |
| Runtime       | .NET 8 (`net8.0-windows`)                 |
| UI            | Windows Forms                             |
| Serialisation | `System.Text.Json`                        |
| Architecture  | Interface-driven services, manual DI      |

## Architecture

```
PortfolioChatBot/
├── Program.cs            ← composition root (manual DI)
├── PortfolioChatBot.csproj
├── Data/
│   └── portfolio.json    ← all content lives here
├── Models/
│   ├── PortfolioData.cs  ← root aggregate
│   ├── PersonalInfo.cs
│   ├── Skill.cs
│   ├── Project.cs
│   ├── ContactInfo.cs
│   └── ChatMessage.cs
├── Services/
│   ├── IPortfolioService.cs / PortfolioService.cs
│   ├── IIntentRecognizer.cs / IntentRecognizer.cs
│   ├── IChatService.cs      / ChatService.cs
│   ├── IActivityLogger.cs   / ActivityLogger.cs
│   └── Intent.cs
├── Forms/
│   ├── MainForm.cs
│   ├── MainForm.Designer.cs
│   └── MainForm.resx
└── PortfolioChatBot.Tests/
    ├── IntentRecognizerTests.cs
    ├── ChatServiceTests.cs
    ├── PortfolioServiceTests.cs
    └── Fakes.cs
```

**Flow of a single chat turn:**

1. `MainForm` reads the user's input.
2. `ChatService.Respond()` passes it to `IntentRecognizer`.
3. The recogniser scores every intent by keyword matches and returns the top scorer.
4. `ChatService` builds the reply from `PortfolioService.GetPortfolio()`.
5. `MainForm` renders the reply with sender, timestamp, and colour coding.

## Getting Started

### Prerequisites

- Windows 10 / 11
- .NET 8 SDK — <https://dotnet.microsoft.com/download>

### Run from Visual Studio

1. Open `PortfolioChatBot.sln`.
2. Set `PortfolioChatBot` as the startup project (it already is).
3. Press `F5`.

### Run from the command line

```bash
dotnet restore
dotnet build -c Release
dotnet run --project PortfolioChatBot.csproj
```

## Customising the content

Open `Data/portfolio.json` and edit:

- `personal` — your name, headline, bio, career goal, tagline
- `skills` — array of `{ name, category, proficiencyLevel, inProgress }`
- `projects` — array of projects with tech stack, highlights, and links
- `contact` — email, LinkedIn, GitHub, optional website
- `funFacts` — short strings the bot can volunteer on demand

No recompile required — `portfolio.json` is copied to the output directory on every build and loaded at runtime.

## Testing

The solution ships with an xUnit test project (`PortfolioChatBot.Tests`) covering the three core services:

- `IntentRecognizerTests` — asserts every intent category classifies its representative phrases, and that null / empty / gibberish input falls back to `Intent.Unknown`.
- `ChatServiceTests` — uses hand-rolled fakes (no mocking library) to verify constructor guards, per-intent response content, and recogniser / logger integration.
- `PortfolioServiceTests` — covers missing files, corrupt JSON, case-insensitive deserialisation, and the in-memory cache.

Run the full suite from the repo root:

```bash
dotnet test PortfolioChatBot.sln -c Release
```

Every push and pull request to `main` runs the same command on GitHub Actions (`.github/workflows/build.yml`).

## Extending the bot

Adding a new intent takes three steps:

1. Add a new value to `Services/Intent.cs`.
2. Add trigger phrases to the `Triggers` dictionary in `IntentRecognizer.cs`.
3. Handle it in the `switch` inside `ChatService.GetResponseFor()`.

## Author

**Tayler Usmar** — 3rd-Year BCAD Student, Johannesburg, South Africa.

- Email: <taylerusmar@gmail.com>
- LinkedIn: <https://www.linkedin.com/in/tayler-usmar-b94a433b1/>
- GitHub: <https://github.com/UsmarTayler>

## License

MIT — feel free to fork this and point it at your own `portfolio.json`.
