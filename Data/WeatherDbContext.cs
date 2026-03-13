using Microsoft.EntityFrameworkCore;
using WeatherService.Models;

namespace WeatherService.Data
{
    public class WeatherDbContext : DbContext
    {
        public WeatherDbContext(DbContextOptions<WeatherDbContext> options)
            : base(options)
        {
        }

        public DbSet<WeatherData> WeatherRecords { get; set; }
        public DbSet<WeatherAlertSubscription> AlertSubscriptions { get; set; }
    }
}
