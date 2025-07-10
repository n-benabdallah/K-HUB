using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace Hkn.Module.Transactions.Services;

public class LiensSystempayTransactionsCBService : ILiensSystempayTransactionsCBService
{
    private readonly ILogger<LiensSystempayTransactionsCBService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LiensSystempayTransactionsCBService(
        ILogger<LiensSystempayTransactionsCBService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LienSystempayTransactionCB> CreateLienSystempayTransactionAsync(LienSystempayTransactionCB lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionCBEntity entity = _mapper.Map<LienSystempayTransactionCBEntity>(lien);
            _ = await _context.LiensSystempayTransactionsCB.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienSystempayTransactionCB>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lien entre Systempay et la transaction.", ex);
        }
    }

    public async Task<LienSystempayTransactionCB> GetLienByTransactionIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionCBEntity? entity = await _context.LiensSystempayTransactionsCB.FirstOrDefaultAsync(q => q.ModuleId == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lien n'existe pas.");
            }

            return _mapper.Map<LienSystempayTransactionCB>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien par son Id de Transaction.", ex);
        }
    }

    public async Task<LienSystempayTransactionCB> GetLienBySystempayIdAsync(string id, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionCBEntity? entity = await _context.LiensSystempayTransactionsCB.FirstOrDefaultAsync(q => q.SystempayId == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce lien n'existe pas.");
            }

            return _mapper.Map<LienSystempayTransactionCB>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du lien par son Id de Systempay.", ex);
        }
    }
}
