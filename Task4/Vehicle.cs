public abstract class Vehicle
{
    public abstract void StartEngine();
    public abstract void StopEngine();

    // Normal method
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}
