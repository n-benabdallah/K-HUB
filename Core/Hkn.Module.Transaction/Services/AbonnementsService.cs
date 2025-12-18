using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Models;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Transactions.Services;

public class AbonnementsService : IAbonnementsService
{
    private readonly ILogger<AbonnementsService> _logger;
    private readonly ISystempayService _systempayService;
    private readonly ICBInfosService _cbInfosService;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public AbonnementsService(
        ILogger<AbonnementsService> logger,
        ISystempayService systempayService,
        ICBInfosService cbInfosService,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _systempayService = systempayService;
        _cbInfosService = cbInfosService;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Abonnement> CreateAbonnementAsync(Abonnement abonnement, CancellationToken cancellationToken = default)
    {
        try
        {
            AbonnementEntity entity = _mapper.Map<AbonnementEntity>(abonnement);
            _ = await _context.Abonnements.AddAsync(entity, cancellationToken);

            Abonnement abonnementCree = _mapper.Map<Abonnement>(entity);
            
            return abonnementCree;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'abonnement", ex);
        }
    }

    public async Task<Abonnement> GetAbonnementByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AbonnementEntity? entity = await _context.Abonnements.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet abonnement n'existe pas.");
            }

            return _mapper.Map<Abonnement>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du mandat par son Id.", ex);
        }
    }

    public async Task<Abonnement> UpdateAbonnementAsync(Abonnement abonnement, CancellationToken cancellationToken = default)
    {
        try
        {
            AbonnementEntity? entity = await _context.Abonnements.FindAsync([abonnement.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet abonnement n'existe pas.");
            }

            if (entity.EstActif == false)
            {
                throw new ArgumentException(
                    "Cet abonnement n'est plus actif.");
            }

            _ = _mapper.Map(abonnement, entity);

            return _mapper.Map<Abonnement>(entity);
        }
        catch(Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'abonnement.", ex);
        }
    }

    public async Task<Abonnement> UpdateSubscriptionAsync(Abonnement abonnement, CancellationToken cancellationToken = default)
    {
        try
        {
            AbonnementEntity? entity = await _context.Abonnements.FindAsync([abonnement.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet abonnement n'existe pas.");
            }

            if (entity.EstActif == false)
            {
                throw new ArgumentException(
                    "Cet abonnement n'est plus actif.");
            }

            _ = _mapper.Map(abonnement, entity);

            if (abonnement.CBInfosId == null)
            {
                throw new ArgumentException(
                    "Cet abonnement n'a pas d'alias");
            }

            CBInfos cbInfos = await _cbInfosService.GetCBInfosByIdAsync((Guid)abonnement.CBInfosId, cancellationToken);

            LienSystempayAbonnement lien = await _systempayService.UpdateSubscription(abonnement, cbInfos.Alias, cancellationToken);

            LienSystempayAbonnementEntity lienEntity = _mapper.Map<LienSystempayAbonnementEntity>(lien);

            _ = await _context.LiensSystempayAbonnements.AddAsync(lienEntity, cancellationToken);

            return _mapper.Map<Abonnement>(entity);
        }
        catch(Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'abonnement.", ex);
        }
    }

    public async Task<Abonnement> StartAbonnementAsync(Abonnement abonnement, CancellationToken cancellationToken = default)
    {
        try
        {
            if (abonnement.EstActif == false)
            {
                throw new ArgumentException(
                    "Cet abonnement n'est plus actif.");
            }

            if (abonnement.CBInfosId == null)
            {
                throw new ArgumentException(
                    "Cet abonnement ne possède pas d'infos cb");
            }

            CBInfos cbInfos = await _cbInfosService.GetCBInfosByIdAsync((Guid)abonnement.CBInfosId, cancellationToken);

            LienSystempayAbonnement lien = await _systempayService.CreateSubscription(abonnement, cbInfos.Alias, cancellationToken);

            LienSystempayAbonnementEntity lienEntity = _mapper.Map<LienSystempayAbonnementEntity>(lien);

            _ = await _context.LiensSystempayAbonnements.AddAsync(lienEntity, cancellationToken);

            return abonnement;
        }
        catch(Exception ex)
        {
            throw new Exception("Erreur lors du démarrage de l'abonnement", ex);
        }
    }

    public async Task<Abonnement> CancelAbonnementAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AbonnementEntity? entity = await _context.Abonnements.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet abonnement n'existe pas.");
            }

            if (entity.EstActif == false)
            {
                throw new ArgumentException(
                    "Cet abonnement n'est déjà plus actif.");
            }
            
            entity.EstActif = false; // TODO : mettre à jour la date de fin ? ça ecrasrait la date de fin initialement prévue

            _ = await _systempayService.CancelSubscription(id, cancellationToken);

            return _mapper.Map<Abonnement>(entity);
        }
        catch(Exception ex)
        {
            throw new Exception("Erreur lors de l'annulation de l'abonnement", ex);
        }
    }
}