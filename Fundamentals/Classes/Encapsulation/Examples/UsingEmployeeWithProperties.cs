using Encapsulation.Examples.Models;

namespace Encapsulation.Examples;

internal static class UsingEmployeeWithProperties {
    public static void Run() {
        var employee = new EmployeeWithGettersAndSetters("Diego", 1, 30_000.587);

        Console.WriteLine(employee);
    }
}