using System;

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car();

        Console.WriteLine("===== CAR =====");
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        Bike bike = new Bike();

        Console.WriteLine("===== BIKE =====");
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}