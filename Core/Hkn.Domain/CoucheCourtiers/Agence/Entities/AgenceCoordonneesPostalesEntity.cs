using Hkn.Domain.Common.Entities;

namespace Hkn.Domain.CoucheCourtiers.Agence.Entities;
public class AgenceCoordonneesPostalesEntity : CoordonneesPostalesEntity
{
    public Guid AgenceId { get; set; }
}
