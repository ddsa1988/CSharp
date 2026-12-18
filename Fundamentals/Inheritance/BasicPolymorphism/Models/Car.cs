namespace BasicPolymorphism.Models;

internal class Car {
    public string? PetName { get; set; }
    public int CurrentSpeed { get; set; }

    public virtual void DisplayStats() {
        Console.WriteLine($"The car '{PetName}' is going at {CurrentSpeed} km/h.");
    }
}