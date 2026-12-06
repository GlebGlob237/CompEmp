using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullFlow_AddCompanyAndEmployees_Works()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c1 = repo.AddCompany("Acme")!;
        var c2 = repo.AddCompany("Globex")!;
        repo.AddEmployee("Bob", c1);
        repo.AddEmployee("Alice", c1);
        repo.AddEmployee("Eve", c2);

        Assert.Equal(2, ctx.Companies.Count);
        Assert.Equal(2, c1.Employees.Count);
        Assert.Equal(1, c2.Employees.Count);
        Assert.Equal(1, repo.GetEmployee(1, c2.Id)!.Id);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c = repo.AddCompany("Acme")!;
        repo.RemoveCompany(c);
        Assert.Empty(ctx.Companies);
    }
}
