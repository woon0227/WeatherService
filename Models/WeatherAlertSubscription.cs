namespace WeatherService.Models
{
    public class WeatherAlertSubscription
    {
        public int Id { get; set; }

        public string City { get; set; } = "";

        public double TemperatureThreshold { get; set; }

        public string Email { get; set; } = "";
    }
}