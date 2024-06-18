using Hkn.Application.CoucheCourtiers.Models.Agences;

namespace Hkn.Application.CoucheCourtiers.Agences.Interfaces;
public partial interface ICourtierService
{
    // Agence
    Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> SoftDeleteAgenceAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<Agence> SoftRestoreAgenceAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Agence> GetAgenceByIdAsync(Guid id, bool complet, CancellationToken cancellationToken = default);
    Task<List<Agence>> FilterAgencesAsync(AgenceFiltre filtre, CancellationToken cancellationToken = default);
    Task<Guid?> GetAgenceSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default);

    // Coordonnées bancaires
    Task<AgenceCoordonneesBancaires> AddAgenceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> UpdateAgenceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> SoftDeleteAgenceCoordonneesBancairesAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceCoordonneesBancaires> SoftRestoreAgenceCoordonneesBancairesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> DeactivateAgenceCoordonneesBancairesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> ReactivateAgenceCoordonneesBancairesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> GetAgenceCoordonneesBancairesByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesBancaires>> FilterAgenceCoordonneesBancairesAsync(AgenceCoordonneesBancairesFiltre filtre, CancellationToken cancellationToken = default);
    
    // Coordonnées postales
    Task<AgenceCoordonneesPostales> AddAgenceCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> UpdateAgenceCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> SoftDeleteAgenceCoordonneesPostalesAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceCoordonneesPostales> SoftRestoreAgenceCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> DeactivateAgenceCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> ReactivateAgenceCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> GetAgenceCoordonneesPostalesByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesPostales>> FilterAgenceCoordonneesPostalesAsync(AgenceCoordonneesPostalesFiltre filtre, CancellationToken cancellationToken = default);

    // Email
    Task<AgenceEmail> AddAgenceEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default);
    Task<AgenceEmail> UpdateAgenceEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default);
    Task<AgenceEmail> SoftDeleteAgenceEmailAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceEmail> SoftRestoreAgenceEmailAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<AgenceEmail> GetAgenceEmailByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceEmail>> FilterAgenceEmailsAsync(AgenceEmailFiltre filtre, CancellationToken cancellationToken = default);

    // Téléphone
    Task<AgenceTelephone> AddAgenceTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> UpdateAgenceTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> SoftDeleteAgenceTelephoneAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceTelephone> SoftRestoreAgenceTelephoneAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<AgenceTelephone> GetAgenceTelephoneByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceTelephone>> FilterAgenceTelephonesAsync(AgenceTelephoneFiltre filtre, CancellationToken cancellationToken = default);

    // Moment Clé
    Task<AgenceMomentCle> AddAgenceMomentCleAsync(AgenceMomentCle moment, CancellationToken cancellationToken = default);
    Task<AgenceMomentCle> SoftDeleteAgenceMomentCleAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceMomentCle> GetAgenceMomentCleByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceMomentCle>?> GetAgenceMomentsClesByAgenceIdAsync(Guid agenceId, CancellationToken cancellationToken = default);
    Task<List<AgenceMomentCle>> FilterAgenceMomentsClesAsync(AgenceMomentCleFiltre filtre, CancellationToken cancellationToken = default);

    // Compagnie
    //Task<AgenceCompagnie> CreateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> UpdateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> SoftDeleteCompagnieAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<AgenceCompagnie> SoftRestoreCompagnieAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<AgenceCompagnie> GetCompagnieByIdAsync(Guid id, CancellationToken cancellationToken = default);
    //Task<AgenceCompagnie?> GetCompagnieByLibelleAsync(string libelle, CancellationToken cancellationToken = default);
    Task<List<AgenceCompagnie>> FilterCompagniesAsync(AgenceCompagnieFiltre filtre, CancellationToken cancellationToken = default);
}
