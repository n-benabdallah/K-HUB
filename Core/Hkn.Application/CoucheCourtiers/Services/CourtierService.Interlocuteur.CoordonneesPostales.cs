using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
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
}
