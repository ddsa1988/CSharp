namespace BasicPolymorphism.Models;

internal class MiniVan : Car {
    // Cannot override a sealed method
    public sealed override void DisplayStats() {
        Console.WriteLine($"The minivan '{PetName}' is going at {CurrentSpeed} km/h.");
    }
}