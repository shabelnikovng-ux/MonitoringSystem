namespace MonitoringSystem.Strategy;

public class HtmlFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        return $"<div class='alert'><strong>{timestamp:yyyy-MM-dd HH:mm:ss}</strong><br/>{System.Net.WebUtility.HtmlEncode(message)}</div>";
    }
}