using UrbanNest.Blazor.Components;
using UrbanNest.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor components aur Interactive Server mode
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// API ka address appsettings.json se parho
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new InvalidOperationException(
        "ApiSettings:BaseUrl is missing in appsettings.json.");

// Typed HttpClient: ListingApiClient aur EnquiryApiClient ko tayyar HttpClient milega
builder.Services.AddHttpClient<ListingApiClient>(client =>
{
    // Aakhir mein '/' lagana zaroori hai, taake "api/listings" sahi jur sake
    client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient<EnquiryApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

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