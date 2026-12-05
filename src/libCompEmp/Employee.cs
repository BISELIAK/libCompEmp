namespace libCompEmp;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));

        Name = name.Trim();
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));

        Name = name.Trim();
        Id = id;
        CompanyId = company.Id;
        Company = company;
    }
}