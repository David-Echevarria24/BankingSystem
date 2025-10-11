using System;

namespace BankAccountProj
{
    /// <summary>
    /// Handles console user interface operations
    /// Follows Single Responsibility Principle - only handles UI input/output
    /// </summary>
    public class ConsoleUI : IConsoleUI
    {
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void ShowError(string errorMessage)
        {
            Console.WriteLine($"❌ Error: {errorMessage}");
        }

        public void ShowSuccess(string successMessage)
        {
            Console.WriteLine($"✅ {successMessage}");
        }

        public string? GetUserInput(string prompt)
        {
            Console.Write($"{prompt}: ");
            return Console.ReadLine();
        }

        public decimal? GetDecimalInput(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (or 'cancel' to abort): ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input) && input.ToLower() == "cancel")
                {
                    return null;
                }

                if (decimal.TryParse(input, out decimal amount))
                {
                    return amount;
                }

                if (!TryAgainOrCancel("Invalid amount format. Please enter a valid number."))
                {
                    return null;
                }
            }
        }

        public bool GetConfirmation(string message)
        {
            while (true)
            {
                Console.WriteLine($"\n{message}");
                Console.WriteLine("1. Continue");
                Console.WriteLine("2. Cancel and return to main menu");
                Console.Write("Choose option (1 or 2): ");
                
                string? choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        return true;
                    case "2":
                        Console.WriteLine("Operation cancelled.");
                        return false;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                        continue;
                }
            }
        }

        public string GetHiddenInput(string prompt)
        {
            Console.Write($"{prompt}: ");
            string input = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    input += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input = input[0..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return input;
        }

        public bool TryAgainOrCancel(string errorMessage)
        {
            while (true)
            {
                Console.WriteLine($"\n{errorMessage}");
                Console.WriteLine("1. Try again");
                Console.WriteLine("2. Cancel and return to main menu");
                Console.Write("Choose option (1 or 2): ");
                
                string? choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        return true;
                    case "2":
                        Console.WriteLine("Operation cancelled.");
                        return false;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                        continue;
                }
            }
        }

        public void ShowMenu()
        {
            Console.WriteLine("🏦 === Main Menu ===");
            Console.WriteLine("1. Check Balance & Account Info");
            Console.WriteLine("2. Make Deposit");
            Console.WriteLine("3. Withdraw Funds");
            Console.WriteLine("4. Transfer Money");
            Console.WriteLine("5. View Transaction History");
            Console.WriteLine("6. Change PIN");
            Console.WriteLine("7. Delete Account");
            Console.WriteLine("8. Admin Functions");
            Console.WriteLine("9. Exit");
            Console.WriteLine("\nChoose an option 1-9:");
        }

        public void ShowAccountCreationPrompt()
        {
            Console.WriteLine("🏦 === Create New Bank Account ===");
        }

        public void ShowProcessingMessage(string message)
        {
            Console.WriteLine($"\n⏳ {message}");
        }

        public void WaitForUser()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}