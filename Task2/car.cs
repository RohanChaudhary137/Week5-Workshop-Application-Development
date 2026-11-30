namespace workshop5;

public class Car : Vehicle
{
    public int Seats;

    public Car(string brand, int speed, int seats)
        : base(brand, speed)
    {
        Seats = seats;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Car Information:");
        base.DisplayInfo();
        Console.WriteLine("Seats: " + Seats);
    }
}