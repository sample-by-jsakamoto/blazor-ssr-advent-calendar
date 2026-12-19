using System.Security.Claims;
using AspNet.Security.OAuth.GitHub;
using BlazorAdventCalendar.Components;
using BlazorAdventCalendar.Components.Layout;
using BlazorAdventCalendar.Data;
using BlazorAdventCalendar.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents();

builder.Services.AddDbContextFactory<CalendarDbContext>(options =>
    options.UseAzureSql(builder.Configuration.GetConnectionString("Calendar")));
builder.Services.AddSingleton<CalendarStore>();
// Scoped, so that each request has its own state.
builder.Services.AddScoped<DialogState>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = GitHubAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddGitHub(options => builder.Configuration.Bind("GitHub", options));
builder.Services.AddAuthorizationBuilder()
    // The numeric GitHub user ID of the administrator. Nobody is the administrator when it is not set.
    .AddPolicy(Policies.Admin, policy => policy.RequireClaim(ClaimTypes.NameIdentifier, builder.Configuration["AdminUserId"] ?? ""));
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Create the database, or update it to the latest schema.
await using (var db = await app.Services.GetRequiredService<IDbContextFactory<CalendarDbContext>>().CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

app.UseContentSecurityPolicy();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>();
app.MapGet("/signin", () => Results.Challenge(new AuthenticationProperties { RedirectUri = "/" }));

app.Run();
