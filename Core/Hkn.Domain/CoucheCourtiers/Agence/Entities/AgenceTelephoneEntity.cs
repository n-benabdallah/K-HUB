using Hkn.Domain.Common.Entities;

namespace Hkn.Domain.CoucheCourtiers.Agence.Entities;
public class AgenceTelephoneEntity : TelephoneEntity
{
    public Guid AgenceId { get; set; }
}
