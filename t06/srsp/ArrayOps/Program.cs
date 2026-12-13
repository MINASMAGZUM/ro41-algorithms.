using System;

int[][] testArrays =
{
    new int[] { 4, 1, 7, 3, 9 },
    new int[] { 5 },
    new int[] { -2, -7, -4 },
    new int[] { 2, 2, 2 }
};

const int threshold = 2;

for (int i = 0; i < testArrays.Length; i++)
{
    int[] original = testArrays[i];
    int[] workingCopy = CloneArray(original);

    int sum = ArrayOps.Sum(workingCopy);
    int minIndex = ArrayOps.IndexOfMin(workingCopy);
    int greaterCount = ArrayOps.CountGreater(workingCopy, threshold);
    ArrayOps.Reverse(workingCopy);

    Console.WriteLine($"Тест {i + 1}:");
    Console.WriteLine($"  Исходный массив: [{FormatArray(original)}]");
    Console.WriteLine($"  Сумма: {sum}");
    Console.WriteLine($"  Индекс минимума: {minIndex} (значение {original[minIndex]})");
    Console.WriteLine($"  CountGreater (x = {threshold}): {greaterCount}");
    Console.WriteLine($"  После Reverse: [{FormatArray(workingCopy)}]");
    Console.WriteLine();
}

static int[] CloneArray(int[] a)
{
    int[] copy = new int[a.Length];
    for (int i = 0; i < a.Length; i++)
    {
        copy[i] = a[i];
    }
    return copy;
}

static string FormatArray(int[] a)
{
    if (a.Length == 0)
    {
        return string.Empty;
    }

    string result = "";
    for (int i = 0; i < a.Length; i++)
    {
        if (i > 0)
        {
            result += ", ";
        }
        result += a[i];
    }
    return result;
}

static class ArrayOps
{
    public static int Sum(int[] a)
    {
        int total = 0;
        for (int i = 0; i < a.Length; i++)
        {
            total += a[i];
        }
        return total;
    }

    public static int IndexOfMin(int[] a)
    {
        int minIndex = 0;
        int minValue = a[0];

        for (int i = 1; i < a.Length; i++)
        {
            if (a[i] < minValue)
            {
                minValue = a[i];
                minIndex = i;
            }
        }

        return minIndex;
    }

    public static int CountGreater(int[] a, int x)
    {
        int count = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] > x)
            {
                count++;
            }
        }
        return count;
    }

    public static void Reverse(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n / 2; i++)
        {
            int temp = a[i];
            a[i] = a[n - 1 - i];
            a[n - 1 - i] = temp;
        }
    }
}
