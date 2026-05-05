using MonitoringSystem.Events;
using MonitoringSystem.Models;

namespace MonitoringSystem.Observer;

/// <summary>
/// Субъект (издатель). Использует событие .NET для реализации паттерна Наблюдатель.
/// </summary>
public class EventMonitor
{
    // Событие — ключевой элемент паттерна Observer
    public event MetricEventHandler? OnMetricExceeded;

    /// <summary>
    /// Проверяет метрику и генерирует событие при превышении порога
    /// </summary>
    public void CheckMetric(string metricName, double value, double threshold)
    {
        Console.WriteLine($"[Monitor] Checking {metricName}: {value:F2} vs {threshold:F2}");

        if (value > threshold)
        {
            var eventData = new MetricData(metricName, value, threshold, DateTime.Now);
            var eventArgs = new MetricEventArgs($"{metricName}_Exceeded", eventData);

            // Вызов события (?.Invoke безопасен при отсутствии подписчиков)
            OnMetricExceeded?.Invoke(eventArgs);
        }
    }
}