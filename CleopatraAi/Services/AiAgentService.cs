using Microsoft.Extensions.AI;
using CleopatraAi.Model;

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

        public async Task<string> ProcessMessageAsync(string message)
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
    - For GENERAL questions, provide a helpful answer.
    - For NOT_RELATED requests, politely redirect the user.
    - For HOTEL_INFO requests, leave answer null if hotel
      information must first be retrieved.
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
      "answer": null
    }

    User message: {{message}}
    """
);

            var decision = response.Text.Trim();

            return decision;
        }
    }
}
