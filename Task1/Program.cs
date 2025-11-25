using System;

class Program
{
    static void Main()
    {
        BankAccount acc = new BankAccount("ACC1001", 1000);

        acc.Deposit(500);
        acc.Withdraw(300);

        Console.WriteLine($"Account: {acc.AccountNumber}");
        Console.WriteLine($"Balance: {acc.Balance}");
    }
}
