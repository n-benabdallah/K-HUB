using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Fr.Gouv.Data.Models;


public class Feature
{
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    [JsonPropertyName("geometry")]
    public required Geometry Geometry { get; set; }

    [JsonPropertyName("properties")]
    public required Properties Properties { get; set; }
}
