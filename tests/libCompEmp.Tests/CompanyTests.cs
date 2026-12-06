using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class CompanyTests
{
    private Repository SetupRepoWithoutFactory()
    {
        var ctx = new ApplicationContext();
        return new Repository(ctx);
    }

    private (Repository repo, CEFactory factory) SetupRepoWithFactory()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (repo, factory);
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var repo = SetupRepoWithoutFactory();
        var result = repo.AddCompany("Test");
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesAndAddsToContext()
    {
        var (repo, _) = SetupRepoWithFactory();
        var result = repo.AddCompany("Test");
        
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Contains(result, repo.Context.Companies);
    }

    [Fact]
    public void AddMultipleCompanies_GeneratesCorrectIds()
    {
        var (repo, _) = SetupRepoWithFactory();
        var c1 = repo.AddCompany("C1");
        var c2 = repo.AddCompany("C2");
        var c3 = repo.AddCompany("C3");

        Assert.Equal(1, c1!.Id);
        Assert.Equal(2, c2!.Id);
        Assert.Equal(3, c3!.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        var (repo, _) = SetupRepoWithFactory();
        repo.AddCompany("C1");
        repo.AddCompany("C2");

        var list = repo.GetCompanies();
        Assert.Equal(2, list.Count());
    }

    [Fact]
    public void GetCompany_ByCorrectId_ReturnsCompany()
    {
        var (repo, _) = SetupRepoWithFactory();
        var c = repo.AddCompany("C1");
        var found = repo.GetCompany(c!.Id);
        Assert.Equal(c, found);
    }

    [Fact]
    public void GetCompany_ByIncorrectId_ReturnsNull()
    {
        var (repo, _) = SetupRepoWithFactory();
        Assert.Null(repo.GetCompany(0));
        Assert.Null(repo.GetCompany(-1));
        Assert.Null(repo.GetCompany(999));
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var (repo, _) = SetupRepoWithFactory();
        var c = repo.AddCompany("OldName");
        c!.Name = "NewName";
        var updated = repo.UpdateCompany(c);
        
        Assert.NotNull(updated);
        Assert.Equal("NewName", updated.Name);
        Assert.Equal(1, updated.Id);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContextAndClearsEmployees()
    {
        var (repo, _) = SetupRepoWithFactory();
        var c = repo.AddCompany("C1");
        repo.AddEmployee("Emp1", c!);
        
        repo.RemoveCompany(c!);
        
        Assert.Null(repo.GetCompany(c.Id));
        Assert.Empty(c.Employees);
    }
}