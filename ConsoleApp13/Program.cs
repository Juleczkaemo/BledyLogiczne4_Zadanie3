using System;


class Program
{
    static void Main()
    {
        int n = 5;
        int silnia = 1;

        for (int i = 1; i <= n; i++) // silna to 1*2*3*4*5 a 5 w tym momencie było pomijane bez <=.
        {
            silnia *= i;
        }

        Console.WriteLine($"Silnia z {n}: {silnia}");
    }
}