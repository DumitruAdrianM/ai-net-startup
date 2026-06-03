using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace ai_net_startup.Tests;

/// <summary>
/// Smoke test for the integration testing setup. Verifies that
/// WebApplicationFactory&lt;Program&gt; can spin up the API in-memory and
/// receive an HTTP request against the default WeatherForecast endpoint.
/// If this fails, integration tests AI generates won't work either.
/// </summary>
public class WeatherForecastEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public WeatherForecastEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsFiveItems()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var items = await response.Content.ReadFromJsonAsync<WeatherForecastDto[]>();
        Assert.NotNull(items);
        Assert.Equal(5, items!.Length);
        Assert.All(items, item => Assert.False(string.IsNullOrEmpty(item.Summary)));
    }

    private record WeatherForecastDto(DateOnly Date, int TemperatureC, string? Summary);
}
