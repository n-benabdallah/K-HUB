using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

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
