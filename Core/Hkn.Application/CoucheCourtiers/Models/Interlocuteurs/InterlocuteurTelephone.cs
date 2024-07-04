using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
public class InterlocuteurTelephone : ITelephone, IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid InterlocuteurId { get; set; }

    // ITelephone
    public string? Libelle { get; set; }
    public required string NumeroTelephone { get; set; }

    // TODO : Ajouter la fonction Agence aux enums de téléphone ? 
    // NOTE : Comment faire si le numéro d'agence est transposé à l'interlocuteur ? (cas de suppression / mise à jour du numero etc)
    // => changement automatique ? laisser le choix à l'utilisateur ?
    public required TelephoneFonction Fonction { get; set; } = TelephoneFonction.Defaut;

    //public Interlocuteur? Interlocuteur { get; set; }

    // IAuditable
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUser
    public required Guid CreationUserId { get; set; }
    public required Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
