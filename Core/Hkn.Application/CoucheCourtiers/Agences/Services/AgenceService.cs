using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Modules.Notes.Entities;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public class AgenceService : IAgenceService
{
    private readonly ILogger<AgenceService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public AgenceService(
        ILogger<AgenceService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity entity = _mapper.Map<AgenceEntity>(agence);
            _ = await _context.Agences.AddAsync(entity, cancellationToken);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'agence.", ex);
        }
    }

    public async Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([agence.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence a été supprimée.");
            }

            _ = _mapper.Map(agence, entity);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'agence.", ex);
        }
    }

    public async Task<Agence> DeleteAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([agence.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence a déjà été supprimée.");
            }

            _ = _context.Agences.Remove(entity);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'agence.", ex);
        }
    }

    public async Task<Agence> GetAgenceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'agence par son Id.", ex);
        }
    }
}
