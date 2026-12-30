using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using CleopatraAi.Db;
using CleopatraAi.Db.Model;
using Microsoft.EntityFrameworkCore;

namespace CleopatraAi.Services
{
    public class HotelService
    {
        private readonly HttpClient _httpClient;
        private readonly HotelDbContext _dbContext;

        public HotelService(HttpClient httpClient, HotelDbContext dbContext)
        {
            _httpClient = httpClient;
            _dbContext = dbContext;
        }

        public async Task<string> GetHotelInformationAsync()
        {
            var response = await _httpClient.GetAsync(
                "/api/hotels/information");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetHotelAvailabilityAsync(DateTime checkIn, DateTime checkOut, int guestCount)
        {
            var response = await _httpClient.GetAsync(
                $"/api/hotels/availability?checkIn={checkIn:yyyy-MM-dd}&checkOut={checkOut:yyyy-MM-dd}&guestCount={guestCount}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetHotelPricesAsync(DateTime checkIn, DateTime checkOut, int guestCount, string roomType)
        {
            var response = await _httpClient.GetAsync(
                $"/api/hotels/prices?checkIn={checkIn:yyyy-MM-dd}&checkOut={checkOut:yyyy-MM-dd}&guestCount={guestCount}&roomType={roomType}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetHotelFacilitiesAsync()
        {
            var response = await _httpClient.GetAsync(
                "/api/hotels/facilities");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetHotelLocationAsync()
        {
            var response = await _httpClient.GetAsync(
                "/api/hotels/location");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetHotelAsync(string hotelName)
        {
            var response = await _httpClient.GetAsync(
                $"/api/hotels/{hotelName}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetHotelPoliciesAsync()
        {
            var response = await _httpClient.GetAsync(
                "/api/hotels/policies");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetHotelBookingsAsync(DateTime checkIn, DateTime checkOut, int guestCount, string roomType)
        {
            var response = await _httpClient.GetAsync(
                $"/api/hotels/bookings?checkIn={checkIn:yyyy-MM-dd}&checkOut={checkOut:yyyy-MM-dd}&guestCount={guestCount}&roomType={roomType}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetAllInformationNeeded(
            DateTime checkIn,
            DateTime checkOut,
            int guestCount,
            string roomType,
            decimal budget,
            string hotel)
        {
            if (checkOut <= checkIn)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(checkOut),
                    "Check-out must be later than check-in.");
            }

            if (guestCount < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(guestCount),
                    "At least one guest is required.");
            }

            if (budget < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(budget),
                    "Budget cannot be negative.");
            }

            var stayNights = (checkOut.Date - checkIn.Date).Days;
            var arrivalMonth = checkIn.ToString("MMMM", CultureInfo.InvariantCulture);
            var requestedRoomType = roomType?
            .Replace("Type ", "", StringComparison.OrdinalIgnoreCase)
            .Trim();

            var matchingBookings = await _dbContext.HotelBookings
                .AsNoTracking()
                .Where(booking =>
                    !booking.IsCanceled &&
                    booking.ArrivalYear == checkIn.Year &&
                    booking.ArrivalMonth == arrivalMonth &&
                    booking.ArrivalDay == checkIn.Day &&
                    booking.Adults + (booking.Children ?? 0) + booking.Babies >= guestCount &&
                    booking.WeekendNights + booking.WeekNights >= stayNights &&
                    booking.Hotel == hotel &&
                    booking.ADR <= budget &&
                    (string.IsNullOrEmpty(requestedRoomType) ||
                     booking.ReservedRoomType == requestedRoomType))
                .OrderBy(booking => booking.ADR)
                .Take(10)
                .Select(booking => new
                {
                    booking.Hotel,
                    booking.ArrivalYear,
                    booking.ArrivalMonth,
                    booking.ArrivalDay,
                    booking.WeekendNights,
                    booking.WeekNights,
                    booking.Adults,
                    booking.Children,
                    booking.Babies,
                    booking.ReservedRoomType,
                    historicalAdrPerNight = booking.ADR,
                    estimatedHistoricalStayCost = booking.ADR * stayNights,
                    booking.ReservationStatus
                })
                .ToListAsync();

            return JsonSerializer.Serialize(new
            {
                dataType = "historical booking records; not live inventory or current pricing",
                requestedCheckIn = checkIn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                requestedCheckOut = checkOut.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                guestCount,
                requestedRoomType,
                maximumHistoricalAdr = budget,
                matchingHistoricalBookings = matchingBookings.Count,
                hotel = matchingBookings.FirstOrDefault()?.Hotel,
                examples = matchingBookings
            });
        }

        public async Task<List<int?>> GetAvailableRoomsAsync(DateTime checkIn,
            DateTime checkOut,
            int guestCount,
            string roomType,
            decimal budget,
            string hotel)
        {

            if (checkOut <= checkIn)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(checkOut),
                    "Check-out must be later than check-in.");
            }

            if (guestCount < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(guestCount),
                    "At least one guest is required.");
            }

            if (budget < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(budget),
                    "Budget cannot be negative.");
            }

            var stayNights = (checkOut.Date - checkIn.Date).Days;
            var arrivalMonth = checkIn.ToString("MMMM", CultureInfo.InvariantCulture);
            var requestedRoomType = roomType?
            .Replace("Type ", "", StringComparison.OrdinalIgnoreCase)
            .Trim();
            var matchingBookings = await _dbContext.HotelBookings
                .AsNoTracking()
                .Where(booking =>
                    !booking.IsCanceled &&
                    booking.ArrivalYear == checkIn.Year &&
                    booking.ArrivalMonth == arrivalMonth &&
                    booking.ArrivalDay == checkIn.Day &&
                    booking.Adults + (booking.Children ?? 0) + booking.Babies >= guestCount &&
                    booking.WeekendNights + booking.WeekNights >= stayNights &&
                    booking.Hotel == hotel &&
                    booking.ADR <= budget &&
                    (string.IsNullOrEmpty(requestedRoomType) ||
                     booking.ReservedRoomType == requestedRoomType))
                .OrderBy(booking => booking.ADR)
                .Take(10)
                .Select(booking => booking.RoomNumber
                )
                .ToListAsync();
            return matchingBookings;
        }
    }
}
