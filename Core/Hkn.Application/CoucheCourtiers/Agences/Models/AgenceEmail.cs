using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using System.Text.Json.Serialization;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceEmail : IEmail
{
    public Guid Id { get; set; }
    public Guid AgenceId { get; set; }
    public string? Libelle { get; set; }
    public string? AdresseMail { get; set; }
    public EmailFonction? Fonction { get; set; }

    [JsonIgnore]
    public required Agence Agence { get; set; }
}
