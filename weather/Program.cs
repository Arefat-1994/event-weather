using System.Net.Http.Json;
using System.Text.Json;

public record WeatherSnapshot(
    double Latitude,
    double Longitude,
    CurrentWeather Current_Weather,
    DateTime SampleTime
);

public record CurrentWeather(
    double Temperature,
    double WindSpeed,
    int WeatherCode
);
class Program
{
    private static readonly HttpClient _httpClient = new HttpClient();

    static async Task Main()
    {
        // Updated coordinates for Haramaya University (9.42, 42.04)
        string url = "https://api.open-meteo.com/v1/forecast?latitude=9.42&longitude=42.04&current_weather=true";
        string filePath = "haramaya_weather.json";

        try
        {
            var rawData = await _httpClient.GetFromJsonAsync<WeatherSnapshot>(url);

            if (rawData != null)
            {
                var processedData = rawData with { SampleTime = DateTime.Now };
                var options = new JsonSerializerOptions { WriteIndented = true };

                string jsonString = JsonSerializer.Serialize(processedData, options);
                await File.WriteAllTextAsync(filePath, jsonString);

                Console.WriteLine($"--- Haramaya University Weather Station ---");
                Console.WriteLine($"Saved to: {Path.GetFullPath(filePath)}");
                Console.WriteLine($"Current Temperature: {processedData.Current_Weather.Temperature}°C");
                Console.WriteLine($"Wind Speed: {processedData.Current_Weather.WindSpeed} km/h");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CRITICAL] Data Pipeline Failed: {ex.Message}");
        }
    }
}