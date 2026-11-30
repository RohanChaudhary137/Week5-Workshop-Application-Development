using System;

namespace workshop5;

class Program
{
    static void Main(string[] args)
    {
        // Create Car object
        Car car = new Car("Toyota", 180, 5);

        // Create Motorcycle object
        Motorcycle bike = new Motorcycle("Yamaha", 120, "Sports");

        // Car methods
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        // Motorcycle methods
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}