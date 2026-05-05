using System.Text.Json;

namespace MonitoringSystem.Strategy;

public class JsonFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        var obj = new { Timestamp = timestamp, Message = message };
        return JsonSerializer.Serialize(obj);
    }
}