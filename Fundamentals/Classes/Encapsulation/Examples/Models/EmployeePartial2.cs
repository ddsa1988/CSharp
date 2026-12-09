using System.Globalization;

namespace Encapsulation.Examples.Models;

internal partial class EmployeePartial {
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