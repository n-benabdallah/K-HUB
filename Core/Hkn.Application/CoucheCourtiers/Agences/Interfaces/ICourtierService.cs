using Hkn.Application.CoucheCourtiers.Agences.Models;

namespace Hkn.Application.CoucheCourtiers.Agences.Interfaces;
public interface ICourtierService
{
    // Agence
    Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> DeleteAgenceAsync(Agence agence, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<Agence> RestoreAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> GetAgenceIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsAgenceDeletedAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Agence>> FilterAgencesAsync(AgenceFiltre filtre, CancellationToken cancellationToken = default);
    Task<Guid?> GetAgenceSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default);

    // Coordonnées bancaires
    Task<AgenceCoordonneesBancaires> AddCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> UpdateCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> DeleteCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> DeactivateCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> RestoreCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> RemoveCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> ReplaceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> GetCoordonneesBancairesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesBancaires>> FilterCoordonneesBancairesAsync(AgenceCoordonneesBancairesFiltre filtre, CancellationToken cancellationToken = default);
    
    // Coordonnées postales
    Task<AgenceCoordonneesPostales> AddCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> UpdateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> DeleteCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> DeactivateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> RestoreCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> RemoveCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> ReplaceCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> GetCoordonneesPostalesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesPostales>> FilterCoordonneesPostalesAsync(AgenceCoordonneesPostalesFiltre filtre, CancellationToken cancellationToken = default);

    // Email
    Task<AgenceEmail> AddEmailAsync(AgenceEmail email, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceEmail> UpdateEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default);
    Task<AgenceEmail> DeleteEmailAsync(AgenceEmail email, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<AgenceEmail> RestoreEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default);
    Task<AgenceEmail> GetEmailIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceEmail>> FilterEmailsAsync(AgenceEmailFiltre filtre, CancellationToken cancellationToken = default);

    // Téléphone
    Task<AgenceTelephone> AddTelephoneAsync(AgenceTelephone telephone, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> UpdateTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> DeleteTelephoneAsync(AgenceTelephone telephone, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> RestoreTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> GetTelephoneIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceTelephone>> FilterTelephonesAsync(AgenceTelephoneFiltre filtre, CancellationToken cancellationToken = default);

    // Moment Clé
    Task<AgenceMomentCle> AddMomentCleAsync(AgenceMomentCle moment, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceMomentCle> DeleteMomentCleAsync(AgenceMomentCle moment, CancellationToken cancellationToken = default);
    Task<AgenceMomentCle> GetMomentCleIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceMomentCle>?> GetMomentsClesAgenceAsync(Guid agenceId, CancellationToken cancellationToken = default);
    Task<List<AgenceMomentCle>> FilterMomentsClesAsync(AgenceMomentCleFiltre filtre, CancellationToken cancellationToken = default);

    // Compagnie
    //Task<AgenceCompagnie> CreateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> AddCompagnieAsync(AgenceCompagnie compagnie, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> UpdateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> DeleteCompagnieAsync(AgenceCompagnie compagnie, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> RestoreCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> GetCompagnieIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie?> GetCompagnieLibelleAsync(string libelle, CancellationToken cancellationToken = default);
    Task<List<AgenceCompagnie>> FilterCompagniesAsync(AgenceCompagnieFiltre filtre, CancellationToken cancellationToken = default);
}
