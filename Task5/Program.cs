class Program
{
    static void Main(string[] args)
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop l = new Laptop("Acer", 780);
        Smartphone s = new Smartphone("Oppo", 325);

        store.AddDevice(l);
        store.AddDevice(s);

        store.ShowAllDeviceDetails();
    }
}
