using System.ComponentModel.DataAnnotations;

namespace Hkn.Infrastructure.Gouv;

public class AddressOptions
{
    public const string ConfigurationName = "data.gouv.fr";

    /// <summary>
    /// L'adresse de base de l'api
    /// </summary>
    [Required]
    [Url]
    public Uri BaseAddress { get; set; } = new Uri("https://api-adresse.data.gouv.fr");
}
