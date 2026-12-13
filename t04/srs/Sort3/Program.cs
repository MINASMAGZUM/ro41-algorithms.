using System;

static class Order
{
    public static void Swap(ref int x, ref int y)
    {
        int temp = x;
        x = y;
        y = temp;
    }

    public static void Sort3(ref int a, ref int b, ref int c)
    {
        if (a > b) Swap(ref a, ref b);
        if (a > c) Swap(ref a, ref c);
        if (b > c) Swap(ref b, ref c);
    }
}

class Program
{
    static void CheckTriple(int a, int b, int c)
    {
        int ra = a;
        int rb = b;
        int rc = c;
        Order.Sort3(ref ra, ref rb, ref rc);
        Console.WriteLine($"{a} {b} {c} -> {ra} {rb} {rc}");
    }

    static void Main()
    {
        CheckTriple(3, 1, 2);
        CheckTriple(1, 2, 3);
        CheckTriple(3, 2, 1);
        CheckTriple(2, 2, 1);
        CheckTriple(5, 5, 5);
    }
}
