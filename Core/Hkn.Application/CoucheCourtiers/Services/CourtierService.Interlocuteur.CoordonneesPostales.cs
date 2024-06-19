using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<InterlocuteurCoordonneesPostales> AddInterlocuteurCoordonneesPostalesAsync(InterlocuteurCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? interlocuteurEntity = await _context.Interlocuteurs.FindAsync([coordonnees.InterlocuteurId], cancellationToken: cancellationToken);

            if (interlocuteurEntity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            InterlocuteurCoordonneesPostalesEntity coordonneesEntity = _mapper.Map<InterlocuteurCoordonneesPostalesEntity>(coordonnees);
            _ = await _context.InterlocuteurCoordonneesPostales.AddAsync(coordonneesEntity, cancellationToken);

            return _mapper.Map<InterlocuteurCoordonneesPostales>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout des coordonnées postales à l'interlocuteur.", ex);
        }
    }

    public async Task<InterlocuteurCoordonneesPostales> UpdateInterlocuteurCoordonneesPostalesAsync(InterlocuteurCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurCoordonneesPostalesEntity? entity = await _context.InterlocuteurCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales ont été supprimées.");
            }

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales ont été désactivées.");
            }

            _ = _mapper.Map(coordonnees, entity);

            return _mapper.Map<InterlocuteurCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour des coordonnées postales.", ex);
        }
    }

    public async Task<InterlocuteurCoordonneesPostales> SoftDeleteInterlocuteurCoordonneesPostalesAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurCoordonneesPostalesEntity? entity = await _context.InterlocuteurCoordonneesPostales.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales ont déjà été supprimées.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.InterlocuteurCoordonneesPostales.Remove(entity);

            return _mapper.Map<InterlocuteurCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression des coordonnees postales.", ex);
        }
    }

    public async Task<InterlocuteurCoordonneesPostales> SoftRestoreInterlocuteurCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurCoordonneesPostalesEntity? coordonneesEntity = await _context.InterlocuteurCoordonneesPostales.FindAsync([id], cancellationToken: cancellationToken);

            if (coordonneesEntity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            if (!coordonneesEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'ont pas été supprimées.");
            }

            coordonneesEntity.EstSupprime = false;
            coordonneesEntity.SuppressionDate = null;
            coordonneesEntity.SuppressionToken = null;

            return _mapper.Map<InterlocuteurCoordonneesPostales>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution des coordonnees postales.", ex);
        }
    }

    public async Task<InterlocuteurCoordonneesPostales> DeactivateInterlocuteurCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurCoordonneesPostalesEntity? entity = await _context.InterlocuteurCoordonneesPostales.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales ont déjà été désactivées.");
            }

            entity.EstActif = false;
            entity.FinDate = DateTime.Now;

            return _mapper.Map<InterlocuteurCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la désactivation des coordonnees postales.", ex);
        }
    }

    public async Task<InterlocuteurCoordonneesPostales> ReactivateInterlocuteurCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurCoordonneesPostalesEntity? entity = await _context.InterlocuteurCoordonneesPostales.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales ont déjà été supprimées.");
            }

            if (entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees postales n'ont pas été désactivées.");
            }

            entity.EstActif = true;
            entity.FinDate = null;
            // TODO : faut-il remettre une nouvelle debutDate à chaque réactivation ou conserver l'ancienne? 
            // Quid de l'ajout de coordonnées qui passe par cette fonciton (initialisation de DebutDate si on le fait pas ici)
            entity.DebutDate = DateTime.Now;

            return _mapper.Map<InterlocuteurCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la réactivation des coordonnees postales.", ex);
        }
    }

    public async Task<InterlocuteurCoordonneesPostales> GetInterlocuteurCoordonneesPostalesByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurCoordonneesPostalesEntity? entity = await _context.InterlocuteurCoordonneesPostales.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales n'existent pas.");
            }

            return _mapper.Map<InterlocuteurCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des coordonnées postales par leur Id.", ex);
        }
    }
}
