using System;
using System.Threading;

namespace BankAccountProj
{
    /// <summary>
    /// Application entry point with dependency injection setup
    /// Demonstrates Dependency Inversion Principle and proper application architecture
    /// </summary>
    class MainProgram
    {
        static void Main(string[] args)
        {
            // Create dependencies (manual dependency injection)
            // In a real application, you might use a DI container like Microsoft.Extensions.DependencyInjection
            
            var transactionProcessor = new TransactionProcessor();
            var authenticationService = new AuthenticationService();
            var dataPersistence = new JsonDataPersistence(transactionProcessor);
            var accountManager = new AccountManager(dataPersistence, authenticationService, transactionProcessor);
            var consoleUI = new ConsoleUI();
            var bankingController = new BankingController(consoleUI, authenticationService, accountManager);

            // Load existing accounts
            try
            {
                accountManager.LoadAllAccounts();
                consoleUI.ShowMessage($"📂 Loaded {accountManager.GetAllAccounts().Count} existing accounts.");
            }
            catch (Exception ex)
            {
                consoleUI.ShowError($"Error loading accounts: {ex.Message}");
                consoleUI.ShowMessage("Starting with empty account database.");
            }

            // Create initial account
            var account = CreateAccount(consoleUI, accountManager);
            if (account == null)
            {
                consoleUI.ShowError("Failed to create account. Exiting application.");
                return;
            }

            // Main application loop
            RunBankingApplication(consoleUI, bankingController, accountManager, account);
        }

        private static IBankAccount? CreateAccount(IConsoleUI ui, IAccountManager accountManager)
        {
            ui.ShowAccountCreationPrompt();
            
            while (true)
            {
                string? accountName = ui.GetUserInput("Enter your full name");
                if (string.IsNullOrWhiteSpace(accountName))
                {
                    ui.ShowError("Name cannot be empty. Please try again.");
                    continue;
                }

                string pin;
                while (true)
                {
                    pin = ui.GetHiddenInput("Create a 4-digit PIN");
                    
                    if (pin.Length == 4 && pin.All(char.IsDigit))
                        break;
                    
                    if (!ui.TryAgainOrCancel("PIN must be exactly 4 digits."))
                    {
                        ui.ShowMessage("Account creation cancelled. Starting over...");
                        Thread.Sleep(1000);
                        return CreateAccount(ui, accountManager);
                    }
                }

                // Confirm PIN
                while (true)
                {
                    string confirmPin = ui.GetHiddenInput("Confirm your 4-digit PIN");
                    
                    if (pin == confirmPin)
                        break;
                    
                    if (!ui.TryAgainOrCancel("PINs do not match."))
                    {
                        ui.ShowMessage("Account creation cancelled. Starting over...");
                        Thread.Sleep(1000);
                        return CreateAccount(ui, accountManager);
                    }
                }

                try
                {
                    ui.ShowProcessingMessage("Processing your account information...");
                    Thread.Sleep(1500);
                    
                    ui.ShowProcessingMessage("Generating account number...");
                    Thread.Sleep(1000);

                    var account = accountManager.CreateAccount(accountName, pin);

                    ui.ShowSuccess("Account created successfully!");
                    ui.ShowMessage($"Account Holder: {accountName}");
                    ui.ShowMessage($"Account Number: {account.AccountNumber}");
                    ui.ShowMessage("⚠️  IMPORTANT: Remember your PIN - you'll need it for all transactions.");
                    ui.ShowMessage("Your PIN is secure and cannot be recovered if forgotten.");
                    
                    ui.WaitForUser();
                    
                    return account;
                }
                catch (Exception ex)
                {
                    ui.ShowError($"Error creating account: {ex.Message}");
                    if (ui.TryAgainOrCancel("Account creation failed."))
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    else
                    {
                        Environment.Exit(0);
                        return null;
                    }
                }
            }
        }

        private static void RunBankingApplication(
            IConsoleUI ui, 
            IBankingController controller, 
            IAccountManager accountManager, 
            IBankAccount currentAccount)
        {
            while (true)
            {
                ui.ShowMenu();
                string? userChoice = ui.GetUserInput("Your choice");

                try
                {
                    switch (userChoice)
                    {
                        case "1":
                            controller.ShowAccountInfo(currentAccount);
                            break;
                        case "2":
                            controller.HandleDeposit(currentAccount);
                            accountManager.SaveAllAccounts();
                            break;
                        case "3":
                            controller.HandleWithdrawal(currentAccount);
                            accountManager.SaveAllAccounts();
                            break;
                        case "4":
                            controller.HandleTransfer(currentAccount, accountManager.GetAllAccounts());
                            accountManager.SaveAllAccounts();
                            break;
                        case "5":
                            controller.ShowTransactionHistory(currentAccount);
                            break;
                        case "6":
                            controller.HandlePinChange(currentAccount);
                            accountManager.SaveAllAccounts();
                            break;
                        case "7":
                            controller.HandleAccountDeletion(currentAccount, accountManager);
                            // If account was deleted, exit the application
                            if (accountManager.FindAccount(currentAccount.AccountNumber) == null)
                            {
                                ui.ShowMessage("Exiting application...");
                                return;
                            }
                            break;
                        case "8":
                            ShowAdminMenu(ui, accountManager);
                            break;
                        case "9":
                            accountManager.SaveAllAccounts();
                            ui.ShowSuccess("Thank you for banking with us. Goodbye!");
                            return;
                        default:
                            ui.ShowError("Invalid entry. Please choose options 1-9.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ui.ShowError($"An error occurred: {ex.Message}");
                    ui.ShowMessage("Please try again.");
                }
                
                ui.WaitForUser();
            }
        }

        private static void ShowAdminMenu(IConsoleUI ui, IAccountManager accountManager)
        {
            ui.ShowMessage("👨‍💼 === Admin Functions ===");
            ui.ShowMessage("1. View All Accounts");
            ui.ShowMessage("2. Create Backup");
            ui.ShowMessage("3. Account Statistics");
            ui.ShowMessage("4. Return to Main Menu");
            ui.ShowMessage("\nChoose an option 1-4:");

            string? choice = ui.GetUserInput("Your choice");

            switch (choice)
            {
                case "1":
                    ShowAllAccounts(ui, accountManager);
                    break;
                case "2":
                    try
                    {
                        if (accountManager is AccountManager manager && 
                            typeof(AccountManager).GetField("_dataPersistence", 
                                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(manager) is IDataPersistence dataPersistence)
                        {
                            dataPersistence.CreateBackup();
                            ui.ShowSuccess("Backup created successfully!");
                        }
                    }
                    catch (Exception ex)
                    {
                        ui.ShowError($"Backup failed: {ex.Message}");
                    }
                    break;
                case "3":
                    ShowAccountStatistics(ui, accountManager);
                    break;
                case "4":
                    return;
                default:
                    ui.ShowError("Invalid choice.");
                    break;
            }
        }

        private static void ShowAllAccounts(IConsoleUI ui, IAccountManager accountManager)
        {
            var accounts = accountManager.GetAllAccounts();
            ui.ShowMessage($"\n📊 === All Accounts ({accounts.Count}) ===");
            ui.ShowMessage("Account #  | Name                 | Balance    | Status | Transactions");
            ui.ShowMessage("─".PadRight(70, '─'));

            foreach (var acc in accounts)
            {
                string status = acc.IsLocked ? "LOCKED" : "Active";
                ui.ShowMessage($"{acc.AccountNumber} | {acc.AccountName.PadRight(20)} | ${acc.Balance,8:F2} | {status,6} | {acc.TransactionCount,8}");
            }
        }

        private static void ShowAccountStatistics(IConsoleUI ui, IAccountManager accountManager)
        {
            var accounts = accountManager.GetAllAccounts();
            
            if (accounts.Count == 0)
            {
                ui.ShowMessage("No accounts to analyze.");
                return;
            }

            var totalBalance = accounts.Sum(a => a.Balance);
            var averageBalance = totalBalance / accounts.Count;
            var activeAccounts = accounts.Count(a => !a.IsLocked);
            var lockedAccounts = accounts.Count(a => a.IsLocked);
            var totalTransactions = accounts.Sum(a => a.TransactionCount);

            ui.ShowMessage("📈 === Banking System Statistics ===");
            ui.ShowMessage($"Total Accounts: {accounts.Count}");
            ui.ShowMessage($"Active Accounts: {activeAccounts}");
            ui.ShowMessage($"Locked Accounts: {lockedAccounts}");
            ui.ShowMessage($"Total Balance: ${totalBalance:F2}");
            ui.ShowMessage($"Average Balance: ${averageBalance:F2}");
            ui.ShowMessage($"Total Transactions: {totalTransactions}");
        }
    }
}