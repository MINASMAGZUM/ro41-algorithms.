using System;

Console.Write("Введите количество секунд (>= 0): ");
string? input = Console.ReadLine();

if (!long.TryParse(input, out long totalSeconds) || totalSeconds < 0)
{
    Console.WriteLine("Ошибка ввода: введите целое число не меньше 0.");
    return;
}

long hours = totalSeconds / 3600;
long rem = totalSeconds % 3600;
long minutes = rem / 60;
long seconds = rem % 60;

Console.WriteLine($"{hours} ч {minutes} мин {seconds} сек");
