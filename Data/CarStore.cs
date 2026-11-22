using wt_lab5_5razor_borisevich.Models;

namespace wt_lab5_5razor_borisevich.Data;

public static class CarStore
{
    public static List<Car> Cars { get; } = new()
    {
        new Car { Id = 1, Brand = "Toyota", Model = "Camry", Year = 2022, PricePerDay = 75, IsAvailable = true },
        new Car { Id = 2, Brand = "BMW", Model = "X5", Year = 2021, PricePerDay = 150, IsAvailable = true },
        new Car { Id = 3, Brand = "Kia", Model = "Rio", Year = 2020, PricePerDay = 45, IsAvailable = false }
    };
}