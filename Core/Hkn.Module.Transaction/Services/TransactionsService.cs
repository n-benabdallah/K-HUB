using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transaction.Services;

public class TransactionsService : ITransactionsService
{
    private readonly ILogger<TransactionsService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public TransactionsService(
        ILogger<TransactionsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }
}
