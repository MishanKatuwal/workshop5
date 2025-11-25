using System;

public class BankAccount
{
   
    private string accountNumber;
    private double balance;


    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            // Only allow positive values
            if (value >= 0)
            {
                balance = value;
            }
        }
    }

    // Constructor
    public BankAccount(string accNo, double initialBalance)
    {
        accountNumber = accNo;
        Balance = initialBalance;
    }

    // Method to deposit money
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance = Balance + amount;
        }
    }

    // Method to withdraw money
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance = Balance - amount;
        }
    }
}
