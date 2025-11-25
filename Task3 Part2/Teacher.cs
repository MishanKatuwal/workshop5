public class Teacher
{
    public string Name { get; set; }

    // Normal method
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Cannot override this
    public sealed void SalaryInfo()
    {
        Console.WriteLine("Salary information");
    }
}
