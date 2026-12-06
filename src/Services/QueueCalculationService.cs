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
        if (lambda <= 0 || mu <= 0 || channels <= 0)
            throw new ArgumentException(
                "Интенсивности и количество каналов должны быть положительными.");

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

    /// <summary>
    /// Рассчитывает вероятность ожидания заявки дольше заданного дедлайна.
    /// </summary>
    public double ProbabilityWaitingLongerThanDeadline(
        double lambda,
        double mu,
        int channels,
        double deadlineSeconds)
    {
        if (deadlineSeconds < 0)
        {
            throw new ArgumentException(
                "Время ожидания не может быть отрицательным.");
        }

        // Получаем характеристики многоканальной системы.
        MmnMetrics metrics = MmNMetrics(lambda, mu, channels);

        // Рассчитываем вероятность превышения дедлайна.
        double probability =
            metrics.ProbabilityWaiting *
            Math.Exp(-(channels * mu - lambda) * deadlineSeconds);

        return probability;
    }

    /// <summary>
    /// Рассчитывает вероятность ожидания заявки по формуле Эрланга C.
    /// </summary>
    public double ErlangC(double lambda, double mu, int channels)
    {
        if (lambda <= 0 || mu <= 0 || channels <= 0)
            throw new ArgumentException(
                "Параметры должны быть положительными.");

        double rho = Rho(lambda, mu, channels);

        if (rho >= 1)
            throw new InvalidOperationException(
                "Многоканальная система неустойчива.");

        // Общая предлагаемая нагрузка системы.
        double a = lambda / mu;

        // Суммируем вероятности состояний от 0 до n - 1.
        double sum = 0;

        for (int k = 0; k < channels; k++)
        {
            sum += Math.Pow(a, k) / Factorial(k);
        }

        // Дополнительная составляющая формулы Эрланга C.
        double lastTerm =
            Math.Pow(a, channels) /
            (Factorial(channels) * (1 - rho));

        // Вероятность того, что заявка будет ожидать обслуживания.
        return lastTerm / (sum + lastTerm);
    }

    /// <summary>
    /// Вычисляет факториал целого неотрицательного числа.
    /// </summary>
    private double Factorial(int number)
    {
        double result = 1;

        for (int i = 2; i <= number; i++)
        {
            result *= i;
        }

        return result;
    }

    /// <summary>
    /// Рассчитывает характеристики многоканальной СМО M/M/n.
    /// </summary>
    public MmnMetrics MmNMetrics(
        double lambda,
        double mu,
        int channels)
    {
        if (lambda <= 0 || mu <= 0 || channels <= 0)
            throw new ArgumentException(
                "Параметры должны быть положительными.");

        double rho = Rho(lambda, mu, channels);

        // Проверяем условие устойчивости системы.
        if (rho >= 1)
        {
            throw new InvalidOperationException(
                "Система M/M/n неустойчива.");
        }

        // Вероятность ожидания по формуле Эрланга C.
        double probabilityWaiting =
            ErlangC(lambda, mu, channels);

        // Среднее время ожидания в очереди.
        double averageWaitingTime =
            probabilityWaiting / (channels * mu - lambda);

        // Среднее время пребывания в системе.
        double averageTimeInSystem =
            averageWaitingTime + 1 / mu;

        // Среднее количество заявок в очереди.
        double averageInQueue =
            lambda * averageWaitingTime;

        // Среднее количество заявок в системе.
        double averageInSystem =
            lambda * averageTimeInSystem;

        return new MmnMetrics
        {
            Utilization = rho,
            ProbabilityWaiting = probabilityWaiting,
            AverageInQueue = averageInQueue,
            AverageInSystem = averageInSystem,
            AverageWaitingTime = averageWaitingTime,
            AverageTimeInSystem = averageTimeInSystem,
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

/// <summary>
/// Содержит результаты расчета характеристик M/M/n.
/// </summary>
public class MmnMetrics
{
    public double Utilization { get; set; }
    public double ProbabilityWaiting { get; set; }
    public double AverageInQueue { get; set; }
    public double AverageInSystem { get; set; }
    public double AverageWaitingTime { get; set; }
    public double AverageTimeInSystem { get; set; }
    public bool IsStable { get; set; }
}
