using Hkn.Application.Modules.Taches.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RecupererLienTacheSuppressionTokenQuery : IRequest<Guid?>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLienTacheSuppressionTokenQuery, Guid?>
    {
        private readonly ILiensTachesService _liensTachesServices;

        public Handler(ILiensTachesService liensTachesService)
        {
            _liensTachesServices = liensTachesService;
        }

        public async Task<Guid?> Handle(RecupererLienTacheSuppressionTokenQuery request, CancellationToken cancellationToken)
        {
            Guid? token = await _liensTachesServices
                .GetLienTacheSuppressionTokenAsync(
                    request.Id, 
                    cancellationToken);
            
            return token;
        }
    }
}