using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;

namespace Hkn.Application.CoucheCourtiers.Interfaces;

public partial interface ICourtierService
{
    // Interlocuteur 
    Task<Interlocuteur> CreateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default);
    Task<Interlocuteur> UpdateInterlocuteurAsync(Interlocuteur interlocuteur, CancellationToken cancellationToken = default);
    Task<Interlocuteur> SoftDeleteInterlocuteurAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<Interlocuteur> SoftRestoreInterlocuteurAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Interlocuteur> GetInterlocuteurByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Interlocuteur>> FilterInterlocuteursAsync(InterlocuteurFiltre filtre, CancellationToken cancellationToken = default);
    Task<Guid?> GetInterlocuteurSuppressionTokenAsync(Guid id, CancellationToken cancellationToken = default);

    // Email
    Task<InterlocuteurEmail> AddInterlocuteurEmailAsync(InterlocuteurEmail email, CancellationToken cancellationToken = default);
    Task<InterlocuteurEmail> UpdateInterlocuteurEmailAsync(InterlocuteurEmail email, CancellationToken cancellationToken = default);
    Task<InterlocuteurEmail> SoftDeleteInterlocuteurEmailAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<InterlocuteurEmail> SoftRestoreInterlocuteurEmailAsync(Guid id, CancellationToken cancellationToken = default);
    Task<InterlocuteurEmail> GetInterlocuteurEmailByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<InterlocuteurEmail>> FilterInterlocuteurEmailsAsync(InterlocuteurEmailFiltre filtre, CancellationToken cancellationToken = default);

    // Telephone
    Task<InterlocuteurTelephone> AddInterlocuteurTelephoneAsync(InterlocuteurTelephone telephone, CancellationToken cancellationToken = default);
    Task<InterlocuteurTelephone> UpdateInterlocuteurTelephoneAsync(InterlocuteurTelephone telephone, CancellationToken cancellationToken = default);
    Task<InterlocuteurTelephone> SoftDeleteInterlocuteurTelephoneAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<InterlocuteurTelephone> SoftRestoreInterlocuteurTelephoneAsync(Guid id, CancellationToken cancellationToken = default);
    Task<InterlocuteurTelephone> GetInterlocuteurTelephoneByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<InterlocuteurTelephone>> FilterInterlocuteurTelephonesAsync(InterlocuteurTelephoneFiltre filtre, CancellationToken cancellationToken = default);

    // Coordonnees postales
    Task<InterlocuteurCoordonneesPostales> AddInterlocuteurCoordonneesPostalesAsync(InterlocuteurCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<InterlocuteurCoordonneesPostales> UpdateInterlocuteurCoordonneesPostalesAsync(InterlocuteurCoordonneesPostales coordonnees, CancellationToken cancellationToken = default);
    Task<InterlocuteurCoordonneesPostales> SoftDeleteInterlocuteurCoordonneesPostalesAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<InterlocuteurCoordonneesPostales> SoftRestoreInterlocuteurCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<InterlocuteurCoordonneesPostales> DeactivateInterlocuteurCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<InterlocuteurCoordonneesPostales> ReactivateInterlocuteurCoordonneesPostalesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<InterlocuteurCoordonneesPostales> GetInterlocuteurCoordonneesPostalesByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<InterlocuteurCoordonneesPostales>> FilterInterlocuteurCoordonneesPostalesAsync(InterlocuteurCoordonneesPostalesFiltre filtre, CancellationToken cancellationToken = default);
}
