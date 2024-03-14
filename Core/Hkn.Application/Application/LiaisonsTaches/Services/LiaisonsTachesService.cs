using System.Diagnostics;
using System.Linq;
using AutoMapper;
using Hkn.Application.Application.LiaisonsTaches.Interfaces;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LiaisonsTaches.Entities;
using Hkn.Domain.Application.LiaisonsTaches.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Application.LiaisonsTaches.Services;
public class LiaisonsTachesService : ILiaisonsTachesService
{
    private readonly ILogger<LiaisonsTachesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly ITachesService _tachesService;

    public LiaisonsTachesService(
        ILogger<LiaisonsTachesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ITachesService tachesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _tachesService = tachesService;
    }

    public async Task<LiaisonTache> CreateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken)
    {
        LiaisonTacheEntity entity = _mapper.Map<LiaisonTacheEntity>(liaison);
        _ = await _context.LiaisonsTaches.AddAsync(entity, cancellationToken);

        //_ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<LiaisonTache>(entity);
    }

    public async Task<LiaisonTache> UpdateLiaisonTacheAsync(LiaisonTache liaison, CancellationToken cancellationToken = default)
    {
        LiaisonTacheEntity? entity = await _context.LiaisonsTaches.FindAsync([liaison.Id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        _ = _mapper.Map(liaison, entity);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<LiaisonTache>(entity);
    }

    public async Task<LiaisonTache> GetLiaisonTacheIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LiaisonTacheEntity? entity = await _context.LiaisonsTaches.FindAsync([id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        return _mapper.Map<LiaisonTache>(entity);
    }

    public async Task<List<LiaisonTache>> FilterLiaisonsTachesAsync(LiaisonTacheFiltre filtre, CancellationToken cancellationToken = default)
    {
        List<LiaisonTacheEntity> liste = await _context.LiaisonsTaches
            .Where(x => filtre.UtilisateurId != null ? x.UtilisateurId == filtre.UtilisateurId : true)
            .Where(x => filtre.CoucheMetierId != null ? x.CoucheMetierId == filtre.CoucheMetierId : true)
            .Where(x => filtre.CoucheMetier != null ? x.CoucheMetier == _mapper.Map<LiaisonTacheCoucheMetierEnum>(filtre.CoucheMetier) : true)
            .ToListAsync();

        List<LiaisonTache> liaisons = _mapper.Map<List<LiaisonTache>>(liste);

        // lister taches

        IEnumerable<Guid> ids = liaisons.Select(l => l.Id);

        List<Tache> taches = await _tachesService.ListTachesIdAsync(ids, cancellationToken);
        // TODO : vérifier si meilleure option que le foreach (pour les très grands nombres de données)
        liaisons.ForEach(l => l.Tache = taches.FirstOrDefault(t => t.Id == l.Id));

        return liaisons;
    }
}

