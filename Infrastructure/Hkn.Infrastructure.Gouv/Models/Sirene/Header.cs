using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.Models.Sirene;

public class Header
{
    [JsonPropertyName("statut")]
    public int Statut { get; set; }

    [JsonPropertyName("message")]
    public required string Message { get; set; }
}
