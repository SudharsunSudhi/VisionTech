using VisonTechs.Web.Components;
using VisonTechs.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App with interactive server rendering
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// App services
builder.Services.AddSingleton<IContactService, ContactService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
