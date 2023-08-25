using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.Models.GeoRisques;

internal class Response<T> where T : class
{
    [JsonPropertyName("results")]
    public required int Results { get; set; }

    [JsonPropertyName("page")]
    public required int Page { get; set; }

    [JsonPropertyName("total_pages")]
    public required int TotalPages { get; set; }

    [JsonPropertyName("data")]
    public required T Data { get; set; }

    [JsonPropertyName("response_code")]
    public int ResponseCode { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }
}
