using System;

class Program
{
    static int[] MultiplicationTable(int n, int upto)
    {
        int[] row = new int[upto];

        for (int i = 0; i < upto; i++)
        {
            row[i] = n * (i + 1);
        }

        return row;
    }

    static void Main()
    {
        int n = 3;
        int upto = 5;

        int[] result = MultiplicationTable(n, upto);

        foreach (int value in result)
        {
            Console.Write(value + " ");
        }
    }
}