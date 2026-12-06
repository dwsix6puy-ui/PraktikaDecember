namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;
    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory == null) return null;
        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist == null) throw new ArgumentNullException(nameof(companieslist));
        Context.Companies.Clear();
        foreach (var c in companieslist)
        {
            Context.Companies.Add(c);
        }
        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company == null) throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(company.Name)) throw new ArgumentException("Пустое имя");

        var existing = GetCompany(company.Id);
        if (existing == null) return null;

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null) return;

        // чистим сотрудников, чтобы не было битых ссылок
        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }
        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies.ToList(); // возвращаю копию для безопасности
    }

    public Company? GetCompany(int id)
    {
        if (id <= 0) return null;
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory == null) return null;
        if (company == null) return null;
        
        // проверяем, есть ли компания в контексте
        var realCompany = GetCompany(company.Id);
        if (realCompany == null) return null;

        return _factory.CreateEmployee(employeeName, realCompany);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory == null) return null;
        var company = GetCompany(companyId);
        if (company == null) return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (company == null) throw new ArgumentNullException(nameof(company));
        if (emplist == null) throw new ArgumentNullException(nameof(emplist));

        company.Employees.Clear();
        foreach (var emp in emplist)
        {
            company.Employees.Add(emp);
        }
        return emplist.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee == null) throw new ArgumentNullException(nameof(employee));
        if (company == null) return null;

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing == null) return null;

        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee == null || company == null) return;
        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company == null) return new List<Employee>();
        return company.Employees.ToList();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0) return null;

        var company = GetCompany(companyId);
        if (company is null) return null;

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}