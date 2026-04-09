namespace VendingMachine.Console;

public class User
{
    public decimal Wallet { get; set; }
    public List<string> Inventory = new List<string>();
}