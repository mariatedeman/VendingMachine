using System.Reflection.PortableExecutable;
    
namespace VendingMachine.Console;

public class User
{
    public Bank MyBank { get; set; } = new Bank();
    public Inventory MyInventory { get; set; } = new Inventory();

    public void ShowInventory()
    {
        MyInventory.Display();
    }
    
    // Pay to bank
    public void MakePurchase(Product product)
    {
        MyBank.Withdraw(product.Price);
    }
}
    
