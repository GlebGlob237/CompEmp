using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private (ApplicationContext, Repository, CEFactory) Setup()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (ctx, repo, factory);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var company = new Company("X", 1);
        ctx.Companies.Add(company);
        Assert.Null(repo.AddEmployee("Bob", company));
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_Works()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        var e = repo.AddEmployee("Bob", c);
        Assert.NotNull(e);
        Assert.Equal(1, e!.Id);
        Assert.Single(c.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_Works()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        var e = repo.AddEmployee("Bob", c.Id);
        Assert.NotNull(e);
        Assert.Equal(1, e!.Id);
    }

    [Fact]
    public void AddEmployees_AddsSeveral()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        var list = new List<Employee> { new("A", 0, c), new("B", 0, c) };
        int added = repo.AddEmployees(list, c);
        Assert.Equal(2, added);
        Assert.Equal(2, c.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAllFromCompany()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        repo.AddEmployee("A", c);
        repo.AddEmployee("B", c);
        Assert.Equal(2, repo.GetEmployees(c).Count());
    }

    [Fact]
    public void GetEmployee_ById_Works()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        var e = repo.AddEmployee("A", c)!;
        var found = repo.GetEmployee(e.Id, c.Id);
        Assert.Equal(e.Id, found!.Id);
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        var (_, repo, _) = Setup();
        Assert.Null(repo.GetEmployee(999, 999));
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        var e = repo.AddEmployee("Old", c)!;
        e.Name = "New";
        var updated = repo.UpdateEmployee(e, c);
        Assert.Equal("New", updated!.Name);
    }

    [Fact]
    public void RemoveEmployee_Removes()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        var e = repo.AddEmployee("A", c)!;
        repo.RemoveEmployee(e, c);
        Assert.Empty(c.Employees);
    }
}
