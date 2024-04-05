using Hkn.Application.Modules.Siren.Models;

namespace Hkn.Application.Modules.Siren.Interfaces;
public interface IGouvService
{
    Task<Etablissement?> ObtenirEtablissement(string query);
}
