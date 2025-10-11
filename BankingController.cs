using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace BankAccountProj
{
    /// <summary>
    /// Controls banking operations and coordinates between services
    /// Follows Single Responsibility Principle - only handles business logic coordination
    /// </summary>
    public class BankingController : IBankingController
    {
        private readonly IConsoleUI _ui;
        private readonly IAuthenticationService _authService;
        private readonly IAccountManager _accountManager;

        public BankingController(
            IConsoleUI ui, 
            IAuthenticationService authService, 
            IAccountManager accountManager)
        {
            _ui = ui ?? throw new ArgumentNullException(nameof(ui));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _accountManager = accountManager ?? throw new ArgumentNullException(nameof(accountManager));
        }

        public void HandleDeposit(IBankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            while (true)
            {
                _ui.ShowMessage("\n💰 === Make a Deposit ===");
                _ui.ShowMessage($"Current Balance: ${account.Balance:F2}");
                
                decimal? amount = _ui.GetDecimalInput("Enter deposit amount (e.g., 100.00)");

                if (amount == null)
                {
                    _ui.ShowMessage("Deposit cancelled.");
                    return;
                }

                if (amount <= 0)
                {
                    if (!_ui.TryAgainOrCancel("Deposit amount must be greater than zero."))
                        return;
                    continue;
                }

                // Show confirmation
                _ui.ShowMessage($"\nDeposit Summary:");
                _ui.ShowMessage($"Amount: ${amount:F2}");
                _ui.ShowMessage($"Current Balance: ${account.Balance:F2}");
                _ui.ShowMessage($"New Balance: ${account.Balance + amount:F2}");

                if (!_ui.GetConfirmation("Do you want to proceed with this deposit?"))
                    return;

                try
                {
                    _ui.ShowProcessingMessage("Processing your deposit...");
                    Thread.Sleep(1200); // Realistic delay
                    
                    bool success = account.Deposit(amount.Value);
                    if (success)
                    {
                        Thread.Sleep(800);
                        _ui.ShowSuccess("Deposit completed successfully!");
                        return;
                    }
                }
                catch (InvalidTransactionException ex)
                {
                    if (!_ui.TryAgainOrCancel($"Deposit failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (Exception ex)
                {
                    if (!_ui.TryAgainOrCancel($"Unexpected error: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public void HandleWithdrawal(IBankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            while (true)
            {
                _ui.ShowMessage("\n📉 === Withdraw Funds ===");
                _ui.ShowMessage($"Current Balance: ${account.Balance:F2}");
                
                decimal? amount = _ui.GetDecimalInput("Enter withdrawal amount (e.g., 50.00)");

                if (amount == null)
                {
                    _ui.ShowMessage("Withdrawal cancelled.");
                    return;
                }

                if (amount <= 0)
                {
                    if (!_ui.TryAgainOrCancel("Withdrawal amount must be greater than zero."))
                        return;
                    continue;
                }

                if (amount > account.Balance)
                {
                    if (!_ui.TryAgainOrCancel($"Insufficient funds. You can withdraw up to ${account.Balance:F2}."))
                        return;
                    continue;
                }

                // Show confirmation
                _ui.ShowMessage($"\nWithdrawal Summary:");
                _ui.ShowMessage($"Amount: ${amount:F2}");
                _ui.ShowMessage($"Current Balance: ${account.Balance:F2}");
                _ui.ShowMessage($"Remaining Balance: ${account.Balance - amount:F2}");

                if (!_ui.GetConfirmation("Do you want to proceed with this withdrawal?"))
                    return;

                try
                {
                    _ui.ShowProcessingMessage("Processing your withdrawal...");
                    Thread.Sleep(1200);
                    
                    bool success = account.WithDraw(amount.Value);
                    if (success)
                    {
                        Thread.Sleep(800);
                        _ui.ShowSuccess("Withdrawal completed successfully!");
                        return;
                    }
                }
                catch (InsufficientFundsException ex)
                {
                    if (!_ui.TryAgainOrCancel($"Withdrawal failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (InvalidTransactionException ex)
                {
                    if (!_ui.TryAgainOrCancel($"Withdrawal failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (Exception ex)
                {
                    if (!_ui.TryAgainOrCancel($"Unexpected error: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public void HandleTransfer(IBankAccount fromAccount, IEnumerable<IBankAccount> allAccounts)
        {
            if (!AuthenticateUser(fromAccount)) return;

            var accountsList = allAccounts.ToList();
            
            while (true)
            {
                _ui.ShowMessage("\n💸 === Transfer Money ===");
                _ui.ShowMessage($"Your Balance: ${fromAccount.Balance:F2}");
                
                // Get target account
                string? targetAccountNumber = _ui.GetUserInput("Enter target account number");
                if (targetAccountNumber == null || targetAccountNumber.ToLower() == "cancel")
                {
                    _ui.ShowMessage("Transfer cancelled.");
                    return;
                }

                var targetAccount = accountsList.FirstOrDefault(a => a.AccountNumber == targetAccountNumber);
                if (targetAccount == null)
                {
                    if (!_ui.TryAgainOrCancel("Target account not found. Please check the account number."))
                        return;
                    continue;
                }

                if (targetAccount.AccountNumber == fromAccount.AccountNumber)
                {
                    if (!_ui.TryAgainOrCancel("Cannot transfer to the same account. Please enter a different account number."))
                        return;
                    continue;
                }

                if (targetAccount.IsLocked)
                {
                    if (!_ui.TryAgainOrCancel("Target account is locked and cannot receive transfers."))
                        return;
                    continue;
                }

                _ui.ShowMessage($"Target Account: {targetAccount.AccountName} ({targetAccount.AccountNumber})");

                // Get transfer amount
                decimal? amount = _ui.GetDecimalInput("Enter transfer amount");
                if (amount == null)
                {
                    _ui.ShowMessage("Transfer cancelled.");
                    return;
                }

                if (amount <= 0)
                {
                    if (!_ui.TryAgainOrCancel("Transfer amount must be greater than zero."))
                        return;
                    continue;
                }

                if (amount > fromAccount.Balance)
                {
                    if (!_ui.TryAgainOrCancel($"Insufficient funds. You can transfer up to ${fromAccount.Balance:F2}."))
                        return;
                    continue;
                }

                // Get optional description
                string? description = _ui.GetUserInput("Enter transfer description (optional)");
                if (description?.ToLower() == "cancel")
                {
                    _ui.ShowMessage("Transfer cancelled.");
                    return;
                }

                // Show confirmation
                _ui.ShowMessage($"\nTransfer Summary:");
                _ui.ShowMessage($"From: {fromAccount.AccountName} ({fromAccount.AccountNumber})");
                _ui.ShowMessage($"To: {targetAccount.AccountName} ({targetAccount.AccountNumber})");
                _ui.ShowMessage($"Amount: ${amount:F2}");
                _ui.ShowMessage($"Description: {(string.IsNullOrWhiteSpace(description) ? "None" : description)}");
                _ui.ShowMessage($"Your Balance After Transfer: ${fromAccount.Balance - amount:F2}");

                if (!_ui.GetConfirmation("Do you want to proceed with this transfer?"))
                    return;

                try
                {
                    _ui.ShowProcessingMessage("Processing transfer...");
                    Thread.Sleep(1500);

                    bool success = fromAccount.TransferTo(targetAccount, amount.Value, description ?? "");
                    if (success)
                    {
                        _ui.ShowSuccess("Transfer completed successfully!");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    if (!_ui.TryAgainOrCancel($"Transfer failed: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public void HandlePinChange(IBankAccount account)
        {
            while (true)
            {
                _ui.ShowMessage("\n🔑 === Change PIN ===");
                _ui.ShowMessage("You will need to enter your current PIN and then create a new 4-digit PIN.");
                
                if (!_ui.GetConfirmation("Do you want to proceed with changing your PIN?"))
                    return;

                string currentPin = _ui.GetHiddenInput("Enter current PIN");
                if (currentPin.ToLower() == "cancel")
                {
                    _ui.ShowMessage("PIN change cancelled.");
                    return;
                }

                // Validate new PIN format before attempting change
                string? newPin;
                while (true)
                {
                    newPin = _ui.GetHiddenInput("Enter new PIN (4 digits)");
                    if (newPin.ToLower() == "cancel")
                    {
                        _ui.ShowMessage("PIN change cancelled.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(newPin) || newPin.Length != 4 || !newPin.All(char.IsDigit))
                    {
                        if (!_ui.TryAgainOrCancel("New PIN must be exactly 4 digits."))
                            return;
                        continue;
                    }
                    break;
                }

                // Confirm new PIN
                string confirmPin = _ui.GetHiddenInput("Confirm new PIN (4 digits)");
                if (newPin != confirmPin)
                {
                    if (!_ui.TryAgainOrCancel("PINs do not match. Please try again."))
                        return;
                    continue;
                }

                try
                {
                    bool success = _authService.ChangePin(account.AccountNumber, currentPin, newPin);
                    if (success)
                    {
                        _ui.ShowSuccess("PIN changed successfully!");
                        _ui.ShowMessage("Please remember your new PIN for future transactions.");
                        return;
                    }
                }
                catch (InvalidPinException ex)
                {
                    if (!_ui.TryAgainOrCancel($"Current PIN verification failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (InvalidAccountException ex)
                {
                    if (!_ui.TryAgainOrCancel($"PIN change failed: {ex.Message}"))
                        return;
                    continue;
                }
                catch (Exception ex)
                {
                    if (!_ui.TryAgainOrCancel($"Unexpected error: {ex.Message}"))
                        return;
                    continue;
                }
            }
        }

        public void ShowAccountInfo(IBankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            _ui.ShowProcessingMessage("Retrieving account information...");
            Thread.Sleep(800);
            
            _ui.ShowMessage($"\n🏦 === Account Information ===");
            _ui.ShowMessage($"Account Holder: {account.AccountName}");
            _ui.ShowMessage($"Account Number: {account.AccountNumber}");
            _ui.ShowMessage($"Current Balance: ${account.Balance:F2}");
            _ui.ShowMessage($"Total Transactions: {account.TransactionCount}");
            _ui.ShowMessage($"Last Access: {account.LastAccessTime:MM/dd/yyyy HH:mm}");
            _ui.ShowMessage($"Account Status: {(account.IsLocked ? "LOCKED" : "Active")}");
        }

        public void ShowTransactionHistory(IBankAccount account)
        {
            if (!AuthenticateUser(account)) return;

            _ui.ShowProcessingMessage("Retrieving transaction history...");
            Thread.Sleep(800);

            var transactions = account.GetTransactionHistory();
            
            if (transactions.Count == 0)
            {
                _ui.ShowMessage("No transactions found.");
                return;
            }

            _ui.ShowMessage($"\n📊 === Transaction History ({transactions.Count} transactions) ===");
            _ui.ShowMessage("Date/Time        | Type      | Amount     | Balance    | Description");
            _ui.ShowMessage("─".PadRight(80, '─'));

            foreach (var transaction in transactions.OrderByDescending(t => t.Timestamp))
            {
                _ui.ShowMessage(transaction.ToDisplayString());
            }
        }

        private bool AuthenticateUser(IBankAccount account)
        {
            if (account.IsLocked)
            {
                _ui.ShowError("Account is locked. Please contact customer service.");
                return false;
            }

            while (true)
            {
                string pin = _ui.GetHiddenInput("Enter your PIN (or type 'cancel' to return to menu)");

                if (!string.IsNullOrEmpty(pin) && pin.ToLower() == "cancel")
                {
                    _ui.ShowMessage("Authentication cancelled.");
                    return false;
                }

                try
                {
                    if (_authService.ValidatePin(account.AccountNumber, pin))
                    {
                        return true;
                    }
                }
                catch (InvalidPinException ex)
                {
                    _ui.ShowError(ex.Message);
                    
                    if (account.IsLocked)
                    {
                        _ui.ShowError("Account has been locked. Please contact customer service.");
                        return false;
                    }

                    if (!_ui.TryAgainOrCancel("Invalid PIN entered."))
                    {
                        return false;
                    }
                }
            }
        }

        public void HandleAccountDeletion(IBankAccount account, IAccountManager accountManager)
        {
            _ui.ShowMessage("⚠️  === Account Deletion ===");
            _ui.ShowError("WARNING: This action cannot be undone!");
            _ui.ShowMessage($"Account: {account.AccountName} ({account.AccountNumber})");
            _ui.ShowMessage($"Current Balance: ${account.Balance:F2}");
            
            if (account.Balance > 0)
            {
                _ui.ShowError("Cannot delete account with remaining balance.");
                _ui.ShowMessage("Please withdraw all funds before deleting the account.");
                return;
            }

            if (!_ui.GetConfirmation("Are you absolutely sure you want to delete this account?"))
            {
                _ui.ShowMessage("Account deletion cancelled.");
                return;
            }

            _ui.ShowMessage("Please enter your PIN to confirm account deletion:");
            
            for (int attempts = 0; attempts < 3; attempts++)
            {
                try
                {
                    string pin = _ui.GetHiddenInput("Enter PIN");
                    
                    if (accountManager.DeleteAccount(account.AccountNumber, pin))
                    {
                        _ui.ShowSuccess("Account has been successfully deleted.");
                        _ui.ShowMessage("Thank you for banking with us.");
                        return;
                    }
                }
                catch (InvalidPinException)
                {
                    _ui.ShowError($"Invalid PIN. {2 - attempts} attempts remaining.");
                    if (attempts == 2)
                    {
                        _ui.ShowError("Too many failed attempts. Account deletion cancelled.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    _ui.ShowError($"Error deleting account: {ex.Message}");
                    return;
                }
            }
        }
    }
}