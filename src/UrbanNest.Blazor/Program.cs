using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Components.Authorization;
using UrbanNest.Blazor.Components;
using UrbanNest.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor components aur Interactive Server mode
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Authentication & Authorization state management
builder.Services.AddAuthentication();
builder.Services.AddAuthorizationCore();
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, BlazorAuthorizationMiddlewareResultHandler>();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthSessionStore>();
builder.Services.AddScoped<PortalAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<PortalAuthStateProvider>());
builder.Services.AddTransient<JwtAuthorizationHandler>();

// API ka address appsettings.json / environment variable se parho
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new InvalidOperationException(
        "ApiSettings:BaseUrl is missing in appsettings.json.");

void ConfigureApiClient(HttpClient client)
{
    client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(30);
}

// Named HttpClient + Scoped API clients (har Blazor circuit ke apne AuthSessionStore ke saath)
builder.Services.AddHttpClient("UrbanNestApi", ConfigureApiClient);
builder.Services.AddScoped<AuthApiClient>();
builder.Services.AddScoped<DashboardApiClient>();
builder.Services.AddScoped<ListingApiClient>();
builder.Services.AddScoped<EnquiryApiClient>();
builder.Services.AddScoped<UsersApiClient>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

if (!app.Configuration.GetValue<bool>("DisableHttpsRedirection"))
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// Blazor Interactive Server mein auth ProtectedSessionStorage se AuthorizeRouteView handle karta hai,
// is liye HTTP pipeline ko App.razor shell render karne dena zaroori hai.
file sealed class BlazorAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    public Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult) => next(context);
}
