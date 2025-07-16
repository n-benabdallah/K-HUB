using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transactions.Services;

public class LiensSystempayAbonnementsService : ILiensSystempayAbonnementsService
{
    private readonly ILogger<LiensSystempayAbonnementsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LiensSystempayAbonnementsService(
        ILogger<LiensSystempayAbonnementsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LienSystempayAbonnement> CreateLienSystempayAbonnementAsync(LienSystempayAbonnement lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayAbonnementEntity entity = _mapper.Map<LienSystempayAbonnementEntity>(lien);
            _ = await _context.LiensSystempayAbonnements.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienSystempayAbonnement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lien entre Systempay et l'abonnement.", ex);
        }
    }

    public async Task<LienSystempayAbonnement> GetLienByAbonnementIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayAbonnementEntity? entity = await _context.LiensSystempayAbonnements.FirstOrDefaultAsync(q => q.ModuleId == id && q.EstSupprime == false, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lien n'existe pas");
            }

            return _mapper.Map<LienSystempayAbonnement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien par son Id d'Abonnement", ex);
        }
    }

    public async Task<LienSystempayAbonnement> GetLienBySystempayIdAsync(string id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayAbonnementEntity? entity = await _context.LiensSystempayAbonnements.FirstOrDefaultAsync(q => q.SystempayId == id && q.EstSupprime == false, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lien n'existe pas.");
            }

            return _mapper.Map<LienSystempayAbonnement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien par son Id de Systempay", ex);
        }
    }

    public async Task<LienSystempayAbonnement> DeleteLienSystempayAbonnementAsync(Guid moduleId, string systempayId, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayAbonnementEntity? entity = await _context.LiensSystempayAbonnements.FirstOrDefaultAsync(q => q.ModuleId == moduleId && q.SystempayId == systempayId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lien n'existe pas");
            }

            _ = _context.LiensSystempayAbonnements.Remove(entity);

            return _mapper.Map<LienSystempayAbonnement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression logique du lien abonnement-systempay", ex);
        }
    }
}