using Hkn.Application.CoucheCompta.Models;

namespace Hkn.Application.CoucheCompta.Interfaces;

public partial interface IComptaService
{
    Task<Echeance> CreateEcheanceAsync(Echeance echeance, CancellationToken cancellationToken = default);
    Task<Echeance> UpdateEcheanceAsync(Echeance echeance, CancellationToken cancellationToken = default);
    Task<Echeance> SoftDeleteEcheanceAsync(Guid id, Guid suppresionToken, CancellationToken cancellationToken = default);
    Task<Echeance> GetEcheanceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Echeance>> FilterEcheancesAsync(EcheanceFiltre filtre, CancellationToken cancellationToken = default);
}