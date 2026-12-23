using Microsoft.AspNetCore.Mvc;
using CleopatraAi.Model;
using CleopatraAi.Services;

namespace CleopatraAi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResponseController : ControllerBase
    {
        private readonly AiAgentService _aiAgent;
        private readonly HotelService _hotelService;

        public ResponseController(AiAgentService aiAgent, HotelService hotelService)
        {
            _aiAgent = aiAgent;
            _hotelService = hotelService;
        }

        [HttpPost]
        public async Task<IActionResult> Respond(
            [FromBody] ChatRequestModel request)
        {
            if (string.IsNullOrWhiteSpace(request.Request))
            {
                return BadRequest(new AiAnalysisResultModel
                {
                    Category = "GENERAL",
                    Answer = "Please enter a message so I can help you."
                });
            }

            var response = await _aiAgent.ProcessMessageAsync(request.Request);
            return Ok(response);
        }
    }
}
