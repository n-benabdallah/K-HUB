using Hkn.Domain.Application.CoucheCourtiers.Agence.Enums;

namespace Hkn.Application.CoucheCourtiers.Agence.Models;
public class AgenceMomentCle
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public MomentCleEnum Moment { get; set; }
    public DateTimeOffset Date { get; set; }
}
