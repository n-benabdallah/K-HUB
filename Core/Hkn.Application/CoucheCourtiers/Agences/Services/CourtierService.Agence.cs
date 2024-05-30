using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
            // TODO : à supprimer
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

    public async Task<Agence> DeleteAgenceAsync(Agence agence, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FirstOrDefaultAsync(a => a.Id == agence.Id, cancellationToken: cancellationToken);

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

            entity.SuppressionToken = suppressionToken;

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
            agenceEntity.SuppressionToken = null;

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
            //.Include(a => a.Telephones)
            //.Include(a => a.CoordonneesBancaires)
            //.Include(a => a.CoordonneesPostales)
            //.Include(a => a.MomentsCles)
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

    public async Task<bool> IsAgenceDeletedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            return entity.EstSupprime;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la vérification de la suppression de l'agence.", ex);
        }
    }

    // TODO : réorganiser l'ordre des filtres du moins gourmand au + gourmand 
    public async Task<List<Agence>> FilterAgencesAsync(AgenceFiltre filtre, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<AgenceEntity> query = _context.Agences.Where(x => true);

            if (filtre.CompagnieId != null)
                query = query.Where(x => x.CompagnieId == filtre.CompagnieId);
            if (filtre.Type != null)
                query = query.Where(x => x.Type == _mapper.Map<AgenceTypeEnum>(filtre.Type));
            if (filtre.RaisonSociale != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x.RaisonSociale) && EF.Functions.Like(x.RaisonSociale, $"%{filtre.RaisonSociale}%"));
            if (filtre.NomCommercial != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x.NomCommercial) && EF.Functions.Like(x.NomCommercial, $"%{filtre.NomCommercial}%"));
            if (filtre.Orias != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x.Orias) && x.Orias == filtre.Orias);
            if (filtre.Siren != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x.Siren) && x.Siren == filtre.Siren);
            if (filtre.Statut != null)
                query = query.Where(x => x.Statut == _mapper.Map<AgenceStatutEnum>(filtre.Statut));
            if (filtre.CapitalSocial != null)
                query = query.Where(x => x.CapitalSocial == filtre.CapitalSocial);
            if (filtre.RCS != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x.RCS) && x.RCS == filtre.RCS);
            if (filtre.CreationDate != null)
                query = query.Where(x => x.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.ModificationDate != null)
                query = query.Where(x => x.ModificationDate.Date == filtre.ModificationDate.Value.Date);
            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x.EstSupprime == false);
            if (filtre.SuppressionDate != null)
                query = query.Where(x => x.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date);
            if (filtre.SuppressionToken != null)
                query = query.Where(x => x.SuppressionToken == filtre.SuppressionToken);
            if (filtre.CreationUserId != null)
                query = query.Where(x => x.CreationUserId == filtre.CreationUserId);
            if (filtre.ModificationUserId != null)
                query = query.Where(x => x.ModificationUserId == filtre.ModificationUserId);
            if (filtre.SuppressionUserId != null)
                query = query.Where(x => x.SuppressionUserId == filtre.SuppressionUserId);

            if (filtre.EmailFiltre != null)
            {
                query = FilterEmails(query, filtre.EmailFiltre);
            }

            if (filtre.TelephoneFiltre != null)
            {
                query = FilterTelephones(query, filtre.TelephoneFiltre);
            }

            if (filtre.CoordonneesBancairesFiltre != null)
            {
                query = FilterCoordonneesBancaires(query, filtre.CoordonneesBancairesFiltre);
            }

            if (filtre.CoordonneesPostalesFiltre != null)
            {
                query = FilterCoordonneesPostales(query, filtre.CoordonneesPostalesFiltre);
            }

            if (filtre.MomentCleFiltre != null)
            {
                query = FilterMomentsCles(query, filtre.MomentCleFiltre);
            }

            List<AgenceEntity> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Agence>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des agences.", ex);
        }
    }

    private IQueryable<AgenceEntity> FilterEmails(IQueryable<AgenceEntity> queryAgences, AgenceEmailFiltre filtre)
    {
        queryAgences = queryAgences.Include(x => x.Emails);
        queryAgences = queryAgences.Where(x => x.Emails!.Any(e =>
                ((filtre.AgenceId == null || (filtre.AgenceId != null && e.AgenceId == filtre.AgenceId))
                && (filtre.Libelle == null || (filtre.Libelle != null && EF.Functions.Like(e.Libelle, $"%{filtre.Libelle}%")))
                && (filtre.AdresseMail == null || (filtre.AdresseMail != null && e.AdresseMail == filtre.AdresseMail))
                && (filtre.Fonction == null || (filtre.Fonction != null && e.Fonction == _mapper.Map<EmailFonctionEnum>(filtre.Fonction)))
                && (filtre.CreationDate == null || (filtre.CreationDate != null && e.CreationDate.Date == filtre.CreationDate.Value.Date))
                && (filtre.ModificationDate == null || (filtre.ModificationDate != null && e.ModificationDate.Date == filtre.ModificationDate.Value.Date))
                && (filtre.InclureSupprime == true || ((filtre.InclureSupprime == null || filtre.InclureSupprime == false) && e.EstSupprime == false))
                && (filtre.SuppressionDate == null || (filtre.SuppressionDate != null && (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date)))
                && (filtre.SuppressionToken == null || (filtre.SuppressionToken != null && e.SuppressionToken == filtre.SuppressionToken))
                && (filtre.CreationUserId == null || (filtre.CreationUserId != null && e.CreationUserId == filtre.CreationUserId))
                && (filtre.ModificationUserId == null || (filtre.ModificationUserId != null && e.ModificationUserId == filtre.ModificationUserId))
                && (filtre.SuppressionUserId == null || (filtre.SuppressionUserId != null && e.SuppressionUserId == filtre.SuppressionUserId)))
                ? true
                : false
        ));
        //queryAgences = queryAgences.Where(x => x.Emails!.Any(e => ValidateFilter(e, filtre)));
        //queryAgences = queryAgences.Where(x => x.Emails!.Any(e => !string.IsNullOrWhiteSpace(e.AdresseMail) && e.AdresseMail.ToLower() == filtre.AdresseMail.ToLower()));

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterTelephones(IQueryable<AgenceEntity> queryAgences, AgenceTelephoneFiltre filtre)
    {
        queryAgences = queryAgences.Include(x => x.Telephones);
        queryAgences = queryAgences.Where(x => x.Telephones!.Any(e =>
                ((filtre.AgenceId == null || (filtre.AgenceId != null && e.AgenceId == filtre.AgenceId))
                && (filtre.Libelle == null || (filtre.Libelle != null && EF.Functions.Like(e.Libelle, $"%{filtre.Libelle}%")))
                && (filtre.NumeroTelephone == null || (filtre.NumeroTelephone != null && e.NumeroTelephone == filtre.NumeroTelephone))
                && (filtre.Fonction == null || (filtre.Fonction != null && e.Fonction == _mapper.Map<TelephoneFonctionEnum>(filtre.Fonction)))
                && (filtre.CreationDate == null || (filtre.CreationDate != null && e.CreationDate.Date == filtre.CreationDate.Value.Date))
                && (filtre.ModificationDate == null || (filtre.ModificationDate != null && e.ModificationDate.Date == filtre.ModificationDate.Value.Date))
                && (filtre.InclureSupprime == true || ((filtre.InclureSupprime == null || filtre.InclureSupprime == false) && e.EstSupprime == false))
                && (filtre.SuppressionDate == null || (filtre.SuppressionDate != null && (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date)))
                && (filtre.SuppressionToken == null || (filtre.SuppressionToken != null && e.SuppressionToken == filtre.SuppressionToken))
                && (filtre.CreationUserId == null || (filtre.CreationUserId != null && e.CreationUserId == filtre.CreationUserId))
                && (filtre.ModificationUserId == null || (filtre.ModificationUserId != null && e.ModificationUserId == filtre.ModificationUserId))
                && (filtre.SuppressionUserId == null || (filtre.SuppressionUserId != null && e.SuppressionUserId == filtre.SuppressionUserId)))
                ? true
                : false
        ));

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterCoordonneesBancaires(IQueryable<AgenceEntity> queryAgences, AgenceCoordonneesBancairesFiltre filtre)
    {
        queryAgences = queryAgences.Include(x => x.CoordonneesBancaires);
        queryAgences = queryAgences.Where(x => x.CoordonneesBancaires!.Any(e =>
            ((filtre.AgenceId == null || (filtre.AgenceId != null && e.AgenceId == filtre.AgenceId))
            && (filtre.Type == null || (filtre.Type != null && e.Type == _mapper.Map<CoordonneesBancairesTypeEnum>(filtre.Type)))
            && (filtre.Titulaire == null || (filtre.Titulaire != null && e.Titulaire == filtre.Titulaire))
            && (filtre.Domiciliation == null || (filtre.Domiciliation != null && EF.Functions.Like(e.Domiciliation, $"%{filtre.Domiciliation}%")))
            && (filtre.Iban == null || (filtre.Iban != null && e.Iban == filtre.Iban))
            && (filtre.Bic == null || (filtre.Bic != null && e.Bic == filtre.Bic))
            && (filtre.CreationDate == null || (filtre.CreationDate != null && e.CreationDate.Date == filtre.CreationDate.Value.Date))
            && (filtre.ModificationDate == null || (filtre.ModificationDate != null && e.ModificationDate.Date == filtre.ModificationDate.Value.Date))
            && (filtre.InclureSupprime == true || ((filtre.InclureSupprime == null || filtre.InclureSupprime == false) && e.EstSupprime == false))
            && (filtre.SuppressionDate == null || (filtre.SuppressionDate != null && (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date)))
            && (filtre.SuppressionToken == null || (filtre.SuppressionToken != null && e.SuppressionToken == filtre.SuppressionToken))
            && (filtre.CreationUserId == null || (filtre.CreationUserId != null && e.CreationUserId == filtre.CreationUserId))
            && (filtre.ModificationUserId == null || (filtre.ModificationUserId != null && e.ModificationUserId == filtre.ModificationUserId))
            && (filtre.SuppressionUserId == null || (filtre.SuppressionUserId != null && e.SuppressionUserId == filtre.SuppressionUserId)))
            ? true
            : false
        ));

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterCoordonneesPostales(IQueryable<AgenceEntity> queryAgences, AgenceCoordonneesPostalesFiltre filtre)
    {
        queryAgences = queryAgences.Include(x => x.CoordonneesPostales);
        queryAgences = queryAgences.Where(x => x.CoordonneesPostales!.Any(e =>
            ((filtre.AgenceId == null || (filtre.AgenceId != null && e.AgenceId == filtre.AgenceId))
            && (filtre.Type == null || (filtre.Type != null &&e.Type == _mapper.Map<CoordonneesPostalesTypeEnum>(filtre.Type)))
            && (filtre.NumeroVoie == null || (filtre.NumeroVoie != null && e.NumeroVoie == filtre.NumeroVoie))
            && (filtre.Bis == null || (filtre.Bis != null && e.Bis == filtre.Bis))
            && (filtre.TypeVoie == null || (filtre.TypeVoie != null && e.TypeVoie == filtre.TypeVoie))
            && (filtre.LibelleVoie == null || (filtre.LibelleVoie != null && EF.Functions.Like(e.LibelleVoie, $"%{filtre.LibelleVoie}%")))
            && (filtre.ComplementAdresse == null || (filtre.ComplementAdresse != null && EF.Functions.Like(e.ComplementAdresse, $"%{filtre.ComplementAdresse}%")))
            && (filtre.CodeCommune == null || (filtre.CodeCommune != null && e.CodeCommune == filtre.CodeCommune))
            && (filtre.CodePostal == null || (filtre.CodePostal != null && e.CodePostal == filtre.CodePostal))
            && (filtre.LibelleCommune == null || (filtre.LibelleCommune != null && EF.Functions.Like(e.LibelleCommune, $"%{filtre.LibelleCommune}%")))
            && (filtre.Cedex == null || (filtre.Cedex != null && e.Cedex == filtre.Cedex))
            && (filtre.CodePaysEtranger == null || (filtre.CodePaysEtranger != null && e.CodePaysEtranger == filtre.CodePaysEtranger))
            && (filtre.Adresse == null || (filtre.Adresse != null && EF.Functions.Like(e.Adresse, $"%{filtre.Adresse}%")))
            && (filtre.Latitude == null || (filtre.Latitude != null && e.Latitude == filtre.Latitude))
            && (filtre.Longitude == null || (filtre.Longitude != null && e.Longitude == filtre.Longitude))
            && (filtre.CreationDate == null || (filtre.CreationDate != null && e.CreationDate.Date == filtre.CreationDate.Value.Date))
            && (filtre.ModificationDate == null || (filtre.ModificationDate != null && e.ModificationDate.Date == filtre.ModificationDate.Value.Date))
            && (filtre.InclureSupprime == true || ((filtre.InclureSupprime == null || filtre.InclureSupprime == false) && e.EstSupprime == false))
            && (filtre.SuppressionDate == null || (filtre.SuppressionDate != null && (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date)))
            && (filtre.SuppressionToken == null || (filtre.SuppressionToken != null && e.SuppressionToken == filtre.SuppressionToken))
            && (filtre.CreationUserId == null || (filtre.CreationUserId != null && e.CreationUserId == filtre.CreationUserId))
            && (filtre.ModificationUserId == null || (filtre.ModificationUserId != null && e.ModificationUserId == filtre.ModificationUserId))
            && (filtre.SuppressionUserId == null || (filtre.SuppressionUserId != null && e.SuppressionUserId == filtre.SuppressionUserId)))
            && (filtre.InclureNonActif == true || ((filtre.InclureNonActif == null || filtre.InclureNonActif == false) && e.EstActif == true))
            && (filtre.DebutDate == null || (filtre.DebutDate != null && e.DebutDate >= filtre.DebutDate.Value.Date))
            && (filtre.FinDate == null || (filtre.FinDate != null && e.FinDate <= filtre.FinDate.Value.Date))
            ? true
            : false
        ));

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterMomentsCles(IQueryable<AgenceEntity> queryAgences, AgenceMomentCleFiltre filtre)
    {
        queryAgences = queryAgences.Include(x => x.MomentsCles);
        queryAgences = queryAgences.Where(x => x.MomentsCles!.Any(e =>
            ((filtre.AgenceId == null || (filtre.AgenceId != null && e.AgenceId == filtre.AgenceId))
            && (filtre.Moment == null || (filtre.Moment != null && e.Moment == _mapper.Map<MomentCleEnum>(filtre.Moment)))
            && (filtre.DebutDate == null || (filtre.DebutDate != null && e.Date.Date >= filtre.DebutDate.Value.Date))
            && (filtre.FinDate == null || (filtre.FinDate != null && e.Date.Date <= filtre.FinDate.Value.Date)))
            ? true
            : false
        ));

        return queryAgences;
    }

    public async Task<Guid?> GetAgenceSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FindAsync([id], cancellationToken: cancellationToken);

            if (entity == null)
            {
                throw new ArgumentException(
                    "Cette agence n'existe pas.");
            }

            return entity.SuppressionToken;
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors de la récupération du token de suppression de l'agence.", ex);
        }
    }
}
