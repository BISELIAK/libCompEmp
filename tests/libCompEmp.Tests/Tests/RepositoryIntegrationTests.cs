using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void AddCompany_AddEmployees_GetEmployees_ReturnsThemAll()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("TechCorp");
        Assert.NotNull(company1);

        int companyIdFromContext = context.Companies.First().Id;
        var existingCompany1 = context.Companies.First();

        var employee1 = repo.AddEmployee("Alice", companyIdFromContext);
        var employee2 = repo.AddEmployee("Bob", companyIdFromContext);

        Assert.NotNull(employee1);
        Assert.NotNull(employee2);

        var company2 = repo.AddCompany("SoftTech");
        Assert.NotNull(company2);

        int companyId2FromContext = context.Companies.Skip(1).First().Id;
        var existingCompany2 = context.Companies.Skip(1).First();

        var employee3 = repo.AddEmployee("Charlie", companyId2FromContext);
        Assert.NotNull(employee3);

        var allCompanies = repo.GetCompanies().ToList();
        var techCorpEmployees = repo.GetEmployees(existingCompany1).ToList();
        var softTechEmployees = repo.GetEmployees(existingCompany2).ToList();

        var emp1Get = repo.GetEmployee(employee1.Id, companyIdFromContext);
        var emp3Get = repo.GetEmployee(employee3.Id, companyId2FromContext);

        Assert.Equal(2, allCompanies.Count);
        Assert.Equal(2, techCorpEmployees.Count);
        Assert.Single(softTechEmployees);
        Assert.Equal("Alice", emp1Get?.Name);
        Assert.Equal("Charlie", emp3Get?.Name);
    }

    [Fact]
    public void AddCompanies_ClearAndReplace_CompaniesAreReplaced()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        repo.AddCompany("Old Company 1");
        repo.AddCompany("Old Company 2");

        var initialCount = repo.Context.Companies.Count;
        Assert.Equal(2, initialCount);

        var newCompanies = new List<Company>
        {
            new Company("New Company A", 1),
            new Company("New Company B", 2),
            new Company("New Company C", 3)
        };

        var count = repo.AddCompanies(newCompanies);
        var afterCount = repo.Context.Companies.Count;

        Assert.Equal(3, count);
        Assert.Equal(3, afterCount);
    }

    [Fact]
    public void RemoveCompany_CascadeDelete_EmployeesDisconnected()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var existingCompany = context.Companies.First();

        var emp1 = repo.AddEmployee("Employee 1", companyIdFromContext);
        var emp2 = repo.AddEmployee("Employee 2", companyIdFromContext);
        Assert.NotNull(emp1);
        Assert.NotNull(emp2);

        repo.RemoveCompany(existingCompany);

        Assert.Null(repo.GetCompany(companyIdFromContext));
        Assert.Null(repo.GetEmployee(emp1.Id, companyIdFromContext));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}