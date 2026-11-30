namespace workshop5;

public class Motorcycle : Vehicle
{
    public string Type;

    public Motorcycle(string brand, int speed, string type)
        : base(brand, speed)
    {
        Type = type;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Motorcycle Information:");
        base.DisplayInfo();
        Console.WriteLine("Type: " + Type);
    }
}