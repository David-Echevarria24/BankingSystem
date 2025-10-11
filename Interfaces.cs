using System;
using System.Collections.Generic;

namespace BankAccountProj
{
    /// <summary>
    /// Defines the contract for bank account operations
    /// </summary>
    public interface IBankAccount
    {
        string AccountNumber { get; }
        string AccountName { get; }
        decimal Balance { get; }
        bool IsLocked { get; }
        DateTime LastAccessTime { get; }
        int TransactionCount { get; }

        bool Deposit(decimal amount);
        bool WithDraw(decimal amount);
        bool TransferTo(IBankAccount targetAccount, decimal amount, string description = "");
        IReadOnlyList<Transaction> GetTransactionHistory();
        IReadOnlyList<Transaction> GetRecentTransactions(int count = 10);
        IReadOnlyList<Transaction> GetTransactionsByDateRange(DateTime startDate, DateTime endDate);
    }

    /// <summary>
    /// Defines the contract for authentication services
    /// </summary>
    public interface IAuthenticationService
    {
        bool ValidatePin(string accountNumber, string enteredPin);
        bool ChangePin(string accountNumber, string currentPin, string newPin);
        void UnlockAccount(string accountNumber);
        bool IsAccountLocked(string accountNumber);
        int GetFailedAttempts(string accountNumber);
    }

    /// <summary>
    /// Defines the contract for data persistence operations
    /// </summary>
    public interface IDataPersistence
    {
        void SaveAccounts(IEnumerable<IBankAccount> accounts);
        List<IBankAccount> LoadAccounts();
        void CreateBackup();
        string GetDataDirectory();
    }

    /// <summary>
    /// Defines the contract for transaction processing
    /// </summary>
    public interface ITransactionProcessor
    {
        void ProcessTransaction(IBankAccount account, Transaction transaction);
        bool ValidateTransaction(IBankAccount account, TransactionType type, decimal amount);
        decimal GetDailyWithdrawalTotal(IBankAccount account);
    }

    /// <summary>
    /// Defines the contract for user interface operations
    /// </summary>
    public interface IConsoleUI
    {
        void ShowMessage(string message);
        void ShowError(string errorMessage);
        void ShowSuccess(string successMessage);
        string? GetUserInput(string prompt);
        decimal? GetDecimalInput(string prompt);
        bool GetConfirmation(string message);
        string GetHiddenInput(string prompt);
        bool TryAgainOrCancel(string errorMessage);
        void ShowProcessingMessage(string message);
        void ShowAccountCreationPrompt();
        void ShowMenu();
        void WaitForUser();
    }

    /// <summary>
    /// Defines the contract for banking operations controller
    /// </summary>
    public interface IBankingController
    {
        void HandleDeposit(IBankAccount account);
        void HandleWithdrawal(IBankAccount account);
        void HandleTransfer(IBankAccount fromAccount, IEnumerable<IBankAccount> allAccounts);
        void HandlePinChange(IBankAccount account);
        void HandleAccountDeletion(IBankAccount account, IAccountManager accountManager);
        void ShowAccountInfo(IBankAccount account);
        void ShowTransactionHistory(IBankAccount account);
    }

    /// <summary>
    /// Defines the contract for account management operations
    /// </summary>
    public interface IAccountManager
    {
        IBankAccount CreateAccount(string name, string pin);
        IBankAccount? FindAccount(string accountNumber);
        IReadOnlyList<IBankAccount> GetAllAccounts();
        void AddAccount(IBankAccount account);
        bool DeleteAccount(string accountNumber, string pin);
        void SaveAllAccounts();
        void LoadAllAccounts();
        string GenerateUniqueAccountNumber();
    }
}