namespace QueueReliability.Services;

/// <summary>
/// Сервис математических расчетов систем массового обслуживания.
/// </summary>
public class QueueCalculationService
{
    /// <summary>
    /// Рассчитывает коэффициент загрузки системы.
    /// </summary>
    public double Rho(double lambda, double mu, int channels)
    {
        if (mu <= 0 || channels <= 0)
            throw new ArgumentException(
                "Интенсивность обслуживания и число каналов должны быть положительными.");

        return lambda / (channels * mu);
    }

    /// <summary>
    /// Рассчитывает характеристики одноканальной СМО M/M/1.
    /// </summary>
    public Mm1Metrics Mm1Metrics(double lambda, double mu)
    {
        if (lambda <= 0 || mu <= 0)
            throw new ArgumentException(
                "Интенсивности должны быть положительными.");

        double rho = Rho(lambda, mu, 1);

        // Проверяем условие устойчивости системы.
        if (rho >= 1)
        {
            throw new InvalidOperationException(
                "Система M/M/1 неустойчива: коэффициент загрузки >= 1.");
        }

        // Вероятность простоя системы.
        double idleProbability = 1 - rho;

        // Среднее количество заявок в системе.
        double averageInSystem = rho / (1 - rho);

        // Среднее количество заявок в очереди.
        double averageInQueue = Math.Pow(rho, 2) / (1 - rho);

        // Среднее время пребывания заявки в системе.
        double averageTimeInSystem = 1 / (mu - lambda);

        // Среднее время ожидания заявки в очереди.
        double averageWaitingTime = rho / (mu - lambda);

        return new Mm1Metrics
        {
            Utilization = rho,
            IdleProbability = idleProbability,
            AverageInSystem = averageInSystem,
            AverageInQueue = averageInQueue,
            AverageTimeInSystem = averageTimeInSystem,
            AverageWaitingTime = averageWaitingTime,
            IsStable = true
        };
    }
}

/// <summary>
/// Содержит результаты расчета характеристик M/M/1.
/// </summary>
public class Mm1Metrics
{
    public double Utilization { get; set; }
    public double IdleProbability { get; set; }
    public double AverageInSystem { get; set; }
    public double AverageInQueue { get; set; }
    public double AverageTimeInSystem { get; set; }
    public double AverageWaitingTime { get; set; }
    public bool IsStable { get; set; }
}
