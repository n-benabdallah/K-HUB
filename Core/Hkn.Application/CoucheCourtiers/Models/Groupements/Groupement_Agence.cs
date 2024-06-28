using Hkn.Application.CoucheCourtiers.Models.Agences;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.CoucheCourtiers.Models.Groupements;
public class Groupement_Agence
{
    public required Guid GroupementId { get; set; }
    public required Guid AgenceId { get; set; }

    [SwaggerSchema(ReadOnly = true)]
    public Groupement? Groupement { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Agence? Agence { get; set; }
}
