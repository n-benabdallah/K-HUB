using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;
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

    public async Task<Mandat> SoftDeleteMandatAsync(Guid moduleId, CancellationToken cancellationToken = default)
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
            throw new Exception("Erreur lors de la mise à jour du mandat.", ex);
        }
    }

    public async Task<List<Mandat>> FilterMandatsAsync(MandatFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<MandatEntity> query = _context.Mandats.Where(x => true);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);
            if (filtre.InclureNonActif is null or false)
                query = query.Where(x => x.EstActif == true);
            if (filtre.FirstPrelevement != null)
                query = query.Where(x => filtre.FirstPrelevement == true ? x.DernierPrelevementDate == null : x.DernierPrelevementDate != null);

            if (filtre.ICS != null)
                query = query.Where(x => x.ICS == filtre.ICS);
            if (filtre.RumId != null)
                query = query.Where(x => x.RumId == filtre.RumId);
            if (filtre.DossierId != null)
                query = query.Where(x => x.DossierId == filtre.DossierId);
            if (filtre.ClientRibId != null)
                query = query.Where(x => x.ClientRibId == filtre.ClientRibId);
            if (filtre.HokenRibId != null)
                query = query.Where(x => x.HokenRibId == filtre.HokenRibId);

            if (filtre.DebutDernierPrelevementDate != null)
            {
                DateTimeOffset start = new DateTimeOffset(
                    filtre.DebutDernierPrelevementDate.Value.Date,
                    filtre.DebutDernierPrelevementDate.Value.Offset);

                query = query.Where(x =>
                    x.DernierPrelevementDate.HasValue &&
                    x.DernierPrelevementDate.Value >= start);
            }

            if (filtre.FinDernierPrelevementDate != null)
            {
                DateTimeOffset endExclusive = new DateTimeOffset(
                    filtre.FinDernierPrelevementDate.Value.Date,
                    filtre.FinDernierPrelevementDate.Value.Offset).AddDays(1);

                query = query.Where(x =>
                    x.DernierPrelevementDate.HasValue &&
                    x.DernierPrelevementDate.Value < endExclusive);
            }

            if (filtre.DebutDate != null)
            {
                DateTimeOffset start = new DateTimeOffset(filtre.DebutDate.Value.Date, filtre.DebutDate.Value.Offset);
                query = query.Where(m => m.DebutDate >= start);
            }

            if (filtre.FinDate != null)
            {
                DateTimeOffset endExclusive = new DateTimeOffset(filtre.FinDate.Value.Date, filtre.FinDate.Value.Offset).AddDays(1);
                query = query.Where(m => m.DebutDate < endExclusive);
            }

            if (filtre.CreationDate != null)
            {
                DateTimeOffset start = new DateTimeOffset(
                    filtre.CreationDate.Value.Date,
                    filtre.CreationDate.Value.Offset);

                DateTimeOffset endExclusive = start.AddDays(1);

                query = query.Where(x => x.CreationDate >= start && x.CreationDate < endExclusive);
            }

            List<MandatEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Mandat>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des mandats.", ex);
        }
    }

    public async Task<Mandat> DeactivateMandatAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            MandatEntity? entity = await _context.Mandats.FindAsync([id], cancellationToken: cancellationToken);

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

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ce mandat a déjà été désactivé.");
            }

            entity.EstActif = false;
            entity.FinDate = DateTime.Now; // Attention : on perd l'info de la date de fin de mandat initialement prévue

            return _mapper.Map<Mandat>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la désactivation du mandat.", ex);
        }
    }
}