namespace SimpleClassExample.Examples.Models;

internal class Car {
    // The 'state' of the car
    public string? PetName;
    public int CurrentSpeed;

    // A custom default constructor
    public Car() : this(petName: "Chuck", currentSpeed: 10) {
        // Console.WriteLine("Constructor without arguments.");
    }

    public Car(string petName) : this(petName, 10) {
        // Console.WriteLine("Constructor with only {0} argument", nameof(petName));
    }

    public Car(int currentSpeed) : this("Chuck", currentSpeed) {
        // Console.WriteLine("Constructor with only {0} argument", nameof(currentSpeed));
    }

    public Car(string petName, int currentSpeed) {
        PetName = petName;
        CurrentSpeed = currentSpeed;

        // Console.WriteLine("Constructor with full state of car.");
    }

    // The functionality of the car
    public void PrintState() {
        Console.WriteLine($"{PetName} is going {CurrentSpeed} MPH.");
    }

    public void SpeedUp(int delta) {
        CurrentSpeed += delta;
    }
}