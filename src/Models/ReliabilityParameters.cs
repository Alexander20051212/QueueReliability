namespace QueueReliability.Models;

/// <summary>
/// Хранит параметры надёжности вычислительной системы.
/// </summary>
public class ReliabilityParameters
{
    // Среднее время безотказной работы (часы).
    public double Mtbf { get; set; }

    // Среднее время восстановления (часы).
    public double Mttr { get; set; }
}
