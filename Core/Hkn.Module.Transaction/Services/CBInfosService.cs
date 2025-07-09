using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transactions.Services;

public class CBInfosService : ICBInfosService
{
    private readonly ILogger<CBInfosService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly ISystempayService _systempayService;

    public CBInfosService(
        ILogger<CBInfosService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ISystempayService systempayService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _systempayService = systempayService;
    }

    public async Task<CBInfos> CreateCBInfosAsync(CBInfos cbInfos, CancellationToken cancellationToken = default)
    {
        try
        {
            if (cbInfos == null)
                throw new ArgumentNullException(nameof(cbInfos));

            CBInfosEntity entity = _mapper.Map<CBInfosEntity>(cbInfos);

            _ = await _context.CBInfos.AddAsync(entity, cancellationToken);

            CBInfos cbInfosCree = _mapper.Map<CBInfos>(entity);

            return cbInfosCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du CBInfos.", ex);
        }
    }

    public async Task<CBInfos> GetCBInfosByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            CBInfosEntity? entity = await _context.CBInfos.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces infos cb n'existent pas.");
            }

            return _mapper.Map<CBInfos>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des infos cb par son Id.", ex);
        }
    }

    public async Task<CBInfos> GetCBInfosByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        try
        {
            string? alias = await _systempayService.GetAliasByTransactionId(transactionId, cancellationToken);

            if (alias == null)
            {
                throw new ArgumentException(
                    "Auncun alias ne correspond à cette transaction.");
            }

            CBInfos cbInf = await _systempayService.GetCBInfosByAlias(alias, cancellationToken);

            if (cbInf == null)
            {
                throw new ArgumentException(
                    "Aucunes infos cb ne correspondent à cet alias.");
            }

            return cbInf;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des infos cb par l'id d'une transaction.", ex);
        }
    }

    public async Task<CBInfos> UpdateCBInfos(CBInfos cbInfos, CancellationToken cancellationToken = default)
    {
        try
        {
            CBInfosEntity? entity = await _context.CBInfos.FindAsync([cbInfos.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces infos cb n'existent pas.");
            }

            _ = _mapper.Map(cbInfos, entity);

            return _mapper.Map<CBInfos>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du mise à jour des infos cb.", ex);
        }
    }

    public async Task<CBInfos> GetCBInfosAsync(string alias, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _systempayService.GetCBInfosByAlias(alias, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du statut de la transaction prelevement CB.", ex);
        }
    }
}
