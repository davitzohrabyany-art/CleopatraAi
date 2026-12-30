namespace CleopatraAi.Db.Model
{
    public class HotelConversation
    {
        public Guid ConversationId { get; set; }

        public string? Hotel { get; set; }

        public int? GuestCount { get; set; }

        public DateTime? CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public string? RoomType { get; set; }

        public decimal? Budget { get; set; }

        public string? Currency { get; set; }

        public DateTime UpdatedAt { get; set; }

        }
}