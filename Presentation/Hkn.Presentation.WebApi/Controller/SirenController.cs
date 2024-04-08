using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

/// <summary>
/// 
/// </summary>
[ApiController]
public class SirenController : ControllerBase
{
    private readonly IMediator _mediator;

    public SirenController(
        IMediator mediator)
    {
        _mediator = mediator;
    }
    
    /// <summary>
    /// Récupère les informations du siège de l'entreprise concernée
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/Siege")]
    [HttpPost]
    [ProducesResponseType(typeof(Etablissement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirSiege([Required][FromBody] ObtenirSiegeQuery command)
    {
        Siege result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupère la liste des dirigeants de l'entreprise concernée ainsi que leurs informations 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/Dirigeants")]
    [HttpPost]
    [ProducesResponseType(typeof(Etablissement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirDirigeants([Required][FromBody] ObtenirDirigeantsQuery command)
    {
        List<Dirigeant> result = await _mediator.Send(command);

        return Ok(result);
    }
}