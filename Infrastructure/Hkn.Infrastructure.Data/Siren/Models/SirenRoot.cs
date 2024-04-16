using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Data.Siren.Models;
public class SirenRoot
{
    [JsonProperty("results")]
    [JsonPropertyName("results")]
    public List<SirenResult>? Results { get; set; }

    [JsonProperty("total_results")]
    [JsonPropertyName("total_results")]
    public int? TotalResults { get; set; }

    [JsonProperty("page")]
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    [JsonProperty("per_page")]
    [JsonPropertyName("per_page")]
    public int? PerPage { get; set; }

    [JsonProperty("total_pages")]
    [JsonPropertyName("total_pages")]
    public int? TotalPages { get; set; }
}