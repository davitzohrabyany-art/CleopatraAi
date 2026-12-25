namespace CleopatraAi.Db.Model
{
    public class HotelBooking
    {
        public int BookingId { get; set; }

        public string? Hotel { get; set; }

        public bool IsCanceled { get; set; }

        public int LeadTime { get; set; }

        public int ArrivalYear { get; set; }

        public string? ArrivalMonth { get; set; }

        public int ArrivalDay { get; set; }

        public int WeekendNights { get; set; }

        public int WeekNights { get; set; }

        public int Adults { get; set; }

        public int? Children { get; set; }

        public int Babies { get; set; }

        public int? RoomNumber { get; set; }

        public string? Meal { get; set; }

        public string? Country { get; set; }

        public string? ReservedRoomType { get; set; }

        public decimal ADR { get; set; }

        public string? ReservationStatus { get; set; }
    }
}