using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceEmail : IEmail
{
    public Guid Id { get; set; }
    public required Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public required string AdresseMail { get; set; }
    public required EmailFonction Fonction { get; set; } = EmailFonction.Defaut;

    [JsonIgnore]
    public Agence? Agence { get; set; }
}
