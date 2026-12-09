using Encapsulation.Examples.Models;

namespace Encapsulation.Examples;

internal static class UsingObjectInitializationSyntax {
    public static void Run() {
        var point = new Point() { X = 20, Y = 30 };

        Console.WriteLine(point);
    }
}