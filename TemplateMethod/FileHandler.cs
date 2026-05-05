using MonitoringSystem.Models;
using MonitoringSystem.Strategy;

namespace MonitoringSystem.TemplateMethod;

/// <summary>
/// Конкретный обработчик: запись в файл (имитация)
/// </summary>
public class FileHandler : EventHandlerBase
{
    private readonly string _logFilePath;

    public FileHandler(IFormatStrategy strategy, string logFilePath = "monitoring.log") : base(strategy)
    {
        _logFilePath = logFilePath;
    }

    protected override string FormatMessage(string eventType, MetricData data)
    {
        string content = $"[EVENT: {eventType}] {data.MetricName} = {data.Value:F2} (threshold: {data.Threshold:F2})";
        return _formatStrategy.Format(content, data.Timestamp);
    }

    protected override void SendMessage(string formattedMessage)
    {
        // Имитация записи в файл
        Console.WriteLine($"[FileHandler] Writing to '{_logFilePath}': {formattedMessage}");
        // В реальном приложении здесь была бы запись в файл:
        // File.AppendAllText(_logFilePath, formattedMessage + Environment.NewLine);
    }

    protected override void LogResult()
    {
        Console.WriteLine($"[FileHandler] Log entry written to {_logFilePath}");
    }
}