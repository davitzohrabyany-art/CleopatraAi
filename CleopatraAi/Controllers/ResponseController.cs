using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using CleopatraAi.Model;

namespace CleopatraAi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResponseController : ControllerBase
    {
        private readonly IChatClient _chatClient;
        public ResponseController(IChatClient chatClient)
        {
            _chatClient = chatClient;
        }
        [HttpPost]
        public async Task<IActionResult> Translate(
        [FromBody] TranslationRequestModel request)
        {
            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are a professional translation agent.
                Translate accurately between human languages.
                Follow the user's instructions.
                Return only the translated text.
                """),

            new(ChatRole.User,
                $"""
                Source language: {request.SourceLanguage}
                Target language: {request.TargetLanguage}

                Text:
                {request.Text}
                """)
        };
            var response = await _chatClient.GetResponseAsync(messages);

            return Ok(new
            {
                OriginalText = request.Text,
                Translation = response.Text
            });
        }
    }
}
