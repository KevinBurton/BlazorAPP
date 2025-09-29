using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BlazorApp.Components.Models;
using Newtonsoft.Json.Linq;

namespace BlazorApp.Components.Services
{
    public class WeatherForecastService : IWeatherForecastService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public WeatherForecastService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }
        public async Task<WeatherForecast> LoadForecastAsync(string city)
        {
            var locationApiBaseUrl = _config["locationApiBaseUrl"];
            var locationApiKey = _config["locationApiKey"];
            var weatherApiBaseUrl = _config["weatherApiBaseUrl"];
            var weatherApiKey = _config["weatherApiKey"];
            var cityLocation = await _httpClient.GetAsync($"{locationApiBaseUrl}?address={city}&key={locationApiKey}");
            cityLocation.EnsureSuccessStatusCode();
            string cityLocationResponseBody = await cityLocation.Content.ReadAsStringAsync();
            JObject cityLocationJson = JObject.Parse(cityLocationResponseBody);
            if(cityLocationJson == null || (string)cityLocationJson["status"] != "OK")
            {
                throw new Exception($"City {city} not found");
            }   
            JArray cityLocationResults = (JArray)cityLocationJson["results"];
            if(cityLocationResults == null || cityLocationResults.Count == 0)
            {
                throw new Exception($"City location not found - {city}");
            }
            var formattedName = (string)cityLocationResults[0]["formatted_address"];
            var lat = (string)cityLocationResults[0]["geometry"]["location"]["lat"];
            var lng = (string)cityLocationResults[0]["geometry"]["location"]["lng"];
            var localForecast = await _httpClient.GetAsync($"{weatherApiBaseUrl}?key={weatherApiKey}&location.latitude={lat}&location.longitude={lng}&days=4");
            localForecast.EnsureSuccessStatusCode();
            string responseBody = await localForecast.Content.ReadAsStringAsync();
            JObject json = JObject.Parse(responseBody);
            JArray jsonForecasts = (JArray)json["forecastDays"];
            var weatherForecast = new WeatherForecast(formattedName);

            foreach (var jsonForecast in jsonForecasts)
            {
                JObject displayDate = (JObject)jsonForecast["displayDate"];
                JObject daytimeForecast = (JObject)jsonForecast["daytimeForecast"];
                JObject weatherCondition = (JObject)daytimeForecast["weatherCondition"];
                JObject weatherDescripton = (JObject)weatherCondition["description"];
                JObject maxTemperature = (JObject)jsonForecast["maxTemperature"];
                weatherForecast.Forecasts.Add(new Forecast
                {
                    Date = new DateOnly((int)displayDate["year"], (int)displayDate["month"], (int)displayDate["day"]),
                    Summary = weatherDescripton["text"].ToString(),
                    TemperatureC = (int)maxTemperature["degrees"]
                });
            }
            return weatherForecast;
        }
    }
}