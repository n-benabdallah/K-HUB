using Hkn.Domain.Common.Enums;

namespace Hkn.Domain.Common.Interfaces;
public interface ICoordonneesBancairesEntity
{
    public CoordonneesBancairesTypeEnum? Type { get; set; }
    public string? Titulaire { get; set; }
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    public string? Bic { get; set; }
}
