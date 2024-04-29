using Hkn.Domain.Common.Enums;

namespace Hkn.Domain.Common.Interfaces;
public interface IEmailEntity
{
    public string? Libelle { get; set; }
    public string? AdresseMail { get; set; }
    public EmailFonctionEnum? Fonction { get; set; }
}
