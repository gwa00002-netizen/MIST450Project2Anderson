using System.Text.Json;
using MIST450Project2Anderson.Models;

namespace MIST450Project2Anderson.Services
{
    public class NOAAWeatherService : INOAAWeatherService
    {
        private readonly HttpClient _httpClient;

        public NOAAWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SnowCast/1.0 (student project)");
        }

        public async Task<WeatherData> GetWeatherAsync(string city)
        {
            
            string geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&countryCode=US";
            using var geoJson = JsonDocument.Parse(await _httpClient.GetStringAsync(geoUrl));
            var location = geoJson.RootElement.GetProperty("results")[0];
            double latitude = location.GetProperty("latitude").GetDouble();
            double longitude = location.GetProperty("longitude").GetDouble();

          
            string pointsUrl = $"https://api.weather.gov/points/{latitude},{longitude}";
            using var pointsJson = JsonDocument.Parse(await _httpClient.GetStringAsync(pointsUrl));
            string forecastUrl = pointsJson.RootElement.GetProperty("properties").GetProperty("forecast").GetString();

           
            using var forecastJson = JsonDocument.Parse(await _httpClient.GetStringAsync(forecastUrl));
            var firstPeriod = forecastJson.RootElement.GetProperty("properties").GetProperty("periods")[0];

           
            return new WeatherData
            {
                City = city,
                Temperature = firstPeriod.GetProperty("temperature").GetInt32(),
                WindSpeed = firstPeriod.GetProperty("windSpeed").GetString(),
                Forecast = firstPeriod.GetProperty("shortForecast").GetString()
            };
        }
    }
}
