using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using CleopatraAi.Model;
using CleopatraAi.Services;

namespace CleopatraAi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResponseController : ControllerBase
    {
        private readonly AiAgentService _aiAgent;

        public ResponseController(AiAgentService aiAgent)
        {
            _aiAgent = aiAgent;
        }

        [HttpPost]
        public async Task<IActionResult> Respond(
            [FromBody] ChatRequestModel request)
        {
            var response = await _aiAgent.ProcessMessageAsync(
                request.Request);

            return Ok(response);
        }
    }
}
