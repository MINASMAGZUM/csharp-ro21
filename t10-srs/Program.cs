Console.OutputEncoding = System.Text.Encoding.UTF8;

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();

        if (int.TryParse(input, out int value))
        {
            return value;
        }

        Console.WriteLine("Ошибка ввода! Введите целое число.");
    }
}

static void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== Меню (t10-srs / t09-menu) ===");
    Console.WriteLine("1. Сумма двух чисел");
    Console.WriteLine("2. Разность двух чисел");
    Console.WriteLine("3. Произведение двух чисел");
    Console.WriteLine("4. Сравнение двух чисел");
    Console.WriteLine("0. Выход");
}

static void SumNumbers()
{
    int a = ReadInt("Введите первое целое число: ");
    int b = ReadInt("Введите второе целое число: ");
    Console.WriteLine($"Результат: {a} + {b} = {a + b}");
}

static void SubtractNumbers()
{
    int a = ReadInt("Введите уменьшаемое: ");
    int b = ReadInt("Введите вычитаемое: ");
    Console.WriteLine($"Результат: {a} - {b} = {a - b}");
}

static void MultiplyNumbers()
{
    int a = ReadInt("Введите первый множитель: ");
    int b = ReadInt("Введите второй множитель: ");
    Console.WriteLine($"Результат: {a} * {b} = {a * b}");
}

static void CompareNumbers()
{
    int a = ReadInt("Введите первое число: ");
    int b = ReadInt("Введите второе число: ");

    if (a > b)
    {
        Console.WriteLine($"{a} больше {b}");
    }
    else if (a < b)
    {
        Console.WriteLine($"{a} меньше {b}");
    }
    else
    {
        Console.WriteLine($"{a} равно {b}");
    }
}

static void ShowUnknownChoice()
{
    Console.WriteLine("Неизвестный пункт меню. Выберите вариант из списка.");
}

static void ExitProgram()
{
    Console.WriteLine("Работа программы завершена.");
}

bool running = true;

while (running)
{
    PrintMenu();
    int choice = ReadInt("Выберите пункт меню: ");

    switch (choice)
    {
        case 1:
            SumNumbers();
            break;
        case 2:
            SubtractNumbers();
            break;
        case 3:
            MultiplyNumbers();
            break;
        case 4:
            CompareNumbers();
            break;
        case 0:
            ExitProgram();
            running = false;
            break;
        default:
            ShowUnknownChoice();
            break;
    }
}
