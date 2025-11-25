class Program
{
    static void Main(string[] args)
    {
        Printer p = new Printer();

        p.Print("Hello");
        p.Print(325);
        p.Print("Total:", 12);
    }
}
