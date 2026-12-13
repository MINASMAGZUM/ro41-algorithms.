using System;

int[] digitInputs = { 0, 7, 12345, 1000 };
foreach (int n in digitInputs)
{
    Console.WriteLine($"DigitSum({n}) = {Rec.DigitSum(n)}");
}

Console.WriteLine();

(int x, int n)[] powInputs = { (2, 0), (2, 10), (5, 3), (7, 1) };
foreach (var (x, n) in powInputs)
{
    Console.WriteLine($"Pow({x}, {n}) = {Rec.Pow(x, n)}");
}

static class Rec
{
    public static int DigitSum(int n)
    {
        // Базовый случай: число состоит из одной цифры (меньше 10)
        if (n < 10)
        {
            return n;
        }

        // Шаг рекурсии: последняя цифра + сумма цифр оставшейся части числа
        return (n % 10) + DigitSum(n / 10);
    }

    public static long Pow(int x, int n)
    {
        // Базовый случай: любое число в нулевой степени равно 1
        if (n == 0)
        {
            return 1;
        }

        // Шаг рекурсии: x^n = x * x^(n - 1)
        return x * Pow(x, n - 1);
    }
}
