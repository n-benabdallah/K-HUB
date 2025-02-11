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
    /// Créer une relance
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]")]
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
    /// Récupérer une relance via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererRelanceId([FromRoute] Guid id)
    {
        LienRelance lienRelance = await _mediator.Send(new RecupererRelanceParIdQuery() { Id = id });
        Relance? result = lienRelance.Relance;
        return Ok(result);
    }

    /// <summary>
    /// Filtrer les liens des relances
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/filtrer-liens")]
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
    /// Filtrer les relances
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/filtrer")]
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
    /// Reprogrammer une relance
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/reprogrammer")]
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
    /// Envoyer une relance
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/envoyer")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> LancerRelance([Required][FromQuery] Guid id)
    {
        LancerRelanceCommand command = new LancerRelanceCommand() { ModuleId = id };
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Terminer une relance en cours
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/terminer")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> TerminerRelance([Required][FromQuery] Guid id)
    {
        TerminerRelanceCommand command = new TerminerRelanceCommand() { Id = id };
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Annuler une relance qui n'a pas encore démarré
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/annuler")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AnnulerRelance([Required][FromQuery] Guid id)
    {
        AnnulerRelanceCommand command = new AnnulerRelanceCommand() { Id = id };
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer une relance
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerRelance([Required][FromQuery] Guid id)
    {
        SupprimerRelanceCommand command = new SupprimerRelanceCommand() { Id = id };
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }
}
