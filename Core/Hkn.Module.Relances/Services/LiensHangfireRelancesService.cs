using AutoMapper;
using FluentValidation.Validators;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Module.Relances.Interfaces;
using Hkn.Module.Relances.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Relances.Services;
public class LiensHangfireRelancesService : ILiensHangfireRelancesService
{
    private readonly ILogger<LiensHangfireRelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public LiensHangfireRelancesService(
        ILogger<LiensHangfireRelancesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LienHangfireRelance> CreateLienHangfireRelanceAsync(LienHangfireRelance lien, CancellationToken cancellationToken = default)
    {
        try
        {
            LienHangfireRelanceEntity entity = _mapper.Map<LienHangfireRelanceEntity>(lien);
            _ = await _context.LiensHangfireRelances.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienHangfireRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la lien entre Hangfire et la relance.", ex);
        }
    }

    public async Task<LienHangfireRelance> GetLienHangfireRelanceIdsAsync(string hangfireId, Guid moduleId, CancellationToken cancellationToken = default)
    {
        try
        {
            LienHangfireRelanceEntity? entity = await _context.LiensHangfireRelances.FirstOrDefaultAsync(q => (q.HangfireId == hangfireId && q.ModuleId == moduleId), cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<LienHangfireRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la lien entre hangfire et la relance.", ex);
        }
    }

    public async Task<List<LienHangfireRelance>> FilterLiensHangfireRelancesAsync(string? hangfireId, Guid? moduleId)
    {
        try
        {
            List<LienHangfireRelanceEntity> listeEntity = await _context.LiensHangfireRelances
            .Where(x => hangfireId != null ? x.HangfireId == hangfireId : true)
            .Where(x => moduleId != null ? x.ModuleId == moduleId : true)
            .ToListAsync();

            return _mapper.Map<List<LienHangfireRelance>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des liens de relances en fonction de la couche métier associée.", ex);
        }
    }

    public string? RecupererDernierHangfireIdAsync(Guid moduleId)
    {
        try
        {
            string? hangfireId = _context.LiensHangfireRelances
            .Where(x =>  x.ModuleId == moduleId)
            .Max(x => x.HangfireId);

            return hangfireId;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des liens de relances en fonction de la couche métier associée.", ex);
        }
    }
}
