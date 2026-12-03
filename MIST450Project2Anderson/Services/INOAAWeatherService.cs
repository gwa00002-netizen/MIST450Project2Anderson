using MIST450Project2Anderson.Models;

namespace MIST450Project2Anderson.Services
{
    public interface INOAAWeatherService
    {
        Task<WeatherData> GetWeatherAsync(string city);
    }
}
