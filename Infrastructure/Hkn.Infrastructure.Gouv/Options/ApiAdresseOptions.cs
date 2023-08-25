using System.ComponentModel.DataAnnotations;

namespace Hkn.Infrastructure.Gouv.Options;

public class ApiAdresseOptions
{
    public const string ConfigurationName = "data.gouv.fr";

    /// <summary>
    /// L'adresse de base de l'api
    /// </summary>
    [Required]
    [Url]
    public required Uri BaseAddress { get; set; } = new Uri("https://api-adresse.data.gouv.fr");
}
