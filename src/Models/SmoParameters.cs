namespace QueueReliability.Models;

/// <summary>
/// Хранит параметры системы массового обслуживания.
/// </summary>
public class SmoParameters
{
    // Интенсивность поступления заявок (заявок в секунду).
    public double Lambda { get; set; }

    // Интенсивность обслуживания одним процессором (заявок в секунду).
    public double Mu { get; set; }

    // Количество процессоров в системе.
    public int Channels { get; set; }

    // Допустимое время ожидания заявки (в секундах).
    public double DeadlineSeconds { get; set; }
}
