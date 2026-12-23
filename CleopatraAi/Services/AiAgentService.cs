using System.Text.Json;
using CleopatraAi.Model;
using Microsoft.Extensions.AI;

namespace CleopatraAi.Services
{
    public class AiAgentService
    {
        private readonly IChatClient _chatClient;
        private readonly HotelService _hotelService;

        public AiAgentService(
            IChatClient chatClient,
            HotelService hotelService)
        {
            _chatClient = chatClient;
            _hotelService = hotelService;
        }

        public async Task<AiAnalysisResultModel> ProcessMessageAsync(string message)
        {
            var response = await _chatClient.GetResponseAsync(
    $$"""
    You are an AI hotel assistant for CleopatraAi.

    Analyze the user's message and return a structured JSON response.

    1. CLASSIFICATION:
    Determine the category:
    - HOTEL_INFO: Questions about hotel services, rooms,
      availability, prices, facilities, location or bookings.
    - GENERAL: General conversation and questions.
    - NOT_RELATED: Requests unrelated to the hotel or general conversation.

    2. INFORMATION EXTRACTION:
    Extract the following information when available:
    - guestCount: Number of guests.
    - checkIn: Check-in date.
    - checkOut: Check-out date.
    - roomType: Requested room type.
    - budget: Maximum budget.
    - currency: Budget currency.

    Do not invent missing information. Use null when unknown.

    3. HOTEL API DECISION:
    Determine whether actual hotel information is required.
    Set requiresHotelService to true only when external
    hotel data is needed to answer accurately.

    4. MISSING INFORMATION:
    Identify information needed to fulfill the request.
    Do not ask for information that is unnecessary.

    5. RESPONSE:
    - Always provide a helpful, non-empty answer. Never set answer to null.
    - For GENERAL questions, answer helpfully.
    - For NOT_RELATED requests, politely redirect the user.
    - For HOTEL_INFO requests you cannot verify, say what information is missing
      and ask a useful follow-up question. Do not leave answer empty.
    - Never invent room availability, prices or hotel policies.

    Return ONLY valid JSON in this format:

    {
      "category": "HOTEL_INFO",
      "requiresHotelService": true,
      "guestCount": null,
      "checkIn": null,
      "checkOut": null,
      "roomType": null,
      "budget": null,
      "currency": null,
      "missingInformation": [],
      "answer": "A clear answer to the user's message."
    }

    User message: {{message}}
    """
);

            var responseText = response.Text.Trim();
            if (string.IsNullOrWhiteSpace(responseText))
            {
                return new AiAnalysisResultModel
                {
                    Category = "GENERAL",
                    Answer = "I couldn't generate an answer just now. Please try again."
                };
            }

            AiAnalysisResultModel? result;
            try
            {
                result = JsonSerializer.Deserialize<AiAnalysisResultModel>(
                    responseText,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException)
            {
                return new AiAnalysisResultModel
                {
                    Category = "GENERAL",
                    Answer = responseText
                };
            }

            if (result is null)
            {
                return new AiAnalysisResultModel
                {
                    Category = "GENERAL",
                    Answer = "I couldn't understand the response. Please try asking another way."
                };
            }

            if (string.IsNullOrWhiteSpace(result.Answer))
            {
                result.Answer = result.RequiresHotelService
                    ? "I don't have enough verified hotel information to answer that. Please provide more details or contact the hotel."
                    : "I couldn't generate a complete answer. Please try rephrasing your question.";
            }
       
            return result;
        }
    }
}
