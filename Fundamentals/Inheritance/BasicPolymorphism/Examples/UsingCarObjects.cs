using BasicPolymorphism.Models;

namespace BasicPolymorphism.Examples;

internal static class UsingCarObjects {
    public static void Run() {
        Car[] cars = [
            new Car() { PetName = "Car 1", CurrentSpeed = 80 },
            new MiniVan() { PetName = "MiniVan 1", CurrentSpeed = 50 },
            new MiniVan() { PetName = "MiniVan 2", CurrentSpeed = 70 },
            new Car() { PetName = "Car 2", CurrentSpeed = 90 },
        ];

        foreach (Car car in cars) {
            car.DisplayStats();
        }
    }
}