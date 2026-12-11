namespace BasicInheritance.Examples.Models;

// MiniVan "is-a" Car.
// The sealed keyword prevents other classes from inheriting from this class.
internal sealed class MiniVan : Car {
    public MiniVan() {
        Console.WriteLine("Derived class parameterless constructor.");
    }

    public MiniVan(int maxSpeed) : base(maxSpeed) {
        Console.WriteLine("Derived class with parameter constructor.");
    }
}