using RecordType.Examples.Models;

namespace RecordType.Examples;

internal static class RecordEquality {
    public static void Run() {
        var car1 = new CarRecord("Honda", "Civic", "Black");
        var car2 = new CarRecord("Toyota", "Corolla", "White");
        var car3 = new CarRecord("Honda", "Civic", "Black");

        Console.WriteLine(car1.Equals(car2));
        Console.WriteLine(car1.Equals(car3));
    }
}