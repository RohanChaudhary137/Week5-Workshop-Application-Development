namespace workshop5;

public class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Constructor
    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }

    // AccountNumber property
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Balance property
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
        }
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance = balance + amount;
            Console.WriteLine("Deposit successful.");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount < balance)
        {
            Balance = balance - amount;
            Console.WriteLine("Withdrawal successful.");
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount.");
        }
    }
}