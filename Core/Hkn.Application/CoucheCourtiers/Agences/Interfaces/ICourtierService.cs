using Hkn.Application.CoucheCourtiers.Agences.Models;

namespace Hkn.Application.CoucheCourtiers.Agences.Interfaces;
public interface ICourtierService
{
    // Agence
    Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> SoftDeleteAgenceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<Agence> SoftRestoreAgenceAsync(Guid id, CancellationToken cancellationToken = default);
    // TODO : modifier en ajouter By
    Task<Agence> GetAgenceIdAsync(Guid id, CancellationToken cancellationToken = default);
    // TODO : voir pour regrouper isDeleted et l'obtention du token
    Task<bool> IsAgenceDeletedAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Agence>> FilterAgencesAsync(AgenceFiltre filtre, CancellationToken cancellationToken = default);
    Task<Guid?> GetAgenceSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default);

    // Coordonnées bancaires
    // TODO : utiliser la propriété AgenceId au lieu de le passer en paramètre
    // TODO : renommer les services avec le terme Agence
    Task<AgenceCoordonneesBancaires> AddAgenceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> UpdateAgenceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> SoftDeleteCoordonneesBancairesAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceCoordonneesBancaires> SoftRestoreCoordonneesBancairesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> DeactivateCoordonneesBancairesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> ReactivateCoordonneesBancairesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> GetCoordonneesBancairesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesBancaires>> FilterCoordonneesBancairesAsync(AgenceCoordonneesBancairesFiltre filtre, CancellationToken cancellationToken = default);
    
    // Coordonnées postales
    Task<AgenceCoordonneesPostales> AddCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> UpdateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> SoftDeleteCoordonneesPostalesAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceCoordonneesPostales> SoftRestoreCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> DeactivateCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> ReactivateCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> GetCoordonneesPostalesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesPostales>> FilterCoordonneesPostalesAsync(AgenceCoordonneesPostalesFiltre filtre, CancellationToken cancellationToken = default);

    // Email
    Task<AgenceEmail> AddEmailAsync(AgenceEmail email, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceEmail> UpdateEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default);
    Task<AgenceEmail> SoftDeleteEmailAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceEmail> SoftRestoreEmailAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<AgenceEmail> GetEmailIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceEmail>> FilterEmailsAsync(AgenceEmailFiltre filtre, CancellationToken cancellationToken = default);

    // Téléphone
    Task<AgenceTelephone> AddTelephoneAsync(AgenceTelephone telephone, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> UpdateTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> SoftDeleteTelephoneAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceTelephone> SoftRestoreTelephoneAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<AgenceTelephone> GetTelephoneIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceTelephone>> FilterTelephonesAsync(AgenceTelephoneFiltre filtre, CancellationToken cancellationToken = default);

    // Moment Clé
    Task<AgenceMomentCle> AddMomentCleAsync(AgenceMomentCle moment, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceMomentCle> SoftDeleteMomentCleAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceMomentCle> GetMomentCleIdAsync(Guid id, CancellationToken cancellationToken = default);
    // TODO : GetMomentsClesByAgenceId
    Task<List<AgenceMomentCle>?> GetMomentsClesAgenceAsync(Guid agenceId, CancellationToken cancellationToken = default);
    Task<List<AgenceMomentCle>> FilterMomentsClesAsync(AgenceMomentCleFiltre filtre, CancellationToken cancellationToken = default);

    // Compagnie
    Task<AgenceCompagnie> CreateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    //Task<AgenceCompagnie> AddCompagnieAsync(AgenceCompagnie compagnie, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> UpdateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> SoftDeleteCompagnieAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceCompagnie> SoftRestoreCompagnieAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<AgenceCompagnie> GetCompagnieIdAsync(Guid id, CancellationToken cancellationToken = default);
    // TODO : GetCompagnieByLibelleAsync
    Task<AgenceCompagnie?> GetCompagnieLibelleAsync(string libelle, CancellationToken cancellationToken = default);
    Task<List<AgenceCompagnie>> FilterCompagniesAsync(AgenceCompagnieFiltre filtre, CancellationToken cancellationToken = default);
}
