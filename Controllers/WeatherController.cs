using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeatherService.Data;
using WeatherService.Models;
using WeatherService.Services;
using System.Text;


namespace WeatherService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly OpenWeatherService _weatherService;
        private readonly WeatherDbContext _context;

        public WeatherController(OpenWeatherService weatherService, WeatherDbContext context)
        {
            _weatherService = weatherService;
            _context = context;
        }
        [HttpGet("forecast")]
        public async Task<IActionResult> GetForecast(string city)
        {
            var forecast = await _weatherService.GetForecast(city);

            return Content(forecast, "application/json");
        }
        [HttpPost("fetch")]
        public async Task<IActionResult> FetchWeather(string city)
        {
            var result = await _weatherService.GetWeather(city);

            var data = new WeatherData
            {
                City = city,
                Temperature = result.temp,
                Humidity = result.humidity,
                Timestamp = DateTime.UtcNow
            };

            _context.WeatherRecords.Add(data);

            await _context.SaveChangesAsync();
            var alerts = _context.AlertSubscriptions
            .Where(x => x.City == city && result.temp >= x.TemperatureThreshold)
            .ToList();

            if (alerts.Any())
            {
                Console.WriteLine("Weather alert triggered!");
            }
            return Ok(data);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(string city)
        {
            var records = await _context.WeatherRecords
                .Where(x => x.City == city)
                .OrderByDescending(x => x.Timestamp)
                .ToListAsync();

            return Ok(records);
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportWeather(string city)
        {
            var records = await _context.WeatherRecords
                .Where(x => x.City.ToUpper() == city.ToUpper())
                .OrderBy(x => x.Timestamp)
                .ToListAsync();

            var alerts = await _context.AlertSubscriptions
                .Where(x => x.City.ToUpper() == city.ToUpper())
                .ToListAsync();

            var csv = new StringBuilder();

            // CSV header
            csv.AppendLine("City,Temperature,Humidity,Timestamp,Email,TemperatureThreshold");

            foreach (var record in records)
            {
                if (alerts.Any())
                {
                    foreach (var alert in alerts)
                    {
                        csv.AppendLine($"{record.City},{record.Temperature},{record.Humidity},{record.Timestamp},{alert.Email},{alert.TemperatureThreshold}");
                    }
                }
                else
                {
                    csv.AppendLine($"{record.City},{record.Temperature},{record.Humidity},{record.Timestamp},,");
                }
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());

            return File(bytes, "text/csv", $"{city}_weather.csv");
        }
        [HttpPost("subscribe")]
        public async Task<IActionResult> SubscribeAlert(string city, double threshold, string email)
        {
            var sub = new WeatherAlertSubscription
            {
                City = city,
                TemperatureThreshold = threshold,
                Email = email
            };

            _context.AlertSubscriptions.Add(sub);

            await _context.SaveChangesAsync();

            return Ok(sub);
        }
    }
}