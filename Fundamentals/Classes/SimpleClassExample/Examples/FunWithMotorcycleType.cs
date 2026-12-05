using SimpleClassExample.Examples.Models;

namespace SimpleClassExample.Examples;

internal static class FunWithMotorcycleType {
    public static void Run() {
        Motorcycle[] motorcycles = [
            new(),
            new("Tiny"),
            new(intensity: 7)
        ];

        foreach (Motorcycle motorcycle in motorcycles) {
            Console.WriteLine(motorcycle);
        }
    }
}