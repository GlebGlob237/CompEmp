using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly ApplicationContext _ctx;
    private readonly Repository _repo;

    public Menu(ApplicationContext ctx, Repository repo)
    {
        _ctx = ctx;
        _repo = repo;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Главное меню ===");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр всех данных");
            Console.WriteLine("4. Очистить всё");
            Console.WriteLine("0. Выход");

            var choice = ConsoleInput.ReadInt("Выбор: ");
            switch (choice)
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ViewAll(); break;
                case 4:
                    _ctx.Companies.Clear();
                    Console.WriteLine("Все данные успешно удалены.");
                    break;
                case 0: return;
                default: Console.WriteLine("Неверный пункт меню."); break;
            }
        }
    }

    private void CompanyMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Компании ---");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить название компании");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("0. Назад");

            var choice = ConsoleInput.ReadInt("Выбор: ");
            switch (choice)
            {
                case 1:
                    var name = ConsoleInput.ReadString("Название компании: ");
                    var c = _repo.AddCompany(name);
                    Console.WriteLine(c is null ? "Ошибка: Фабрика не зарегистрирована." : $"Создана компания ID={c.Id}");
                    break;
                case 2: ViewUtils.PrintCompanies(_repo.GetCompanies()); break;
                case 3:
                    var id = ConsoleInput.ReadInt("ID компании для обновления: ");
                    var target = _repo.GetCompany(id);
                    if (target is null) { Console.WriteLine("Компания не найдена."); break; }
                    target.Name = ConsoleInput.ReadString("Новое название: ");
                    _repo.UpdateCompany(target);
                    Console.WriteLine("Обновлено.");
                    break;
                case 4:
                    var idToRemove = ConsoleInput.ReadInt("ID компании для удаления: ");
                    var targetToRemove = _repo.GetCompany(idToRemove);
                    if (targetToRemove is null) { Console.WriteLine("Компания не найдена."); break; }
                    _repo.RemoveCompany(targetToRemove);
                    Console.WriteLine("Удалено.");
                    break;
                case 0: return;
            }
        }
    }

    private void EmployeeMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Сотрудники ---");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников компании");
            Console.WriteLine("3. Обновить имя сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("0. Назад");

            var choice = ConsoleInput.ReadInt("Выбор: ");
            switch (choice)
            {
                case 1:
                    var companyId = ConsoleInput.ReadInt("ID компании: ");
                    var empName = ConsoleInput.ReadString("Имя сотрудника: ");
                    var e = _repo.AddEmployee(empName, companyId);
                    Console.WriteLine(e is null ? "Не удалось создать (компания не найдена или нет фабрики)." : $"Создан сотрудник ID={e.Id}");
                    break;
                case 2:
                    var cid = ConsoleInput.ReadInt("ID компании: ");
                    var comp = _repo.GetCompany(cid);
                    if (comp is null) { Console.WriteLine("Компания не найдена."); break; }
                    ViewUtils.PrintEmployees(comp);
                    break;
                case 3:
                    var cid2 = ConsoleInput.ReadInt("ID компании: ");
                    var comp2 = _repo.GetCompany(cid2);
                    if (comp2 is null) { Console.WriteLine("Компания не найдена."); break; }

                    var eid = ConsoleInput.ReadInt("ID сотрудника: ");
                    var emp = _repo.GetEmployee(eid, cid2);
                    if (emp is null) { Console.WriteLine("Сотрудник не найден."); break; }

                    emp.Name = ConsoleInput.ReadString("Новое имя: ");
                    _repo.UpdateEmployee(emp, comp2);
                    Console.WriteLine("Обновлено.");
                    break;
                case 4:
                    var cid3 = ConsoleInput.ReadInt("ID компании: ");
                    var comp3 = _repo.GetCompany(cid3);
                    if (comp3 is null) { Console.WriteLine("Компания не найдена."); break; }

                    var eid2 = ConsoleInput.ReadInt("ID сотрудника: ");
                    var emp2 = _repo.GetEmployee(eid2, cid3);
                    if (emp2 is null) { Console.WriteLine("Сотрудник не найден."); break; }

                    _repo.RemoveEmployee(emp2, comp3);
                    Console.WriteLine("Удалено.");
                    break;
                case 0: return;
            }
        }
    }

    private void ViewAll()
    {
        Console.WriteLine("\n=== ПОЛНЫЙ ОТЧЕТ ===");
        if (!_ctx.Companies.Any())
        {
            Console.WriteLine("База данных пуста.");
            return;
        }

        foreach (var c in _repo.GetCompanies())
        {
            ViewUtils.PrintEmployees(c);
        }
    }
}