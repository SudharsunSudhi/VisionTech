# VisonTechs.Web

Company website for VisonTechs built with **ASP.NET Core 10** and **Blazor** (Blazor Web App, interactive server rendering).

## Requirements
- .NET 10 SDK (https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022 (17.8+) or VS Code with the C# Dev Kit

## Run
```bash
cd VisonTechs.Web
dotnet run --launch-profile https
```
Open https://localhost:7080 (or http://localhost:5080 with the `http` profile).

## Deploy to Render
1. Push this repository to GitHub.
2. In Render, create a **New Web Service** and connect the repository.
3. Choose **Docker** as the runtime. Leave the Dockerfile path and Docker build context at their defaults (the repository root); no separate build or start command is needed.
4. Create the service. The Docker image binds the app to Render's `PORT` environment variable (defaulting to `10000`).

The contact form currently saves enquiries to `App_Data/messages.jsonl`. Render's container filesystem is ephemeral, so submissions may not survive a redeploy or instance replacement. Use an email service or database, or configure persistent storage mounted at `/app/App_Data` before relying on this for production enquiries.

## Structure
| Path | Purpose |
|---|---|
| `Program.cs` | App startup and service registration |
| `Components/App.razor`, `Routes.razor` | Root HTML shell and router |
| `Components/Layout/` | Main layout, navigation, footer |
| `Components/Pages/` | Home, Services, Technologies, About, Contact |
| `Models/ContactMessage.cs` | Contact form model with validation |
| `Services/ContactService.cs` | Saves enquiries to `App_Data/messages.jsonl` |
| `wwwroot/css/site.css` | Site styling |

## Next steps
- Swap `ContactService` for an EF Core + SQL Server implementation (`dotnet add package Microsoft.EntityFrameworkCore.SqlServer`) or an SMTP email sender.
- Replace the placeholder email `hello@visontechs.com` in `MainLayout.razor`.
- Add your logo and favicon to `wwwroot/`.
- Add pages by creating a `.razor` file in `Components/Pages` with an `@page "/route"` directive.
