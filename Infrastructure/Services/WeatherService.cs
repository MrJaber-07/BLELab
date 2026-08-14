using Application.Common;
using Application.DTOs;
using Application.Exceptions;
using Application.Services;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private record GeoResponse(
            [property: JsonPropertyName("results")] List<GeoResult>? Results
        );

        private record GeoResult(
            [property: JsonPropertyName("latitude")] double Latitude,
            [property: JsonPropertyName("longitude")] double Longitude,
            [property: JsonPropertyName("name")] string Name,
            [property: JsonPropertyName("country")] string Country
        );

        private record WeatherResponse(
            [property: JsonPropertyName("current_weather")] CurrentWeather? CurrentWeather
        );

        private record CurrentWeather(
            [property: JsonPropertyName("temperature")] double Temperature,
            [property: JsonPropertyName("weathercode")] int WeatherCode
        );

        public async Task<WeatherInfoDto> GetWeatherForLocationAsync(string location)
        {
            string geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(location)}&count=1&language=en&format=json";
            var geoResponse = await _httpClient.GetFromJsonAsync<GeoResponse>(geoUrl);

            if (geoResponse?.Results == null || geoResponse.Results.Count == 0)
            {
                throw new BaseServiceException(
                    $"Location '{location}' not found.",
                    ExceptionCodes.ItemNotFound);
            }

            var matchedLocation = geoResponse.Results[0];

            string weatherUrl = $"https://api.open-meteo.com/v1/forecast?latitude={matchedLocation.Latitude}&longitude={matchedLocation.Longitude}&current_weather=true";
            var weatherData = await _httpClient.GetFromJsonAsync<WeatherResponse>(weatherUrl);

            if (weatherData?.CurrentWeather == null)
            {
                throw new BaseServiceException(
                    "Unable to fetch weather data.",
                    ExceptionCodes.Operation);
            }

            return new WeatherInfoDto
            {
                Location = $"{matchedLocation.Name}, {matchedLocation.Country}",
                Temperature = weatherData.CurrentWeather.Temperature,
                Condition = GetWeatherCondition(weatherData.CurrentWeather.WeatherCode)
            };
        }

        private string GetWeatherCondition(int code) => code switch
        {
            0 => "Clear Sky",
            1 => "Mainly Clear",
            2 => "Partly Cloudy",
            3 => "Overcast",
            45 or 48 => "Foggy",
            51 or 53 or 55 => "Drizzle",
            61 or 63 or 65 => "Rain",
            71 or 73 or 75 => "Snowfall",
            80 or 81 or 82 => "Rain Showers",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Unknown"
        };
    }
}