namespace VendingMachine.Console;

public class User
{
    public decimal Wallet { get; set; }
    public List<Product> Inventory { get; set; } = new List<Product>();

    
    // SHOW LIST OF INVENTORY
    public void ShowInventory()
    {
        System.Console.WriteLine(">> YOUR INVENTORY <<");

        if (Inventory.Count == 0)
        {
            System.Console.WriteLine("No products found.");
        }
        else
        {
            foreach (var product in Inventory)
            {
                System.Console.WriteLine($"- {product.Name}");
            }
        }
        
        System.Console.WriteLine($"You have ${Wallet} left.");
    }

    
    // ADD PRODUCT TO INVENTORY
    public void MakePurchase(Product product)
    {
        Wallet -= product.Price;
        Inventory.Add(product);
    }
}