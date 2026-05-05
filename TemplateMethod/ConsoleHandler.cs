using MonitoringSystem.Models;
using MonitoringSystem.Strategy;

namespace MonitoringSystem.TemplateMethod;

/// <summary>
/// Конкретный обработчик: вывод в консоль
/// </summary>
public class ConsoleHandler : EventHandlerBase
{
    public ConsoleHandler(IFormatStrategy strategy) : base(strategy) { }

    protected override string FormatMessage(string eventType, MetricData data)
    {
        string content = $"[EVENT: {eventType}] {data.MetricName} = {data.Value:F2} (threshold: {data.Threshold:F2})";
        return _formatStrategy.Format(content, data.Timestamp);
    }

    protected override void SendMessage(string formattedMessage)
    {
        Console.WriteLine($"[ConsoleHandler] {formattedMessage}");
    }
}