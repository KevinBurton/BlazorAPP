namespace BlazorApp.Components.Models
{
    public class WeatherForecast
    {
        public WeatherForecast()
        {
            Forecasts = new List<Forecast>();
        }
        public WeatherForecast(string city)
        {
            City = city;
            Forecasts = new List<Forecast>();
        }

        public string? City { get; set; }
        public List<Forecast> Forecasts { get; set; } = new List<Forecast>();
    }
}