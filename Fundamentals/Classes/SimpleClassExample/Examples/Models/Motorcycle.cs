namespace SimpleClassExample.Examples.Models;

internal class Motorcycle {
    public string DriverName;
    public int DriverIntensity;

    public Motorcycle(string driverName = "", int intensity = 0) {
        DriverName = driverName;
        SetIntensity(intensity);
    }

    public void SetIntensity(int intensity) {
        DriverIntensity = intensity < 10 ? intensity : 10;
    }

    public override string ToString() {
        return $"Motorcycle [{nameof(DriverName)} = {DriverName}, {nameof(DriverIntensity)} = {DriverIntensity}]";
    }
}