namespace MonitoringSystem.Strategy;

/// <summary>
/// Интерфейс стратегии форматирования
/// </summary>
public interface IFormatStrategy
{
    string Format(string message, DateTime timestamp);
}