namespace AbstractClasses.Models;

internal abstract class Shape {
    public string PetName { get; set; }

    protected Shape(string name) {
        PetName = name;
    }

    public abstract void Draw();
}