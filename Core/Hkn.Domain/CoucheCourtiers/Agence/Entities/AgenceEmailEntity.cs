using Hkn.Domain.Common.Entities;

namespace Hkn.Domain.CoucheCourtiers.Agence.Entities;
public class AgenceEmailEntity : EmailEntity
{
    public Guid AgenceId { get; set; }
}
