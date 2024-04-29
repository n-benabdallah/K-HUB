using Hkn.Application.Common.Enums;

namespace Hkn.Application.Common.Interfaces;
public interface IEmail
{
    public string? Libelle { get; set; }
    public string? AdresseMail { get; set; }
    public EmailFonction? Fonction { get; set; }
}