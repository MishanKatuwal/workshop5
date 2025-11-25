class Program
{
    static void Main(string[] args)
    {
        // Creating object of BankAccount
        BankAccount acc1 = new BankAccount("ACC101", 1000);
        BankAccount acc2 = new BankAccount("ACC202", 500);

        // Using methods
        acc1.Deposit(300);
        acc1.Withdraw(200);

        acc2.Deposit(100);
        acc2.Withdraw(50);

        // Printing values
        Console.WriteLine("Account 1 Number: " + acc1.AccountNumber);
        Console.WriteLine("Account 1 Balance: " + acc1.Balance);

        Console.WriteLine("Account 2 Number: " + acc2.AccountNumber);
        Console.WriteLine("Account 2 Balance: " + acc2.Balance);
    }
}
