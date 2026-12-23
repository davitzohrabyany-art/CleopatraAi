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
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Booking CSV file was not found.", filePath);
            }

            await _context.Database.EnsureCreatedAsync();

            var existingCount = await _context.HotelBookings.CountAsync();
            if (existingCount > 0)
            {
                throw new InvalidOperationException(
                    $"HotelBookings already contains {existingCount} records. Import was stopped to avoid duplicates.");
            }

            using var reader = new StreamReader(filePath);
            using var csv = CsvReader.Create(reader, CsvReaderOptions.Default);
            await using var transaction = await _context.Database.BeginTransactionAsync();

            const int batchSize = 1000;
            var batch = new List<HotelBooking>(batchSize);
            var importedCount = 0;

            await foreach (var record in csv.GetRecordsAsync<dynamic>())
            {
                batch.Add(new HotelBooking
                {
                    Hotel = record.hotel,
                    IsCanceled = Convert.ToBoolean(Convert.ToInt32(record.is_canceled)),
                    LeadTime = Convert.ToInt32(record.lead_time),
                    ArrivalYear = Convert.ToInt32(record.arrival_date_year),
                    ArrivalMonth = record.arrival_date_month,
                    ArrivalDay = Convert.ToInt32(record.arrival_date_day_of_month),
                    WeekendNights = Convert.ToInt32(record.stays_in_weekend_nights),
                    WeekNights = Convert.ToInt32(record.stays_in_week_nights),
                    Adults = Convert.ToInt32(record.adults),
                    Children = string.IsNullOrWhiteSpace(Convert.ToString(record.children))
                        ? null
                        : Convert.ToInt32(record.children),
                    Babies = Convert.ToInt32(record.babies),
                    Meal = record.meal,
                    Country = record.country,
                    ReservedRoomType = record.reserved_room_type,
                    ADR = Convert.ToDecimal(record.adr, CultureInfo.InvariantCulture),
                    ReservationStatus = record.reservation_status
                });

                if (batch.Count == batchSize)
                {
                    importedCount += await SaveBatchAsync(batch);
                }
            }

            if (batch.Count > 0)
            {
                importedCount += await SaveBatchAsync(batch);
            }

            await transaction.CommitAsync();
            return importedCount;
        }

        private async Task<int> SaveBatchAsync(List<HotelBooking> batch)
        {
            var batchCount = batch.Count;
            await _context.HotelBookings.AddRangeAsync(batch);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();
            batch.Clear();
            return batchCount;
        }
    }
}