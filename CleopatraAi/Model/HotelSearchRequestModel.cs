namespace CleopatraAi.Model
{
    public class HotelSearchRequestModel
    {
        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        public int GuestCount { get; set; }

        public string? RoomType { get; set; }

        public decimal Budget { get; set; }
        public string? Hotel { get; set; }
    }
}
