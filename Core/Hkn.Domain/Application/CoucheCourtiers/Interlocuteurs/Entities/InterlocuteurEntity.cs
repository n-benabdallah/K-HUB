using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Enums;

namespace Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
public class InterlocuteurEntity
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public required InterlocuteurCiviliteEnum Civilite { get; set; }
    public required InterlocuteurRoleEnum Role { get; set; }
    public required InterlocuteurStatutEnum Statut { get; set; }

    // TODO : avoir plutot un seul tel/email par interlocuteur ?
    public List<AgenceEmailEntity>? Emails { get; set; }
    public List<AgenceCoordonneesPostalesEntity>? CoordonneesPostales { get; set; }
    public List<AgenceTelephoneEntity>? Telephones { get; set; }

}
