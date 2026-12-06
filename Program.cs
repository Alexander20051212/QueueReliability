using System.Globalization;
using QueueReliability.Services;

// Устанавливаем русскую культуру для отображения чисел.
CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

// Создаем экземпляры сервисов.
var csvService = new CsvDataService();
var queueService = new QueueCalculationService();
var reliabilityService = new ReliabilityCalculationService();

try
{
    // Загружаем исходные параметры из CSV-файла.
    string filePath = Path.Combine(
        AppContext.BaseDirectory,
        "data",
        "parameters.csv");

    var parameters = csvService.LoadParameters(filePath);

    var smo = parameters.Smo;
    var reliability = parameters.Reliability;

    Console.WriteLine("==============================================");
    Console.WriteLine(" АНАЛИЗ СИСТЕМЫ МАССОВОГО ОБСЛУЖИВАНИЯ");
    Console.WriteLine("==============================================");

    // Выводим исходные параметры.
    Console.WriteLine("\nИСХОДНЫЕ ДАННЫЕ:");
    Console.WriteLine($"Интенсивность поступления заявок: {smo.Lambda} заявок/с");
    Console.WriteLine($"Интенсивность обслуживания: {smo.Mu} заявок/с");
    Console.WriteLine($"Количество процессоров: {smo.Channels}");
    Console.WriteLine($"Дедлайн ожидания: {smo.DeadlineSeconds} с");
    Console.WriteLine($"MTBF: {reliability.Mtbf} ч");
    Console.WriteLine($"MTTR: {reliability.Mttr} ч");

    // Рассчитываем характеристики одноканальной системы M/M/1.
    Mm1Metrics mm1 = queueService.Mm1Metrics(
        smo.Lambda,
        smo.Mu);

    Console.WriteLine("\n----------------------------------------------");
    Console.WriteLine("1. ОДНОКАНАЛЬНАЯ СИСТЕМА M/M/1");
    Console.WriteLine("----------------------------------------------");

    Console.WriteLine($"Коэффициент загрузки: {mm1.Utilization:F6}");
    Console.WriteLine($"Вероятность простоя: {mm1.IdleProbability:F6}");
    Console.WriteLine($"Среднее число заявок в системе: {mm1.AverageInSystem:F6}");
    Console.WriteLine($"Среднее число заявок в очереди: {mm1.AverageInQueue:F6}");
    Console.WriteLine($"Среднее время пребывания в системе: {mm1.AverageTimeInSystem:F6} с");
    Console.WriteLine($"Среднее время ожидания: {mm1.AverageWaitingTime:F6} с");
    Console.WriteLine($"Устойчивость системы: {(mm1.IsStable ? "Да" : "Нет")}");

    // Рассчитываем характеристики многоканальной системы M/M/n.
    MmnMetrics mmn = queueService.MmNMetrics(
        smo.Lambda,
        smo.Mu,
        smo.Channels);

    Console.WriteLine("\n----------------------------------------------");
    Console.WriteLine("2. МНОГОКАНАЛЬНАЯ СИСТЕМА M/M/n");
    Console.WriteLine("----------------------------------------------");

    Console.WriteLine($"Количество каналов: {smo.Channels}");
    Console.WriteLine($"Коэффициент загрузки: {mmn.Utilization:F6}");
    Console.WriteLine($"Вероятность ожидания: {mmn.ProbabilityWaiting:F6}");
    Console.WriteLine($"Среднее число заявок в системе: {mmn.AverageInSystem:F6}");
    Console.WriteLine($"Среднее число заявок в очереди: {mmn.AverageInQueue:F6}");
    Console.WriteLine($"Среднее время пребывания в системе: {mmn.AverageTimeInSystem:F6} с");
    Console.WriteLine($"Среднее время ожидания: {mmn.AverageWaitingTime:F6} с");
    Console.WriteLine($"Устойчивость системы: {(mmn.IsStable ? "Да" : "Нет")}");

    // Рассчитываем вероятность превышения установленного дедлайна.
    double deadlineProbability =
        queueService.ProbabilityWaitingLongerThanDeadline(
            smo.Lambda,
            smo.Mu,
            smo.Channels,
            smo.DeadlineSeconds);

    Console.WriteLine("\n----------------------------------------------");
    Console.WriteLine("3. АНАЛИЗ ДЕДЛАЙНА");
    Console.WriteLine("----------------------------------------------");

    Console.WriteLine($"Допустимое время ожидания: {smo.DeadlineSeconds:F6} с");
    Console.WriteLine(
        $"Вероятность ожидания дольше дедлайна: {deadlineProbability:F6}");
    Console.WriteLine(
        $"Вероятность в процентах: {deadlineProbability * 100:F2}%");

    // Рассчитываем коэффициент готовности системы.
    double availability = reliabilityService.CalculateAvailability(
        reliability.Mtbf,
        reliability.Mttr);

    Console.WriteLine("\n----------------------------------------------");
    Console.WriteLine("4. АНАЛИЗ НАДЕЖНОСТИ");
    Console.WriteLine("----------------------------------------------");

    Console.WriteLine($"MTBF: {reliability.Mtbf:F2} ч");
    Console.WriteLine($"MTTR: {reliability.Mttr:F2} ч");
    Console.WriteLine($"Коэффициент готовности: {availability:F6}");
    Console.WriteLine($"Коэффициент готовности в процентах: {availability * 100:F2}%");

    // Формируем итоговые заключения.
    Console.WriteLine("\n==============================================");
    Console.WriteLine("5. ИТОГОВЫЕ ЗАКЛЮЧЕНИЯ");
    Console.WriteLine("==============================================");

    Console.WriteLine(
        mm1.IsStable
            ? "Система M/M/1 устойчива."
            : "Система M/M/1 неустойчива.");

    Console.WriteLine(
        mmn.IsStable
            ? "Система M/M/n устойчива."
            : "Система M/M/n неустойчива.");

    Console.WriteLine(
        deadlineProbability <= 0.05
            ? "Вероятность превышения дедлайна не превышает 5%."
            : "Вероятность превышения дедлайна превышает 5%.");

    Console.WriteLine(
        availability >= 0.99
            ? "Коэффициент готовности системы составляет не менее 99%."
            : "Коэффициент готовности системы ниже 99%.");

    Console.WriteLine("\nРасчет завершен.");
}
catch (Exception exception)
{
    Console.WriteLine("\nОШИБКА ВЫПОЛНЕНИЯ:");
    Console.WriteLine(exception.Message);
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();
