namespace VendingMachine.Console;

public class Inventory
{
    public List<Product> OwnedProducts { get; set; } = new List<Product>();

    public void AddProduct(Product product)
    {
        OwnedProducts.Add(product);
    }

    // SHOW LIST OF INVENTORY
    public void Display()
    {
        System.Console.Clear();
        System.Console.WriteLine("💭 Fulfilled dreams");
        System.Console.WriteLine();

        if (OwnedProducts.Count == 0)
        {
            System.Console.WriteLine("No fulfilled dreams found.");
            System.Console.WriteLine();
        }
        else
        {
            foreach (var product in OwnedProducts)
            {
                System.Console.WriteLine($"✅  {product.Name}  ");
            }
            System.Console.WriteLine(); 
        }
    }
}