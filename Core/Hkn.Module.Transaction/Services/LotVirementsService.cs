using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transactions.Services;

public class LotVirementsService: ILotVirementsService
{
    private readonly ILogger<LotVirementsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LotVirementsService(
        ILogger<LotVirementsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LotVirements> CreateLotVirementsAsync(LotVirements lotVirements, CancellationToken cancellationToken = default)
    {
        try
        {
            if (lotVirements == null)
                throw new ArgumentNullException(nameof(lotVirements));

            LotVirementsEntity entity = _mapper.Map<LotVirementsEntity>(lotVirements);

            _ = await _context.LotsVirements.AddAsync(entity, cancellationToken);

            LotVirements lotVirementsCree = _mapper.Map<LotVirements>(entity);

            return lotVirementsCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lot de virements.", ex);
        }
    }

    public async Task<LotVirements> DeleteLotVirementsAsync(Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            LotVirementsEntity? lotVirementsEntity = await _context.LotsVirements.FindAsync([moduleId], cancellationToken: cancellationToken);

            if (lotVirementsEntity == null)
            {
                throw new ArgumentException(
                    "Ce lot de virements n'existe pas.");
            }

            _ = _context.LotsVirements.Remove(lotVirementsEntity);

            return _mapper.Map<LotVirements>(lotVirementsEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du lot de transactions.", ex);
        }
    }

    public async Task<LotVirements> GetLotVirementsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LotVirementsEntity? entity = await _context.LotsVirements.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lot de virements n'existe pas.");
            }

            return _mapper.Map<LotVirements>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lot de transactions par son Id.", ex);
        }
    }
}
