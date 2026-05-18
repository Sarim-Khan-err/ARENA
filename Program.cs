using Arena.Components;
using Arena.Data;
using Arena.Services;
using Arena.RealTime;
using Arena.Hubs;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Custom services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpClient<IGeminiService, GeminiService>();
builder.Services.AddSingleton<RoomManager>();

// Auth — pure Blazor custom auth, no HTTP auth scheme needed.
// AddAuthorization registers the policy engine; AddCascadingAuthenticationState
// makes the auth state flow down the Blazor component tree.
// We do NOT call AddAuthentication() because that requires a DefaultChallengeScheme
// which would fail when AuthorizeRouteView tries to challenge unauthenticated users.
// Instead, our RedirectToLogin component handles the redirect in Blazor space.
builder.Services.AddAuthorization();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddCascadingAuthenticationState();

// SignalR
builder.Services.AddSignalR();

// Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

// DO NOT call app.UseAuthentication() or app.UseAuthorization() here.
// These middleware intercept requests and call ChallengeAsync which needs
// a DefaultChallengeScheme. Blazor handles authorization in-component via
// AuthorizeRouteView + our RedirectToLogin component.

app.UseAntiforgery();
app.MapStaticAssets();
app.MapHub<PressureHub>("/pressureHub");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
