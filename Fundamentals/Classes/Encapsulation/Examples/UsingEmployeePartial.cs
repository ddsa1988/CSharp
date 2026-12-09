using Encapsulation.Examples.Models;

namespace Encapsulation.Examples;

internal static class UsingEmployeePartial {
    public static void Run() {
        var employee = new EmployeePartial("Diego", 10, 5_000);

        Console.WriteLine(employee);

        employee.GiveBonus(1000);
        Console.WriteLine(employee);
    }
}