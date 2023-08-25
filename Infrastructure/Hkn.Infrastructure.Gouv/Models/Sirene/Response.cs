using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.Models.Sirene;

public class Response
{
    [JsonPropertyName("header")]
    public required Header Header { get; set; }

    [JsonPropertyName("uniteLegale")]
    public required UniteLegale UniteLegale { get; set; }
}