using System.Globalization;
using QueueReliability.Models;

namespace QueueReliability.Services;

/// <summary>
/// Сервис загрузки параметров системы из CSV-файла.
/// </summary>
public class CsvDataService
{
    /// <summary>
    /// Загружает параметры СМО и надёжности из CSV-файла.
    /// </summary>
    public (SmoParameters Smo, ReliabilityParameters Reliability)
        LoadParameters(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"Файл с параметрами не найден: {filePath}");
        }

        string[] lines = File.ReadAllLines(filePath);

        if (lines.Length < 2)
        {
            throw new InvalidDataException(
                "CSV-файл не содержит строки с параметрами.");
        }

        // Разделяем заголовок и строку со значениями.
        string[] headers = lines[0].Split(',');
        string[] values = lines[1].Split(',');

        if (headers.Length != values.Length)
        {
            throw new InvalidDataException(
                "Количество столбцов заголовка и данных не совпадает.");
        }

        // Преобразуем CSV-данные в словарь.
        var data = new Dictionary<string, string>();

        for (int i = 0; i < headers.Length; i++)
        {
            data[headers[i].Trim()] = values[i].Trim();
        }

        // Используем инвариантную культуру для числовых значений.
        var culture = CultureInfo.InvariantCulture;

        // Создаем модель параметров СМО.
        var smo = new SmoParameters
        {
            Lambda = double.Parse(data["Lambda"], culture),
            Mu = double.Parse(data["Mu"], culture),
            Channels = int.Parse(data["Channels"], culture),
            DeadlineSeconds = double.Parse(
                data["DeadlineSeconds"], culture)
        };

        // Создаем модель параметров надежности.
        var reliability = new ReliabilityParameters
        {
            Mtbf = double.Parse(data["Mtbf"], culture),
            Mttr = double.Parse(data["Mttr"], culture)
        };

        // Проверяем корректность исходных значений.
        if (smo.Lambda <= 0 || smo.Mu <= 0 ||
            smo.Channels <= 0 || smo.DeadlineSeconds < 0)
        {
            throw new InvalidDataException(
                "Параметры СМО содержат недопустимые значения.");
        }

        if (reliability.Mtbf <= 0 || reliability.Mttr < 0)
        {
            throw new InvalidDataException(
                "Параметры надежности содержат недопустимые значения.");
        }

        return (smo, reliability);
    }
}
