using System.ComponentModel.DataAnnotations;

namespace Hkn.Infrastructure.Gouv.Options
{
    public class ApiGeoRisquesOptions
    {
        public const string ConfigurationName = "www.georisques.gouv.fr";

        /// <summary>
        /// L'adresse de base de l'api
        /// </summary>
        [Required]
        [Url]
        public required Uri BaseAddress { get; set; } = new Uri("https://www.georisques.gouv.fr");
    }
}
