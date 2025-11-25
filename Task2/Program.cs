class Program
{
    static void Main(string[] args)
    {
        Car c = new Car();
        c.Brand = "Nissan";
        c.Speed = 325;
        c.Seats = 5;
        c.Start();
        c.DisplayInfo();

        Motorcycle m = new Motorcycle();
        m.Brand = "Honda";
        m.Speed = 180;
        m.Type = "Sport";
        m.Start();
        m.DisplayInfo();
    }
}
