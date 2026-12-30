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
                    ConversationId = request.ConversationId,
                    Category = "GENERAL",
                    Answer = "Please enter a message so I can help you."
                });
            }

            var response = await _aiAgent.ProcessMessageAsync(request.Request, request.ConversationId);
            return Ok(response);
        }

        [HttpPost("options")]
        public async Task<IActionResult> FindOptions(
            [FromBody] HotelSearchRequestModel request)
        {
            if (request.CheckOut.Date <= request.CheckIn.Date)
            {
                return BadRequest(new
                {
                    error = "CheckOut must be later than CheckIn."
                });
            }

            if (request.GuestCount < 1)
            {
                return BadRequest(new
                {
                    error = "GuestCount must be at least 1."
                });
            }

            if (request.Budget < 0)
            {
                return BadRequest(new
                {
                    error = "Budget cannot be negative."
                });
            }

            var options = await _hotelService.GetAllInformationNeeded(
                request.CheckIn,
                request.CheckOut,
                request.GuestCount,
                request.RoomType ?? string.Empty,
                request.Budget,
                request.Hotel ?? string.Empty);

            return Content(options, "application/json");
        }
    }
}
