namespace Hkn.Infrastructure.Gouv.Providers
{
    internal interface ITokenProvider
    {
        Task<string> GetAccessTokenAsync(string username, string secret, CancellationToken cancellationToken = default);
    }
}
