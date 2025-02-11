using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Features.Groupements;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Infrastructure.SqlServer.Migrations;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Creer un groupement
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements")]
    [HttpPost]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerGroupement([Required][FromBody] CreerGroupementCommand command)
    {
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer tous les groupements
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/groupements/Filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Groupement>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerGroupements([FromQuery] Guid? agenceId, [FromQuery] GroupementFiltre filtre)
    {
        FiltrerGroupementsQuery query = new() { AgenceId = agenceId, Filtre = filtre };
        List<Groupement> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un groupement via son id
    /// </summary>
    /// <param name="groupementId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererGroupement([FromRoute] Guid groupementId)
    {
        RecupererGroupementParIdQuery query = new RecupererGroupementParIdQuery() { Id = groupementId };
        Groupement result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer (logiquement) un groupement ainsi que ses données en cascade
    /// </summary>
    /// <param name="groupementId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerGroupement([Required][FromRoute] Guid groupementId)
    {
        SupprimerGroupementCommand command = new() { Id = groupementId };
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un groupement
    /// </summary>
    /// <param name="groupementId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}")]
    [HttpPut]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierGroupement([FromRoute] Guid groupementId, [Required][FromBody] ModifierGroupementCommand command)
    {
        if (command.Groupement.Id != groupementId)
            throw new Exception("Vous devez renseigner un seul identifiant de groupement");

        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un groupement
    /// </summary>
    /// <param name="groupementId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerGroupement([Required][FromRoute] Guid groupementId)
    {
        RestaurerGroupementCommand command = new() { Id = groupementId };
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter une liste d'agences à un groupement
    /// </summary>
    /// <param name="groupementId"></param>
    /// <param name="agencesIds"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}/agences")]
    [HttpPost]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterAgencesGroupement([Required][FromRoute] Guid groupementId, [Required][FromBody] List<Guid> agencesIds)
    {
        AjouterAgencesGroupementCommand command = new AjouterAgencesGroupementCommand() { GroupementId = groupementId, AgencesIds = agencesIds };
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Retirer une liste d'agences d'un groupement
    /// </summary>
    /// <param name="groupementId"></param>
    /// <param name="agencesIds"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}/agences")]
    [HttpDelete]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RetirerAgencesGroupement([Required][FromRoute] Guid groupementId, [Required][FromBody] List<Guid> agencesIds)
    {
        RetirerAgencesGroupementCommand command = new RetirerAgencesGroupementCommand() { GroupementId = groupementId, AgencesIds = agencesIds };
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les agences d'un groupement
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}/agences")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Agence>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgencesGroupement([FromQuery] Guid? groupementId, [FromQuery] AgenceFiltre filtre)
    {
        FiltrerAgencesQuery query = new() { GroupementId = groupementId, Filtre = filtre };
        List<Agence> result = await _mediator.Send(query);

        return Ok(result);
    }
}
