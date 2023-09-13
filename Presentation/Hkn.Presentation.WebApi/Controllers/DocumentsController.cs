using Asp.Versioning;
using Hkn.Application.Modules.Documents.Features;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers;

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

    [HttpGet]
    [Authorize(DocumentEndpointPolicies.GetAll)]
    public async Task<IActionResult> GetAsync()
    {
        var documents = await _mediator.Send(
            new ListerDocumentsQuery(),
            HttpContext.RequestAborted);

        return Ok(documents);
    }

    [HttpPost]
    [Authorize(DocumentEndpointPolicies.Post)]
    public async Task<IActionResult> PostAsync(
        [Required][FromForm] IFormFile file)
    {
        var document = await _mediator.Send(new CreerDocumentCommand
        {
            Name = file.FileName,
            Document = file.OpenReadStream(),
            ContentType = file.ContentType,
        });

        return Ok(document);
    }

    [HttpGet("{documentId:Guid}/securiser")]
    [Authorize(DocumentEndpointPolicies.Get)]
    public async Task<IActionResult> GetAsync([Required][FromRoute] Guid documentId)
    {
        var result = await _mediator.Send(
            new ObtenirDocumentPdfCommand
            {
                Id = documentId
            });

        if (result.Item1 is null || result.Item2 is null)
            return NotFound(documentId);

        return File(
            result.Item2, 
            result.Item1.MimeType, 
            result.Item1.Name);
    }
}
