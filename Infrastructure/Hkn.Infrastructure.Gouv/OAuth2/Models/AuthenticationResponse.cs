using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.OAuth2.Models
{
    internal class AuthenticationResponse
    {
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; set; }

        [JsonPropertyName("scope")]
        public required string Scope { get; set; }

        [JsonPropertyName("token_type")]
        public required string TokenType { get; set; }

        [JsonPropertyName("expires_in")]
        public required double ExpiresIn { get; set; }
    }
}
