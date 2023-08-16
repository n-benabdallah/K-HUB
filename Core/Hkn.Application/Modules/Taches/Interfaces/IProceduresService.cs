using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Procedures.Interfaces;

public interface IProceduresService
{
    Task<IEnumerable<Procedure>> GetProceduresAsync(
        CancellationToken cancellationToken = default);

    Task<Procedure> GetProcedureAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Procedure>> GetProceduresByUtilisateurAffecteAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Procedure>> GetProceduresByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Procedure>> GetProceduresByRelatedTacheTypeAsync(
            Taches.Enums.TacheTypeEnum tacheType,
            CancellationToken cancellationToken = default);

    Task<Procedure> CreateProcedureAsync(
        Procedure Procedure,
        CancellationToken cancellationToken = default);

    Task<Procedure> UpdateProcedureAsync(
        Procedure Procedure,
        CancellationToken cancellationToken = default);

    Task<Procedure> DeleteProcedureAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
