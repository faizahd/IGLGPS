using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IGGWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   // [Authorize]
    public class KnowledgeController : ControllerBase
    {
        private readonly IKnowledgeIngestionService _ingestionService;

        public KnowledgeController(IKnowledgeIngestionService ingestionService)
        {
            _ingestionService = ingestionService;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(26 * 1024 * 1024)]
        public async Task<IActionResult> Upload(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select a document.");

            var result = await _ingestionService.UploadAsync(
                file.FileName,
                file.OpenReadStream(),
                "GPS",
                cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Document uploaded and processed successfully.",
                data = result
            });
        }
    }
}
