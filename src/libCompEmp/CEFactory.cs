namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));

        int newId = 1;
        // считаю макс id вручную, так надежнее кажется, чем LINQ Max() на пустой коллекции
        if (_repo.Context.Companies.Count > 0)
        {
            int maxId = 0;
            foreach (var c in _repo.Context.Companies)
            {
                if (c.Id > maxId) maxId = c.Id;
            }
            newId = maxId + 1;
        }

        var newCompany = new Company(companyName, newId);
        _repo.Context.Companies.Add(newCompany);
        return newCompany;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
        
        var company = _repo.GetCompany(companyId);
        if (company == null) return null;

        return CreateEmployee(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
        if (company == null) return null;

        int newId = 1;
        if (company.Employees.Count > 0)
        {
            int maxId = 0;
            foreach (var e in company.Employees)
            {
                if (e.Id > maxId) maxId = e.Id;
            }
            newId = maxId + 1;
        }

        var newEmp = new Employee(employeeName, newId, company);
        company.Employees.Add(newEmp);
        return newEmp;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}