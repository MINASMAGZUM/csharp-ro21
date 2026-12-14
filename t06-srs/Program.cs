using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

static bool TryReadPositiveDouble(string prompt, out double value)
{
    Console.Write(prompt);
    string? input = Console.ReadLine()?.Trim().Replace(',', '.');

    if (double.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value) && value > 0)
    {
        return true;
    }

    Console.WriteLine("Ошибка ввода! Укажите положительное число (например: 250 или 12.5).");
    return false;
}

static bool TryReadPositiveDecimal(string prompt, out decimal value)
{
    Console.Write(prompt);
    string? input = Console.ReadLine()?.Trim().Replace(',', '.');

    if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value) && value > 0)
    {
        return true;
    }

    Console.WriteLine("Ошибка ввода! Укажите положительную сумму в тенге (например: 205 или 215.50).");
    return false;
}

if (!TryReadPositiveDouble("Введите расстояние (км): ", out double distanceKm))
    return;

if (!TryReadPositiveDouble("Введите расход топлива (л на 100 км): ", out double consumptionPer100Km))
    return;

if (!TryReadPositiveDecimal("Введите цену 1 литра топлива (тг): ", out decimal pricePerLiter))
    return;

double litersUsed = distanceKm * consumptionPer100Km / 100.0;
decimal totalCost = (decimal)litersUsed * pricePerLiter;

Console.WriteLine();
Console.WriteLine($"Расход топлива: {litersUsed:F1} л");
Console.WriteLine($"Стоимость поездки: {totalCost:N2} тг");
