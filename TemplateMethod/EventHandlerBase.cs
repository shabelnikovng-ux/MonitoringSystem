using MonitoringSystem.Events;
using MonitoringSystem.Models;
using MonitoringSystem.Strategy;

namespace MonitoringSystem.TemplateMethod;

/// <summary>
/// Абстрактный базовый класс, определяющий шаблонный метод обработки события.
/// Также использует паттерн Стратегия для форматирования.
/// </summary>
public abstract class EventHandlerBase
{
    protected IFormatStrategy _formatStrategy;

    protected EventHandlerBase(IFormatStrategy strategy)
    {
        _formatStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    /// <summary>
    /// Установка стратегии форматирования (можно менять на лету)
    /// </summary>
    public void SetStrategy(IFormatStrategy strategy)
    {
        _formatStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        Console.WriteLine($"[{GetType().Name}] Strategy changed to {strategy.GetType().Name}");
    }

    /// <summary>
    /// Шаблонный метод: определяет скелет алгоритма обработки события.
    /// </summary>
    public void ProcessEvent(MetricEventArgs e)
    {
        var message = FormatMessage(e.EventType, e.Data);
        SendMessage(message);
        LogResult();
    }

    // Шаги алгоритма, которые могут быть переопределены в подклассах
    protected abstract string FormatMessage(string eventType, MetricData data);
    protected abstract void SendMessage(string formattedMessage);
    protected virtual void LogResult()
    {
        Console.WriteLine($"[{GetType().Name}] Event processed successfully.");
    }
}