using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Cloud.Options;

public class MicrosoftGraphOptions
{
    public const string ConfigurationName = "Hoken_MicrosoftGraph";

    public required string[] Scopes { get; set; } = new[] { "https://graph.microsoft.com/.default" };

    [Required]
    public required string ClientId { get; set; }

    [Required]
    public required string ClientSecret { get; set; }

    [Required]
    public required string TenantId { get; set; }
}
