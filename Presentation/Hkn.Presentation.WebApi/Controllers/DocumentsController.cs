using Asp.Versioning;
using Hkn.Application.Modules.Documents.Features;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers
{
    [ApiVersion(1.0, "dev")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DocumentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(AdresseEndpointPolicies.Post)]
        public async Task<IActionResult> PostAsync([Required][FromForm] IFormFile file)
        {
            var document = await _mediator.Send(new CreerDocumentCommand
            {

            });
            return Ok();
        }

    }
}
