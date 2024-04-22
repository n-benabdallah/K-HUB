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
    /// Récupère les informations de la société
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}")]
    [HttpGet]
    [ProducesResponseType(typeof(Societe), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirInfosSociete([Required][FromRoute] string siren)
    {
        Societe result = await _mediator.Send(new ObtenirSocieteQuery(siren));

        return Ok(result);
    }

    /// <summary>
    /// Récupère les informations du siège de l'entreprise concernée
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}/siege")]
    [HttpGet]
    [ProducesResponseType(typeof(Siege), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirSiege([Required][FromRoute] string siren)
    {
        Siege result = await _mediator.Send(new ObtenirSiegeQuery(siren));

        return Ok(result);
    }

    /// <summary>
    /// Récupère la liste des dirigeants de l'entreprise concernée ainsi que leurs informations 
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}/dirigeants")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Dirigeant>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirDirigeants([Required][FromRoute] string siren)
    {
        List<Dirigeant> result = await _mediator.Send(new ObtenirDirigeantsQuery(siren));

        return Ok(result);
    }

    /// <summary>
    /// Renvoie true si l'entreprise est fermée, false sinon
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}/fermee")]
    [HttpGet]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EntrepriseFermee([Required][FromRoute] string siren)
    {
        bool result = await _mediator.Send(new SocieteEstFermeeQuery(siren));

        return Ok(result);
    }

    /// <summary>
    /// Récupère les coordonnées postales du siège de l'entreprise
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}/coordonnees")]
    [HttpGet]
    [ProducesResponseType(typeof(CoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CoodonneesPostales([Required][FromRoute] string siren)
    {
        CoordonneesPostales result = await _mediator.Send(new ObtenirCoordonneesPostalesQuery(siren));

        return Ok(result);
    }

    /// <summary>
    /// Récupère la liste des établissements de l'entreprise concernée avec le siège en tête de liste
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}/etablissements")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Etablissement>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirEtablissements([Required][FromRoute] string siren)
    {
        List<Etablissement> result = await _mediator.Send(new ObtenirEtablissementsQuery(siren));

        return Ok(result);
    }

    /// <summary>
    /// Récupère le dernier chiffre d'affaires connu de l'entreprise en euros
    /// </summary>
    /// <param name="siren"></param>
    /// <param name="annee"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}/chiffre-affaires/{annee}")]
    [HttpGet]
    [ProducesResponseType(typeof(FinanceParAnnee), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirDernierChiffreAffaires([Required][FromRoute] string siren, [Required][FromRoute] string annee)
    {
        FinanceParAnnee result = await _mediator.Send(new ObtenirChiffreAffairesQuery(siren, annee));

        return Ok(result);
    }

    /// <summary>
    /// Récupère l'effectif renseigné par rapport à une année donnée
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    [Route("api/[controller]/{siren}/effectif")]
    [HttpGet]
    [ProducesResponseType(typeof(EffectifSalarie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenirEffectif([Required][FromRoute] string siren)
    {
        EffectifSalarie result = await _mediator.Send(new ObtenirEffectifQuery(siren));

        return Ok(result);
    }
}