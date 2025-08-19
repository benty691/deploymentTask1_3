using System.Net.Http;
using System.Text.Json;

namespace WeatherApp
{
    class Program
    {
        private static readonly HttpClient client = new HttpClient();

        static async Task Main(string[] args)
        {
            Console.WriteLine($"Weather check for {DateTime.Now.Date}");
            Console.WriteLine("Enter a city name (or press Enter for Melbourne default):");

            string city = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(city))
            {
                city = "Melbourne";
            }

            Console.WriteLine($"Fetching weather for {city}...");

            await GetWeatherAsync(city);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static async Task GetWeatherAsync(string city)
        {
            string geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={city}&count=1&language=en&format=json";

            // Get coordinates
            HttpResponseMessage geoResponse = await client.GetAsync(geoUrl);
            geoResponse.EnsureSuccessStatusCode();
            string geoContent = await geoResponse.Content.ReadAsStringAsync();

            JsonDocument geoJson = JsonDocument.Parse(geoContent);
            var results = geoJson.RootElement.GetProperty("results");


            if (results.GetArrayLength() == 0)
            {
                Console.WriteLine($"City '{city}' not found. Please try another city.");
                return;
            }

            var firstResult = results[0];
            double lat = firstResult.GetProperty("latitude").GetDouble();
            double lon = firstResult.GetProperty("longitude").GetDouble();
            string countryCode = firstResult.TryGetProperty("country_code", out var cc) ? cc.GetString() ?? "" : "";
            string foundCity = firstResult.TryGetProperty("name", out var name) ? name.GetString() ?? city : city;

            // Get weather data
            string weatherUrl = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true&temperature_unit=celsius&windspeed_unit=kmh";

            HttpResponseMessage weatherResponse = await client.GetAsync(weatherUrl);
            weatherResponse.EnsureSuccessStatusCode();
            string weatherContent = await weatherResponse.Content.ReadAsStringAsync();

            JsonDocument weatherJson = JsonDocument.Parse(weatherContent);
            var current = weatherJson.RootElement.GetProperty("current_weather");

            // Display results
            Console.WriteLine($"\nWeather for {foundCity}, {countryCode.ToUpper()}");
            Console.WriteLine($"Tempe: {current.GetProperty("temperature").GetDecimal()}°C");
            Console.WriteLine($"Wind Speed: {current.GetProperty("windspeed").GetDecimal()} km/h");

            DateTime time = DateTime.Parse(current.GetProperty("time").GetString());
            Console.WriteLine($"Last Updated: {time:yyyy-MM-dd HH:mm}");
        }
    }
}