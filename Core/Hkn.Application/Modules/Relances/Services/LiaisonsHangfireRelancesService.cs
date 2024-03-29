using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Relances.Services;
public class LiaisonsHangfireRelancesService : ILiaisonsHangfireRelancesService
{
    private readonly ILogger<LiaisonsHangfireRelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly IRelancesService _relancesService;

    public LiaisonsHangfireRelancesService(
        ILogger<LiaisonsHangfireRelancesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        IRelancesService relancesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _relancesService = relancesService;
    }

    public async Task<LiaisonHangfireRelance> CreateLiaisonHangfireRelanceAsync(LiaisonHangfireRelance liaison, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonHangfireRelanceEntity entity = _mapper.Map<LiaisonHangfireRelanceEntity>(liaison);
            _ = await _context.LiaisonsHangfireRelances.AddAsync(entity, cancellationToken);

            return _mapper.Map<LiaisonHangfireRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la liaison entre Hangfire et la relance.", ex);
        }
    }
}
