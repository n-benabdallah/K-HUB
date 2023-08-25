using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.Options;

public class ApiInseeOptions
{
    public const string ConfigurationName = "api.insee.fr";

    /// <summary>
    /// L'adresse de base de l'api
    /// </summary>
    [Required]
    [Url]
    public required Uri BaseAddress { get; set; } = new Uri("https://api.insee.fr");

    [Required]
    public required string Key { get; set; }

    [Required]
    public required string Secret { get; set; }
}
