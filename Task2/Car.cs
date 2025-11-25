public class Car : Vehicle
{
    public int Seats { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine(Brand + " - " + Speed + " - Seats: " + Seats);
    }
}
