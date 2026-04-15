using VendingMachine.Console;

var machine = new VendingMachine.Console.VendingMachine();
var user = new User();
user.MyBank.Balance = 100;
var isRunning = true;

Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("*****************************************************");
Console.ForegroundColor = ConsoleColor.DarkMagenta;
Console.WriteLine();
Console.WriteLine("✨  WELCOME TO THE VENDING MACHINE OF YOUR DREAMS ✨  ");
Console.WriteLine("    The place where all your dreams come true*");
Console.WriteLine();

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine("* If you are rich.");
Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("*****************************************************");
Console.WriteLine();
Console.ResetColor();

Console.WriteLine("Press any key to find your dreams.");
Console.ReadKey();


while (isRunning)
{
    Console.Clear();
    
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine($"💵 ${user.MyBank.Balance} left");
    Console.WriteLine();
    Console.ResetColor();
    
    // Show menu
    machine.ShowMenu(user);
    
    // Make your choice
    isRunning = machine.ChooseProduct(user);
    
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("*****************************************************");
    Console.ResetColor();
    
    Console.WriteLine();
    Console.WriteLine("Press any key to continue.");
    Console.WriteLine();
    Console.ReadKey();
    Console.WriteLine();
}
