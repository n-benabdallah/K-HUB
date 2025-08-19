using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class RecupererEcheanceParIdQuery : IRequest<Echeance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererEcheanceParIdQuery, Echeance>
    {
        private readonly IComptaService _comptaServices;

        public Handler(IComptaService comptaService)
        {
            _comptaServices = comptaService;
        }

        public async Task<Echeance> Handle(RecupererEcheanceParIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Echeance echeance = await _comptaServices.GetEcheanceByIdAsync(request.Id, cancellationToken);

                return echeance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
