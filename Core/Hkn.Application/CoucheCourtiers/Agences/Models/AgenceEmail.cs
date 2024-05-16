using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceEmail : IEmail
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public string? AdresseMail { get; set; }
    public EmailFonction? Fonction { get; set; }

    // TODO : faire le lien dans les autres models

    public required Agence Agence { get; set; }
}
