using System;

class Program
{
    static int Largest(int a, int b, int c)
    {
        int largest = a;

        if (b > largest)
            largest = b;

        if (c > largest)
            largest = c;

        return largest;
    }

    static void Main()
    {
        int a = 10;
        int b = 25;
        int c = 15;

        Console.WriteLine(Largest(a, b, c));
    }
}