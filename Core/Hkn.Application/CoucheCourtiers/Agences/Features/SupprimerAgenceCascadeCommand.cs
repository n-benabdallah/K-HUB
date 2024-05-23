using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerAgenceCascadeCommand : IRequest<Agence>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerAgenceCascadeCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(SupprimerAgenceCascadeCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                Agence agenceDto = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.Id,
                     cancellationToken
                 );

                if (agenceDto.CoordonneesBancaires != null)
                {
                    foreach (AgenceCoordonneesBancaires coordonnee in agenceDto.CoordonneesBancaires)
                    {
                        _ = await _courtiersServices
                            .DeleteCoordonneesBancairesAsync(
                                coordonnee,
                                request.SuppressionToken,
                                cancellationToken);
                    }
                }

                if (agenceDto.CoordonneesPostales != null)
                {
                    foreach (AgenceCoordonneesPostales coordonnee in agenceDto.CoordonneesPostales)
                    {
                        _ = await _courtiersServices
                            .DeleteCoordonneesPostalesAsync(
                                coordonnee,
                                request.SuppressionToken,
                                cancellationToken);
                    }
                }

                if (agenceDto.Emails != null)
                {
                    foreach (AgenceEmail email in agenceDto.Emails)
                    {
                        _ = await _courtiersServices
                            .DeleteEmailAsync(
                                email,
                                request.SuppressionToken,
                                cancellationToken);
                    }
                }

                if (agenceDto.Telephones != null)
                {
                    foreach (AgenceTelephone telephone in agenceDto.Telephones)
                    {
                        _ = await _courtiersServices
                            .DeleteTelephoneAsync(
                                telephone,
                                request.SuppressionToken,
                                cancellationToken);
                    }
                }

                Agence agence = await _courtiersServices
                    .DeleteAgenceAsync(
                        agenceDto,
                        request.SuppressionToken,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return agence;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}