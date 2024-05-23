using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Enums;
using System.Net.Http.Json;

namespace Hkn.Domain.Modules.Relances.Entities;
public class RelanceEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public RelanceStatutEnum Statut { get; set; } = RelanceStatutEnum.Cree;
    public RelanceTypeEnum Type { get; set; } 
    public RelanceFrequenceEnum Frequence { get; set; }
    public RelanceMethodeEnum Methode { get; set; }
    // TODO : à revoir selon la methode
    //public required RelanceDataEntity Data { get; set; } // Message;EmetteurId;DestinataireId
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset FinDate { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; } = null;
}
