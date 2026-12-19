using BlazorAdventCalendar.Data;
using BlazorAdventCalendar.Security;
using BlazorAdventCalendar.Stories;
using BlazorAdventCalendar.Stories.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.EntityFrameworkCore;
using Toolbelt.Blazor.Extensions.DependencyInjection;
using Toolbelt.Blazor.Prismizor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddPrismizorLanguageRegistry(registry =>
{
    // Blazing Story highlights HTML, CSS, JavaScript, Razor, and C# in the code blocks of Markdown pages by itself.
    // To highlight more languages, register them here. For example, registry.Register(PrismizorLanguages.Yaml, "yml");
});

// The same data access service as the app, but on an in-memory database with sample data.
builder.Services.AddDbContextFactory<CalendarDbContext>(options => options.UseInMemoryDatabase("Stories"));
builder.Services.AddSingleton<CalendarStore>();

// The calendar components read the sign-in state, so provide a user who is not signed in.
builder.Services.AddAuthorizationCore(options => options.AddPolicy(Policies.Admin, policy => policy.RequireAssertion(_ => false)));
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddSingleton<AuthenticationStateProvider, AnonymousAuthenticationStateProvider>();

var host = builder.Build();

await using (var db = await host.Services.GetRequiredService<IDbContextFactory<CalendarDbContext>>().CreateDbContextAsync())
{
    db.Entries.AddRange(SampleEntries.Create());
    await db.SaveChangesAsync();
}

await host.RunAsync();
