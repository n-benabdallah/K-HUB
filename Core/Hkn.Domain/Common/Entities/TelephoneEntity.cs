using Hkn.Domain.Common.Enums;

namespace Hkn.Domain.Common.Entities;
public class TelephoneEntity
{
    public Guid Id { get; set; }
    public string? Libelle { get; set; }
    public int NumeroTelephone { get; set; }
    public TelephoneFonctionEnum? Fonction { get; set; }
}
