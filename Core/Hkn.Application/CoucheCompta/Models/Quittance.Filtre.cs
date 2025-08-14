using Hkn.Application.CoucheCompta.Enums;

namespace Hkn.Application.CoucheCompta.Models;

public class QuittanceFiltre
{
    public Guid? ContratId { get; set; }
    public Guid? EcheanceId { get; set; }
    public QuittanceStatut? Statut { get; set; }
    public QuittanceType? Type { get; set; }
    public QuittanceNature? Nature { get; set; }
    public float? ClientSommeTTC { get; set; }
    public bool? InclureSupprime { get; set; } = false;
}
