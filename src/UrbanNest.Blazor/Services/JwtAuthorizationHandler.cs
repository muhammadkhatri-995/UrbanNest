using System.Net.Http.Headers;

namespace UrbanNest.Blazor.Services;

// Har outgoing API request mein active JWT Bearer token attach karta hai
public class JwtAuthorizationHandler : DelegatingHandler
{
    private readonly AuthSessionStore _sessionStore;

    public JwtAuthorizationHandler(AuthSessionStore sessionStore)
    {
        _sessionStore = sessionStore;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (_sessionStore.IsAuthenticated && !string.IsNullOrWhiteSpace(_sessionStore.Token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sessionStore.Token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
