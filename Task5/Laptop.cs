public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery on");
    }

    public override void ShowInfo()
    {
        Console.WriteLine(Brand + " - " + Price);
    }
}
