using System;

namespace workshop5;

class Program
{
    static void Main(string[] args)
    {
        // Create object
        BankAccount account = new BankAccount("ACC101", 5000);

        // Display account number
        Console.WriteLine("Account Number: " + account.AccountNumber);

        // Deposit money
        account.Deposit(2000);

        // Withdraw money
        account.Withdraw(1000);

        // Display remaining balance
        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}