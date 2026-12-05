namespace SimpleClassExample.Examples.Models;

internal class Car {
    // The 'state' of the car
    public string? PetName;
    public int CurrentSpeed;

    // A custom default constructor
    public Car() : this(petName: "Chuck", currentSpeed: 10) { }

    public Car(string petName) : this(petName, 10) { }

    public Car(int currentSpeed) : this("Chuck", currentSpeed) { }

    public Car(string petName, int currentSpeed) {
        PetName = petName;
        CurrentSpeed = currentSpeed;
    }

    // The functionality of the car
    public void PrintState() {
        Console.WriteLine($"{PetName} is going {CurrentSpeed} MPH.");
    }

    public void SpeedUp(int delta) {
        CurrentSpeed += delta;
    }
}