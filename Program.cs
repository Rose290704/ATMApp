using System;

class SimpleATM
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");
        Console.WriteLine();

        //User prompt for a name
        Console.WriteLine("HI , WHAT IS YOUR NAME?");
        string name = Console.ReadLine();
        Console.WriteLine();

        Console.WriteLine($"WELCOME {name.ToUpper()}!");

        //Get account balance
        decimal balance = 0;
        //While loop used to ensure we get a valid starting balance
        while (true)
        {
            Console.Write("Enter account balance: ");
            string balanceInput = Console.ReadLine();

            if (decimal.TryParse(balanceInput, out balance) && balance >= 0)
                break;

            Console.WriteLine("Invalid input. Please enter a valid positive numeric balance.");
        }

        //Get withdrawal amount 
        decimal withdrawal = 0;
        while (true)
        {
            Console.Write("Enter withdrawal amount: ");
            string withdrawalInput = Console.ReadLine();
            //Checks if it is a number and if it is positive
            if (!decimal.TryParse(withdrawalInput, out withdrawal) || withdrawal <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a valid positive numeric amount.");
                continue;
            }
            //This checks if there is enough money
            if (withdrawal > balance)
            {
                Console.WriteLine("Insufficient funds. Withdrawal amount exceeds account balance.");
                continue;
            }

            break;
        }

        //Process withdrawal and output
        decimal updatedBalance = balance - withdrawal;

        Console.WriteLine();
        Console.WriteLine("Withdrawal successful!");
        Console.WriteLine($"Updated Balance: {updatedBalance:N2}");
        Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
    }
}