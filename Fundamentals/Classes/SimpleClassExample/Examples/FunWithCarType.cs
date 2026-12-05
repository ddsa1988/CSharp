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

        var chuck = new Car();
        var mary = new Car("Mary");
        var daisy = new Car("Dayse", 75);

        chuck.PrintState();
        mary.PrintState();
        daisy.PrintState();
    }
}