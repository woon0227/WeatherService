using System.Text.Json;

namespace WeatherService.Services
{
    public class OpenWeatherService
    {
        private readonly HttpClient _httpClient;

        private string apiKey = "266ee5057cb47bdc2d0ecbae52766686";

        public OpenWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(double temp, double humidity)> GetWeather(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

            var response = await _httpClient.GetStringAsync(url);

            using var doc = JsonDocument.Parse(response);

            var main = doc.RootElement.GetProperty("main");

            var temp = main.GetProperty("temp").GetDouble();
            var humidity = main.GetProperty("humidity").GetDouble();

            return (temp, humidity);
        }
        public async Task<string> GetForecast(string city)
        {

            var url = $"https://api.openweathermap.org/data/2.5/forecast?q={city}&appid={apiKey}&units=metric";

            var response = await _httpClient.GetStringAsync(url);

            return response;
        }
    }
}