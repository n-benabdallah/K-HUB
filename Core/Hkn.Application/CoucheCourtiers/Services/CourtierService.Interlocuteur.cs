using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Enums;
using Hkn.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Interlocuteur> CreateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity entity = _mapper.Map<InterlocuteurEntity>(interlocuteur);

            _ = await _context.Interlocuteurs.AddAsync(entity, cancellationToken);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la création de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> UpdateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.FindAsync([interlocuteur.Id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet interlocuteur a été supprimée.");
            }

            _ = _mapper.Map(interlocuteur, entity);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la mise à jour de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> SoftDeleteInterlocuteurAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            if (entity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet interlocuteur a déjà été supprimée.");
            }

            entity.SuppressionToken = suppressionToken;

            _ = _context.Interlocuteurs.Remove(entity);

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la suppression de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> SoftRestoreInterlocuteurAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? interlocuteurEntity = await _context.Interlocuteurs.FindAsync([id], cancellationToken: cancellationToken);

            if (interlocuteurEntity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            if (!interlocuteurEntity.EstSupprime)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'a pas été supprimée.");
            }

            interlocuteurEntity.EstSupprime = false;
            interlocuteurEntity.SuppressionDate = null;
            interlocuteurEntity.SuppressionToken = null;

            return _mapper.Map<Interlocuteur>(interlocuteurEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la restitution de l'interlocuteur.", ex);
        }
    }

    public async Task<Interlocuteur> GetInterlocuteurByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cet interlocuteur n'existe pas.");
            }

            return _mapper.Map<Interlocuteur>(entity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération de l'interlocuteur par son Id.", ex);
        }
    }

    public async Task<List<Interlocuteur>> FilterInterlocuteursAsync(InterlocuteurFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<InterlocuteurEntity> query = _context.Interlocuteurs.AsNoTracking().Where(x => true);

            if (filtre.AgenceId != null)
                query = query.Where(x => x.AgenceId == filtre.AgenceId);
            if (filtre.Prenom != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x.Prenom) && x.Prenom == filtre.Prenom);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);
            if (filtre.SuppressionToken != null)
                query = query.Where(x => x.SuppressionToken == filtre.SuppressionToken);

            if (filtre.Statut != null)
                query = query.Where(x => x.Statut == _mapper.Map<InterlocuteurStatutEnum>(filtre.Statut));
            if (filtre.Role != null)
                query = query.Where(x => x.Role == _mapper.Map<InterlocuteurRoleEnum>(filtre.Role));
            if (filtre.Civilite != null)
                query = query.Where(x => x.Civilite == _mapper.Map<InterlocuteurCiviliteEnum>(filtre.Civilite));
            
            if (filtre.CreationUserId != null)
                query = query.Where(x => x.CreationUserId == filtre.CreationUserId);
            if (filtre.ModificationUserId != null)
                query = query.Where(x => x.ModificationUserId == filtre.ModificationUserId);
            if (filtre.SuppressionUserId != null)
                query = query.Where(x => x.SuppressionUserId == filtre.SuppressionUserId);

            if (filtre.CreationDate != null)
                query = query.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.ModificationDate != null)
                query = query.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date);
            if (filtre.SuppressionDate != null)
                query = query.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date);

            if (filtre.Nom != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x.Nom) && EF.Functions.Like(x.Nom, $"%{filtre.Nom}%"));

            if (filtre.EmailFiltre != null)
            {
                query = FilterEmails(query, filtre.EmailFiltre);
            }

            if (filtre.TelephoneFiltre != null)
            {
                query = FilterTelephones(query, filtre.TelephoneFiltre);
            }

            if (filtre.CoordonneesPostalesFiltre != null)
            {
                query = FilterCoordonneesPostales(query, filtre.CoordonneesPostalesFiltre);
            }

            List<InterlocuteurEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Interlocuteur>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des interlocuteurs.", ex);
        }
    }

    private IQueryable<InterlocuteurEntity> FilterEmails(IQueryable<InterlocuteurEntity> queryInterlocuteurs, InterlocuteurEmailFiltre filtre)
    {
        queryInterlocuteurs = queryInterlocuteurs.Include(x => x.Emails); // TODO : a tester de l'enlever et verifier si fonctionne
        queryInterlocuteurs = queryInterlocuteurs.Where(x => x.Emails!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.InterlocuteurId == null || e.InterlocuteurId == filtre.InterlocuteurId)
                && (filtre.AdresseMail == null || e.AdresseMail == filtre.AdresseMail)
                && (filtre.Fonction == null || e.Fonction == _mapper.Map<EmailFonctionEnum>(filtre.Fonction))
                && (filtre.CreationUserId == null || (filtre.CreationUserId != null && e.CreationUserId == filtre.CreationUserId))
                && (filtre.ModificationUserId == null || (filtre.ModificationUserId != null && e.ModificationUserId == filtre.ModificationUserId))
                && (filtre.SuppressionUserId == null || (filtre.SuppressionUserId != null && e.SuppressionUserId == filtre.SuppressionUserId))
                && (filtre.CreationDate == null || e.CreationDate.Date == filtre.CreationDate.Value.Date)
                && (filtre.ModificationDate == null || e.ModificationDate.Date == filtre.ModificationDate.Value.Date)
                && (filtre.SuppressionDate == null || (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date))
                && (filtre.Libelle == null || EF.Functions.Like(e.Libelle, $"%{filtre.Libelle}%")))
                ? true
                : false
        ));

        return queryInterlocuteurs;
    }

    private IQueryable<InterlocuteurEntity> FilterTelephones(IQueryable<InterlocuteurEntity> queryInterlocuteurs, InterlocuteurTelephoneFiltre filtre)
    {
        queryInterlocuteurs = queryInterlocuteurs.Include(x => x.Telephones);
        queryInterlocuteurs = queryInterlocuteurs.Where(x => x.Telephones!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.InterlocuteurId == null || e.InterlocuteurId == filtre.InterlocuteurId)
                && (filtre.NumeroTelephone == null || e.NumeroTelephone == filtre.NumeroTelephone)
                && (filtre.Fonction == null || e.Fonction == _mapper.Map<TelephoneFonctionEnum>(filtre.Fonction))
                && (filtre.CreationUserId == null || e.CreationUserId == filtre.CreationUserId)
                && (filtre.ModificationUserId == null || e.ModificationUserId == filtre.ModificationUserId)
                && (filtre.SuppressionUserId == null || e.SuppressionUserId == filtre.SuppressionUserId)
                && (filtre.CreationDate == null || e.CreationDate.Date == filtre.CreationDate.Value.Date)
                && (filtre.ModificationDate == null || e.ModificationDate.Date == filtre.ModificationDate.Value.Date)
                && (filtre.SuppressionDate == null || (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date))
                && (filtre.Libelle == null || EF.Functions.Like(e.Libelle, $"%{filtre.Libelle}%")))
                ? true
                : false
        ));

        return queryInterlocuteurs;
    }

    private IQueryable<InterlocuteurEntity> FilterCoordonneesPostales(IQueryable<InterlocuteurEntity> queryInterlocuteurs, InterlocuteurCoordonneesPostalesFiltre filtre)
    {
        queryInterlocuteurs = queryInterlocuteurs.Include(x => x.CoordonneesPostales);
        queryInterlocuteurs = queryInterlocuteurs.Where(x => x.CoordonneesPostales!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.InclureNonActif == true || e.EstActif == true)
                && (filtre.InterlocuteurId == null || e.InterlocuteurId == filtre.InterlocuteurId)
                && (filtre.Type == null || e.Type == _mapper.Map<CoordonneesPostalesTypeEnum>(filtre.Type))
                && (filtre.NumeroVoie == null || e.NumeroVoie == filtre.NumeroVoie)
                && (filtre.Bis == null || e.Bis == filtre.Bis)
                && (filtre.TypeVoie == null || e.TypeVoie == filtre.TypeVoie)
                && (filtre.CodeCommune == null || e.CodeCommune == filtre.CodeCommune)
                && (filtre.CodePostal == null || e.CodePostal == filtre.CodePostal)
                && (filtre.Cedex == null || e.Cedex == filtre.Cedex)
                && (filtre.CodePaysEtranger == null || e.CodePaysEtranger == filtre.CodePaysEtranger)
                && (filtre.Latitude == null || e.Latitude == filtre.Latitude)
                && (filtre.Longitude == null || e.Longitude == filtre.Longitude)
                && (filtre.CreationUserId == null || e.CreationUserId == filtre.CreationUserId)
                && (filtre.ModificationUserId == null || e.ModificationUserId == filtre.ModificationUserId)
                && (filtre.SuppressionUserId == null || e.SuppressionUserId == filtre.SuppressionUserId)
                && (filtre.CreationDate == null || e.CreationDate.Date == filtre.CreationDate.Value.Date)
                && (filtre.ModificationDate == null || e.ModificationDate.Date == filtre.ModificationDate.Value.Date)
                && (filtre.SuppressionDate == null || (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date))
                && (filtre.DebutDate == null || e.DebutDate >= filtre.DebutDate.Value.Date)
                && (filtre.FinDate == null || e.FinDate <= filtre.FinDate.Value.Date)
                && (filtre.Adresse == null || EF.Functions.Like(e.Adresse, $"%{filtre.Adresse}%"))
                && (filtre.LibelleVoie == null || EF.Functions.Like(e.LibelleVoie, $"%{filtre.LibelleVoie}%"))
                && (filtre.LibelleCommune == null || EF.Functions.Like(e.LibelleCommune, $"%{filtre.LibelleCommune}%"))
                && (filtre.ComplementAdresse == null || EF.Functions.Like(e.ComplementAdresse, $"%{filtre.ComplementAdresse}%")))
                ? true
                : false
        ));

        return queryInterlocuteurs;
    }

    public async Task<Guid?> GetInterlocuteurSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            InterlocuteurEntity? entity = await _context.Interlocuteurs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette interlocuteur n'existe pas.");
            }

            return entity.SuppressionToken;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du token de suppression de l'interlocuteur.", ex);
        }
    }
}
