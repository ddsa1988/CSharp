using RecordType.Examples.Models;

namespace RecordType.Examples;

internal static class CopyingRecords {
    public static void Run() {
        var car1 = new CarRecord() { Make = "Honda", Model = "Civic", Color = "Black" };
        CarRecord car2 = car1 with { Color = "White" };

        Console.WriteLine(car1);
        Console.WriteLine(car2);
    }
}