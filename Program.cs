using MonitoringSystem.Events;
using MonitoringSystem.Observer;
using MonitoringSystem.Strategy;
using MonitoringSystem.TemplateMethod;

namespace MonitoringSystem;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Система мониторинга и оповещения ===\n");

        // 1. Создаем издателя (Subject)
        var monitor = new EventMonitor();

        // 2. Создаем обработчики (Observers) с различными стратегиями форматирования
        var consoleHandlerText = new ConsoleHandler(new TextFormatStrategy());
        var consoleHandlerJson = new ConsoleHandler(new JsonFormatStrategy());
        var fileHandlerHtml = new FileHandler(new HtmlFormatStrategy(), "events.html");

        // 3. Подписываем обработчики на события издателя
        monitor.OnMetricExceeded += consoleHandlerText.ProcessEvent;
        monitor.OnMetricExceeded += consoleHandlerJson.ProcessEvent;
        monitor.OnMetricExceeded += fileHandlerHtml.ProcessEvent;

        // 4. Демонстрация работы: генерируем события метрик
        Console.WriteLine("--- Имитация мониторинга метрик ---\n");

        // Проверка CPU (порог 80%)
        monitor.CheckMetric("CPU_Load", 85.5, 80.0);

        // Проверка памяти (порог 70%)
        monitor.CheckMetric("Memory_Usage", 45.2, 70.0); // не превышает порог

        // Проверка сетевой активности (порог 100 Mbps)
        monitor.CheckMetric("Network_Traffic", 125.3, 100.0);

        // 5. Демонстрация смены стратегии на лету
        Console.WriteLine("\n--- Смена стратегии у ConsoleHandler на HTML ---");
        consoleHandlerText.SetStrategy(new HtmlFormatStrategy());

        // Еще одна проверка
        monitor.CheckMetric("CPU_Load", 92.1, 80.0);

        // 6. Отписка одного из обработчиков (демонстрация)
        Console.WriteLine("\n--- Отписка consoleHandlerJson ---");
        monitor.OnMetricExceeded -= consoleHandlerJson.ProcessEvent;

        // Финальная проверка
        monitor.CheckMetric("Memory_Usage", 88.3, 70.0);

        Console.WriteLine("\n=== Работа системы завершена ===");
    }
}