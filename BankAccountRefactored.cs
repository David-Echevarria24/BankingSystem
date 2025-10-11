using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccountProj
{
    /// <summary>
    /// Represents a bank account with core banking operations
    /// Refactored to follow SOLID principles - focused on account data and basic operations
    /// Authentication logic moved to AuthenticationService
    /// Transaction validation moved to TransactionProcessor
    /// </summary>
    public class BankAccountSOLID : IBankAccount
    {
        private readonly ITransactionProcessor _transactionProcessor;
        private readonly List<Transaction> _transactionHistory;
        private IAuthenticationService? _authenticationService;

        public string AccountNumber { get; private set; }
        public string AccountName { get; private set; }
        public decimal Balance { get; internal set; }
        public DateTime LastAccessTime { get; private set; }
        public int TransactionCount => _transactionHistory.Count;

        // Authentication-related properties are now handled by AuthenticationService
        public bool IsLocked => _authenticationService?.IsAccountLocked(AccountNumber) ?? false;

        public BankAccountSOLID(string accountName, string accountNumber, ITransactionProcessor transactionProcessor)
        {
            if (string.IsNullOrWhiteSpace(accountName))
                throw new InvalidAccountException("Account name cannot be empty");
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new InvalidAccountException("Account number cannot be empty");

            AccountName = accountName.Trim();
            AccountNumber = accountNumber.Trim();
            Balance = 0.00m;
            LastAccessTime = DateTime.Now;
            _transactionProcessor = transactionProcessor ?? throw new ArgumentNullException(nameof(transactionProcessor));
            _transactionHistory = new List<Transaction>();
        }

        /// <summary>
        /// Sets the authentication service - using dependency injection
        /// </summary>
        public void SetAuthenticationService(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public bool Deposit(decimal amount)
        {
            try
            {
                if (IsLocked)
                    throw new InvalidAccountException(AccountNumber, "Account is locked");

                // Validate transaction using the transaction processor
                _transactionProcessor.ValidateTransaction(this, TransactionType.Deposit, amount);

                // Process the deposit
                Balance += amount;
                
                var transaction = new Transaction(
                    TransactionType.Deposit, 
                    amount, 
                    Balance, 
                    $"Deposit to account {AccountNumber}"
                );
                _transactionHistory.Add(transaction);

                UpdateLastAccessTime();
                return true;
            }
            catch (Exception)
            {
                // Re-throw to let the UI handle the error display
                throw;
            }
        }

        public bool WithDraw(decimal amount)
        {
            try
            {
                if (IsLocked)
                    throw new InvalidAccountException(AccountNumber, "Account is locked");

                // Validate transaction using the transaction processor
                _transactionProcessor.ValidateTransaction(this, TransactionType.Withdrawal, amount);

                // Process the withdrawal
                Balance -= amount;
                
                var transaction = new Transaction(
                    TransactionType.Withdrawal, 
                    amount, 
                    Balance, 
                    $"Withdrawal from account {AccountNumber}"
                );
                _transactionHistory.Add(transaction);

                UpdateLastAccessTime();
                return true;
            }
            catch (Exception)
            {
                // Re-throw to let the UI handle the error display
                throw;
            }
        }

        public bool TransferTo(IBankAccount targetAccount, decimal amount, string description = "")
        {
            if (targetAccount == null)
                throw new ArgumentNullException(nameof(targetAccount));

            try
            {
                if (IsLocked)
                    throw new InvalidAccountException(AccountNumber, "Source account is locked");

                if (targetAccount.IsLocked)
                    throw new InvalidAccountException(targetAccount.AccountNumber, "Target account is locked");

                if (targetAccount.AccountNumber == this.AccountNumber)
                    throw new InvalidTransactionException("Transfer", amount, "Cannot transfer to the same account");

                // Validate transaction using the transaction processor
                _transactionProcessor.ValidateTransaction(this, TransactionType.Transfer, amount);

                // Process the transfer - this is a bit of a hack for the interface limitation
                // In a real system, we'd have a better way to update balances
                Balance -= amount;
                
                if (targetAccount is BankAccountSOLID targetBankAccount)
                {
                    targetBankAccount.Balance += amount;

                    // Record transactions for both accounts
                    var sourceTransaction = new Transaction(
                        TransactionType.Transfer, 
                        amount, 
                        Balance, 
                        $"Transfer to {targetAccount.AccountName} ({targetAccount.AccountNumber}){(string.IsNullOrEmpty(description) ? "" : " - " + description)}",
                        targetAccount.AccountNumber
                    );
                    _transactionHistory.Add(sourceTransaction);

                    var targetTransaction = new Transaction(
                        TransactionType.Transfer, 
                        amount, 
                        targetAccount.Balance, 
                        $"Transfer from {this.AccountName} ({this.AccountNumber}){(string.IsNullOrEmpty(description) ? "" : " - " + description)}",
                        this.AccountNumber
                    );
                    targetBankAccount._transactionHistory.Add(targetTransaction);

                    UpdateLastAccessTime();
                    targetBankAccount.UpdateLastAccessTime();
                }
                
                return true;
            }
            catch (Exception)
            {
                // Re-throw to let the UI handle the error display
                throw;
            }
        }

        public IReadOnlyList<Transaction> GetTransactionHistory()
        {
            return _transactionHistory.AsReadOnly();
        }

        public IReadOnlyList<Transaction> GetRecentTransactions(int count = 10)
        {
            return _transactionHistory
                .OrderByDescending(t => t.Timestamp)
                .Take(count)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<Transaction> GetTransactionsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _transactionHistory
                .Where(t => t.Timestamp.Date >= startDate.Date && t.Timestamp.Date <= endDate.Date)
                .OrderByDescending(t => t.Timestamp)
                .ToList()
                .AsReadOnly();
        }

        /// <summary>
        /// Internal method to update last access time
        /// </summary>
        internal void UpdateLastAccessTime()
        {
            LastAccessTime = DateTime.Now;
        }
    }
}