Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введите целое число: ");
string? rawInput = Console.ReadLine()?.Trim();

if (!long.TryParse(rawInput, out long number))
{
    Console.WriteLine("Ошибка ввода! Введите целое число (например: 1234 или -507).");
    return;
}

if (number < 0)
{
    number = -number;
}

int digitCount = 0;
long digitSum = 0;

if (number == 0)
{
    digitCount = 1;
    digitSum = 0;
}
else
{
    while (number > 0)
    {
        long digit = number % 10;
        digitSum += digit;
        digitCount++;
        number /= 10;
    }
}

Console.WriteLine($"Количество цифр: {digitCount}");
Console.WriteLine($"Сумма цифр: {digitSum}");
