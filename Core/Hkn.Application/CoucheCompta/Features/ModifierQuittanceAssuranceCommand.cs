using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class ModifierQuittanceAssuranceCommand : IRequest<QuittanceAssurance>
{
    public required QuittanceAssurance QuittanceAssurance { get; set; }

    private class Handler : IRequestHandler<ModifierQuittanceAssuranceCommand, QuittanceAssurance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;

        public Handler(IComptaService comptaService, IHokenDbContext context)
        {
            _comptaServices = comptaService;
            _context = context;
        }

        public async Task<QuittanceAssurance> Handle(ModifierQuittanceAssuranceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance oldQuittance = await _comptaServices
                    .GetQuittanceByIdAsync(
                        request.QuittanceAssurance.Id,
                        cancellationToken);

                float difference = request.QuittanceAssurance.ClientSommeTTC - oldQuittance.ClientSommeTTC;

                if (difference != 0)
                {
                    Echeance echeance = await _comptaServices
                        .GetEcheanceByIdAsync(
                            request.QuittanceAssurance.EcheanceId,
                            cancellationToken);

                    echeance.MontantTotal += difference;
                    echeance.RestantDu += difference;

                    _ = await _comptaServices
                        .UpdateEcheanceAsync(
                            echeance,
                            cancellationToken);
                }

                QuittanceAssurance quittance = await _comptaServices
                    .UpdateQuittanceAssuranceAsync(
                        request.QuittanceAssurance,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return quittance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}