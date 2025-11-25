class Program
{
    static void Main(string[] args)
    {
        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Suresh";
        nt.Teaching();
        nt.SalaryInfo();

        EnglishTeacher et = new EnglishTeacher();
        et.Name = "Ramesh";
        et.Teaching();
        et.SalaryInfo();
    }
}
