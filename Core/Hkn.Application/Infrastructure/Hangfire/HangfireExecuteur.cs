using AutoMapper;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Interfaces;
using MediatR;

namespace Hkn.Application.Infrastructure.Hangfire;
public class HangfireExecuteur : IHangfireExecuteur
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public HangfireExecuteur(
        IMediator mediator,
        IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    public async Task ExecuteRelance(
        Guid id, 
        // string jobName,
        CancellationToken cancellationToken)
    {
        _ = await _mediator.Send(new LancerRelanceCommand() { ModuleId = id });
    }
}
