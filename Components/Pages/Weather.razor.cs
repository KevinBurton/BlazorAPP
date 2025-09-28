using BlazorApp.Components.Models;
using BlazorApp.Components.Pages;
using BlazorApp.Components.Services;
using Microsoft.AspNetCore.Components;

public partial class Weather: ComponentBase
{
    [Inject]
    private WeatherForecastService WeatherService { get; set; } = default!;

    private WeatherForecast forecast = new WeatherForecast();


    private async Task LoadWeather(string city)
    {
        forecast = await WeatherService.LoadForecastAsync(city);
    }
}