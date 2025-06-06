using Hkn.Application.Modules.Transactions.Features.Rib;
using Hkn.Application.Modules.Transactions.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class TransactionsController : ControllerBase
{
    /// <summary>
    /// Ajouter un rib
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-rib")]
    [HttpPost]
    [ProducesResponseType(typeof(TransactionRib), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTransactionRib([Required][FromBody] CreerTransactionRibCommand command)
    {
        TransactionRib result = await _mediator.Send(command);

        return Ok(result);
    }
}
