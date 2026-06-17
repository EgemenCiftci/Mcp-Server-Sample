using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServerSample;

[McpServerToolType]
public static class MyTools
{
    [McpServerTool, Description("İki sayıyı toplar")]
    public static int Add(int a, int b)
    {
        return a + b;
    }

    [McpServerTool, Description("Verilen şehrin hava durumunu getirir")]
    public static async Task<string> GetWeather([Description("Şehir adı")] string city)
    {
        // Gerçek API çağrısı yapılabilir
        await Task.Delay(100);
        return $"{city} için hava durumu: 22°C, parçalı bulutlu";
    }
}