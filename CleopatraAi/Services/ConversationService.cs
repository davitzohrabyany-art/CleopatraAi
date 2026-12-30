using CleopatraAi.Db;
using CleopatraAi.Db.Model;
using CleopatraAi.Model;

namespace CleopatraAi.Services;

public class ConversationService
{
    private readonly HotelDbContext _dbContext;

    public ConversationService(HotelDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<HotelConversation?> GetConversationStateAsync(Guid conversationId)
    {
        return _dbContext.ConversationStates.FindAsync(conversationId).AsTask();
    }

    public async Task UpdateConversationStateAsync(Guid conversationId, AiAnalysisResultModel analysisResult)
    {
        if (conversationId == Guid.Empty)
        {
            throw new ArgumentException("Conversation ID must not be empty.", nameof(conversationId));
        }

        var conversationState = await _dbContext.ConversationStates.FindAsync(conversationId);
        if (conversationState is null)
        {
            conversationState = new HotelConversation
            {
                ConversationId = conversationId
            };
            _dbContext.ConversationStates.Add(conversationState);
        }

        conversationState.Hotel = analysisResult.Hotel ?? conversationState.Hotel;
        conversationState.GuestCount = analysisResult.GuestCount ?? conversationState.GuestCount;
        conversationState.CheckIn = ToUtc(analysisResult.CheckIn) ?? conversationState.CheckIn;
        conversationState.CheckOut = ToUtc(analysisResult.CheckOut) ?? conversationState.CheckOut;
        conversationState.RoomType = analysisResult.RoomType ?? conversationState.RoomType;
        conversationState.Budget = analysisResult.Budget ?? conversationState.Budget;
        conversationState.Currency = analysisResult.Currency ?? conversationState.Currency;
        conversationState.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();
    }

    private static DateTime? ToUtc(DateTime? value)
    {
        if (value is null)
        {
            return null;
        }

        return value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
        };
    }
}
