using System.Globalization;

namespace Encapsulation.Examples.Models;

internal class EmployeeWithProperties {
    // Field data
    private string? _name;
    private int _id;
    private double _salary;

    // Constructors
    public EmployeeWithProperties() : this("Unknown", 1, 1_000) { }

    public EmployeeWithProperties(string name, int id, double salary) {
        Name = name;
        Id = id;
        Salary = salary;
    }

    // Properties
    public string? Name {
        get => _name;
        set {
            if (string.IsNullOrWhiteSpace(value)) {
                throw new ArgumentException("Name must not be null or whitespace.", nameof(value));
            }

            _name = value;
        }
    }

    public int Id {
        get => _id;
        set {
            if (value < 1) {
                throw new ArgumentOutOfRangeException(nameof(value), "Id must be greater than zero.");
            }

            _id = value;
        }
    }

    public double Salary {
        get => _salary;
        set {
            if (value <= 0) {
                throw new ArgumentOutOfRangeException(nameof(value), "Salary must be greater than zero.");
            }

            _salary = value;
        }
    }

    // Methods
    public void GiveBonus(double amount) {
        if (amount < 0) {
            throw new ArgumentOutOfRangeException(nameof(amount), "Bonus must be greater than zero.");
        }

        Salary += amount;
    }

    public override string ToString() {
        return
            $"Employee [{nameof(Name)} = {Name}, {nameof(Id)} = {Id}, {nameof(Salary)} = {Salary:C2}]";
    }
}