using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose input format:");
        Console.WriteLine("1 - CSV");
        Console.WriteLine("2 - JSON");

        string choice = Console.ReadLine();

        List<Employee> employees;

        if (choice == "1")
        {
            employees = LoadFromCsv("employees.csv");
        }
        else if (choice == "2")
        {
            employees = LoadFromJson("employees.json");
        }
        else
        {
            Console.WriteLine("Invalid choice");
            return;
        }

        // Same processing for both formats
        PrintAll(employees);
        PrintEngineering(employees);
        PrintSorted(employees);
        PrintAverage(employees);
    }

    // -------------------------
    // CSV PARSER
    // -------------------------
    static List<Employee> LoadFromCsv(string path)
    {
        List<Employee> employees = new();

        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines.Skip(1))
        {
            string[] parts = line.Split(',');

            employees.Add(new Employee
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Department = parts[2],
                Salary = int.Parse(parts[3])
            });
        }

        return employees;
    }

    // -------------------------
    // JSON PARSER
    // -------------------------
    static List<Employee> LoadFromJson(string path)
    {
        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<List<Employee>>(json)!;
    }

    // -------------------------
    // BUSINESS LOGIC
    // -------------------------
    static void PrintAll(List<Employee> employees)
    {
        Console.WriteLine("\nAll Employees:");

        foreach (var e in employees)
        {
            Console.WriteLine($"{e.Id} {e.Name} {e.Department} {e.Salary}");
        }
    }

    static void PrintEngineering(List<Employee> employees)
    {
        Console.WriteLine("\nEngineering Employees:");

        foreach (var e in employees.Where(e => e.Department == "Engineering"))
        {
            Console.WriteLine(e.Name);
        }
    }

    static void PrintSorted(List<Employee> employees)
    {
        Console.WriteLine("\nSorted by Salary:");

        foreach (var e in employees.OrderBy(e => e.Salary))
        {
            Console.WriteLine($"{e.Name}: {e.Salary}");
        }
    }

    static void PrintAverage(List<Employee> employees)
    {
        Console.WriteLine($"\nAverage Salary: {employees.Average(e => e.Salary)}");
    }
}