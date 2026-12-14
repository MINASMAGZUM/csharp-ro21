Console.WriteLine("=== 1. Максимальные значения типов ===");
Console.WriteLine($"int.MaxValue: {int.MaxValue}");
Console.WriteLine($"long.MaxValue: {long.MaxValue}");
Console.WriteLine($"decimal.MaxValue: {decimal.MaxValue}");
Console.WriteLine();

Console.WriteLine("=== 2. Удары сердца за 80 лет ===");
int beatsInt = unchecked(80 * 365 * 24 * 60 * 70);
Console.WriteLine($"Расчёт в int (переполнение): {beatsInt}");

long beatsLong = 80L * 365 * 24 * 60 * 70;
Console.WriteLine($"Правильный расчёт в long: {beatsLong}");
Console.WriteLine();

Console.WriteLine("=== 3. Конвертация валюты ===");
const decimal UsdToKztRate = 512.37m;
decimal usdAmount = 150m;
decimal kztAmount = usdAmount * UsdToKztRate;

Console.WriteLine($"150 USD в тенге (decimal): {kztAmount}");
Console.WriteLine($"150 USD в тенге ((int) результата): {(int)kztAmount}");
