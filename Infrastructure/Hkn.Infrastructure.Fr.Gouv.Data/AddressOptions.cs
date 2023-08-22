using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Fr.Gouv.Data;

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
