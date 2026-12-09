using System.Globalization;

namespace Encapsulation.Examples.Models;

internal class EmployeeWithGettersAndSetters {
    // Field data
    private string? _name;
    private int _id;
    private double _salary;

    // Constructors
    public EmployeeWithGettersAndSetters() : this("Unknown", 1, 1_000) { }

    public EmployeeWithGettersAndSetters(string name, int id, double salary) {
        SetName(name);
        SetId(id);
        SetSalary(salary);
    }

    // Accessors
    public string? GetName() => _name;
    public int GetId() => _id;
    public double GetSalary() => _salary;

    // Mutators
    public void SetName(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            throw new ArgumentException("Name must not be null or whitespace.", nameof(name));
        }

        _name = name;
    }

    public void SetId(int id) {
        if (id < 1) {
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be greater than zero.");
        }

        _id = id;
    }

    public void SetSalary(double salary) {
        if (salary <= 0) {
            throw new ArgumentOutOfRangeException(nameof(salary), "Salary must be greater than zero.");
        }

        _salary = salary;
    }

    // Methods
    public void GiveBonus(double amount) {
        if (amount < 0) {
            throw new ArgumentOutOfRangeException(nameof(amount), "Bonus must be greater than zero.");
        }

        _salary += amount;
    }

    public override string ToString() {
        return
            $"Employee [Name = {GetName()}, ID = {GetId()}, Salary = {GetSalary():C2}]";
    }
}