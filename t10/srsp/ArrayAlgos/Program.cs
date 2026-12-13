using System;

int[][] bubbleTestArrays =
{
    Array.Empty<int>(),
    new int[] { 5 },
    new int[] { 1, 2, 3, 4, 5 },
    new int[] { 5, 4, 3, 2, 1 },
    new int[] { 3, 1, 3, 2, 3 }
};

Console.WriteLine("=== Проверка BubbleSort и IsSorted ===");
for (int i = 0; i < bubbleTestArrays.Length; i++)
{
    int[] before = CloneArray(bubbleTestArrays[i]);
    int[] arr = CloneArray(bubbleTestArrays[i]);

    int comparisons = ArrayAlgos.BubbleSort(arr);
    bool sortedAfter = ArrayAlgos.IsSorted(arr);

    Console.WriteLine($"Тест {i + 1}:");
    Console.WriteLine($"  До: [{FormatArray(before)}]");
    Console.WriteLine($"  После: [{FormatArray(arr)}]");
    Console.WriteLine($"  IsSorted(после): {sortedAfter}");
    Console.WriteLine($"  Число сравнений: {comparisons}");
}

int[] sorted1000 = new int[1000];
for (int i = 0; i < sorted1000.Length; i++)
{
    sorted1000[i] = i;
}
int cmp1000 = ArrayAlgos.BubbleSort(sorted1000);
Console.WriteLine($"Отсортированный массив из 1000 элементов: сравнений = {cmp1000} (ожидается 999)");

Console.WriteLine();
Console.WriteLine("=== Проверка CountOccurrences ===");
int[] sortedData = { 1, 2, 2, 2, 5, 7 };
int[] searchTargets = { 2, 1, 7, 3, 9 };
int[] expectedCounts = { 3, 1, 1, 0, 0 };

Console.WriteLine($"Массив: [{FormatArray(sortedData)}]");
for (int i = 0; i < searchTargets.Length; i++)
{
    int x = searchTargets[i];
    int expected = expectedCounts[i];
    int actual = ArrayAlgos.CountOccurrences(sortedData, x);
    string status = actual == expected ? "OK" : "FAIL";
    Console.WriteLine($"  x = {x}: найдено = {actual} (ожидается {expected}) -> {status}");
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

static class ArrayAlgos
{
    public static bool IsSorted(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i - 1] > a[i])
            {
                return false;
            }
        }
        return true;
    }

    public static int BubbleSort(int[] a)
    {
        int comparisons = 0;
        int n = a.Length;

        for (int pass = 0; pass < n - 1; pass++)
        {
            bool swapped = false;

            for (int j = 0; j < n - 1 - pass; j++)
            {
                comparisons++;
                if (a[j] > a[j + 1])
                {
                    int temp = a[j];
                    a[j] = a[j + 1];
                    a[j + 1] = temp;
                    swapped = true;
                }
            }

            if (!swapped)
            {
                break;
            }
        }

        return comparisons;
    }

    public static int CountOccurrences(int[] sortedA, int x)
    {
        int firstGreaterOrEqual = LowerBound(sortedA, x);
        int firstGreater = UpperBound(sortedA, x);
        return firstGreater - firstGreaterOrEqual;
    }

    // Первый индекс i, для которого sortedA[i] >= x (или sortedA.Length, если таких нет)
    private static int LowerBound(int[] a, int x)
    {
        int lo = 0;
        int hi = a.Length;

        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (a[mid] < x)
            {
                lo = mid + 1;
            }
            else
            {
                hi = mid;
            }
        }

        return lo;
    }

    // Первый индекс i, для которого sortedA[i] > x (или sortedA.Length, если таких нет)
    private static int UpperBound(int[] a, int x)
    {
        int lo = 0;
        int hi = a.Length;

        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (a[mid] <= x)
            {
                lo = mid + 1;
            }
            else
            {
                hi = mid;
            }
        }

        return lo;
    }
}
