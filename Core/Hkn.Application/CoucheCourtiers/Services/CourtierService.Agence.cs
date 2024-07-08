using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Enums;
using Hkn.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.CoucheCourtiers.Services;
public partial class CourtierService : ICourtierService
{
    public async Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default)
    {
        try
        {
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
            AgenceEntity? entity = await _context.Agences.FirstOrDefaultAsync(a => a.Id == agence.Id, cancellationToken: cancellationToken);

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

    public async Task<Agence> SoftDeleteAgenceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);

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

    public async Task<Agence> SoftRestoreAgenceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? agenceEntity = await _context.Agences.FindAsync([id], cancellationToken: cancellationToken);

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

    public async Task<Agence> GetAgenceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            // NOTE : vérifier l'utilitée du AsNoTracking dans les services GET
            AgenceEntity? entity = await _context.Agences.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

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
            AgenceEntity? entity = await _context.Agences.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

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

    public async Task<List<Agence>> FilterAgencesAsync(AgenceFiltre filtre, Guid? groupementId, CancellationToken cancellationToken = default)
    {
        try
        {
            IQueryable<AgenceEntity?> query;
            
            if (groupementId != null)
                query = _context.Groupements_Agences.AsNoTracking().Where(x => x.GroupementId == groupementId).Select(x => x.Agence);
            else
                query = _context.Agences.AsNoTracking().Where(x => true);

            if (filtre.Orias != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x!.Orias) && x.Orias == filtre.Orias);
            if (filtre.CompagnieId != null)
                query = query.Where(x => x!.CompagnieId == filtre.CompagnieId);

            if (filtre.InclureSupprime is null or false)
                query = query.Where(x => x!.EstSupprime == false);
            if (filtre.SuppressionToken != null)
                query = query.Where(x => x!.SuppressionToken == filtre.SuppressionToken);

            if (filtre.Statut != null)
                query = query.Where(x => x!.Statut == _mapper.Map<AgenceStatutEnum>(filtre.Statut));
            if (filtre.Type != null)
                query = query.Where(x => x!.Type == _mapper.Map<AgenceTypeEnum>(filtre.Type));
            if (filtre.Siren != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x!.Siren) && x.Siren == filtre.Siren);

            if (filtre.CreationUserId != null)
                query = query.Where(x => x!.CreationUserId == filtre.CreationUserId);
            if (filtre.ModificationUserId != null)
                query = query.Where(x => x!.ModificationUserId == filtre.ModificationUserId);
            if (filtre.SuppressionUserId != null)
                query = query.Where(x => x!.SuppressionUserId == filtre.SuppressionUserId);

            if (filtre.RCS != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x!.RCS) && x.RCS == filtre.RCS);
            if (filtre.CapitalSocial != null)
                query = query.Where(x => x!.CapitalSocial == filtre.CapitalSocial);

            if (filtre.CreationDate != null)
                query = query.Where(x => x!.CreationDate.Date == filtre.CreationDate.Value.Date);
            if (filtre.ModificationDate != null)
                query = query.Where(x => x!.ModificationDate.Date == filtre.ModificationDate.Value.Date);
            if (filtre.SuppressionDate != null)
                query = query.Where(x => x!.SuppressionDate.HasValue && x.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date);

            if (filtre.NomCommercial != null)
                query = query.Where(x => !string.IsNullOrWhiteSpace(x!.NomCommercial) && (EF.Functions.Like(x.NomCommercial, $"%{filtre.NomCommercial}%") || EF.Functions.Like(x.RaisonSociale, $"%{filtre.NomCommercial}%")));
            
            if (filtre.CompagnieFiltre != null)
            {
                query = FilterCompagnies(query!, filtre.CompagnieFiltre);
            }

            if (filtre.EmailFiltre != null)
            {
                query = FilterEmails(query!, filtre.EmailFiltre);
            }

            if (filtre.TelephoneFiltre != null)
            {
                query = FilterTelephones(query!, filtre.TelephoneFiltre);
            }

            if (filtre.CoordonneesBancairesFiltre != null)
            {
                query = FilterCoordonneesBancaires(query!, filtre.CoordonneesBancairesFiltre);
            }

            if (filtre.CoordonneesPostalesFiltre != null)
            {
                query = FilterCoordonneesPostales(query!, filtre.CoordonneesPostalesFiltre);
            }

            if (filtre.MomentCleFiltre != null)
            {
                query = FilterMomentsCles(query!, filtre.MomentCleFiltre);
            }

            if (filtre.InterlocuteurFiltre != null)
            {
                query = FilterInterlocuteurs(query!, filtre.InterlocuteurFiltre);
            }

            List<AgenceEntity?> listeEntity = await query.ToListAsync();

            return _mapper.Map<List<Agence>>(listeEntity);
        }
        catch (Exception ex)
        {
            throw new Exception("Erreur lors du filtrage des agences.", ex);
        }
    }

    private IQueryable<AgenceEntity> FilterCompagnies(IQueryable<AgenceEntity> queryAgences, AgenceCompagnieFiltre filtre)
    {
        //queryAgences = queryAgences.Include(x => x.Compagnie); // TODO : a tester de l'enlever et verifier si fonctionne
        queryAgences = queryAgences.Where(e => 
                ((filtre.InclureSupprime == true || (e.Compagnie != null && e.Compagnie.EstSupprime == false))
                && (filtre.SuppressionToken == null || (e.Compagnie != null && e.Compagnie.SuppressionToken == filtre.SuppressionToken))
                && (filtre.CreationUserId == null || (e.Compagnie != null && e.Compagnie.CreationUserId == filtre.CreationUserId))
                && (filtre.ModificationUserId == null || (e.Compagnie != null && e.Compagnie.ModificationUserId == filtre.ModificationUserId))
                && (filtre.SuppressionUserId == null || (e.Compagnie != null && e.Compagnie.SuppressionUserId == filtre.SuppressionUserId))
                && (filtre.ModificationDate == null || (e.Compagnie != null && e.Compagnie.ModificationDate.Date == filtre.ModificationDate.Value.Date))
                && (filtre.SuppressionDate == null || (e.Compagnie != null && (e.Compagnie.SuppressionDate.HasValue && e.Compagnie.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date)))
                && (filtre.Libelle == null || (e.Compagnie != null && EF.Functions.Like(e.Compagnie.Libelle, $"%{filtre.Libelle}%"))))
                ? true
                : false
        );

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterEmails(IQueryable<AgenceEntity> queryAgences, AgenceEmailFiltre filtre)
    {
        //queryAgences = queryAgences.Include(x => x.Emails); // TODO : a tester de l'enlever et verifier si fonctionne
        queryAgences = queryAgences.Where(x => x.Emails!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.AgenceId == null || e.AgenceId == filtre.AgenceId)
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

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterTelephones(IQueryable<AgenceEntity> queryAgences, AgenceTelephoneFiltre filtre)
    {
        //queryAgences = queryAgences.Include(x => x.Telephones);
        queryAgences = queryAgences.Where(x => x.Telephones!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.AgenceId == null || e.AgenceId == filtre.AgenceId)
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

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterCoordonneesBancaires(IQueryable<AgenceEntity> queryAgences, AgenceCoordonneesBancairesFiltre filtre)
    {
        //queryAgences = queryAgences.Include(x => x.CoordonneesBancaires);
        queryAgences = queryAgences.Where(x => x.CoordonneesBancaires!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.InclureNonActif == true || e.EstActif == true)
                && (filtre.AgenceId == null || e.AgenceId == filtre.AgenceId)
                && (filtre.Iban == null || e.Iban == filtre.Iban)
                && (filtre.Type == null || e.Type == _mapper.Map<CoordonneesBancairesTypeEnum>(filtre.Type))
                && (filtre.Titulaire == null || e.Titulaire == filtre.Titulaire)
                && (filtre.Bic == null || e.Bic == filtre.Bic)
                && (filtre.CreationUserId == null || e.CreationUserId == filtre.CreationUserId)
                && (filtre.ModificationUserId == null || e.ModificationUserId == filtre.ModificationUserId)
                && (filtre.SuppressionUserId == null || e.SuppressionUserId == filtre.SuppressionUserId)
                && (filtre.CreationDate == null || e.CreationDate.Date == filtre.CreationDate.Value.Date)
                && (filtre.ModificationDate == null || e.ModificationDate.Date == filtre.ModificationDate.Value.Date)
                && (filtre.SuppressionDate == null || (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date))
                && (filtre.Domiciliation == null || EF.Functions.Like(e.Domiciliation, $"%{filtre.Domiciliation}%")))
                ? true
                : false
        ));

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterCoordonneesPostales(IQueryable<AgenceEntity> queryAgences, AgenceCoordonneesPostalesFiltre filtre)
    {
        //queryAgences = queryAgences.Include(x => x.CoordonneesPostales);
        queryAgences = queryAgences.Where(x => x.CoordonneesPostales!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.InclureNonActif == true || e.EstActif == true)
                && (filtre.AgenceId == null || e.AgenceId == filtre.AgenceId)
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

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterMomentsCles(IQueryable<AgenceEntity> queryAgences, AgenceMomentCleFiltre filtre)
    {
        //queryAgences = queryAgences.Include(x => x.MomentsCles);
        queryAgences = queryAgences.Where(x => x.MomentsCles!.Any(e =>
                ((filtre.AgenceId == null || e.AgenceId == filtre.AgenceId)
                && (filtre.Moment == null || e.Evenement == _mapper.Map<AgenceEvenementEnum>(filtre.Moment))
                && (filtre.DebutDate == null || e.MomentDate.Date >= filtre.DebutDate.Value.Date)
                && (filtre.FinDate == null || e.MomentDate.Date <= filtre.FinDate.Value.Date))
                ? true
                : false
        ));

        return queryAgences;
    }

    private IQueryable<AgenceEntity> FilterInterlocuteurs(IQueryable<AgenceEntity> queryAgences, InterlocuteurFiltre filtre)
    {
        //queryAgences = queryAgences.Include(x => x.Interlocuteurs); 
        queryAgences = queryAgences.Where(x => x.Interlocuteurs!.Any(e =>
                ((filtre.InclureSupprime == true || e.EstSupprime == false)
                && (filtre.SuppressionToken == null || e.SuppressionToken == filtre.SuppressionToken)
                && (filtre.AgenceId == null || e.AgenceId == filtre.AgenceId)
                && (filtre.Prenom == null || e.Prenom == filtre.Prenom)
                && (filtre.Statut == null || e.Statut == _mapper.Map<InterlocuteurStatutEnum>(filtre.Statut))
                && (filtre.Role == null || e.Role == _mapper.Map<InterlocuteurRoleEnum>(filtre.Role))
                && (filtre.Civilite == null || e.Civilite == _mapper.Map<InterlocuteurCiviliteEnum>(filtre.Civilite))
                && (filtre.CreationUserId == null || (filtre.CreationUserId != null && e.CreationUserId == filtre.CreationUserId))
                && (filtre.ModificationUserId == null || (filtre.ModificationUserId != null && e.ModificationUserId == filtre.ModificationUserId))
                && (filtre.SuppressionUserId == null || (filtre.SuppressionUserId != null && e.SuppressionUserId == filtre.SuppressionUserId))
                && (filtre.CreationDate == null || e.CreationDate.Date == filtre.CreationDate.Value.Date)
                && (filtre.ModificationDate == null || e.ModificationDate.Date == filtre.ModificationDate.Value.Date)
                && (filtre.SuppressionDate == null || (e.SuppressionDate.HasValue && e.SuppressionDate.Value.Date == filtre.SuppressionDate.Value.Date))
                && (filtre.Nom == null || EF.Functions.Like(e.Nom, $"%{filtre.Nom}%")))
                ? true
                : false
        ));

        return queryAgences;
    }

    public async Task<Guid?> GetAgenceSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            AgenceEntity? entity = await _context.Agences.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);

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
