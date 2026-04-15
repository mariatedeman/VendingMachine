namespace VendingMachine.Console;

public class Bank
{
    public decimal Balance { get; set; }

    public void Withdraw(decimal amount)
    {
        Balance -= amount;
    }
}