using Hkn.Domain.CoucheCourtiers.Agence.Enums;

namespace Hkn.Domain.CoucheCourtiers.Agence.Entities;
public class AgenceEntity
{
    public Guid Id { get; set; }
    public AgenceTypeEnum Type { get; set; }
    public string? RaisonSociale { get; set; }
    public string? NomCommercial { get; set; }
    public string? Orias {  get; set; }
    public string? Siren {  get; set; }
    public Guid? CompagnieId { get; set; }
    public AgenceStatutEnum Statut {  get; set; }
    public int CapitalSocial {  get; set; }
    public string? RCS { get; set; }
    public Guid CoordonneesPostalesId { get; set; }
    public List<Guid>? CoordonneesBancairesIds { get; set; }
    public List<Guid>? EmailsIds { get; set; }
    public List<Guid>? TelephonesIds { get; set; }
    public List<Guid>? MomentClesIds { get; set; }
    public List<Guid>? Groupements_AgencesIds { get; set; }
}
