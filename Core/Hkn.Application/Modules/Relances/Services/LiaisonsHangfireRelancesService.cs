using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Relances.Services;
public class LiaisonsHangfireRelancesService : ILiaisonsHangfireRelancesService
{
    private readonly ILogger<LiaisonsHangfireRelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LiaisonsHangfireRelancesService(
        ILogger<LiaisonsHangfireRelancesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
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

    public async Task<LiaisonHangfireRelance> GetLiaisonHangfireRelanceIdsAsync(string hangfireId, Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            LiaisonHangfireRelanceEntity? entity = await _context.LiaisonsHangfireRelances.FirstOrDefaultAsync(q => (q.HangfireId == hangfireId && q.ModuleId == moduleId), cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<LiaisonHangfireRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liaison entre hangfire et la relance.", ex);
        }
    }

    public async Task<List<LiaisonHangfireRelance>> FilterLiaisonsHangfireRelancesAsync(string? hangfireId, Guid? moduleId)
    {
        try
        {
            List<LiaisonHangfireRelanceEntity> liste = await _context.LiaisonsHangfireRelances
            .Where(x => hangfireId != null ? x.HangfireId == hangfireId : true)
            .Where(x => moduleId != null ? x.ModuleId == moduleId : true)
            .ToListAsync();

            return _mapper.Map<List<LiaisonHangfireRelance>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des liaisons de relances en fonction de la couche métier associée.", ex);
        }
    }
}
