using Hkn.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceFiltre
{
    public AgenceType? Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias { get; set; }
    public string? Siren { get; set; }
    public string? Compagnie { get; set; }
    public AgenceStatut? Statut { get; set; }
    public int? CapitalSocial { get; set; }
    public string? RCS { get; set; }
    public string? Adresse { get; set; }
    public string? Email { get; set; }
    public int? Telephone { get; set; }
    public string? Groupement { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
}
