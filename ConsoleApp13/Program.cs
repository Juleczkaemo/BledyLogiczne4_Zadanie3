using System;


class Program
{
    static void Main()
    {
        int n = 5;
        int silnia = 1;

        for (int i = 1; i < n; i++)
        {
            silnia *= i;
        }

        Console.WriteLine($"Silnia z {n}: {silnia}");
    }
}