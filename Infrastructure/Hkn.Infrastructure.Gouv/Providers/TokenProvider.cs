using Ardalis.GuardClauses;
using Hkn.Infrastructure.Gouv.OAuth2.Models;
using IdentityModel.Client;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;

namespace Hkn.Infrastructure.Gouv.Providers
{
    internal class TokenProvider : ITokenProvider
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _memoryCache;

        internal TokenProvider(
            IHttpClientFactory httpClientFactory,
            IMemoryCache memoryCache
            )
        {
            _httpClientFactory = httpClientFactory;
            _memoryCache = memoryCache;
        }

        public async Task<string> GetAccessTokenAsync(string username, string secret, CancellationToken cancellationToken = default)
        {
            Guard.Against.NullOrWhiteSpace(username);
            Guard.Against.NullOrWhiteSpace(secret);

            if (TryGetAuthenticationFromCacheAsync(out AuthenticationResponse? authenticationResponse))
            {
                return authenticationResponse!.AccessToken;
            }

            var authentication = await GetAuthenticationFromEndpointAsync(username, secret, cancellationToken);
            SetAccessTokenInCacheAsync(authentication);
            return authentication.AccessToken;
        }

        private async Task<AuthenticationResponse> GetAuthenticationFromEndpointAsync(string username, string secret, CancellationToken cancellationToken = default)
        {
            var client = _httpClientFactory.CreateClient(IServiceCollectionExtensions.InseeClientName);
            client.SetBasicAuthentication(username, secret);

            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" }
            });

            var response = await client.PostAsync("/token", content, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var authenticationResponse = await response.Content
                    .ReadFromJsonAsync<AuthenticationResponse>(cancellationToken: cancellationToken);

                if (authenticationResponse is null)
                {
                    throw new InvalidDataException("Authentication response should be correctly parsed after HTTP success");
                }

                return authenticationResponse;
            }

            throw new HttpRequestException(await response.Content.ReadAsStringAsync(cancellationToken));
        }

        private bool TryGetAuthenticationFromCacheAsync(
            out AuthenticationResponse? response)
        {
            if (_memoryCache.TryGetValue(
                $"{IServiceCollectionExtensions.InseeClientName}_token",
                out AuthenticationResponse? authenticationResponse))
            {
                response = authenticationResponse;
                return true;
            }

            response = null;
            return false;
        }

        private void SetAccessTokenInCacheAsync(AuthenticationResponse response)
        {
            _memoryCache.Set(
                $"{IServiceCollectionExtensions.InseeClientName}_token",
                response);
        }
    }
}
