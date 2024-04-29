using Hkn.Application.Common.Enums;

namespace Hkn.Application.Common.Interfaces;
public interface ICoordonneesBancaires
{
    public CoordonneesBancairesType? Type { get; set; }
    public string? Titulaire { get; set; }
    public string? Domiciliation { get; set; }
    public string? Iban { get; set; }
    public string? Bic { get; set; }
}