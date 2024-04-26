using Hkn.Domain.Common.Enums;

namespace Hkn.Domain.Common.Entities;
public class EmailEntity
{
    public Guid Id { get; set; }
    public string? Libelle { get; set; }
    public EmailEntity? AdresseMail { get; set; }
    public EmailFonctionEnum? Fonction { get; set; }
}
