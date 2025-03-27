using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Models;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transactions.Services;

public class LiensSystempayTransactionsService : ILiensSystempayTransactionsService
{
    private readonly ILogger<LiensSystempayTransactionsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LiensSystempayTransactionsService(
        ILogger<LiensSystempayTransactionsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LienSystempayTransaction> CreateLienSystempayTransactionAsync(LienSystempayTransaction lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionEntity entity = _mapper.Map<LienSystempayTransactionEntity>(lien);
            _ = await _context.LiensSystempayTransactions.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienSystempayTransaction>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création du lien entre Systempay et la transaction.", ex);
        }
    }
}
