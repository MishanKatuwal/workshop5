class Program
{
    static void Main(string[] args)
    {
        Car c = new Car();
        c.Display();
        c.StartEngine();
        c.StopEngine();

        Bike b = new Bike();
        b.Display();
        b.StartEngine();
        b.StopEngine();
    }
}
