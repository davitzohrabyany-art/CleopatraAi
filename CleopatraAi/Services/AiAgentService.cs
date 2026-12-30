using CleopatraAi.Db;
using CleopatraAi.Db.Model;
using CleopatraAi.Model;
using Microsoft.Extensions.AI;
using System.Text.Json;

namespace CleopatraAi.Services
{
    public class AiAgentService
    {
        private readonly IChatClient _chatClient;
        private readonly HotelService _hotelService;
        private readonly HotelDbContext _dbContext;
        private readonly ConversationService _conversationService;

        public AiAgentService(
            IChatClient chatClient,
            HotelService hotelService,
            HotelDbContext dbContext,
            ConversationService conversationService)
        {
            _chatClient = chatClient;
            _hotelService = hotelService;
            _dbContext = dbContext;
            _conversationService = conversationService;
        }

        public async Task<AiAnalysisResultModel> ProcessMessageAsync(string message, Guid conversationId)
        {
            if (conversationId == Guid.Empty)
            {
                conversationId = Guid.NewGuid();

                _dbContext.ConversationStates.Add(new HotelConversation
                {
                    ConversationId = conversationId,
                    UpdatedAt = DateTime.UtcNow
                });

                await _dbContext.SaveChangesAsync();
            }

            var previousState = await _conversationService.GetConversationStateAsync(conversationId);
            var conversationContext = JsonSerializer.Serialize(new
            {
                previousState?.Hotel,
                previousState?.GuestCount,
                previousState?.CheckIn,
                previousState?.CheckOut,
                previousState?.RoomType,
                previousState?.Budget,
                previousState?.Currency
            });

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
    Existing conversation details are provided below. Combine them with the new
    message; keep prior values unless the user explicitly changes them. Return
    the complete combined details, not only values mentioned in the latest message.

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
    -Give available hotel information when possible and its needed (like user wants to book), but do not provide unverified information.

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
      "answer": "A clear answer to the user's message.",
      "roomsInHotelFromDb": [],
      "hotel": null
    }

    Previously collected conversation details (JSON): {{conversationContext}}

    Latest user message: {{message}}
    """
);

            var responseText = response.Text.Trim();

            if (string.IsNullOrWhiteSpace(responseText))
            {
                return new AiAnalysisResultModel
                {
                    ConversationId = conversationId,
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
            catch (JsonException ex)
            {
                throw new Exception(
                    $"AI returned invalid JSON: {responseText}", ex);
            }

            if (result is null)
            {
                return new AiAnalysisResultModel
                {
                    ConversationId = conversationId,
                    Category = "GENERAL",
                    Answer = "I couldn't understand the response. Please try asking another way."
                };
            }

            result.ConversationId = conversationId;
            result.Hotel ??= previousState?.Hotel;
            result.GuestCount ??= previousState?.GuestCount;
            result.CheckIn ??= previousState?.CheckIn;
            result.CheckOut ??= previousState?.CheckOut;
            result.RoomType ??= previousState?.RoomType;
            result.Budget ??= previousState?.Budget;
            result.Currency ??= previousState?.Currency;

            await _conversationService.UpdateConversationStateAsync(conversationId, result);

            if (string.IsNullOrWhiteSpace(result.Answer))
            {
                result.Answer = result.RequiresHotelService
                    ? "I don't have enough verified hotel information to answer that. Please provide more details or contact the hotel."
                    : "I couldn't generate a complete answer. Please try rephrasing your question.";
            }

            if (!result.MissingInformation?.Any() == true && result.Budget != null && result.Currency != null && result.CheckIn != null && result.CheckOut != null && result.GuestCount != null && !string.IsNullOrWhiteSpace(result.Hotel))
            {
                var queryResult = await _hotelService.GetAvailableRoomsAsync(
                    result.CheckIn.Value,
                    result.CheckOut.Value,
                    result.GuestCount.Value,
                    result.RoomType ?? string.Empty,
                    result.Budget.Value,
                    result.Hotel ?? string.Empty);
                result.RoomsInHotelFromDb = queryResult;
                if (result.RoomsInHotelFromDb.Any()) {
                    result.Answer = "Here is your options based on the provided details. Please note that availability and prices may vary, so it's best to check with the hotel directly for the most accurate information.";
                }
                else
                {
                    result.Answer = "Unfortunately, there are no available rooms that match your criteria. Please consider adjusting your search parameters or contacting the hotel for further assistance.";

                }
            }

            return result;
        }
    }
}
