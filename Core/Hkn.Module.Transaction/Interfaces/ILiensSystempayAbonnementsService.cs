using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface ILiensSystempayAbonnementsService
{
    Task<LienSystempayAbonnement> CreateLienSystempayAbonnementAsync(LienSystempayAbonnement lien, CancellationToken cancellationToken = default);
    Task<LienSystempayAbonnement> GetLienByAbonnementIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienSystempayAbonnement> GetLienBySystempayIdAsync(string id, CancellationToken cancellationToken = default);
    Task<LienSystempayAbonnement> DeleteLienSystempayAbonnementAsync(Guid moduleId, string systempayId, CancellationToken cancellationToken = default);
}
