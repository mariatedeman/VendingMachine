using System;
namespace VendingMachine.Console;


public class VendingMachine
{
    public List<Product> Products = new List<Product>()
    {
        new Product { Name = "Trip to Hawaii 🌴", Price = 20, Stock = 8 },
        new Product { Name = "Puppy 🐶", Price = 30, Stock = 3 },
        new Product { Name = "Become a princess 👸", Price = 10, Stock = 1 },
        new Product { Name = "$1 million 🤑", Price = 75, Stock = 1 },
        new Product { Name = "Pizza 🍕", Price = 5, Stock = 3 },
        new Product { Name = "Meet Zlatan ⚽️", Price = 15, Stock = 5 },
    };

    
    // SHOW MENU OF AVAILABLE ITEMS
    public void ShowMenu(User user)
    {
        System.Console.ForegroundColor = ConsoleColor.DarkMagenta;
        System.Console.WriteLine("Type in the number of the dream you would like to fulfill.");
        System.Console.ResetColor();
        System.Console.WriteLine();
        
        var num = 1;
        System.Console.BackgroundColor = ConsoleColor.DarkBlue;
        System.Console.ForegroundColor = ConsoleColor.White;
        System.Console.Write("✨  DREAMS TO CHOOSE FROM ✨  ");
        System.Console.ResetColor();
        System.Console.WriteLine();
            
        foreach (var product in Products)
        {
            System.Console.WriteLine($"{num}. {product.Name}, ${product.Price}, {product.Stock} left ");
            num++;
        }

        // ADMIN MENU
        System.Console.WriteLine();
        System.Console.BackgroundColor = ConsoleColor.DarkBlue;
        System.Console.ForegroundColor = ConsoleColor.White;
        System.Console.WriteLine("✨  ADMIN CHOICES ✨  ");
        System.Console.ResetColor();
        System.Console.WriteLine($"{num}. Show fulfilled dreams");
        
        // Quit
        System.Console.WriteLine($"{num+1}. Stop dreaming");
    }
    

    // LET USER CHOOSE WHAT PRODUCT TO BUY
    public bool ChooseProduct(User user)
    {
        System.Console.WriteLine();
        System.Console.ForegroundColor = ConsoleColor.DarkMagenta;
        System.Console.Write("Make your choice 💭  ");
        System.Console.ResetColor();
        var input = System.Console.ReadLine();
        bool success = int.TryParse(input, out int choice);

        // Invalid input
        while (!success || choice > Products.Count + 2)
        {
            System.Console.ForegroundColor = ConsoleColor.DarkRed;
            System.Console.Write($"🤦‍♀️ Your choice must be a number between 1 and {Products.Count + 2}. Try again: ");
            System.Console.ResetColor();

            input = System.Console.ReadLine();
            success = int.TryParse(input, out choice);
        }

        if (choice == Products.Count + 2)
        {
            System.Console.WriteLine(" 👋   Byeeeeee.");
            return false;
        }

        // If inventory exist, show in menu
        if (choice == Products.Count + 1)
        {
            user.ShowInventory();
            return true;
        }
        
        while (Products[choice - 1].Stock < 1)
        {
            System.Console.ForegroundColor = ConsoleColor.DarkRed;
            System.Console.Write(" 😭   Dream is out of stock, chose another: ");
            System.Console.ResetColor();
            
            input = System.Console.ReadLine(); 
            success = int.TryParse(input, out choice);
        }

        // If valid input
        if (success)
        {
            // Not enough money
            if (user.MyBank.Balance < Products[choice - 1].Price)
            {
                System.Console.ForegroundColor = ConsoleColor.DarkRed;
                
                System.Console.Write(" 🫠   Not enough money. Byeeeee.");
                System.Console.WriteLine();
                System.Console.ResetColor();
                return false;
            }
            
            // Display choice
            var chosenProduct = Products[choice-1];
            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine();
            System.Console.WriteLine($"You chose {chosenProduct.Name}  ");
            System.Console.WriteLine("Your dream is fulfilled ✅  ");
            System.Console.WriteLine();
            
            Products[choice - 1].Stock--;
            user.MakePurchase(chosenProduct);
            user.MyInventory.AddProduct(chosenProduct);
            
        }
        return true;
    }
}