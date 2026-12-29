namespace AbstractClasses.Models;

internal class Square : Shape {
    public Square(string name) : base(name) { }

    public override void Draw() {
        Console.WriteLine($"Drawing {PetName} the Square.");
    }
}