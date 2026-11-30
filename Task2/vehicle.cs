namespace workshop5;

public class Vehicle
{
    // Properties
    public string Brand { get; set; }
    public int Speed { get; set; }

    // Constructor
    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    // Methods
    public void Start()
    {
        Console.WriteLine("Vehicle is starting.");
    }

    public void Stop()
    {
        Console.WriteLine("Vehicle is stopping.");
    }

    // Virtual method
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Speed: " + Speed);
    }
}