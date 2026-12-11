namespace BasicInheritance.Examples.Models;

// A simple base class.
internal class Car {
    public readonly int MaxSpeed;
    private int _currentSpeed;

    public Car() : this(55) {
        Console.WriteLine("Base class parameterless constructor.");
    }

    public Car(int maxSpeed) {
        Console.WriteLine("Base class with parameter constructor.");
        MaxSpeed = maxSpeed;
    }

    public int Speed {
        get => _currentSpeed;
        set {
            if (value < 0) {
                throw new ArgumentOutOfRangeException(nameof(value), "Speed can't be less than zero.");
            }

            if (value > MaxSpeed) {
                _currentSpeed = MaxSpeed;
            }

            _currentSpeed = value;
        }
    }

    public override string ToString() {
        return $"Car [{nameof(MaxSpeed)} = {MaxSpeed}, {nameof(Speed)} = {Speed}]";
    }
}