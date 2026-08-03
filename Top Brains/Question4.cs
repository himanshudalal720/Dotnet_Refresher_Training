using System;
using System.Collections.Generic;
using System.Text.Json;

public record Student(string Name, int Score);

class Program
{
    static string GetStudentsJson(string[] items, int minScore)
    {
        List<Student> students = new List<Student>();

        foreach (string item in items)
        {
            string[] parts = item.Split(':');
            string name = parts[0];
            int score = int.Parse(parts[1]);

            if (score >= minScore)
            {
                students.Add(new Student(name, score));
            }
        }

        students.Sort((a, b) =>
        {
            if (b.Score != a.Score)
                return b.Score.CompareTo(a.Score);

            return a.Name.CompareTo(b.Name);
        });

        return JsonSerializer.Serialize(students);
    }

    static void Main()
    {
        string[] items = { "John:85", "Alice:92", "Bob:85", "David:70" };
        int minScore = 80;

        string json = GetStudentsJson(items, minScore);
        Console.WriteLine(json);
    }
}