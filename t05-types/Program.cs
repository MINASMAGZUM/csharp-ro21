string fullName = "Магзум Минас";
int age = 17;
double gpa = 3.85;
decimal stipend = 41898.50m;
bool isSecondYear = true;
char groupLetter = 'б';
var groupName = "ИС 25 26б";

Console.WriteLine($"Имя: {fullName}");
Console.WriteLine($"Возраст: {age}");
Console.WriteLine($"Средний балл: {gpa}");
Console.WriteLine($"Стипендия: {stipend}");
Console.WriteLine($"Второй курс: {isSecondYear}");
Console.WriteLine($"Литера группы: {groupLetter}");
Console.WriteLine($"Группа: {groupName}");
Console.WriteLine($"Тип переменной groupName (var): {groupName.GetType()}");
