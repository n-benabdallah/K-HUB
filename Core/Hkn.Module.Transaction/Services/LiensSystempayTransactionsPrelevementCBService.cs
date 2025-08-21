using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace Hkn.Module.Transactions.Services;

public class LiensSystempayTransactionsPrelevementCBService : ILiensSystempayTransactionsPrelevementCBService
{
    private readonly ILogger<LiensSystempayTransactionsPrelevementCBService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LiensSystempayTransactionsPrelevementCBService(
        ILogger<LiensSystempayTransactionsPrelevementCBService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LienSystempayTransactionPrelevementCB> CreateLienSystempayTransactionAsync(LienSystempayTransactionPrelevementCB lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionPrelevementCBEntity entity = _mapper.Map<LienSystempayTransactionPrelevementCBEntity>(lien);
            _ = await _context.LiensSystempayTransactionsPrelevementCB.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienSystempayTransactionPrelevementCB>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lien entre Systempay et la transaction.", ex);
        }
    }

    public async Task<LienSystempayTransactionPrelevementCB> GetLienByTransactionIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionPrelevementCBEntity? entity = await _context.LiensSystempayTransactionsPrelevementCB.FirstOrDefaultAsync(q => q.ModuleId == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lien n'existe pas.");
            }

            return _mapper.Map<LienSystempayTransactionPrelevementCB>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien par son Id de Transaction.", ex);
        }
    }

    public async Task<LienSystempayTransactionPrelevementCB> GetLienBySystempayIdAsync(string id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionPrelevementCBEntity? entity = await _context.LiensSystempayTransactionsPrelevementCB.FirstOrDefaultAsync(q => q.SystempayId == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lien n'existe pas.");
            }

            return _mapper.Map<LienSystempayTransactionPrelevementCB>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien par son Id de Systempay.", ex);
        }
    }
}
