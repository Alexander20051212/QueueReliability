namespace QueueReliability.Services;

/// <summary>
/// Сервис расчета характеристик надежности вычислительной системы.
/// </summary>
public class ReliabilityCalculationService
{
    /// <summary>
    /// Рассчитывает коэффициент готовности системы.
    /// </summary>
    public double CalculateAvailability(double mtbf, double mttr)
    {
        if (mtbf <= 0 || mttr < 0)
        {
            throw new ArgumentException(
                "MTBF должен быть положительным, а MTTR неотрицательным.");
        }

        // Коэффициент готовности: отношение времени безотказной работы
        // к сумме времени безотказной работы и времени восстановления.
        return mtbf / (mtbf + mttr);
    }
}
