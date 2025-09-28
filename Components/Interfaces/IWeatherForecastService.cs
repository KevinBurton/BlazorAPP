using BlazorApp.Components.Models;
namespace BlazorApp.Components.Services
{
    public interface IWeatherForecastService
    {
        Task<WeatherForecast> LoadForecastAsync(string city);
    }
}