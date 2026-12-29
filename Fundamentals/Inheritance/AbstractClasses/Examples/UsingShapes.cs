using AbstractClasses.Models;

namespace AbstractClasses.Examples;

internal static class UsingShapes {
    public static void Run() {
        Shape[] shapes = [
            new Circle("Circle 1"),
            new Square("Square 1"),
            new Square("Square 2"),
            new Circle("Circle 2"),
        ];

        foreach (Shape shape in shapes) {
            shape.Draw();
        }
    }
}