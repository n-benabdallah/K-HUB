using Hkn.Application.Modules.Relances.Models;
using Hkn.Application.Modules.Relances.Features;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

/// <summary>
/// 
/// </summary>
[ApiController]
public class RelancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RelancesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/RecupererRelanceId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererRelanceId([FromRoute] Guid id)
    {
        LienRelance lienRelance = await _mediator.Send(new RecupererRelanceIdQuery() { Id = id });
        Relance? result = lienRelance.Relance;
        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/FiltrerLiensRelances/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LienRelance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiensRelances([FromQuery] LienRelanceFiltre filtre)
    {
        FiltrerLiensRelancesQuery command = new() { Filtre = filtre };
        List<LienRelance> result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/FiltrerRelances")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Relance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerRelances([FromQuery] RelanceFiltre filtre)
    {
        FiltrerRelancesQuery command = new() { Filtre = filtre };
        List<Relance> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/ReprogrammerRelance")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReprogrammerRelance([Required][FromBody] ReprogrammerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/CreerRelance")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerRelance([Required][FromBody] CreerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/LancerRelance")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> LancerRelance([Required][FromQuery] LancerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/TerminerRelance")]
    [HttpPut]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> TerminerRelance([Required][FromQuery] TerminerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/AnnulerRelance")]
    [HttpPut]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AnnulerRelance([Required][FromQuery] AnnulerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/SupprimerRelance")]
    [HttpDelete]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerRelance([Required][FromBody] SupprimerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }
}
