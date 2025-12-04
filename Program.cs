
using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        int[] a = { 1, 2, 3 }, b = { 4, 5, 6 }, res = new int[a.Length];

        SumFor(a, b, res);
        Console.WriteLine("for: " + string.Join(" ", res));

        SumWhile(a, b, res);
        Console.WriteLine("while: " + string.Join(" ", res));
    }

    static void SumFor(int[] a, int[] b, int[] r)
    {
        if (a.Length != b.Length || b.Length != r.Length)
            throw new ArgumentException("Массивы разной длины");
        for (int i = 0; i < a.Length; i++) r[i] = a[i] + b[i];
    }

    static void SumWhile(int[] a, int[] b, int[] r)
    {
        if (a.Length != b.Length || b.Length != r.Length)
            throw new ArgumentException("Массивы разной длины");
        int i = 0;
        while (i < a.Length) r[i] = a[i] + b[i++];
    }
}
