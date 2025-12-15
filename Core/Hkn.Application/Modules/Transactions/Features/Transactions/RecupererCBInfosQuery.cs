using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class RecupererCBInfosQuery : IRequest<CBInfos>
{
    public required string Alias { get; set; }

    private class Handler : IRequestHandler<RecupererCBInfosQuery, CBInfos>
    {
        private readonly ICBInfosService _cbInfosServices;

        public Handler(ICBInfosService cbInfosService, IHokenDbContext context, IMapper mapper)
        {
            _cbInfosServices = cbInfosService;
        }

        public async Task<CBInfos> Handle(RecupererCBInfosQuery request, CancellationToken cancellationToken)
        {
            try
            {
                CBInfos cbInfos = await _cbInfosServices.GetCBInfosAsync(request.Alias, cancellationToken);

                return cbInfos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}