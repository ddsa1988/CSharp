namespace Encapsulation.Examples.Models;

internal class Point {
    public int X { get; set; }
    public int Y { get; set; }

    public Point() { }

    public Point(int x, int y) {
        X = x;
        Y = y;
    }

    public override string ToString() {
        return $"Point [{nameof(X)} = {X}, {nameof(Y)} = {Y}]";
    }
}