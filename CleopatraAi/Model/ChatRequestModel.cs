namespace CleopatraAi.Model
{
    public class ChatRequestModel
    {
        public required Guid ConversationId { get; set; }
        public string Request { get; set; } = string.Empty;

    }
}
