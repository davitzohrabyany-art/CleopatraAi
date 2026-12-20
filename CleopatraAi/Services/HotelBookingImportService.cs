using CsvHelper;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using CleopatraAi.Db;
using CleopatraAi.Db.Model;

namespace CleopatraAi.Services
{
    public class HotelBookingImportService
    {
        private readonly HotelDbContext _context;

        public HotelBookingImportService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<int> ImportBookingsAsync(string filePath)
        {
            using var reader = new StreamReader(filePath);

            using var csv = CsvReader.Create(
                reader,
                CsvReaderOptions.Default
            );

            var bookings = new List<HotelBooking>();

            await foreach (var record in csv.GetRecordsAsync<dynamic>())
            {
                var booking = new HotelBooking
                {
                    Hotel = record.hotel,
                    IsCanceled = Convert.ToBoolean(
                        Convert.ToInt32(record.is_canceled)
                    ),
                    LeadTime = Convert.ToInt32(record.lead_time),
                    ArrivalYear = Convert.ToInt32(record.arrival_date_year),
                    ArrivalMonth = record.arrival_date_month,
                    ArrivalDay = Convert.ToInt32(record.arrival_date_day_of_month),
                    WeekendNights = Convert.ToInt32(record.stays_in_weekend_nights),
                    WeekNights = Convert.ToInt32(record.stays_in_week_nights),
                    Adults = Convert.ToInt32(record.adults),
                    Children = string.IsNullOrWhiteSpace(
                        Convert.ToString(record.children))
                        ? null
                        : Convert.ToInt32(record.children),
                    Babies = Convert.ToInt32(record.babies),
                    Meal = record.meal,
                    Country = record.country,
                    ReservedRoomType = record.reserved_room_type,
                    ADR = Convert.ToDecimal(
                        record.adr,
                        CultureInfo.InvariantCulture
                    ),
                    ReservationStatus = record.reservation_status
                };

                bookings.Add(booking);
            }

            const int batchSize = 1000;
            int importedCount = 0;

            foreach (var batch in bookings.Chunk(batchSize))
            {
                await _context.HotelBookings.AddRangeAsync(batch);

                await _context.SaveChangesAsync();

                importedCount += batch.Length;
            }

            return importedCount;
        }
    }
}