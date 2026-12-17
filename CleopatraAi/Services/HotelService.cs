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
    }
}
