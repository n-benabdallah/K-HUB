using Hkn.Application.CoucheCourtiers.Agences.Models;

namespace Hkn.Application.CoucheCourtiers.Agences.Interfaces;
public interface ICourtierService
{
    // Agence
    Task<Agence> CreateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> UpdateAgenceAsync(Agence agence, CancellationToken cancellationToken = default);
    Task<Agence> SoftDeleteAgenceAsync(Agence agence, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
    Task<Agence> SoftRestoreAgenceAsync(Agence agence, CancellationToken cancellationToken = default); // TODO via id
    Task<Agence> GetAgenceIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsAgenceDeletedAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Agence>> FilterAgencesAsync(AgenceFiltre filtre, CancellationToken cancellationToken = default);
    Task<Guid?> GetAgenceSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default);

    // Coordonnées bancaires
    Task<AgenceCoordonneesBancaires> AddCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> UpdateCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesBancaires> SoftDeleteCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceCoordonneesBancaires> DeactivateCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default); // TODO via id / doublon / renommer
    Task<AgenceCoordonneesBancaires> SoftRestoreCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceCoordonneesBancaires> RemoveCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default); // TODO via id / doublon / renommer
    Task<AgenceCoordonneesBancaires> ReplaceCoordonneesBancairesAsync(AgenceCoordonneesBancaires coordonnees, CancellationToken cancellationToken = default); // TODO via id / renommer
    Task<AgenceCoordonneesBancaires> GetCoordonneesBancairesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesBancaires>> FilterCoordonneesBancairesAsync(AgenceCoordonneesBancairesFiltre filtre, CancellationToken cancellationToken = default);
    
    // Coordonnées postales
    Task<AgenceCoordonneesPostales> AddCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> UpdateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<AgenceCoordonneesPostales> SoftDeleteCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceCoordonneesPostales> DeactivateCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default); // TODO via id / doublon / renommer
    Task<AgenceCoordonneesPostales> SoftRestoreCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceCoordonneesPostales> RemoveCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default); // TODO via id / doublon / renommer
    Task<AgenceCoordonneesPostales> ReplaceCoordonneesPostalesAsync(AgenceCoordonneesPostales coordonnees, CancellationToken cancellationToken = default); // TODO via id / renommer
    Task<AgenceCoordonneesPostales> GetCoordonneesPostalesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceCoordonneesPostales>> FilterCoordonneesPostalesAsync(AgenceCoordonneesPostalesFiltre filtre, CancellationToken cancellationToken = default);

    // Email
    Task<AgenceEmail> AddEmailAsync(AgenceEmail email, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceEmail> UpdateEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default);
    Task<AgenceEmail> SoftDeleteEmailAsync(AgenceEmail email, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceEmail> SoftRestoreEmailAsync(AgenceEmail email, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceEmail> GetEmailIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceEmail>> FilterEmailsAsync(AgenceEmailFiltre filtre, CancellationToken cancellationToken = default);

    // Téléphone
    Task<AgenceTelephone> AddTelephoneAsync(AgenceTelephone telephone, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> UpdateTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default);
    Task<AgenceTelephone> SoftDeleteTelephoneAsync(AgenceTelephone telephone, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceTelephone> SoftRestoreTelephoneAsync(AgenceTelephone telephone, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceTelephone> GetTelephoneIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceTelephone>> FilterTelephonesAsync(AgenceTelephoneFiltre filtre, CancellationToken cancellationToken = default);

    // Moment Clé
    Task<AgenceMomentCle> AddMomentCleAsync(AgenceMomentCle moment, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceMomentCle> SoftDeleteMomentCleAsync(AgenceMomentCle moment, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceMomentCle> GetMomentCleIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AgenceMomentCle>?> GetMomentsClesAgenceAsync(Guid agenceId, CancellationToken cancellationToken = default);
    Task<List<AgenceMomentCle>> FilterMomentsClesAsync(AgenceMomentCleFiltre filtre, CancellationToken cancellationToken = default);

    // Compagnie
    //Task<AgenceCompagnie> CreateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> AddCompagnieAsync(AgenceCompagnie compagnie, Guid agenceId, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> UpdateCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie> SoftDeleteCompagnieAsync(AgenceCompagnie compagnie, Guid suppressionToken, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceCompagnie> SoftRestoreCompagnieAsync(AgenceCompagnie compagnie, CancellationToken cancellationToken = default); // TODO via id
    Task<AgenceCompagnie> GetCompagnieIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgenceCompagnie?> GetCompagnieLibelleAsync(string libelle, CancellationToken cancellationToken = default);
    Task<List<AgenceCompagnie>> FilterCompagniesAsync(AgenceCompagnieFiltre filtre, CancellationToken cancellationToken = default);
}
