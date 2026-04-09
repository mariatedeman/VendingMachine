using VendingMachine.Console;

var machine = new VendingMachine.Console.VendingMachine();
var user = new User{Wallet = 10};
var isRunning = true;

Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("*****************************************************");
Console.ForegroundColor = ConsoleColor.DarkMagenta;
Console.WriteLine(">>> WELCOME TO THE WENDING MACHINE OF YOUR DREAMS <<<");
Console.WriteLine("The place where all your dreams come true *");
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine("* If you are rich.");
Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("*****************************************************");
Console.WriteLine();
Console.ResetColor();

Console.BackgroundColor = ConsoleColor.DarkYellow;
Console.ForegroundColor = ConsoleColor.Black;
Console.WriteLine($">>> Current balance: ${user.Wallet} <<<");
Console.ResetColor();
Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine();
Console.WriteLine("*****");
Console.ResetColor();
Console.WriteLine();

while (isRunning)
{
    Console.WriteLine("Type in the number of the product you would like to buy.");
    Console.WriteLine("-----");
    machine.ShowMenu(user);
    isRunning = machine.ChooseProduct(user);

    Console.WriteLine();
    user.ShowInventory();
}
