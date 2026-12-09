namespace Encapsulation.Examples.Models;

internal class EmployeeWithPatternMatching {
    // Field data
    private string? _name;
    private int _id;
    private double _salary;
    public EmployeePayTypeEnum PayType { get; set; }

    // Constructors
    public EmployeeWithPatternMatching() : this("Unknown", 1, 1_000, EmployeePayTypeEnum.Hourly) { }

    public EmployeeWithPatternMatching(string name, int id, double salary, EmployeePayTypeEnum payType) {
        Name = name;
        Id = id;
        Salary = salary;
        PayType = payType;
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
        Salary = this switch {
            // Pattern matching
            { PayType: EmployeePayTypeEnum.Commission } => Salary += 0.10F * amount,
            { PayType: EmployeePayTypeEnum.Hourly } => Salary += 40F * amount / 2080F,
            { PayType: EmployeePayTypeEnum.Salaried } => Salary += amount,
            _ => Salary += 0
        };
    }

    public override string ToString() {
        return
            $"Employee [{nameof(Name)} = {Name}, {nameof(Id)} = {Id}, {nameof(Salary)} = {Salary:C2}, {nameof(PayType)} = {PayType}]";
    }
}