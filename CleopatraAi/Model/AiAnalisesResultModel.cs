namespace CleopatraAi.Model
{
    public class AiAnalysisResultModel
    {
        public Guid ConversationId { get; set; }
        public string? Hotel { get; set; }
        public required string Category { get; set; }

        public bool RequiresHotelService { get; set; }

        public int? GuestCount { get; set; }

        public DateTime? CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public string? RoomType { get; set; }

        public decimal? Budget { get; set; }

        public string? Currency { get; set; }

        public List<string> MissingInformation { get; set; } = [];
        public List<int?> RoomsInHotelFromDb { get; set; } = [];

        public string? Answer { get; set; }
    }
}
