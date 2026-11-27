using Microsoft.SemanticKernel;
public class WeatherPlugin
{
    [KernelFunction]
    public string GetWeather(string city)
    {
        return $"Weather in {city} is 32°C";
    }
}