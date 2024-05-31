using AutoMapper;
using Cronos;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Infrastructure.Hangfire;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;
using Hkn.Module.Relances.Helpers;
using Hkn.Module.Relances.Interfaces;
using Hkn.Module.Relances.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Relances.Services;

public class RelancesService : IRelancesService
{
    private readonly ILogger<RelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly IHangfireService _hangfireService;
    private readonly ILiensHangfireRelancesService _liensHangfireRelancesService;

    public RelancesService(
        ILogger<RelancesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        IHangfireService hangfireService,
        ILiensHangfireRelancesService liensHangfireRelancesService
        )
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _hangfireService = hangfireService;
        _liensHangfireRelancesService = liensHangfireRelancesService;
    }

    public async Task<Relance> CreateRelanceAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        try
        {
            if(relance == null)
                throw new ArgumentNullException(nameof(relance));

            RelanceEntity entity = _mapper.Map<RelanceEntity>(relance);

            _ = await _context.Relances.AddAsync(entity, cancellationToken);

            Relance relanceCree = _mapper.Map<Relance>(entity);

            if (entity.Frequence == RelanceFrequenceEnum.UniqueImmediat)
            {
                _ = await ScheduleRelanceAsync(relanceCree, DateTime.Now, cancellationToken);
            } 
            else
            {
                _ = await ScheduleRelanceAsync(relanceCree, relance.DebutDate.DateTime, cancellationToken);
            }
            
            return relanceCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de la relance.", ex);
        }
    }

    public async Task<Relance> DeleteRelanceAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? relanceEntity = await _context.Relances.FindAsync([relance.ModuleId], cancellationToken: cancellationToken);

            if (relanceEntity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            if (relanceEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette relance a déjà été supprimée.");
            }

            _ = _context.Relances.Remove(relanceEntity);

            SuppressionRelanceHangfire(relance.ModuleId);

            return _mapper.Map<Relance>(relanceEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la relance.", ex);
        }
    }

    public async Task<Relance> GetRelanceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? entity = await _context.Relances.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<Relance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la relance par son Id.", ex);
        }
    }

    public async Task<Relance> GetRelanceApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? entity = await _context.Relances.FirstOrDefaultAsync(q => q.ApplicationId == applicationId, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            return _mapper.Map<Relance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la relance par son Id Externe.", ex);
        }
    }

    public async Task<Relance> UpdateRelanceAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        try
        {
            RelanceEntity? entity = await _context.Relances.FindAsync([relance.ModuleId], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette relance a été supprimée.");
            }

            if (entity.Statut == RelanceStatutEnum.Annule)
            {
                throw new ArgumentException(
                    "Cette relance a été annulée.");
            }

            if (entity.Statut == RelanceStatutEnum.Termine)
            {
                throw new ArgumentException(
                    "Cette relance est terminée.");
            }

            if (entity.Statut == RelanceStatutEnum.Echoue)
            {
                throw new ArgumentException(
                    "Cette relance a échoué.");
            }

            if (relance.Statut is RelanceStatut.Annule or RelanceStatut.Termine)
            {
                SuppressionRelanceHangfire(relance.ModuleId);
            }

            _ = _mapper.Map(relance, entity);

            return _mapper.Map<Relance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la relance.", ex);
        }
    }

    public async Task<List<Relance>> FilterRelancesAsync(RelanceFiltre? filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            List<RelanceEntity> listeEntity = await _context.Relances.ToListAsync();

            if (filtre != null)
            {
                if (filtre.Statut != null)
                    listeEntity = listeEntity.Where(x => x.Statut == _mapper.Map<RelanceStatutEnum>(filtre.Statut)).ToList();
                if (filtre.Type != null)
                    listeEntity = listeEntity.Where(x => x.Type == _mapper.Map<RelanceTypeEnum>(filtre.Type)).ToList();
                if (filtre.Frequence != null)
                    listeEntity = listeEntity.Where(x => x.Frequence == _mapper.Map<RelanceFrequenceEnum>(filtre.Frequence)).ToList();
                if (filtre.Methode != null)
                    listeEntity = listeEntity.Where(x => x.Methode == _mapper.Map<RelanceMethodeEnum>(filtre.Methode)).ToList();
                if (filtre.InclureSupprime is null or false)
                    listeEntity = listeEntity.Where(x => x.EstSupprime == false).ToList();
                if (filtre.CreationDate != null)
                    listeEntity = listeEntity.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    listeEntity = listeEntity.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.SuppressionDate != null)
                    listeEntity = listeEntity.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.DebutDate != null)
                    listeEntity = listeEntity.Where(x => x.DebutDate.Date == filtre.DebutDate.Value.Date).ToList();
                if (filtre.FinDate != null)
                    listeEntity = listeEntity.Where(x => x.FinDate.Date == filtre.FinDate.Value.Date).ToList();
            }

            return _mapper.Map<List<Relance>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des relances.", ex);
        }
    }

    public async Task<List<Relance>> ListRelancesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        try
        {
            List<RelanceEntity> listeEntity = await _context.Relances.Where(i => ids.Contains(i.ApplicationId)).ToListAsync();
            return _mapper.Map<List<Relance>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de relances à partir de leur Id.", ex);
        }
    }

    // TODO : à configurer une fois les types de relances définis
    public async Task<Relance> ExecuteRelanceAsync(Relance relance, CancellationToken cancellationToken)
    {
        switch (relance.Type)
        {
            case RelanceType.DemandeRIB:
                //Envoyer une demande de RIB
                break;
            default:
                Console.WriteLine($"Type value is {relance.Type}.");
                break;
        }

        RelanceEntity? entity =  await _context.Relances.FirstOrDefaultAsync(q => q.ApplicationId == relance.Id, cancellationToken: cancellationToken);

        return _mapper.Map<Relance>(entity);
    }

    public async Task<Relance> FollowingSuccessfulExecutionAsync(Relance relance, CancellationToken cancellationToken)
    {
        RelanceEntity? entity = await _context.Relances.FindAsync([relance.ModuleId], cancellationToken: cancellationToken);

        if (relance.Frequence == RelanceFrequence.UniqueImmediat)
        {
            // La relance est unique et s'est exécutée => on la termine
            relance.Statut = RelanceStatut.Termine;
        }
        else
        {
            // La relance est récurrente et s'est exécutée => on vérifie si c'était la dernière exécution à faire pour mettre à jour le statut
            CronExpression expression = CronExpression.Parse(RelanceHelpers.GetCronFromFrequence(relance));
            DateTime? nextOccurence = expression.GetNextOccurrence(DateTime.UtcNow.AddHours(1));

            if (nextOccurence == null || nextOccurence?.CompareTo(relance.FinDate.DateTime) > 0)
            {
                // La prochaine occurence sera après la date de fin
                relance.Statut = RelanceStatut.Termine;
            }
            else
            {
                if (relance.DebutDate.DateTime.CompareTo(DateTime.Now) > 0)
                {
                    // La date de début n'est pas encore là, c'est une relance qui est en attente
                    relance.Statut = RelanceStatut.Prevu;
                } 
                else
                {
                    relance.Statut = RelanceStatut.EnCours;
                }

                await ScheduleRelanceAsync(relance, nextOccurence!.Value, cancellationToken);
            }
        }

        _ = _mapper.Map(relance, entity);

        return _mapper.Map<Relance>(entity);

    }

    public async Task<Relance> FollowingFailureExecutionAsync(Relance relance, CancellationToken cancellationToken)
    {
        RelanceEntity? entity = await _context.Relances.FindAsync([relance.ModuleId], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette relance n'existe pas.");
        }

        entity.Statut = RelanceStatutEnum.Echoue;

        return _mapper.Map<Relance>(entity);
    }

    private async Task<LienHangfireRelance> ScheduleRelanceAsync(Relance relance, DateTime date, CancellationToken cancellationToken = default)
    {
        try
        {
            string hangfireId = _hangfireService.RegisterScheduledJob<HangfireExecuteur>(
                    x => x.ExecuteRelance
                    (
                        relance.ModuleId,
                        default),
                    date.AddMinutes(1));

            LienHangfireRelance lien = new LienHangfireRelance(){
                ModuleId = relance.ModuleId,
                HangfireId = hangfireId,
                DateExecution = date
            };

            LienHangfireRelanceEntity entity = _mapper.Map<LienHangfireRelanceEntity>(lien);

            _ = await _context.LiensHangfireRelances.AddAsync(entity, cancellationToken);

            return _mapper.Map<LienHangfireRelance>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la programmation de la relance.", ex);
        }
    }

    private bool SuppressionRelanceHangfire(Guid idModule)
    {
        string? hangfireId = _liensHangfireRelancesService.RecupererDernierHangfireIdAsync(idModule);

        bool hangfireTacheSupprimee = false; 

        if (hangfireId != null)
        {
            _hangfireService.RemoveScheduledJob(hangfireId);
            if (_hangfireService.GetJobStateById(hangfireId) == "Deleted")
            {
                hangfireTacheSupprimee = true;
            }
        }
            
        if (!hangfireTacheSupprimee)
        {
            throw new ArgumentException(
                "La relance n'a pas bien été supprimée dans hangfire.");
        }

        return hangfireTacheSupprimee;
    }
}
