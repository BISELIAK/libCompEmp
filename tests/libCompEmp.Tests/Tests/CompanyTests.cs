using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_NullFactory_ReturnsNull()
    {
        var repoWithoutFactory = new Repository(new ApplicationContext());
        var result = repoWithoutFactory.AddCompany("Test");
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_Exists_ChangesName()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Original Name");
        Assert.NotNull(company);

        var existingCompany = context.Companies.First();
        existingCompany.Name = "Updated Name";
        var updated = repo.UpdateCompany(existingCompany);

        Assert.NotNull(updated);
        Assert.Equal("Updated Name", updated.Name);
    }

    [Fact]
    public void RemoveCompany_RemoveExisting_CompanyCountDecreases()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("To Remove");
        Assert.NotNull(company);

        int initialCount = context.Companies.Count;
        repo.RemoveCompany(company);

        Assert.Equal(initialCount - 1, context.Companies.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        repo.AddCompany("Company 1");
        repo.AddCompany("Company 2");

        var companies = repo.GetCompanies().ToList();
        Assert.Equal(2, companies.Count);
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result1 = repo.GetCompany(0);
        var result2 = repo.GetCompany(-5);

        Assert.Null(result1);
        Assert.Null(result2);
    }

    [Fact]
    public void GetCompany_ValidId_ReturnsCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test");
        Assert.NotNull(company);

        int companyIdFromContext = context.Companies.First().Id;
        var result = repo.GetCompany(companyIdFromContext);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
    }

    [Fact]
    public void AddCompanies_ClearAndReplace_CompaniesAreReplaced()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        repo.AddCompany("Old Company");
        repo.AddCompany("Another Old");

        var company1 = new Company("New Company 1", 1);
        var company2 = new Company("New Company 2", 2);
        var newCompanies = new List<Company> { company1, company2 };

        var count = repo.AddCompanies(newCompanies);

        var result = context.Companies.ToList();
        Assert.Equal(2, count);
        Assert.Equal(2, result.Count);
    }
}