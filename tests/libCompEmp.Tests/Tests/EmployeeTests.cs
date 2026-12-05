using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_StringAndCompany_NullFactory_ReturnsNull()
    {
        var repoWithoutFactory = new Repository(new ApplicationContext());
        var company = new Company("Test", 1);

        var result = repoWithoutFactory.AddEmployee("John Doe", company);
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test Company");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var employee = repo.AddEmployee("John Doe", companyIdFromContext);

        Assert.NotNull(employee);
        Assert.Equal("John Doe", employee.Name);
    }

    [Fact]
    public void AddEmployees_ListAndCompany_ReplacesEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test Company");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var existingCompany = context.Companies.First();

        var employeesList = new List<Employee>
        {
            new Employee("John", 1, companyIdFromContext),
            new Employee("Jane", 2, companyIdFromContext)
        };

        var count = repo.AddEmployees(employeesList, existingCompany);

        Assert.Equal(2, count);
        Assert.Equal(2, existingCompany.Employees.Count);
    }

    [Fact]
    public void UpdateEmployee_Exists_ChangesName()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test Company");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var existingCompany = context.Companies.First();

        var employee = repo.AddEmployee("Original Name", companyIdFromContext);
        Assert.NotNull(employee);

        employee.Name = "Updated Name";
        var updated = repo.UpdateEmployee(employee, existingCompany);

        Assert.Equal("Updated Name", updated?.Name);
    }

    [Fact]
    public void RemoveEmployee_RemoveExisting_EmployeeCountDecreases()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test Company");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var existingCompany = context.Companies.First();

        var employee = repo.AddEmployee("John Doe", companyIdFromContext);
        Assert.NotNull(employee);

        var initialCount = existingCompany.Employees.Count;
        repo.RemoveEmployee(employee, existingCompany);

        Assert.Equal(initialCount - 1, existingCompany.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test Company");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var existingCompany = context.Companies.First();

        repo.AddEmployee("John Doe", companyIdFromContext);
        repo.AddEmployee("Jane Doe", companyIdFromContext);

        var employees = repo.GetEmployees(existingCompany).ToList();

        Assert.Equal(2, employees.Count);
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result1 = repo.GetEmployee(0, 1);
        var result2 = repo.GetEmployee(-5, -1);

        Assert.Null(result1);
        Assert.Null(result2);
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test Company");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var existingCompany = context.Companies.First();

        var employee = repo.AddEmployee("John Doe", companyIdFromContext);
        Assert.NotNull(employee);

        var result = repo.GetEmployee(employee.Id, companyIdFromContext);

        Assert.Equal(employee.Id, result?.Id);
        Assert.Equal(employee.Name, result?.Name);
    }
}