using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class RecupererQuittanceAssuranceParIdQuery : IRequest<QuittanceAssurance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererQuittanceAssuranceParIdQuery, QuittanceAssurance>
    {
        private readonly IComptaService _comptaServices;

        public Handler(IComptaService comptaService)
        {
            _comptaServices = comptaService;
        }

        public async Task<QuittanceAssurance> Handle(RecupererQuittanceAssuranceParIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                QuittanceAssurance quittanceAssurance = await _comptaServices.GetQuittanceAssuranceByIdAsync(request.Id, cancellationToken);

                return quittanceAssurance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
