using AutoMapper;
using Cronos;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Infrastructure.Hangfire;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;
using Hkn.Module.Relances.Helpers;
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

    public RelancesService(
        ILogger<RelancesService> logger,
        IHokenDbContext context,
        IMapper mapper,
        IHangfireService hangfireService
        )
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _hangfireService = hangfireService;
    }

    public async Task<Relance> CreateRelanceAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        try
        {
            if(relance == null)
                throw new ArgumentNullException(nameof(relance));
            if (relance.DebutDate == null)
                throw new ArgumentNullException(nameof(relance.DebutDate));

            RelanceEntity entity = _mapper.Map<RelanceEntity>(relance);

            _ = await _context.Relances.AddAsync(entity, cancellationToken);

            Relance relanceCree = _mapper.Map<Relance>(entity);
            if (entity.Frequence == RelanceFrequenceEnum.UniqueImmediat)
            {
                _ = await ScheduleRelance(relanceCree, DateTime.Now, cancellationToken);
            } 
            else
            {
                _ = await ScheduleRelance(relanceCree, relance.DebutDate.Value.DateTime, cancellationToken);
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
            // Ne pas gérer la suppression du lien ici
            LienRelanceEntity? lienEntity = await _context.LiensRelances.FindAsync([relance.Id], cancellationToken: cancellationToken);

            if (relanceEntity == null || lienEntity == null)
            {
                throw new ArgumentException(
                    "Cette relance n'existe pas.");
            }

            if (relanceEntity.EstSupprime || lienEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette relance a déjà été supprimée.");
            }

            _ = _context.Relances.Remove(relanceEntity);
            _ = _context.LiensRelances.Remove(lienEntity);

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

            // Automatiser une relance
            if (relance.EstAutomatique && !entity.EstAutomatique && entity.DebutDate == null && relance.DebutDate == null)
            {
                throw new ArgumentException(
                    "Il faut une date de début pour automatiser une relance.");
            }

            _ = _mapper.Map(relance, entity);

            return _mapper.Map<Relance>(relance);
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
            List<RelanceEntity> liste = await _context.Relances.ToListAsync();

            if (filtre != null)
            {
                if (filtre.Statut != null)
                    liste = liste.Where(x => x.Statut == _mapper.Map<RelanceStatutEnum>(filtre.Statut)).ToList();
                if (filtre.Type != null)
                    liste = liste.Where(x => x.Type == _mapper.Map<RelanceTypeEnum>(filtre.Type)).ToList();
                if (filtre.Frequence != null)
                    liste = liste.Where(x => x.Frequence == _mapper.Map<RelanceFrequenceEnum>(filtre.Frequence)).ToList();
                if (filtre.Methode != null)
                    liste = liste.Where(x => x.Methode == _mapper.Map<RelanceMethodeEnum>(filtre.Methode)).ToList();
                if (filtre.Message != null)
                    liste = liste.Where(x => x.Message != null && x.Message.Contains(filtre.Message, StringComparison.CurrentCultureIgnoreCase)).ToList();
                if (filtre.EstAutomatique != null)
                    liste = liste.Where(x => x.EstAutomatique == filtre.EstAutomatique).ToList();
                if (filtre.InclureSupprime is null or false)
                    liste = liste.Where(x => x.EstSupprime == false).ToList();
                if (filtre.CreationDate != null)
                    liste = liste.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date).ToList();
                if (filtre.ModificationDate != null)
                    liste = liste.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date).ToList();
                if (filtre.SuppressionDate != null)
                    liste = liste.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date).ToList();
                if (filtre.DebutDate != null)
                    liste = liste.Where(x => x.DebutDate.HasValue && x.DebutDate.Value.Date == filtre.DebutDate.Value.Date).ToList();
                if (filtre.FinDate != null)
                    liste = liste.Where(x => x.FinDate.Date == filtre.FinDate.Value.Date).ToList();
            }

            return _mapper.Map<List<Relance>>(liste);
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
            List<RelanceEntity> liste = await _context.Relances.Where(i => ids.Contains(i.ApplicationId)).ToListAsync();
            return _mapper.Map<List<Relance>>(liste);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de relances à partir de leur Id.", ex);
        }
    }

    public async Task<Relance> LaunchRelanceAsync (Relance relance, CancellationToken cancellationToken = default)
    {
        RelanceEntity? entity = await _context.Relances.FindAsync([relance.ModuleId], cancellationToken: cancellationToken);
        try
        {
            int quoiFaire = PrecedingExecutionAsync(relance, cancellationToken);
            if (quoiFaire == 1)
            {
                await ExecuteRelanceAsync(relance, cancellationToken);
            } 
            else if (quoiFaire == -1)
            {
                throw new Exception("La relance ne peut pas être exécutée.");
            }

            Relance nouvelleRelance = await FollowingSuccessfulExecutionAsync(relance, cancellationToken);
            _ = _mapper.Map(nouvelleRelance, entity);
        }
        catch (Exception ex)
        {
            _ = FollowingFailureExecutionAsync(relance, cancellationToken);
            throw new Exception("Erreur lors de la récupération de la liste de relances à partir de leur Id.", ex);
        }

        return _mapper.Map<Relance>(entity);
    }

    private int PrecedingExecutionAsync(Relance relance, CancellationToken cancellationToken = default)
    {
        if (relance == null || !relance.EstAutomatique)
            return -1;

        // Relance unique à executer une fois immédiatement
        if (relance.Frequence == RelanceFrequence.UniqueImmediat && relance.Statut == RelanceStatut.Cree)
        {
            return 1;
        }

        // Relance unique à executer une fois dans un certain temps
        if (relance.Frequence == RelanceFrequence.UniqueProgramme)
        {
            if (relance.Statut == RelanceStatut.Cree)
            {
                return 0;
            } 
            else if (relance.Statut == RelanceStatut.Prevu
                    && relance.DebutDate != null 
                    && relance.DebutDate.Value.DateTime.CompareTo(DateTime.Now) <= 0)
            {
                return 1;
            }
        }

        // Relance récurrente 
        if (relance.Frequence != RelanceFrequence.UniqueImmediat 
            && relance.Frequence != RelanceFrequence.UniqueProgramme
            && relance.Statut != RelanceStatut.Annule
            && relance.Statut != RelanceStatut.Termine)
        { 
            if (relance.DebutDate != null && relance.DebutDate.Value.DateTime.CompareTo(DateTime.Now) <= 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        return -1;
    }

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

        if(relance.DebutDate == null)
        {
            throw new ArgumentNullException(nameof(relance.DebutDate));
        }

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
                if (relance.DebutDate.Value.DateTime.CompareTo(DateTime.Now) > 0)
                {
                    // La date de début n'est pas encore là, c'est une relance qui est en attente
                    relance.Statut = RelanceStatut.Prevu;
                } 
                else
                {
                    relance.Statut = RelanceStatut.EnCours;
                }

                await ScheduleRelance(relance, nextOccurence!.Value, cancellationToken);
            }
        }

        _ = _mapper.Map(relance, entity);

        return _mapper.Map<Relance>(relance);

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

    public async Task<LienHangfireRelanceEntity> ScheduleRelance (Relance relance, DateTime date, CancellationToken cancellationToken = default)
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

            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la programmation de la relance.", ex);
        }
    }
}
