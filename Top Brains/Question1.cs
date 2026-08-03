using System;

class Program
{
    static void SwapUsingRef(ref int a, ref int b)
    {
        a = a + b;
        b = a - b;
        a = a - b;
    }

    static void SwapUsingOut(int x, int y, out int a, out int b)
    {
        a = y;
        b = x;
    }

    static void Main()
    {
        int num1 = 10, num2 = 20;

        Console.WriteLine("Before Swap (ref): " + num1 + " " + num2);
        SwapUsingRef(ref num1, ref num2);
        Console.WriteLine("After Swap (ref): " + num1 + " " + num2);

        int num3 = 30, num4 = 40;
        int result1, result2;

        Console.WriteLine("Before Swap (out): " + num3 + " " + num4);
        SwapUsingOut(num3, num4, out result1, out result2);
        Console.WriteLine("After Swap (out): " + result1 + " " + result2);
    }
}