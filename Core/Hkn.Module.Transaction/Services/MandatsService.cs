using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Mandats.Services;

public class MandatsService : IMandatsService
{
    private readonly ILogger<MandatsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public MandatsService(
        ILogger<MandatsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Mandat> CreateMandatAsync(Mandat mandat, CancellationToken cancellationToken = default)
    {
        try
        {
            if (mandat == null)
                throw new ArgumentNullException(nameof(mandat));

            MandatEntity entity = _mapper.Map<MandatEntity>(mandat);

            _ = await _context.Mandats.AddAsync(entity, cancellationToken);

            Mandat mandatCree = _mapper.Map<Mandat>(entity);

            return mandatCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du création du mandat.", ex);
        }
    }

    public async Task<Mandat> DeleteMandatAsync(Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            MandatEntity? mandatEntity = await _context.Mandats.FindAsync([moduleId], cancellationToken: cancellationToken);

            if (mandatEntity == null)
            {
                throw new ArgumentException(
                    "Ce mandat n'existe pas.");
            }

            if (mandatEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce mandat a déjà été supprimé.");
            }

            _ = _context.Mandats.Remove(mandatEntity);

            return _mapper.Map<Mandat>(mandatEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du mandat.", ex);
        }
    }

    public async Task<Mandat> GetMandatByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            MandatEntity? entity = await _context.Mandats.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce mandat n'existe pas.");
            }

            return _mapper.Map<Mandat>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du mandat par son Id.", ex);
        }
    }

    public async Task<Mandat> UpdateMandatAsync(Mandat mandat, CancellationToken cancellationToken = default)
    {
        try
        {
            MandatEntity? entity = await _context.Mandats.FindAsync([mandat.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce mandat n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce mandat a été supprimé.");
            }

            if (entity.EstActif == false)
            {
                throw new ArgumentException(
                    "Ce mandat n'est pas actif.");
            }

            _ = _mapper.Map(mandat, entity);

            return _mapper.Map<Mandat>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du mise à jour du mandat.", ex);
        }
    }
}