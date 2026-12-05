using System;
using System.Collections.Generic;
using System.Linq;

namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed = false;

    public CEFactory(Repository repository)
    {
        _repo = repository;
    }

    public Company CreateCompany(string companyName)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));

        int newId = _repo.Context.Companies.Count == 0 ? 1 : _repo.Context.Companies.Max(c => c.Id) + 1;

        var company = new Company(companyName, newId);
        _repo.Context.Companies.Add(company);

        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));

        var existingCompany = _repo.GetCompany(companyId);
        if (existingCompany == null)
            return null;

        int newEmployeeId = existingCompany.Employees.Count == 0 ? 1 : existingCompany.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, newEmployeeId, existingCompany);
        existingCompany.Employees.Add(employee);

        return employee;
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));

        if (company != null && _repo.GetCompany(company.Id) == null)
        {
            if (string.IsNullOrEmpty(company.Name))
                return null;

            var createdCompany = CreateCompany(company.Name);
            company = createdCompany ?? company;
        }

        if (company == null || _repo.GetCompany(company.Id) == null)
            return null;

        var existingCompanyForIdCalc = _repo.GetCompany(company.Id);
        if (existingCompanyForIdCalc == null)
            return null;

        int newEmployeeId = existingCompanyForIdCalc.Employees.Count == 0 ? 1 : existingCompanyForIdCalc.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, newEmployeeId, existingCompanyForIdCalc);
        existingCompanyForIdCalc.Employees.Add(employee);

        return employee;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}