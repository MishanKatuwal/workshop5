using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice d)
    {
        devices.Add(d);
    }

    public void RemoveDevice(ElectronicDevice d)
    {
        devices.Remove(d);
    }

    public void ShowAllDeviceDetails()
    {
        foreach (var d in devices)
        {
            d.ShowInfo();

            if (d is Laptop)
            {
                ((Laptop)d).TurnOnBattery();
            }
            else if (d is Smartphone)
            {
                ((Smartphone)d).EnableCamera();
            }
        }
    }
}
