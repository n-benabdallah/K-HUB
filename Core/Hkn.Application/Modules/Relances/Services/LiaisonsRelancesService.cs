using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Relances.Services;
public class LiaisonsRelancesService : ILiaisonsRelancesService
{
    private readonly ILogger<LiaisonsRelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public LiaisonsRelancesService(
        ILogger<LiaisonsRelancesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LiaisonRelance> CreateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonRelanceEntity entity = _mapper.Map<LiaisonRelanceEntity>(liaison);
            _ = await _context.LiaisonsRelances.AddAsync(entity, cancellationToken);

            return _mapper.Map<LiaisonRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la liaison de relance.", ex);
        }
    }

    public async Task<LiaisonRelance> UpdateLiaisonRelanceAsync(LiaisonRelance liaison, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonRelanceEntity? entity = await _context.LiaisonsRelances.FindAsync([liaison.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            _ = _mapper.Map(liaison, entity);

            return _mapper.Map<LiaisonRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la liaison de relance.", ex);
        }
    }

    public async Task<LiaisonRelance> GetLiaisonRelanceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonRelanceEntity? entity = await _context.LiaisonsRelances.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<LiaisonRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liaison de relance.", ex);
        }
    }
}
