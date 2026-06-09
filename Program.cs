using System;
using System.IO;
using System.Linq;

// Create an empty list to store Employee objects
List<Employee> employees = new();

// Read all lines from the CSV file
string[] lines = File.ReadAllLines("employees.csv");

// Skip the first line (the header)
foreach (string line in lines.Skip(1))
{
    // Split the CSV line into parts
    string[] parts = line.Split(',');

    // Create a new Employee object
    Employee employee = new Employee
    {
        Id = int.Parse(parts[0]),
        Name = parts[1],
        Department = parts[2],
        Salary = int.Parse(parts[3])
    };

    // Add the Employee to the list
    employees.Add(employee);
}

// Print all employees
Console.WriteLine("All Employees:");
foreach (Employee employee in employees)
{
    Console.WriteLine(
        $"{employee.Id} " +
        $"{employee.Name} " +
        $"{employee.Department} " +
        $"{employee.Salary}"
    );
}

// Print only Engineering employees
Console.WriteLine();
Console.WriteLine("Engineering Employees:");

foreach (Employee employee in employees)
{
    if (employee.Department == "Engineering")
    {
        Console.WriteLine(employee.Name);
    }
}

// Sort employees by salary
Console.WriteLine();
Console.WriteLine("Employees Sorted by Salary:");

foreach (Employee employee in employees.OrderBy(e => e.Salary))
{
    Console.WriteLine($"{employee.Name}: {employee.Salary}");
}

// Calculate average salary
double averageSalary = employees.Average(e => e.Salary);

Console.WriteLine();
Console.WriteLine($"Average Salary: {averageSalary}");