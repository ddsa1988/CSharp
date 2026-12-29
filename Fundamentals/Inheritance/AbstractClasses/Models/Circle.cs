namespace AbstractClasses.Models;

internal class Circle : Shape {
    public Circle(string name) : base(name) { }

    public override void Draw() {
        Console.WriteLine($"Drawing {PetName} the Circle.");
    }
}