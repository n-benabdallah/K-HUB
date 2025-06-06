using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Mandats;

public class CreerMandatCommand : IRequest<Mandat>
{
    public required string RumId { get; set; }
    public required string ICS { get; set; }
    public required Guid DossierId { get; set; }
    public required Guid HokenRibId { get; set; }
    public required Guid ClientRibId { get; set; }
    public DateTimeOffset? DernierPrelevementDate { get; set; }
    public required bool EstActif { get; set; }
    public required DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }

    private class Handler : IRequestHandler<CreerMandatCommand, Mandat>
    {
        private readonly IMandatsService _mandatsServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IMandatsService mandatsService, IHokenDbContext context, IMapper mapper)
        {
            _mandatsServices = mandatsService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Mandat> Handle(CreerMandatCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Mandat dtoMandat = _mapper.Map<Mandat>(request);

                Mandat mandat = await _mandatsServices
                    .CreateMandatAsync(
                        dtoMandat,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return mandat;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
