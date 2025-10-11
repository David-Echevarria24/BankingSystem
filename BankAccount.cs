using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccountProj;

public class BankAccount
{
    private string accountNumber = null!;
    private string accountName = null!;
    private decimal balance;
    private string pin = null!;
    private int failedPinAttempts;
    private bool isLocked;
    private List<Transaction> transactionHistory = null!;
    private DateTime lastAccessTime;

    // Constants
    private const int MAX_PIN_ATTEMPTS = 3;
    private const decimal MINIMUM_DEPOSIT = 0.01m;
    private const decimal MAXIMUM_DAILY_WITHDRAWAL = 1000.00m;

    public string AccountNumber { get { return accountNumber; } }
    public string AccountName { get { return accountName; } }
    public decimal Balance { get { return balance; } }
    public bool IsLocked { get { return isLocked; } }
    public DateTime LastAccessTime { get { return lastAccessTime; } }
    public int TransactionCount { get { return transactionHistory.Count; } }

    public BankAccount()
    {
        accountName = "Default User";
        accountNumber = "00000";
        balance = 0.00m;
        pin = "0000"; // Default PIN
        failedPinAttempts = 0;
        isLocked = false;
        transactionHistory = new List<Transaction>();
        lastAccessTime = DateTime.Now;
    }

    public BankAccount(string name, string accNum)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidAccountException("Account name cannot be empty");
        if (string.IsNullOrWhiteSpace(accNum))
            throw new InvalidAccountException("Account number cannot be empty");

        accountName = name.Trim();
        accountNumber = accNum.Trim();
        balance = 0.00m;
        pin = "0000"; // Default PIN - should be changed immediately
        failedPinAttempts = 0;
        isLocked = false;
        transactionHistory = new List<Transaction>();
        lastAccessTime = DateTime.Now;
    }

    public BankAccount(string name, string accNum, string initialPin)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidAccountException("Account name cannot be empty");
        if (string.IsNullOrWhiteSpace(accNum))
            throw new InvalidAccountException("Account number cannot be empty");
        if (string.IsNullOrWhiteSpace(initialPin) || initialPin.Length != 4 || !initialPin.All(char.IsDigit))
            throw new InvalidAccountException("PIN must be exactly 4 digits");

        accountName = name.Trim();
        accountNumber = accNum.Trim();
        balance = 0.00m;
        pin = initialPin;
        failedPinAttempts = 0;
        isLocked = false;
        transactionHistory = new List<Transaction>();
        lastAccessTime = DateTime.Now;
    }
    /// <summary>
    /// Validates PIN and updates last access time
    /// </summary>
    public bool ValidatePin(string enteredPin)
    {
        if (isLocked)
            throw new InvalidPinException("Account is locked due to too many failed attempts");

        if (enteredPin == pin)
        {
            failedPinAttempts = 0;
            lastAccessTime = DateTime.Now;
            return true;
        }

        failedPinAttempts++;
        if (failedPinAttempts >= MAX_PIN_ATTEMPTS)
        {
            isLocked = true;
            throw new InvalidPinException("Account has been locked due to too many failed PIN attempts");
        }

        throw new InvalidPinException(MAX_PIN_ATTEMPTS - failedPinAttempts);
    }

    /// <summary>
    /// Changes the account PIN
    /// </summary>
    public bool ChangePin(string currentPin, string newPin)
    {
        ValidatePin(currentPin);
        
        if (string.IsNullOrWhiteSpace(newPin) || newPin.Length != 4 || !newPin.All(char.IsDigit))
            throw new InvalidAccountException("New PIN must be exactly 4 digits");

        if (newPin == currentPin)
            throw new InvalidAccountException("New PIN must be different from current PIN");

        pin = newPin;
        return true;
    }

    /// <summary>
    /// Unlocks account (administrative function)
    /// </summary>
    public void UnlockAccount()
    {
        isLocked = false;
        failedPinAttempts = 0;
    }

    public bool Deposit(decimal amount)
    {
        try
        {
            if (isLocked)
                throw new InvalidAccountException(accountNumber, "Account is locked");

            if (amount < MINIMUM_DEPOSIT)
                throw new InvalidTransactionException("Deposit", amount, $"Amount must be at least ${MINIMUM_DEPOSIT}");

            if (amount > decimal.MaxValue - balance)
                throw new InvalidTransactionException("Deposit", amount, "Deposit would cause account balance to overflow");

            balance += amount;
            
            var transaction = new Transaction(
                TransactionType.Deposit, 
                amount, 
                balance, 
                $"Deposit to account {accountNumber}"
            );
            transactionHistory.Add(transaction);

            Console.WriteLine($"\nYou deposited ${amount:F2} to your current balance.");
            Console.WriteLine($"Transaction ID: {transaction.TransactionId}");
            Console.WriteLine($"Transaction was successful. Your new total is ${balance:F2}.");
            return true;
        }
        catch (InvalidTransactionException)
        {
            Console.WriteLine($"\nInvalid deposit amount: ${amount:F2}. Please try again.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nDeposit failed: {ex.Message}");
            throw;
        }
    }

    public bool WithDraw(decimal amount)
    {
        try
        {
            if (isLocked)
                throw new InvalidAccountException(accountNumber, "Account is locked");

            if (amount <= 0)
                throw new InvalidTransactionException("Withdrawal", amount, "Amount must be greater than zero");

            if (amount > balance)
                throw new InsufficientFundsException(amount, balance);

            if (amount > MAXIMUM_DAILY_WITHDRAWAL)
            {
                var todaysWithdrawals = GetTodaysWithdrawals();
                if (todaysWithdrawals + amount > MAXIMUM_DAILY_WITHDRAWAL)
                    throw new InvalidTransactionException("Withdrawal", amount, 
                        $"Daily withdrawal limit of ${MAXIMUM_DAILY_WITHDRAWAL} exceeded");
            }

            balance -= amount;
            
            var transaction = new Transaction(
                TransactionType.Withdrawal, 
                amount, 
                balance, 
                $"Withdrawal from account {accountNumber}"
            );
            transactionHistory.Add(transaction);

            Console.WriteLine($"\nWithdrawing ${amount:F2}.");
            Console.WriteLine($"Transaction ID: {transaction.TransactionId}");
            Console.WriteLine($"Success! Your new balance is ${balance:F2}.");
            return true;
        }
        catch (InsufficientFundsException)
        {
            Console.WriteLine($"\nError: ${amount:F2} exceeds your balance of ${balance:F2}.");
            throw;
        }
        catch (InvalidTransactionException)
        {
            Console.WriteLine($"\nInvalid withdrawal amount: ${amount:F2}. Please try again.");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nWithdrawal failed: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Transfer money to another account
    /// </summary>
    public bool TransferTo(BankAccount targetAccount, decimal amount, string description = "")
    {
        try
        {
            if (isLocked)
                throw new InvalidAccountException(accountNumber, "Source account is locked");

            if (targetAccount.isLocked)
                throw new InvalidAccountException(targetAccount.accountNumber, "Target account is locked");

            if (targetAccount.accountNumber == this.accountNumber)
                throw new InvalidTransactionException("Transfer", amount, "Cannot transfer to the same account");

            if (amount <= 0)
                throw new InvalidTransactionException("Transfer", amount, "Transfer amount must be greater than zero");

            if (amount > balance)
                throw new InsufficientFundsException(amount, balance);

            // Perform the transfer
            balance -= amount;
            targetAccount.balance += amount;

            // Record transactions for both accounts
            var sourceTransaction = new Transaction(
                TransactionType.Transfer, 
                amount, 
                balance, 
                $"Transfer to {targetAccount.accountName} ({targetAccount.accountNumber}){(string.IsNullOrEmpty(description) ? "" : " - " + description)}",
                targetAccount.accountNumber
            );
            transactionHistory.Add(sourceTransaction);

            var targetTransaction = new Transaction(
                TransactionType.Transfer, 
                amount, 
                targetAccount.balance, 
                $"Transfer from {this.accountName} ({this.accountNumber}){(string.IsNullOrEmpty(description) ? "" : " - " + description)}",
                this.accountNumber
            );
            targetAccount.transactionHistory.Add(targetTransaction);

            Console.WriteLine($"\nTransfer successful!");
            Console.WriteLine($"Transferred ${amount:F2} to {targetAccount.accountName}");
            Console.WriteLine($"Transaction ID: {sourceTransaction.TransactionId}");
            Console.WriteLine($"Your new balance: ${balance:F2}");
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nTransfer failed: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Gets total withdrawals for today
    /// </summary>
    private decimal GetTodaysWithdrawals()
    {
        var today = DateTime.Today;
        return transactionHistory
            .Where(t => t.Type == TransactionType.Withdrawal && t.Timestamp.Date == today)
            .Sum(t => t.Amount);
    }

    /// <summary>
    /// Gets transaction history
    /// </summary>
    public IReadOnlyList<Transaction> GetTransactionHistory()
    {
        return transactionHistory.AsReadOnly();
    }

    /// <summary>
    /// Gets recent transactions (last N transactions)
    /// </summary>
    public IReadOnlyList<Transaction> GetRecentTransactions(int count = 10)
    {
        return transactionHistory
            .OrderByDescending(t => t.Timestamp)
            .Take(count)
            .ToList()
            .AsReadOnly();
    }

    /// <summary>
    /// Gets transactions for a specific date range
    /// </summary>
    public IReadOnlyList<Transaction> GetTransactionsByDateRange(DateTime startDate, DateTime endDate)
    {
        return transactionHistory
            .Where(t => t.Timestamp.Date >= startDate.Date && t.Timestamp.Date <= endDate.Date)
            .OrderByDescending(t => t.Timestamp)
            .ToList()
            .AsReadOnly();
    }

    /// <summary>
    /// Stub method for compatibility with SOLID version - not used in original version
    /// </summary>
    public void SetAuthenticationService(object authService)
    {
        // This method is only used by the SOLID version
        // The original version handles authentication internally
    }
}