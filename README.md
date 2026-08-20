# EventEase

Blazor WebAssembly event management app built with **Microsoft Copilot** — Event Card with two-way binding, routing, validated registration, session state, and an attendance tracker.

## Rubric coverage

| Points | Requirement | Evidence |
|--------|-------------|----------|
| 5 | Public GitHub repository | This repo |
| 5 | Event Card + two-way data binding | `Components/EventCard.razor` |
| 5 | Routing implemented & debugged | `App.razor`, `Pages/*`, `@page` routes |
| 5 | Performance / validation / routing fixes | Form validation, capacity checks, `NotFound`, invalid event ids |
| 5 | Registration + session + attendance | `Pages/Register.razor`, `Services/SessionState.cs`, `Components/AttendanceTracker.razor` |
| 5 | Copilot development summary | [COPILOT_SUMMARY.md](./COPILOT_SUMMARY.md) |

## Run locally

Requires [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet run
```

Open the URL shown in the terminal (default http://localhost:5123).

```bash
dotnet build
```

## Features

- **Event Card** — title, description, date, location, capacity; optional edit mode with `@bind` two-way binding and live preview
- **Routes** — `/`, `/events/{id}`, `/register`, `/register/{id}`, `/attendance`, `/session`, plus friendly 404
- **Registration form** — `EditForm` + DataAnnotations validation
- **Session state** — `SessionState` service shared across layout and pages
- **Attendance Tracker** — mark attendees present; pre-fills email from session

## Project structure

```
Components/EventCard.razor
Components/AttendanceTracker.razor
Pages/Home.razor
Pages/EventDetails.razor
Pages/Register.razor
Pages/Attendance.razor
Pages/Session.razor
Services/EventService.cs
Services/SessionState.cs
Models/
Layout/MainLayout.razor
COPILOT_SUMMARY.md
```

## License

MIT
