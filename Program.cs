using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

static bool TryReadDouble(string prompt, out double value)
{
    Console.Write(prompt);
    string? input = Console.ReadLine()?.Trim().Replace(',', '.');

    if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
    {
        return true;
    }

    Console.WriteLine("Ошибка ввода! Введите корректное число (например: 12.5 или -4).");
    return false;
}

if (!TryReadDouble("Введите первое число: ", out double a))
    return;

Console.Write("Введите знак операции (+, -, *, /): ");
string? op = Console.ReadLine()?.Trim();

if (!TryReadDouble("Введите второе число: ", out double b))
    return;

string output = op switch
{
    "+" => $"Результат: {a + b}",
    "-" => $"Результат: {a - b}",
    "*" => $"Результат: {a * b}",
    "/" => b == 0 ? "Ошибка: деление на ноль невозможно." : $"Результат: {a / b}",
    _ => $"Ошибка: неизвестный знак операции '{op}'. Используйте +, -, * или /."
};

Console.WriteLine(output);
