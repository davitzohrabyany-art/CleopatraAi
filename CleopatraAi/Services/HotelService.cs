using System.Data.Common;

namespace CleopatraAi.Services
{
    public class HotelService
    {
        private readonly HttpClient _httpClient;

        public HotelService(HttpClient httpClient)
        {
            _httpClient = httpClient;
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
    }
}
