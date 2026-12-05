using System;
using System.Collections.Generic;
using System.Linq;

namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;
    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context;
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory;
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist == null)
            throw new ArgumentNullException(nameof(companieslist));

        Context.Companies.Clear();

        if (companieslist.Count == 0)
            return 0;

        foreach (Company company in companieslist)
        {
            Context.Companies.Add(company);
        }
        return Context.Companies.Count;
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory != null)
            return _factory.CreateCompany(companyName);
        return null;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company == null)
            throw new ArgumentNullException(nameof(company));

        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Название компании не может быть пустым.", nameof(company));

        var existingCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existingCompany != null)
        {
            existingCompany.Name = company.Name;
            return existingCompany;
        }
        return null;
    }

    public void RemoveCompany(Company company)
    {
        if (company == null) return;

        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }
        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies;
    }

    public Company? GetCompany(int id)
    {
        if (id <= 0) return null;
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory != null)
            return _factory.CreateEmployee(employeeName, company);
        return null;
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory != null)
            return _factory.CreateEmployee(employeeName, companyId);
        return null;
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (emplist == null)
            throw new ArgumentNullException(nameof(emplist));
        if (company == null)
            throw new ArgumentNullException(nameof(company));

        var existCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existCompany == null) return 0;

        existCompany.Employees.Clear();

        if (emplist.Count == 0)
            return 0;

        foreach (var emp in emplist)
        {
            existCompany.Employees.Add(emp);
        }
        return emplist.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));
        if (company == null)
            throw new ArgumentNullException(nameof(company));

        var existingEmployee = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existingEmployee != null)
        {
            existingEmployee.Name = employee.Name;
            return existingEmployee;
        }
        return null;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee == null || company == null) return;
        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company == null) return new List<Employee>();
        return company.Employees;
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0) return null;
        var company = GetCompany(companyId);
        if (company == null) return null;
        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}