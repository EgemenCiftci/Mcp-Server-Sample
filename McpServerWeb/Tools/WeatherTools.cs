using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServerWeb.Tools;

[McpServerToolType]
public class WeatherTools()
{
    [McpServerTool, Description("Returns the weather information for given city")]
    public async Task<string> GetWeather([Description("City Name")] string city, CancellationToken ct)
    {
        await Task.Delay(50, ct);
        return $"{city}: 22°C, sunny";
    }

    [McpServerTool, Description("Adds two numbers")]
    public int Add(int a, int b)
    {
        return a + b;
    }

    [McpServerTool, Description("Sums multiple numbers")]
    public int Sum(params int[] numbers)
    {
        return numbers.Sum();
    }
}
