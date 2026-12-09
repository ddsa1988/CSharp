using RecordType.Examples.Models;

namespace RecordType.Examples;

internal static class UsingCarRecord {
    public static void Run() {
        var car1 = new CarRecord("Honda", "Civic", "Black");
        var car2 = new CarRecordPrimaryConstructor("Honda", "Civic", "Black");

        Console.WriteLine(car1);
        Console.WriteLine(car2);
    }
}