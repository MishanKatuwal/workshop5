public class Printer
{
    // Prints a string
    public void Print(string message)
    {
        Console.WriteLine(message);
    }

    // Prints a number
    public void Print(int number)
    {
        Console.WriteLine(number);
    }

    // Prints string and number
    public void Print(string message, int count)
    {
        Console.WriteLine(message + " " + count);
    }
}
