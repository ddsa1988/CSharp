namespace AbstractClasses.Models;

internal abstract class Shape {
    public string PetName { get; set; }

    protected Shape(string name) {
        PetName = name;
    }

    public void Draw() {
        Console.WriteLine($"Inside Shape.{nameof(Draw)}");
    }
}