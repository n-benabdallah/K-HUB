using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Fr.Gouv.Data.Models;

public class Geometry
{
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    [JsonPropertyName("coordinates")]
    public required double[] Coordinates { get; set; }
}
