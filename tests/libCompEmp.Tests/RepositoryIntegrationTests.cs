using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_WorksCorrectly()
    {
        // 1-4. Создаем и связываем
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // 5. Компании
        var c1 = repo.AddCompany("TechCorp");
        var c2 = repo.AddCompany("SoftStudio");

        // 6. Сотрудники
        var e1 = repo.AddEmployee("Ivan", c1!);
        var e2 = repo.AddEmployee("Maria", c1!);
        var e3 = repo.AddEmployee("Alex", c2!);

        // 7. Проверки
        Assert.Equal(2, context.Companies.Count);
        Assert.Equal(c1, repo.GetCompany(1));
        Assert.Equal(e1, repo.GetEmployee(1, 1));
        Assert.Equal(2, repo.GetEmployees(c1!).Count());
        Assert.Equal(1, repo.GetEmployees(c2!).Count());
    }

    [Fact]
    public void RemoveCompany_ClearsEmployeesAndLinks()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}