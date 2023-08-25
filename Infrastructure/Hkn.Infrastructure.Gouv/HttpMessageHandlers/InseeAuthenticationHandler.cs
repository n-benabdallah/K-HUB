using Hkn.Infrastructure.Gouv.Options;
using Hkn.Infrastructure.Gouv.Providers;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using System.Net;
using System.Net.Http.Headers;

namespace Hkn.Infrastructure.Gouv.HttpMessageHandlers
{
    internal class InseeAuthenticationHandler : DelegatingHandler
    {
        private readonly IOptions<ApiInseeOptions> _options;
        private readonly ITokenProvider _tokenProvider;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _policy;

        internal InseeAuthenticationHandler(
            IOptions<ApiInseeOptions> options,
            ITokenProvider tokenProvider
            )
        {
            _options = options;
            _tokenProvider = tokenProvider;

            _policy = Policy
                .HandleResult<HttpResponseMessage>(result => result.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                .RetryAsync(retryCount: 3, (message, retry) => tokenProvider.GetAccessTokenAsync(_options.Value.Key, _options.Value.Secret));
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _tokenProvider.GetAccessTokenAsync(
                _options.Value.Key,
                _options.Value.Secret,
                cancellationToken);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
