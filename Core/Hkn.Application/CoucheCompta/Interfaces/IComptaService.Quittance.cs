using Hkn.Application.CoucheCompta.Models;

namespace Hkn.Application.CoucheCompta.Interfaces;

public partial interface IComptaService
{
    Task<Quittance> CreateQuittanceAsync(Quittance quittance, CancellationToken cancellationToken = default);
    Task<Quittance> UpdateQuittanceAsync(Quittance quittance, CancellationToken cancellationToken = default);
    Task<Quittance> SoftDeleteQuittanceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<Quittance> GetQuittanceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Quittance>> FilterQuittancesAsync(QuittanceFiltre filtre, CancellationToken cancellationToken = default);
    Task<QuittanceAssurance> CreateQuittanceAssuranceAsync(QuittanceAssurance quittance, CancellationToken cancellationToken = default);
    Task<QuittanceAssurance> UpdateQuittanceAssuranceAsync(QuittanceAssurance quittance, CancellationToken cancellationToken = default);
    Task<QuittanceAssurance> GetQuittanceAssuranceByIdAsync(Guid id, CancellationToken cancellationToken = default);
}