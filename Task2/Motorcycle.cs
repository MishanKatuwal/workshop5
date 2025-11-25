using System;

public class Motorcycle : Vehicle
{
    public string Type { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine(Brand + " - " + Speed + " - Type: " + Type);
    }
}
