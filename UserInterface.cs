using System;
using System.Linq;
using System.Threading;
using System.Collections.Generic;

namespace BankAccountProj
{
    public static class UserInterface
    {
        private static List<BankAccount> allAccounts = new List<BankAccount>();

        static UserInterface()
        {
            // Load existing accounts on startup
            allAccounts = DataPersistence.LoadAccounts();
            Console.WriteLine($"Loaded {allAccounts.Count} existing accounts.");
        }

        /// <summary>
        /// Saves all accounts to persistent storage
        /// </summary>
        public static void SaveAllAccounts()
        {
            DataPersistence.SaveAccounts(allAccounts);
        }

        /// <summary>
        /// Asks user for confirmation or to cancel the operation
        /// </summary>
        private static bool ConfirmOrCancel(string message)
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

        /// <summary>
        /// Prompts user to try again or cancel after an error
        /// </summary>
        private static bool TryAgainOrCancel(string errorMessage)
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

        /// <summary>
        /// Gets a decimal amount from user with validation and cancel option
        /// </summary>
        private static decimal? GetAmountFromUser(string prompt, bool allowCancel = true)
        {
            while (true)
            {
                Console.Write($"{prompt}");
                if (allowCancel)
                {
                    Console.Write(" (or 'cancel' to abort): ");
                }
                else
                {
                    Console.Write(": ");
                }

                string? input = Console.ReadLine();

                if (allowCancel && !string.IsNullOrEmpty(input) && input.ToLower() == "cancel")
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

        /// <summary>
        /// Gets a string input from user with validation and cancel option
        /// </summary>
        private static string? GetStringFromUser(string prompt, bool allowEmpty = false, bool allowCancel = true)
        {
            while (true)
            {
                Console.Write($"{prompt}");
                if (allowCancel)
                {
                    Console.Write(" (or 'cancel' to abort): ");
                }
                else
                {
                    Console.Write(": ");
                }

                string? input = Console.ReadLine();

                if (allowCancel && !string.IsNullOrEmpty(input) && input.ToLower() == "cancel")
                {
                    return null;
                }

                if (!string.IsNullOrWhiteSpace(input) || allowEmpty)
                {
                    return input ?? "";
                }

                if (!TryAgainOrCancel("Input cannot be empty. Please enter a valid value."))
                {
                    return null;
                }
            }
        }

        public static BankAccount CreateAccount()
        {
            Console.WriteLine("=== Create New Bank Account ===");
            
            string accountName;
            while (true)
            {
                accountName = GetStringFromUser("Enter your full name", allowCancel: false) ?? "";
                if (!string.IsNullOrWhiteSpace(accountName))
                    break;
                
                Console.WriteLine("Name cannot be empty. Please try again.");
            }

            // Get PIN with validation
            string pin;
            while (true)
            {
                Console.Write("Create a 4-digit PIN: ");
                pin = GetHiddenInput();
                
                if (pin.Length == 4 && pin.All(char.IsDigit))
                    break;
                
                if (!TryAgainOrCancel("PIN must be exactly 4 digits."))
                {
                    // If user cancels during account creation, restart the process
                    Console.WriteLine("Account creation cancelled. Starting over...");
                    Thread.Sleep(1000);
                    return CreateAccount();
                }
            }

            // Confirm PIN
            while (true)
            {
                Console.Write("Confirm your 4-digit PIN: ");
                string confirmPin = GetHiddenInput();
                
                if (pin == confirmPin)
                    break;
                
                if (!TryAgainOrCancel("PINs do not match."))
                {
                    Console.WriteLine("Account creation cancelled. Starting over...");
                    Thread.Sleep(1000);
                    return CreateAccount();
                }
            }

            // Simulate processing
            Console.WriteLine("\nProcessing your account information...");
            Thread.Sleep(1500); // 1.5 second delay
            
            // Generate random 5-digit account number
            Random random = new Random();
            string accountNumber;
            do
            {
                accountNumber = random.Next(10000, 99999).ToString();
            } while (allAccounts.Any(a => a.AccountNumber == accountNumber));

            Console.WriteLine("Generating account number...");
            Thread.Sleep(1000); // 1 second delay

            try
            {
                var account = new BankAccount(accountName, accountNumber, pin);
                allAccounts.Add(account);

                Console.WriteLine($"\n✅ Account created successfully!");
                Console.WriteLine($"Account Holder: {accountName}");
                Console.WriteLine($"Account Number: {accountNumber}");
                Console.WriteLine("⚠️  IMPORTANT: Remember your PIN - you'll need it for all transactions.");
                Console.WriteLine("Your PIN is secure and cannot be recovered if forgotten.");
                
                Thread.Sleep(500); // 0.5 second delay
                Console.WriteLine("\nPress any key to continue to the main menu...");
                Console.ReadKey();
                Console.Clear();
                
                return account;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error creating account: {ex.Message}");
                if (TryAgainOrCancel("Account creation failed."))
                {
                    Thread.Sleep(1000);
                    return CreateAccount(); // Retry
                }
                else
                {
                    Environment.Exit(0);
                    return null!; // This won't be reached
                }
            }
        }

        /// <summary>
        /// Authenticates user with PIN with retry and cancel options
        /// </summary>
        private static bool AuthenticateUser(BankAccount account)
        {
            if (account.IsLocked)
            {
                Console.WriteLine("Account is locked. Please contact customer service.");
                return false;
            }

            while (true)
            {
                Console.Write("Enter your PIN");
                Console.Write(" (or 'cancel' to return to menu): ");
                string? pin = GetHiddenInput();

                if (!string.IsNullOrEmpty(pin) && pin.ToLower() == "cancel")
                {
                    Console.WriteLine("Authentication cancelled.");
                    return false;
                }

                try
                {
                    if (account.ValidatePin(pin ?? ""))
                    {
                        return true;
                    }
                }
                catch (InvalidPinException ex)
                {
                    Console.WriteLine($"\n{ex.Message}");
                    
                    if (account.IsLocked)
                    {
                        Console.WriteLine("Account has been locked. Please contact customer service.");
                        return false;
                    }

                    if (!TryAgainOrCancel("Invalid PIN entered."))
                    {
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Gets hidden input for PIN entry
        /// </summary>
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
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return input;
        }

        public static void HandleUserDeposit(BankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            while (true)
            {
                Console.WriteLine("\n=== Make a Deposit ===");
                decimal? amount = GetAmountFromUser("Enter deposit amount (e.g., 100.00)");

                if (amount == null)
                {
                    Console.WriteLine("Deposit cancelled.");
                    return;
                }

                if (amount <= 0)
                {
                    if (!TryAgainOrCancel("Deposit amount must be greater than zero."))
                        return;
                    continue;
                }

                // Show confirmation
                Console.WriteLine($"\nDeposit Summary:");
                Console.WriteLine($"Amount: ${amount:F2}");
                Console.WriteLine($"Current Balance: ${account.Balance:F2}");
                Console.WriteLine($"New Balance: ${account.Balance + amount:F2}");

                if (!ConfirmOrCancel("Do you want to proceed with this deposit?"))
                    return;

                try
                {
                    Console.WriteLine("Processing your deposit...");
                    Thread.Sleep(1200); // 1.2 second delay
                    
                    bool success = account.Deposit(amount.Value);
                    if (success)
                    {
                        Thread.Sleep(800); // 0.8 second delay
                        Console.WriteLine("Deposit completed successfully!");
                        return;
                    }
                }
                catch (InvalidTransactionException ex)
                {
                    if (!TryAgainOrCancel($"Deposit failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (Exception ex)
                {
                    if (!TryAgainOrCancel($"Unexpected error: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public static void HandleUserWithdrawal(BankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            while (true)
            {
                Console.WriteLine("\n=== Withdraw Funds ===");
                Console.WriteLine($"Current Balance: ${account.Balance:F2}");
                
                decimal? amount = GetAmountFromUser("Enter withdrawal amount (e.g., 50.00)");

                if (amount == null)
                {
                    Console.WriteLine("Withdrawal cancelled.");
                    return;
                }

                if (amount <= 0)
                {
                    if (!TryAgainOrCancel("Withdrawal amount must be greater than zero."))
                        return;
                    continue;
                }

                if (amount > account.Balance)
                {
                    if (!TryAgainOrCancel($"Insufficient funds. You can withdraw up to ${account.Balance:F2}."))
                        return;
                    continue;
                }

                // Show confirmation
                Console.WriteLine($"\nWithdrawal Summary:");
                Console.WriteLine($"Amount: ${amount:F2}");
                Console.WriteLine($"Current Balance: ${account.Balance:F2}");
                Console.WriteLine($"Remaining Balance: ${account.Balance - amount:F2}");

                if (!ConfirmOrCancel("Do you want to proceed with this withdrawal?"))
                    return;

                try
                {
                    Console.WriteLine("Processing your withdrawal...");
                    Thread.Sleep(1200); // 1.2 second delay
                    
                    bool success = account.WithDraw(amount.Value);
                    if (success)
                    {
                        Thread.Sleep(800); // 0.8 second delay
                        Console.WriteLine("Withdrawal completed successfully!");
                        return;
                    }
                }
                catch (InsufficientFundsException ex)
                {
                    if (!TryAgainOrCancel($"Withdrawal failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (InvalidTransactionException ex)
                {
                    if (!TryAgainOrCancel($"Withdrawal failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (Exception ex)
                {
                    if (!TryAgainOrCancel($"Unexpected error: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public static void ShowCurrentBalance(BankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            Console.WriteLine("Retrieving account information...");
            Thread.Sleep(800); // 0.8 second delay
            
            Console.WriteLine($"\n=== Account Information ===");
            Console.WriteLine($"Account Holder: {account.AccountName}");
            Console.WriteLine($"Account Number: {account.AccountNumber}");
            Console.WriteLine($"Current Balance: ${account.Balance:F2}");
            Console.WriteLine($"Total Transactions: {account.TransactionCount}");
            Console.WriteLine($"Last Access: {account.LastAccessTime:MM/dd/yyyy HH:mm}");
            Console.WriteLine($"Account Status: {(account.IsLocked ? "LOCKED" : "Active")}");
        }

        public static void ShowTransactionHistory(BankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            Console.WriteLine("Retrieving transaction history...");
            Thread.Sleep(800);

            var transactions = account.GetTransactionHistory();
            
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            Console.WriteLine($"\n=== Transaction History ({transactions.Count} transactions) ===");
            Console.WriteLine("Date/Time        | Type      | Amount     | Balance    | Description");
            Console.WriteLine("─".PadRight(80, '─'));

            foreach (var transaction in transactions.OrderByDescending(t => t.Timestamp))
            {
                Console.WriteLine(transaction.ToDisplayString());
            }
        }

        public static void HandleTransfer(BankAccount fromAccount)
        {
            if (!AuthenticateUser(fromAccount)) return;

            while (true)
            {
                Console.WriteLine("\n=== Transfer Money ===");
                Console.WriteLine($"Your Balance: ${fromAccount.Balance:F2}");
                
                // Get target account
                string? targetAccountNumber = GetStringFromUser("Enter target account number");
                if (targetAccountNumber == null)
                {
                    Console.WriteLine("Transfer cancelled.");
                    return;
                }

                var targetAccount = allAccounts.FirstOrDefault(a => a.AccountNumber == targetAccountNumber);
                if (targetAccount == null)
                {
                    if (!TryAgainOrCancel("Target account not found. Please check the account number."))
                        return;
                    continue;
                }

                if (targetAccount.AccountNumber == fromAccount.AccountNumber)
                {
                    if (!TryAgainOrCancel("Cannot transfer to the same account. Please enter a different account number."))
                        return;
                    continue;
                }

                if (targetAccount.IsLocked)
                {
                    if (!TryAgainOrCancel("Target account is locked and cannot receive transfers."))
                        return;
                    continue;
                }

                Console.WriteLine($"Target Account: {targetAccount.AccountName} ({targetAccount.AccountNumber})");

                // Get transfer amount
                decimal? amount = GetAmountFromUser("Enter transfer amount");
                if (amount == null)
                {
                    Console.WriteLine("Transfer cancelled.");
                    return;
                }

                if (amount <= 0)
                {
                    if (!TryAgainOrCancel("Transfer amount must be greater than zero."))
                        return;
                    continue;
                }

                if (amount > fromAccount.Balance)
                {
                    if (!TryAgainOrCancel($"Insufficient funds. You can transfer up to ${fromAccount.Balance:F2}."))
                        return;
                    continue;
                }

                // Get optional description
                string? description = GetStringFromUser("Enter transfer description (optional)", allowEmpty: true);
                if (description?.ToLower() == "cancel")
                {
                    Console.WriteLine("Transfer cancelled.");
                    return;
                }

                // Show confirmation
                Console.WriteLine($"\nTransfer Summary:");
                Console.WriteLine($"From: {fromAccount.AccountName} ({fromAccount.AccountNumber})");
                Console.WriteLine($"To: {targetAccount.AccountName} ({targetAccount.AccountNumber})");
                Console.WriteLine($"Amount: ${amount:F2}");
                Console.WriteLine($"Description: {(string.IsNullOrWhiteSpace(description) ? "None" : description)}");
                Console.WriteLine($"Your Balance After Transfer: ${fromAccount.Balance - amount:F2}");

                if (!ConfirmOrCancel("Do you want to proceed with this transfer?"))
                    return;

                try
                {
                    Console.WriteLine("Processing transfer...");
                    Thread.Sleep(1500);

                    bool success = fromAccount.TransferTo(targetAccount, amount.Value, description ?? "");
                    if (success)
                    {
                        Console.WriteLine("Transfer completed successfully!");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    if (!TryAgainOrCancel($"Transfer failed: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public static void HandlePinChange(BankAccount account)
        {
            while (true)
            {
                Console.WriteLine("\n=== Change PIN ===");
                Console.WriteLine("You will need to enter your current PIN and then create a new 4-digit PIN.");
                
                if (!ConfirmOrCancel("Do you want to proceed with changing your PIN?"))
                    return;

                Console.Write("Enter current PIN");
                Console.Write(" (or type 'cancel' to abort): ");
                string? currentPin = GetHiddenInput();

                if (!string.IsNullOrEmpty(currentPin) && currentPin.ToLower() == "cancel")
                {
                    Console.WriteLine("PIN change cancelled.");
                    return;
                }

                // Validate new PIN format before attempting change
                string? newPin;
                while (true)
                {
                    Console.Write("Enter new PIN (4 digits)");
                    Console.Write(" (or type 'cancel' to abort): ");
                    newPin = GetHiddenInput();

                    if (!string.IsNullOrEmpty(newPin) && newPin.ToLower() == "cancel")
                    {
                        Console.WriteLine("PIN change cancelled.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(newPin) || newPin.Length != 4 || !newPin.All(char.IsDigit))
                    {
                        if (!TryAgainOrCancel("New PIN must be exactly 4 digits."))
                            return;
                        continue;
                    }
                    break;
                }

                // Confirm new PIN
                Console.Write("Confirm new PIN (4 digits): ");
                string? confirmPin = GetHiddenInput();

                if (newPin != confirmPin)
                {
                    if (!TryAgainOrCancel("PINs do not match. Please try again."))
                        return;
                    continue;
                }

                try
                {
                    bool success = account.ChangePin(currentPin ?? "", newPin);
                    if (success)
                    {
                        Console.WriteLine("PIN changed successfully!");
                        Console.WriteLine("Please remember your new PIN for future transactions.");
                        return;
                    }
                }
                catch (InvalidPinException ex)
                {
                    if (!TryAgainOrCancel($"Current PIN verification failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (InvalidAccountException ex)
                {
                    if (!TryAgainOrCancel($"PIN change failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (Exception ex)
                {
                    if (!TryAgainOrCancel($"Unexpected error: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public static void ShowMenu(BankAccount account)
        {
            Console.WriteLine("=== Main Menu ===");
            Console.WriteLine("1. Check Balance & Account Info");
            Console.WriteLine("2. Make Deposit");
            Console.WriteLine("3. Withdraw Funds");
            Console.WriteLine("4. Transfer Money");
            Console.WriteLine("5. View Transaction History");
            Console.WriteLine("6. Change PIN");
            Console.WriteLine("7. Admin Functions");
            Console.WriteLine("8. Exit");
            Console.WriteLine("\nChoose an option 1-8:");

            string? userChoice = Console.ReadLine();

            try
            {
                switch (userChoice)
                {
                    case "1":
                        ShowCurrentBalance(account);
                        break;
                    case "2":
                        HandleUserDeposit(account);
                        SaveAllAccounts(); // Save after transaction
                        break;
                    case "3":
                        HandleUserWithdrawal(account);
                        SaveAllAccounts(); // Save after transaction
                        break;
                    case "4":
                        HandleTransfer(account);
                        SaveAllAccounts(); // Save after transaction
                        break;
                    case "5":
                        ShowTransactionHistory(account);
                        break;
                    case "6":
                        HandlePinChange(account);
                        SaveAllAccounts(); // Save after PIN change
                        break;
                    case "7":
                        ShowAdminMenu(account);
                        break;
                    case "8":
                        SaveAllAccounts(); // Save before exit
                        Console.WriteLine("Thank you for banking with us. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid entry. Please choose options 1-8.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine("Please try again.");
            }
            
            Console.WriteLine("\nPress any key to continue....");
            Console.ReadKey();
            Console.Clear();
            ShowMenu(account);
        }

        public static void ShowAdminMenu(BankAccount account)
        {
            Console.WriteLine("=== Admin Functions ===");
            Console.WriteLine("1. View All Accounts");
            Console.WriteLine("2. Create Backup");
            Console.WriteLine("3. Account Statistics");
            Console.WriteLine("4. Unlock Account");
            Console.WriteLine("5. Return to Main Menu");
            Console.WriteLine("\nChoose an option 1-5:");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllAccounts();
                    break;
                case "2":
                    DataPersistence.CreateBackup();
                    Console.WriteLine("Backup created successfully!");
                    break;
                case "3":
                    ShowAccountStatistics();
                    break;
                case "4":
                    HandleAccountUnlock();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        private static void ShowAllAccounts()
        {
            Console.WriteLine($"\n=== All Accounts ({allAccounts.Count}) ===");
            Console.WriteLine("Account #  | Name                 | Balance    | Status | Transactions");
            Console.WriteLine("─".PadRight(70, '─'));

            foreach (var acc in allAccounts)
            {
                string status = acc.IsLocked ? "LOCKED" : "Active";
                Console.WriteLine($"{acc.AccountNumber} | {acc.AccountName.PadRight(20)} | ${acc.Balance,8:F2} | {status,6} | {acc.TransactionCount,8}");
            }
        }

        private static void ShowAccountStatistics()
        {
            if (allAccounts.Count == 0)
            {
                Console.WriteLine("No accounts to analyze.");
                return;
            }

            var totalBalance = allAccounts.Sum(a => a.Balance);
            var averageBalance = totalBalance / allAccounts.Count;
            var activeAccounts = allAccounts.Count(a => !a.IsLocked);
            var lockedAccounts = allAccounts.Count(a => a.IsLocked);
            var totalTransactions = allAccounts.Sum(a => a.TransactionCount);

            Console.WriteLine("=== Banking System Statistics ===");
            Console.WriteLine($"Total Accounts: {allAccounts.Count}");
            Console.WriteLine($"Active Accounts: {activeAccounts}");
            Console.WriteLine($"Locked Accounts: {lockedAccounts}");
            Console.WriteLine($"Total Balance: ${totalBalance:F2}");
            Console.WriteLine($"Average Balance: ${averageBalance:F2}");
            Console.WriteLine($"Total Transactions: {totalTransactions}");
            Console.WriteLine($"Data Location: {DataPersistence.GetDataDirectory()}");
        }

        private static void HandleAccountUnlock()
        {
            while (true)
            {
                Console.WriteLine("\n=== Unlock Account ===");
                
                if (allAccounts.Count == 0)
                {
                    Console.WriteLine("No accounts exist in the system.");
                    return;
                }

                var lockedAccounts = allAccounts.Where(a => a.IsLocked).ToList();
                if (lockedAccounts.Count == 0)
                {
                    Console.WriteLine("No accounts are currently locked.");
                    return;
                }

                Console.WriteLine("Locked Accounts:");
                foreach (var acc in lockedAccounts)
                {
                    Console.WriteLine($"- {acc.AccountNumber}: {acc.AccountName}");
                }

                string? accountNumber = GetStringFromUser("Enter account number to unlock");
                if (accountNumber == null)
                {
                    Console.WriteLine("Account unlock cancelled.");
                    return;
                }

                var account = allAccounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (account == null)
                {
                    if (!TryAgainOrCancel("Account not found. Please check the account number."))
                        return;
                    continue;
                }

                if (!account.IsLocked)
                {
                    if (!TryAgainOrCancel("Account is not locked."))
                        return;
                    continue;
                }

                Console.WriteLine($"\nAccount Details:");
                Console.WriteLine($"Account Number: {account.AccountNumber}");
                Console.WriteLine($"Account Holder: {account.AccountName}");
                Console.WriteLine($"Current Status: LOCKED");

                if (!ConfirmOrCancel("Do you want to unlock this account?"))
                    return;

                account.UnlockAccount();
                SaveAllAccounts();
                Console.WriteLine($"✅ Account {accountNumber} has been unlocked successfully.");
                return;
            }
        }
    }
}