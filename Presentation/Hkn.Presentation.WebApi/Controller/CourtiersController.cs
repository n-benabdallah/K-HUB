using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public partial class CourtiersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CourtiersController(
        IMediator mediator)
    {
        _mediator = mediator;
    }
}
