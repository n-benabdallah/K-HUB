using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            // TODO : à supprimer
            agence.CoordonneesBancairesIds = new List<Guid>();
            agence.CoordonneesPostalesIds = new List<Guid>();
            //agence.EmailsIds = new List<Guid>();
            agence.TelephonesIds = new List<Guid>();
            agence.MomentsClesIds = new List<Guid>();
            agence.Groupements_AgencesIds = new List<Guid>();

            AgenceEntity entity = _mapper.Map<AgenceEntity>(agence);
            _ = await _context.Agences.AddAsync(entity, cancellationToken);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'agence.", ex);
        }
    }

    public async Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([agence.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence a été supprimée.");
            }

            _ = _mapper.Map(agence, entity);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'agence.", ex);
        }
    }

    public async Task<Agence> DeleteAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([agence.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence a déjà été supprimée.");
            }

            _ = _context.Agences.Remove(entity);

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'agence.", ex);
        }
    }

    public async Task<Agence> RestoreAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agence.Id], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            if (!agenceEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette agence n'a pas été supprimée.");
            }

            agenceEntity.EstSupprime = false;
            agenceEntity.SuppressionDate = null;

            return _mapper.Map<Agence>(agenceEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de l'agence.", ex);
        }
    }

    public async Task<Agence> GetAgenceIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([id], cancellationToken: cancellationToken);
            //.Include(a => a.Emails)
            //.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            return _mapper.Map<Agence>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'agence par son Id.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> AddCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceCoordonneesBancairesEntity coordonneesEntity = _mapper.Map<AgenceCoordonneesBancairesEntity>(coordonnees);
            _ = await _context.AgenceCoordonneesBancaires.AddAsync(coordonneesEntity, cancellationToken);

            if(agenceEntity.CoordonneesBancairesIds != null)
            {
                agenceEntity.CoordonneesBancairesIds.Add(coordonneesEntity.Id);
            }

            return _mapper.Map<AgenceCoordonneesBancaires>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout des coordonnées bancaires à l'agence.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> UpdateCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnées bancaires ont été supprimées.");
            }

            _ = _mapper.Map(coordonnees, entity);

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour des coordonnées bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> DeleteCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont déjà été supprimées.");
            }

            _ = _context.AgenceCoordonneesBancaires.Remove(entity);

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> RestoreCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? coordonneesEntity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (coordonneesEntity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (!coordonneesEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'ont pas été supprimées.");
            }

            coordonneesEntity.EstSupprime = false;
            coordonneesEntity.SuppressionDate = null;

            return _mapper.Map<AgenceCoordonneesBancaires>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> RemoveCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont déjà été supprimées.");
            }

            if (!entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont déjà été désactivées.");
            }

            entity.EstActif = false;
            entity.FinDate = DateTime.UtcNow;

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la désactivation des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> ReplaceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'existent pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires ont été supprimées.");
            }

            if (entity.EstActif)
            {
                throw new ArgumentException(
                    "Ces coordonnees bancaires n'ont pas été désactivées.");
            }

            entity.EstActif = true;
            entity.FinDate = null;

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la réactivation des coordonnees bancaires.", ex);
        }
    }

    public async Task<AgenceCoordonneesBancaires> GetCoordonneesBancairesIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesBancairesEntity? entity = await _context.AgenceCoordonneesBancaires.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées bancaires n'existent pas.");
            }

            return _mapper.Map<AgenceCoordonneesBancaires>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des coordonnées bancaires par leur Id.", ex);
        }
    }

    public async Task<List<AgenceCoordonneesBancaires>> ListCoordonneesBancairesIdsAsync(List<Guid>? ids, CancellationToken cancellationToken = default)
    {
        try
        {
            if (ids == null)
            {
                return new List<AgenceCoordonneesBancaires>();
            }

            List<AgenceCoordonneesBancairesEntity> listeEntity = await _context.AgenceCoordonneesBancaires.Where(i => ids.Contains(i.Id)).ToListAsync();
            return _mapper.Map<List<AgenceCoordonneesBancaires>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de coordonnées bancaires à partir de leur Id.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> AddCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceCoordonneesPostalesEntity coordonneesEntity = _mapper.Map<AgenceCoordonneesPostalesEntity>(coordonnees);
            _ = await _context.AgenceCoordonneesPostales.AddAsync(coordonneesEntity, cancellationToken);

            if (agenceEntity.CoordonneesPostalesIds != null)
            {
                agenceEntity.CoordonneesPostalesIds.Add(coordonneesEntity.Id);
            }

            return _mapper.Map<AgenceCoordonneesPostales>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout des coordonnées postales à l'agence.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> UpdateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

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

            _ = _mapper.Map(coordonnees, entity);

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour des coordonnées postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> DeleteCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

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

            _ = _context.AgenceCoordonneesPostales.Remove(entity);

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression des coordonnees postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> RestoreCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? coordonneesEntity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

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

            return _mapper.Map<AgenceCoordonneesPostales>(coordonneesEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution des coordonnees postales.", ex);
        }
    }
    
    public async Task<AgenceCoordonneesPostales> RemoveCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
        {
            try
            {
                AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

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

                if (!entity.EstActif)
                {
                    throw new ArgumentException(
                        "Ces coordonnees postales ont déjà été désactivées.");
                }

                entity.EstActif = false;
                entity.FinDate = DateTime.UtcNow;

                return _mapper.Map<AgenceCoordonneesPostales>(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la désactivation des coordonnees postales.", ex);
            }
        }

    public async Task<AgenceCoordonneesPostales> ReplaceCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([coordonnees.Id], cancellationToken: cancellationToken);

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

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la réactivation des coordonnees postales.", ex);
        }
    }

    public async Task<AgenceCoordonneesPostales> GetCoordonneesPostalesIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCoordonneesPostalesEntity? entity = await _context.AgenceCoordonneesPostales.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ces coordonnées postales n'existent pas.");
            }

            return _mapper.Map<AgenceCoordonneesPostales>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des coordonnées postales par leur Id.", ex);
        }
    }

    public async Task<List<AgenceCoordonneesPostales>> ListCoordonneesPostalesIdsAsync(List<Guid>? ids, CancellationToken cancellationToken = default)
    {
        try
        {
            if (ids == null)
            {
                return new List<AgenceCoordonneesPostales>();
            }

            List<AgenceCoordonneesPostalesEntity> listeEntity = await _context.AgenceCoordonneesPostales.Where(i => ids.Contains(i.Id)).ToListAsync();
            return _mapper.Map<List<AgenceCoordonneesPostales>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de coordonnées postales  à partir de leur Id.", ex);
        }
    }

    public async Task<AgenceEmail> AddEmailAsync(AgenceEmail email, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceEmailEntity emailEntity = _mapper.Map<AgenceEmailEntity>(email);
            _ = await _context.AgenceEmails.AddAsync(emailEntity, cancellationToken);

            // TODO : à supprimer
            //if (agenceEntity.EmailsIds != null)
            //{
            //    agenceEntity.EmailsIds.Add(emailEntity.Id);
            //}

            return _mapper.Map<AgenceEmail>(emailEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout de l'email à l'agence.", ex);
        }
    }

    public async Task<AgenceEmail> UpdateEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([email.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet email a été supprimé.");
            }

            _ = _mapper.Map(email, entity);

            return _mapper.Map<AgenceEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'Email.", ex);
        }
    }

    public async Task<AgenceEmail> DeleteEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([email.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet email a déjà été supprimé.");
            }

            _ = _context.AgenceEmails.Remove(entity);

            return _mapper.Map<AgenceEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'email.", ex);
        }
    }

    public async Task<AgenceEmail> RestoreEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? emailEntity = await _context.AgenceEmails.FindAsync([email.Id], cancellationToken: cancellationToken);

            if (emailEntity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            if (!emailEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet email n'a pas été supprimé.");
            }

            emailEntity.EstSupprime = false;
            emailEntity.SuppressionDate = null;

            return _mapper.Map<AgenceEmail>(emailEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de l'email.", ex);
        }
    }

    public async Task<AgenceEmail> GetEmailIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEmailEntity? entity = await _context.AgenceEmails.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet email n'existe pas.");
            }

            return _mapper.Map<AgenceEmail>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'email par son Id.", ex);
        }
    }

    // TODO : à modifier en liste emails via agence id
    public async Task<List<AgenceEmail>> ListEmailsIdsAsync(List<Guid>? ids, CancellationToken cancellationToken = default)
    {
        try
        {
            if (ids == null)
            {
                return new List<AgenceEmail>();
            }

            List<AgenceEmailEntity> listeEntity = await _context.AgenceEmails.Where(i => ids.Contains(i.Id)).ToListAsync();
            return _mapper.Map<List<AgenceEmail>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste d'emails à partir de leur Id.", ex);
        }
    }

    public async Task<AgenceTelephone> AddTelephoneAsync(AgenceTelephone telephone, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceTelephoneEntity telephoneEntity = _mapper.Map<AgenceTelephoneEntity>(telephone);
            _ = await _context.AgenceTelephones.AddAsync(telephoneEntity, cancellationToken);

            if (agenceEntity.TelephonesIds != null)
            {
                agenceEntity.TelephonesIds.Add(telephoneEntity.Id);
            }

            return _mapper.Map<AgenceTelephone>(telephoneEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout du téléphone à l'agence.", ex);
        }
    }

    public async Task<AgenceTelephone> UpdateTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? entity = await _context.AgenceTelephones.FindAsync([telephone.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce telephone n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce telephone a été supprimé.");
            }

            _ = _mapper.Map(telephone, entity);

            return _mapper.Map<AgenceTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour du telephone.", ex);
        }
    }

    public async Task<AgenceTelephone> DeleteTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? entity = await _context.AgenceTelephones.FindAsync([telephone.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce telephone n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce telephone a déjà été supprimé.");
            }

            _ = _context.AgenceTelephones.Remove(entity);

            return _mapper.Map<AgenceTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'email.", ex);
        }
    }

    public async Task<AgenceTelephone> RestoreTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? telephoneEntity = await _context.AgenceTelephones.FindAsync([telephone.Id], cancellationToken: cancellationToken);

            if (telephoneEntity == null)
            {
                throw new ArgumentException(
                    "Ce telephone n'existe pas.");
            }

            if (!telephoneEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Ce telephone n'a pas été supprimé.");
            }

            telephoneEntity.EstSupprime = false;
            telephoneEntity.SuppressionDate = null;

            return _mapper.Map<AgenceTelephone>(telephoneEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution du telephone.", ex);
        }
    }

    public async Task<AgenceTelephone> GetTelephoneIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceTelephoneEntity? entity = await _context.AgenceTelephones.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce téléphone n'existe pas.");
            }

            return _mapper.Map<AgenceTelephone>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du téléphone par son Id.", ex);
        }
    }

    public async Task<List<AgenceTelephone>> ListTelephonesIdsAsync(List<Guid>? ids, CancellationToken cancellationToken = default)
    {
        try
        {
            if (ids == null)
            {
                return new List<AgenceTelephone>();
            }

            List<AgenceTelephoneEntity> listeEntity = await _context.AgenceTelephones.Where(i => ids.Contains(i.Id)).ToListAsync();
            return _mapper.Map<List<AgenceTelephone>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la liste de téléphones à partir de leur Id.", ex);
        }
    }

    public async Task<AgenceMomentCle> AddMomentCleAsync(AgenceMomentCle moment, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceMomentCleEntity momentEntity = _mapper.Map<AgenceMomentCleEntity>(moment);
            _ = await _context.AgenceMomentsCles.AddAsync(momentEntity, cancellationToken);

            if (agenceEntity.MomentsClesIds != null)
            {
                agenceEntity.MomentsClesIds.Add(momentEntity.Id);
            }

            return _mapper.Map<AgenceMomentCle>(momentEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout du moment clé à l'agence.", ex);
        }
    }

    public async Task<AgenceMomentCle> DeleteMomentCleAsync(AgenceMomentCle moment, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceMomentCleEntity? entity = await _context.AgenceMomentsCles.FindAsync([moment.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce moment clé n'existe pas.");
            }

            AgenceEntity? agenceEntity = await _context.Agences.FirstOrDefaultAsync(e => e.MomentsClesIds != null && e.MomentsClesIds.Contains(moment.Id));

            _ = _context.AgenceMomentsCles.Remove(entity);

            agenceEntity?.MomentsClesIds?.Remove(moment.Id);

            return _mapper.Map<AgenceMomentCle>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression du moment clé.", ex);
        }
    }

    public async Task<AgenceMomentCle> GetMomentCleIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceMomentCleEntity? entity = await _context.AgenceMomentsCles.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Ce moment clé n'existe pas.");
            }

            return _mapper.Map<AgenceMomentCle>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du moment clé par son Id.", ex);
        }
    }

    public async Task<List<AgenceMomentCle>?> GetMomentsClesAgenceAsync(Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            List<AgenceMomentCleEntity>? entity = await _context.AgenceMomentsCles.Where(e => e.AgenceId == agenceId).ToListAsync();

            if (entity == null)
            {
                return null;
            }

            return _mapper.Map<List<AgenceMomentCle>>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération des moments clés par leur id d'agence.", ex);
        }
    }

    public async Task<AgenceCompagnie> AddCompagnieAsync(AgenceCompagnie compagnie, Guid agenceId, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([agenceId], cancellationToken: cancellationToken);

            if (agenceEntity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            AgenceCompagnieEntity compagnieEntity = _mapper.Map<AgenceCompagnieEntity>(compagnie);
            _ = await _context.AgenceCompagnies.AddAsync(compagnieEntity, cancellationToken);

            agenceEntity.CompagnieId = compagnieEntity.Id;

            return _mapper.Map<AgenceCompagnie>(compagnieEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de l'ajout de la compagnie à l'agence.", ex);
        }
    }

    public async Task<AgenceCompagnie> UpdateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FindAsync([compagnie.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette compagnie a été supprimée.");
            }

            _ = _mapper.Map(compagnie, entity);

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de la compagnie.", ex);
        }
    }

    public async Task<AgenceCompagnie> DeleteCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FindAsync([compagnie.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette compagnie a déjà été supprimée.");
            }

            _ = _context.AgenceCompagnies.Remove(entity);

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de la compagnie.", ex);
        }
    }

    public async Task<AgenceCompagnie> RestoreCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? compagnieEntity = await _context.AgenceCompagnies.FindAsync([compagnie.Id], cancellationToken: cancellationToken);

            if (compagnieEntity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            if (!compagnieEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cette compagnie n'a pas été supprimée.");
            }

            compagnieEntity.EstSupprime = false;
            compagnieEntity.SuppressionDate = null;

            return _mapper.Map<AgenceCompagnie>(compagnieEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de la compagnie.", ex);
        }
    }

    public async Task<AgenceCompagnie> GetCompagnieIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette compagnie n'existe pas.");
            }

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la compagnie par son Id.", ex);
        }
    }

    public async Task<AgenceCompagnie?> GetCompagnieLibelleAsync(string libelle, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceCompagnieEntity? entity = await _context.AgenceCompagnies.FirstOrDefaultAsync(s => s.Libelle == libelle);

            if (entity == null)
            {
                return null;
            }

            return _mapper.Map<AgenceCompagnie>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de la compagnie par son libellé.", ex);
        }
    }
}
