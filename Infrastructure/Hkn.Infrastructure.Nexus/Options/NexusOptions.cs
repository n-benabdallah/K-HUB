using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Nexus.Options;

public class NexusOptions
{
    public const string ConfigurationName = "Hoken_Nexus";

    [Required]
    public required string BaseAddress { get; set; }
}
