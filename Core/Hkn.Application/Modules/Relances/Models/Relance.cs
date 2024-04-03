using Hkn.Application.Modules.Relances.Enums;
using System.Net.Http.Json;

namespace Hkn.Application.Modules.Relances.Models;
public class Relance
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public RelanceStatut Statut { get; set; } = RelanceStatut.Cree;
    public RelanceType Type { get; set; }
    public RelanceFrequence Frequence { get; set; }
    public RelanceMethode Methode { get; set; }
    public JsonContent? Data { get; set; } // Message;EmetteurId;DestinataireId
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset FinDate { get; set; }
}
