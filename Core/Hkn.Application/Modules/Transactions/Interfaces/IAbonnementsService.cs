using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Interfaces;

public interface IAbonnementsService
{
    Task<Abonnement> CreateAbonnementAsync(Abonnement abonnement, CancellationToken cancellationToken = default);
    Task<Abonnement> GetAbonnementByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Abonnement> UpdateAbonnementAsync(Abonnement abonnement, CancellationToken cancellationToken = default);
    Task<Abonnement> UpdateSubscriptionAsync(Abonnement abonnement, CancellationToken cancellationToken = default);
    Task<Abonnement> StartAbonnementAsync(Abonnement abonnement, CancellationToken cancellationToken = default);
    Task<Abonnement> CancelAbonnementAsync(Guid id, CancellationToken cancellationToken = default);
}