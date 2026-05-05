using System.Text;

namespace MonitoringSystem.Strategy;

public class TextFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        return $"[{timestamp:yyyy-MM-dd HH:mm:ss}] {message}";
    }
}