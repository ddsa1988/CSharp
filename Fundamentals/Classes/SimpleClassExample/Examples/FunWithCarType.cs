using SimpleClassExample.Examples.Models;

namespace SimpleClassExample.Examples;

internal static class FunWithCarType {
    public static void Run() {
        Console.WriteLine("***** Fun with Class Types *****\n");

        // Allocate and configure a Car object.
        var myCar = new Car() { PetName = "Henry", CurrentSpeed = 10 };

        // Speed up the car a few times and print out the new state
        for (int i = 0; i < 10; i++) {
            myCar.SpeedUp(5);
            myCar.PrintState();
        }

        Console.WriteLine();

        Car[] cars = [
            new(),
            new("Mary"),
            new("Dayse", 75)
        ];

        foreach (Car car in cars) {
            car.PrintState();
        }
    }
}