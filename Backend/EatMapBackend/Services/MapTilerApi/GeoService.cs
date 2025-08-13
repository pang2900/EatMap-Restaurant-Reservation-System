using System.Text.Json;

namespace EatMapBackend.Services.MapTilerApi {
    public class GeoService {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public GeoService(IHttpClientFactory httpClientFactory, IConfiguration config) {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        public async Task<(double lat, double lng)?> GeocodeAddressAsync(string address) {
            if (string.IsNullOrWhiteSpace(address))
                return null;

            var encoded = Uri.EscapeDataString(address.Trim());
            var apiKey = _config["MapTiler:ApiKey"];

            var url = $"https://api.maptiler.com/geocoding/{encoded}.json?key={apiKey}&country=tw&limit=1&fuzzyMatch=false";

            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var features = doc.RootElement.GetProperty("features");
            if (features.GetArrayLength() == 0)
                return null;

            var center = features[0].GetProperty("center");
            var lng = center[0].GetDouble();
            var lat = center[1].GetDouble();

            return (lat, lng);
        }
    }
}
