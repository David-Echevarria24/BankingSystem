using System;
using System.Collections.Generic;
using System.Threading;

namespace BankAccountProj
{
    /// <summary>
    /// Simple User Interface - Easy to understand console interactions
    /// All the menu and user input stuff in one place
    /// </summary>
    public static class SimpleUI
    {
        
        public static SimpleBankAccount CreateAccount()
        {
            Console.WriteLine("🏦 === Create New Bank Account ===");
            
           
            string name;
            while (true)
            {
                Console.Write("Enter your full name: ");
                name = Console.ReadLine()?.Trim();
                
                if (!string.IsNullOrEmpty(name))
                    break;
                    
                Console.WriteLine("❌ Name cannot be empty. Please try again.");
            }
            
            
            string pin;
            while (true)
            {
                Console.Write("Create a 4-digit PIN: ");
                pin = GetHiddenInput();
                
                if (pin.Length == 4 && pin.All(char.IsDigit))
                    break;
                    
                Console.WriteLine("❌ PIN must be exactly 4 digits. Please try again.");
            }
            
            
            while (true)
            {
                Console.Write("Confirm your 4-digit PIN: ");
                string confirmPin = GetHiddenInput();
                
                if (pin == confirmPin)
                    break;
                    
                Console.WriteLine("❌ PINs don't match. Please try again.");
            }
            
            
            var random = new Random();
            string accountNumber = random.Next(10000, 99999).ToString();
            
            Console.WriteLine("\n⏳ Creating your account...");
            Thread.Sleep(1500);
            
            var account = new SimpleBankAccount(name, accountNumber, pin);
            
            Console.WriteLine("✅ Account created successfully!");
            Console.WriteLine($"Account Holder: {name}");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine("⚠️  Remember your PIN - you'll need it for all transactions!");
            
            WaitForUser();
            return account;
        }

        
        public static void ShowMenu(SimpleBankAccount account, List<SimpleBankAccount> allAccounts)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("🏦 === Main Menu ===");
                Console.WriteLine("1. Check Balance & Account Info");
                Console.WriteLine("2. Make Deposit");
                Console.WriteLine("3. Withdraw Funds");
                Console.WriteLine("4. Transfer Money");
                Console.WriteLine("5. View Transaction History");
                Console.WriteLine("6. Change PIN");
                Console.WriteLine("7. Delete Account");
                Console.WriteLine("8. Exit");
                Console.WriteLine("\nChoose an option 1-8:");
                
                string choice = Console.ReadLine();
                
                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowAccountInfo(account);
                            break;
                        case "2":
                            HandleDeposit(account);
                            break;
                        case "3":
                            HandleWithdrawal(account);
                            break;
                        case "4":
                            HandleTransfer(account, allAccounts);
                            break;
                        case "5":
                            ShowTransactionHistory(account);
                            break;
                        case "6":
                            HandlePinChange(account);
                            break;
                        case "7":
                            if (HandleAccountDeletion(account, allAccounts))
                            {
                                Console.WriteLine("Account deleted. Goodbye!");
                                return; 
                            }
                            break;
                        case "8":
                            Console.WriteLine("Thank you for banking with us. Goodbye!");
                            return;
                        default:
                            Console.WriteLine("❌ Invalid choice. Please choose 1-8.");
                            WaitForUser();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error: {ex.Message}");
                    WaitForUser();
                }
            }
        }

        // Ask for PIN and verify it
        private static bool GetPinAndVerify(SimpleBankAccount account)
        {
            for (int attempts = 0; attempts < 3; attempts++)
            {
                try
                {
                    Console.Write("Enter your PIN: ");
                    string pin = GetHiddenInput();
                    
                    if (account.CheckPin(pin))
                        return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ {ex.Message}");
                    if (account.IsLocked)
                        return false;
                }
            }
            return false;
        }

        
        private static void ShowAccountInfo(SimpleBankAccount account)
        {
            if (!GetPinAndVerify(account)) return;
            
            Console.WriteLine("\n💰 === Account Information ===");
            Console.WriteLine($"Account Holder: {account.AccountName}");
            Console.WriteLine($"Account Number: {account.AccountNumber}");
            Console.WriteLine($"Current Balance: ${account.Balance:F2}");
            Console.WriteLine($"Total Transactions: {account.TransactionCount}");
            Console.WriteLine($"Last Access: {account.LastAccessTime:MM/dd/yyyy HH:mm}");
            Console.WriteLine($"Account Status: {(account.IsLocked ? "LOCKED" : "Active")}");
            
            WaitForUser();
        }

        
        private static void HandleDeposit(SimpleBankAccount account)
        {
            if (!GetPinAndVerify(account)) return;
            
            Console.WriteLine("\n📈 === Make a Deposit ===");
            Console.Write("Enter deposit amount: $");
            
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine($"\nDeposit Summary:");
                Console.WriteLine($"Amount: ${amount:F2}");
                Console.WriteLine($"Current Balance: ${account.Balance:F2}");
                Console.WriteLine($"New Balance: ${account.Balance + amount:F2}");
                
                if (GetConfirmation("Proceed with this deposit?"))
                {
                    account.Deposit(amount);
                    Console.WriteLine("✅ Deposit completed successfully!");
                }
            }
            else
            {
                Console.WriteLine("❌ Invalid amount entered.");
            }
            
            WaitForUser();
        }

        
        private static void HandleWithdrawal(SimpleBankAccount account)
        {
            if (!GetPinAndVerify(account)) return;
            
            Console.WriteLine("\n📉 === Withdraw Funds ===");
            Console.WriteLine($"Current Balance: ${account.Balance:F2}");
            Console.Write("Enter withdrawal amount: $");
            
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine($"\nWithdrawal Summary:");
                Console.WriteLine($"Amount: ${amount:F2}");
                Console.WriteLine($"Remaining Balance: ${account.Balance - amount:F2}");
                
                if (GetConfirmation("Proceed with this withdrawal?"))
                {
                    account.Withdraw(amount);
                    Console.WriteLine("✅ Withdrawal completed successfully!");
                }
            }
            else
            {
                Console.WriteLine("❌ Invalid amount entered.");
            }
            
            WaitForUser();
        }

        // Handle money transfer
        private static void HandleTransfer(SimpleBankAccount account, List<SimpleBankAccount> allAccounts)
        {
            if (!GetPinAndVerify(account)) return;
            
            Console.WriteLine("\n💸 === Transfer Money ===");
            Console.WriteLine($"Your Balance: ${account.Balance:F2}");
            Console.Write("Enter target account number: ");
            
            string targetAccountNumber = Console.ReadLine();
            var targetAccount = allAccounts.FirstOrDefault(a => a.AccountNumber == targetAccountNumber);
            
            if (targetAccount == null)
            {
                Console.WriteLine("❌ Account not found.");
                WaitForUser();
                return;
            }
            
            Console.WriteLine($"Transfer to: {targetAccount.AccountName} ({targetAccount.AccountNumber})");
            Console.Write("Enter transfer amount: $");
            
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine($"\nTransfer Summary:");
                Console.WriteLine($"From: {account.AccountName} ({account.AccountNumber})");
                Console.WriteLine($"To: {targetAccount.AccountName} ({targetAccount.AccountNumber})");
                Console.WriteLine($"Amount: ${amount:F2}");
                Console.WriteLine($"Your Balance After: ${account.Balance - amount:F2}");
                
                if (GetConfirmation("Proceed with this transfer?"))
                {
                    account.TransferTo(targetAccount, amount);
                    Console.WriteLine("✅ Transfer completed successfully!");
                }
            }
            else
            {
                Console.WriteLine("❌ Invalid amount entered.");
            }
            
            WaitForUser();
        }

        // Show transaction history
        private static void ShowTransactionHistory(SimpleBankAccount account)
        {
            if (!GetPinAndVerify(account)) return;
            
            var transactions = account.GetTransactionHistory();
            
            Console.WriteLine($"\n📊 === Transaction History ({transactions.Count} transactions) ===");
            
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }
            else
            {
                Console.WriteLine("Date/Time        | Type         | Amount   | Balance  | Description");
                Console.WriteLine("─".PadRight(80, '─'));
                
                foreach (var transaction in transactions.Take(10)) // Show last 10
                {
                    Console.WriteLine(transaction.ToString());
                }
                
                if (transactions.Count > 10)
                {
                    Console.WriteLine($"... and {transactions.Count - 10} more transactions");
                }
            }
            
            WaitForUser();
        }

        // Handle PIN change
        private static void HandlePinChange(SimpleBankAccount account)
        {
            Console.WriteLine("\n🔑 === Change PIN ===");
            Console.Write("Enter your current PIN: ");
            string oldPin = GetHiddenInput();
            
            Console.Write("Enter your new 4-digit PIN: ");
            string newPin = GetHiddenInput();
            
            Console.Write("Confirm your new PIN: ");
            string confirmPin = GetHiddenInput();
            
            if (newPin != confirmPin)
            {
                Console.WriteLine("❌ New PINs don't match.");
                WaitForUser();
                return;
            }
            
            try
            {
                if (account.ChangePin(oldPin, newPin))
                {
                    Console.WriteLine("✅ PIN changed successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ {ex.Message}");
            }
            
            WaitForUser();
        }

        // Handle account deletion
        private static bool HandleAccountDeletion(SimpleBankAccount account, List<SimpleBankAccount> allAccounts)
        {
            Console.WriteLine("\n⚠️  === Delete Account ===");
            Console.WriteLine("WARNING: This action cannot be undone!");
            Console.WriteLine($"Account: {account.AccountName} ({account.AccountNumber})");
            Console.WriteLine($"Current Balance: ${account.Balance:F2}");
            
            if (account.Balance > 0)
            {
                Console.WriteLine("❌ Cannot delete account with remaining balance.");
                Console.WriteLine("Please withdraw all funds first.");
                WaitForUser();
                return false;
            }
            
            if (!GetConfirmation("Are you absolutely sure you want to delete this account?"))
            {
                Console.WriteLine("Account deletion cancelled.");
                WaitForUser();
                return false;
            }
            
            if (GetPinAndVerify(account))
            {
                allAccounts.Remove(account);
                Console.WriteLine("✅ Account deleted successfully.");
                return true;
            }
            
            return false;
        }

        // Get hidden input (for PINs)
        private static string GetHiddenInput()
        {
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
            }
            while (key.Key != ConsoleKey.Enter);
            
            Console.WriteLine();
            return input;
        }

        // Get yes/no confirmation
        private static bool GetConfirmation(string message)
        {
            Console.WriteLine($"\n{message}");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");
            Console.Write("Choose option (1 or 2): ");
            
            string choice = Console.ReadLine();
            return choice == "1";
        }

        // Wait for user to press a key
        private static void WaitForUser()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}