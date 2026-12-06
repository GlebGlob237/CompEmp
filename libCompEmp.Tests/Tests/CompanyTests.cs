using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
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
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx); // Фабрику не регистрируем
        var result = repo.AddCompany("Acme");
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_AddsAndGeneratesId()
    {
        var (ctx, repo, _) = Setup();
        var c1 = repo.AddCompany("Acme");
        var c2 = repo.AddCompany("Globex");

        Assert.NotNull(c1);
        Assert.NotNull(c2);
        Assert.Equal(1, c1!.Id);
        Assert.Equal(2, c2!.Id);
        Assert.Equal(2, ctx.Companies.Count);
    }

    [Fact]
    public void AddCompanies_AddsSeveral()
    {
        var (ctx, repo, _) = Setup();
        var list = new List<Company> { new("A", 0), new("B", 0), new("C", 0) };
        int added = repo.AddCompanies(list);

        Assert.Equal(3, added);
        Assert.Equal(3, ctx.Companies.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        var (_, repo, _) = Setup();
        repo.AddCompany("A");
        repo.AddCompany("B");
        Assert.Equal(2, repo.GetCompanies().Count());
    }

    [Fact]
    public void GetCompany_ById_ReturnsCorrect()
    {
        var (_, repo, _) = Setup();
        var created = repo.AddCompany("Acme");
        var found = repo.GetCompany(created!.Id);
        Assert.Equal(created.Id, found!.Id);
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        var (_, repo, _) = Setup();
        Assert.Null(repo.GetCompany(999));
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("Old")!;
        c.Name = "New";
        var updated = repo.UpdateCompany(c);
        Assert.Equal("New", updated!.Name);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        var (ctx, repo, _) = Setup();
        var c = repo.AddCompany("X")!;
        repo.RemoveCompany(c);
        Assert.Empty(ctx.Companies);
    }
}
