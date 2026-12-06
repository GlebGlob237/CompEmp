using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintCompanies(IEnumerable<Company> companies)
    {
        Console.WriteLine("\n=== Компании ===");
        Console.WriteLine($"{"ID",-5} {"Название",-25} {"Сотрудников",-12}");
        Console.WriteLine(new string('-', 45));

        var list = companies.ToList();
        if (!list.Any())
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (var c in list)
        {
            Console.WriteLine($"{c.Id,-5} {c.Name,-25} {c.Employees.Count,-12}");
        }
    }

    public static void PrintEmployees(Company company)
    {
        Console.WriteLine($"\n=== Сотрудники компании '{company.Name}' (ID: {company.Id}) ===");
        Console.WriteLine($"{"ID",-5} {"Имя",-25} {"CompanyId",-10}");
        Console.WriteLine(new string('-', 42));

        if (!company.Employees.Any())
        {
            Console.WriteLine("Сотрудников нет.");
            return;
        }

        foreach (var e in company.Employees)
        {
            Console.WriteLine($"{e.Id,-5} {e.Name,-25} {e.CompanyId,-10}");
        }
    }
}
