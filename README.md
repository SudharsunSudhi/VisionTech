# VisonTechs.Web

Company website for VisonTechs built with **ASP.NET Core 8** and **Blazor** (Blazor Web App, interactive server rendering).

## Requirements
- .NET 8 SDK (https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (17.8+) or VS Code with the C# Dev Kit

## Run
```bash
cd VisonTechs.Web
dotnet run --launch-profile https
```
Open https://localhost:7080 (or http://localhost:5080 with the `http` profile).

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
