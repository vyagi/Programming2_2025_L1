// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
var account1 = new DebitAccount();
account1.Deposit(100);
Console.WriteLine(account1.Withdraw(40));
Console.WriteLine(account1.Withdraw(40));
Console.WriteLine(account1.Withdraw(40));
Console.WriteLine(account1.Withdraw(40));
Console.WriteLine(account1.Withdraw(40));
Console.WriteLine(account1.Withdraw(40));

public class DebitAccount : BankAccount
{
    private static readonly decimal _debitLimit = 100;

    public decimal Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Amount must be positive");

        if (_balance + _debitLimit >= amount)
        {
            _balance -= amount;
            return amount;
        }
        var moneyToReturn = _balance + _debitLimit; 
        _balance = -_debitLimit;
        return moneyToReturn;
    }
}

public class BankAccount
{
    protected decimal _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Amount must be positive");
        _balance += amount;
    }

    public decimal Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Amount must be positive");
        if (_balance >= amount)
        {
            _balance -= amount;
            return amount;
        }
        var moneyToReturn = _balance;
        _balance = 0;
        return moneyToReturn;
    }
}