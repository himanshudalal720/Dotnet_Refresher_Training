using System;

class Program
{
    static string EvaluateExpression(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            return "Error:InvalidExpression";

        string[] parts = expression.Split(' ');

        if (parts.Length != 3)
            return "Error:InvalidExpression";

        int a, b;

        if (!int.TryParse(parts[0], out a) || !int.TryParse(parts[2], out b))
            return "Error:InvalidNumber";

        switch (parts[1])
        {
            case "+":
                return (a + b).ToString();

            case "-":
                return (a - b).ToString();

            case "*":
                return (a * b).ToString();

            case "/":
                if (b == 0)
                    return "Error:DivideByZero";
                return (a / b).ToString();

            default:
                return "Error:UnknownOperator";
        }
    }

    static void Main()
    {
        Console.WriteLine(EvaluateExpression("10 + 20"));
        Console.WriteLine(EvaluateExpression("10 / 0"));
        Console.WriteLine(EvaluateExpression("10 ^ 2"));
        Console.WriteLine(EvaluateExpression("10 a 2"));
        Console.WriteLine(EvaluateExpression("10+20"));
    }
}