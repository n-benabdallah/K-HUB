using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly ILogger<NotesController> _logger;

        public NotesController(ILogger<NotesController> logger)
        {
            _logger = logger;
        }

        [Authorize(NoteEndpointPolicies.GetAll)]
        public async Task<IActionResult> GetAsync()
        {
            throw new NotImplementedException();

            return Ok();
        }
    }
}
