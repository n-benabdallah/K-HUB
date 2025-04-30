using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transactions.Services;

public class LotPrelevementsService : ILotPrelevementsService
{
    private readonly ILogger<LotPrelevementsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LotPrelevementsService(
        ILogger<LotPrelevementsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LotPrelevements> CreateLotPrelevementsAsync(LotPrelevements lotPrelevements, CancellationToken cancellationToken = default)
    {
        try
        {
            if (lotPrelevements == null)
                throw new ArgumentNullException(nameof(lotPrelevements));

            LotPrelevementsEntity entity = _mapper.Map<LotPrelevementsEntity>(lotPrelevements);

            _ = await _context.LotsPrelevements.AddAsync(entity, cancellationToken);

            LotPrelevements lotPrelevementsCree = _mapper.Map<LotPrelevements>(entity);

            return lotPrelevementsCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lotPrelevements de transactions.", ex);
        }
    }

    public async Task<LotPrelevements> DeleteLotPrelevementsAsync(Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            LotPrelevementsEntity? lotPrelevementsEntity = await _context.LotsPrelevements.FindAsync([moduleId], cancellationToken: cancellationToken);

            if (lotPrelevementsEntity == null)
            {
                throw new ArgumentException(
                    "Cette lotPrelevements n'existe pas.");
            }

            _ = _context.LotsPrelevements.Remove(lotPrelevementsEntity);

            return _mapper.Map<LotPrelevements>(lotPrelevementsEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du lot de transactions.", ex);
        }
    }

    public async Task<LotPrelevements> GetLotPrelevementsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LotPrelevementsEntity? entity = await _context.LotsPrelevements.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette lotPrelevements n'existe pas.");
            }

            return _mapper.Map<LotPrelevements>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lot de transactions par son Id.", ex);
        }
    }
}
