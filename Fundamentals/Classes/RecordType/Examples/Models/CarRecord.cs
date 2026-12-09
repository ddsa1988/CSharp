namespace RecordType.Examples.Models;

internal record CarRecord {
    public string Make { get; init; }
    public string Model { get; init; }
    public string Color { get; init; }

    public CarRecord() : this("Unknown", "Unknown", "Unknown") { }

    public CarRecord(string make, string model, string color) {
        Make = make;
        Model = model;
        Color = color;
    }
}