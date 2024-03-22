using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public class LiaisonsRelancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LiaisonsRelancesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }
}