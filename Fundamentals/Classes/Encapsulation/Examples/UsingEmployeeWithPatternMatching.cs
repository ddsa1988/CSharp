using Encapsulation.Examples.Models;

namespace Encapsulation.Examples;

internal static class UsingEmployeeWithPatternMatching {
    public static void Run() {
        var employee = new EmployeeWithPatternMatching("Diego", 1, 30_000.587, EmployeePayTypeEnum.Salaried);

        Console.WriteLine(employee);

        employee.GiveBonus(5000);
        Console.WriteLine(employee);
    }
}