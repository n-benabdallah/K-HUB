using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Mandats;

public class RecupererMandatParIdQuery : IRequest<Mandat>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererMandatParIdQuery, Mandat>
    {
        private readonly IMandatsService _mandatsServices;

        public Handler(IMandatsService mandatsService, IHokenDbContext context, IMapper mapper)
        {
            _mandatsServices = mandatsService;
        }

        public async Task<Mandat> Handle(RecupererMandatParIdQuery request, CancellationToken cancellationToken)
        {
            try
            {

                Mandat mandat = await _mandatsServices.GetMandatByIdAsync(request.Id, cancellationToken);

                return mandat;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
