using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    private (Repository repo, CEFactory factory) Setup()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (repo, factory);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var c = new Company("C", 1);
        ctx.Companies.Add(c);

        var result = repo.AddEmployee("Emp", c);
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesCorrectly()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C1");
        var emp = repo.AddEmployee("Ivan", c!);

        Assert.NotNull(emp);
        Assert.Equal(c!.Id, emp.CompanyId);
        Assert.Equal(c, emp.Company);
        Assert.Contains(emp, c.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesCorrectly()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C1");
        var emp = repo.AddEmployee("Petrov", c!.Id);

        Assert.NotNull(emp);
        Assert.Equal(c.Id, emp.CompanyId);
    }

    [Fact]
    public void AddMultipleEmployees_GeneratesCorrectIds()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C1");
        var e1 = repo.AddEmployee("E1", c!);
        var e2 = repo.AddEmployee("E2", c!);

        Assert.Equal(1, e1!.Id);
        Assert.Equal(2, e2!.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsAllForCompany()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C1");
        repo.AddEmployee("E1", c!);
        repo.AddEmployee("E2", c!);

        var emps = repo.GetEmployees(c!);
        Assert.Equal(2, emps.Count());
    }

    [Fact]
    public void GetEmployee_ByCorrectIds_ReturnsEmployee()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C1");
        var emp = repo.AddEmployee("E1", c!);

        var found = repo.GetEmployee(emp!.Id, c!.Id);
        Assert.Equal(emp, found);
    }

    [Fact]
    public void GetEmployee_ByIncorrectIds_ReturnsNull()
    {
        var (repo, _) = Setup();
        Assert.Null(repo.GetEmployee(0, 1));
        Assert.Null(repo.GetEmployee(1, 0));
        Assert.Null(repo.GetEmployee(-1, -1));
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C1");
        var emp = repo.AddEmployee("Old", c!);
        emp!.Name = "New";

        var updated = repo.UpdateEmployee(emp, c!);
        Assert.NotNull(updated);
        Assert.Equal("New", updated.Name);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCollection()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C1");
        var emp = repo.AddEmployee("E1", c!);

        repo.RemoveEmployee(emp!, c!);
        Assert.DoesNotContain(emp, c!.Employees);
    }
}