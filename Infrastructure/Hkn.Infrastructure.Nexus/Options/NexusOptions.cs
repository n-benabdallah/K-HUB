using System.ComponentModel.DataAnnotations;

namespace Hkn.Infrastructure.Nexus.Options;

public class NexusOptions
{
    public const string ConfigurationName = "Nexus";

    [Required]
    [Url]
    public required Uri BaseAddress { get; set; }
}
