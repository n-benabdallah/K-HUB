using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCompta.Services;

public partial class ComptaService : IComptaService
{
    public async Task<QuittanceAssurance> CreateQuittanceAssuranceAsync(QuittanceAssurance quittance, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceAssuranceEntity entity = _mapper.Map<QuittanceAssuranceEntity>(quittance);

            _ = await _context.QuittancesAssurance.AddAsync(entity, cancellationToken);

            return _mapper.Map<QuittanceAssurance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la quittance.", ex);
        }
    }

    public async Task<QuittanceAssurance> UpdateQuittanceAssuranceAsync(QuittanceAssurance quittance, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceAssuranceEntity? entity = await _context.QuittancesAssurance.FirstOrDefaultAsync(a => a.Id == quittance.Id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette quittance a été supprimée.");
            }

            if (quittance.Statut != _mapper.Map<QuittanceStatut>(entity.Statut))
            {
                entity.StatutDate = DateTimeOffset.Now;
            }

            _ = _mapper.Map(quittance, entity);

            return _mapper.Map<QuittanceAssurance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la quittance.", ex);
        }
    }

    public async Task<QuittanceAssurance> GetQuittanceAssuranceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            QuittanceAssuranceEntity? entity = await _context.QuittancesAssurance.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette quittance n'existe pas.");
            }

            return _mapper.Map<QuittanceAssurance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la quittance par son Id.", ex);
        }
    }
}