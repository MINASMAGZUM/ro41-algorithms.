using System;

Console.Write("Введите целое число n (n >= 0): ");
string? input = Console.ReadLine();

if (!int.TryParse(input, out int n) || n < 0)
{
    Console.WriteLine("Ошибка ввода");
    return;
}

int sum = 0;
int count = 0;

do
{
    int digit = n % 10;
    sum += digit;
    count++;
    n /= 10;
}
while (n > 0);

Console.WriteLine($"Количество цифр: {count}");
Console.WriteLine($"Сумма цифр: {sum}");
