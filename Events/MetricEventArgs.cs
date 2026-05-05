using MonitoringSystem.Models;

namespace MonitoringSystem.Events;

/// <summary>
/// Аргументы события метрики
/// </summary>
public class MetricEventArgs : EventArgs
{
    public string EventType { get; }
    public MetricData Data { get; }

    public MetricEventArgs(string eventType, MetricData data)
    {
        EventType = eventType ?? throw new ArgumentNullException(nameof(eventType));
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }
}

// Делегат для события (можно разместить в пространстве имен)
public delegate void MetricEventHandler(MetricEventArgs e);