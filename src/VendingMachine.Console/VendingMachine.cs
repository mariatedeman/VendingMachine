using System;
namespace VendingMachine.Console;


public class VendingMachine
{
    public List<Product> Products = new List<Product>()
    {
        new Product { Name = "cola", Price = 20, Stock = 8 },
        new Product { Name = "chocolate", Price = 30, Stock = 3 },
        new Product { Name = "apple", Price = 10, Stock = 5 },
    };

    
    // SHOW MENU OF AVAILABLE ITEMS
    public void ShowMenu(User user)
    {
        var num = 1;
        System.Console.WriteLine(">> PRODUCTS TO CHOOSE <<");
            
        foreach (var product in Products)
        {
            System.Console.Write($"{num}. {product.Name}, {product.Price}kr | ");
            num++;
        }

        if (user.Inventory.Count != 0)
        {
            System.Console.WriteLine();
            System.Console.WriteLine(">>> ADMIN CHOICES <<<");
            System.Console.Write($"{num}. Show inventory | ");
        }
    }

    // LET USER CHOOSE WHAT PRODUCT TO BUY
    public bool ChooseProduct(User user)
    {
        var input = System.Console.ReadLine();
        bool success = int.TryParse(input, out int choice);

        // if (Products[choice].Stock <= 1)
        // {
        //     System.Console.WriteLine($"There are no {Products[choice].Name} in stock. Please choose something else.");
        // }

        if (user.Wallet < Products[choice - 1].Price)
        {
            System.Console.WriteLine("Not enough money. Byeeeee.");
            return false;
        }
        

        if (choice == 1)
        {
            var product = Products[choice-1];
            System.Console.WriteLine($"You chose {product.Name}");
            user.MakePurchase(product);
        }

        if (choice == 2)
        {
            var product = Products[choice-1];
            System.Console.WriteLine($"You chose {product.Name}");
            user.MakePurchase(product);
        }

        if (choice == 3)
        {
            var product = Products[choice-1];
            System.Console.WriteLine($"You chose {product.Name}");
            user.MakePurchase(product);
        }

        return true;
    }
    
    

    public void HandlePurchase()
    {
        
    }
}