using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public partial class ComptaController : ControllerBase
{
    private readonly IMediator _mediator;

    public ComptaController(
        IMediator mediator)
    {
        _mediator = mediator;
    }
}
