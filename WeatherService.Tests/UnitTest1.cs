using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace WeatherService.Tests;

public class WeatherApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public WeatherApiTests(WebApplicationFactory<Program> factory)
    {
        // This starts your API in-memory
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetForecast_ReturnsSuccessAndJson_ForValidCity()
    {
        // 1. Arrange: Define your city and the correct URL
        // Based on [HttpGet("forecast")], the URL is /weather/forecast (if controller is Weather)
        // or just /forecast. Let's try /forecast first.
        var city = "Singapore";
        var url = $"api/weather/forecast?city={city}";

        // 2. Act: Call the GET endpoint
        var response = await _client.GetAsync(url);

        // 3. Assert: Verify the result
        if (response.StatusCode == HttpStatusCode.InternalServerError)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new Exception($"API Crashed with 500! Error: {errorBody}");
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        // Verify that the content type is actually JSON
        Assert.Equal("application/json", response.Content.Headers.ContentType?.ToString());
    }
}