using System;

namespace BankAccountProj
{
    /// <summary>
    /// Exception thrown when attempting to withdraw more money than available in the account
    /// </summary>
    public class InsufficientFundsException : Exception
    {
        public decimal RequestedAmount { get; }
        public decimal AvailableBalance { get; }

        public InsufficientFundsException(decimal requestedAmount, decimal availableBalance)
            : base($"Insufficient funds. Requested: ${requestedAmount}, Available: ${availableBalance}")
        {
            RequestedAmount = requestedAmount;
            AvailableBalance = availableBalance;
        }

        public InsufficientFundsException(decimal requestedAmount, decimal availableBalance, string message)
            : base(message)
        {
            RequestedAmount = requestedAmount;
            AvailableBalance = availableBalance;
        }
    }

    /// <summary>
    /// Exception thrown when there are issues with account validation or operations
    /// </summary>
    public class InvalidAccountException : Exception
    {
        public string? AccountNumber { get; }

        public InvalidAccountException(string message) : base(message) { }

        public InvalidAccountException(string accountNumber, string message)
            : base($"Invalid account operation for account {accountNumber}: {message}")
        {
            AccountNumber = accountNumber;
        }

        public InvalidAccountException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when a transaction is invalid (negative amounts, etc.)
    /// </summary>
    public class InvalidTransactionException : Exception
    {
        public decimal TransactionAmount { get; }
        public string TransactionType { get; }

        public InvalidTransactionException(string transactionType, decimal amount, string message)
            : base($"Invalid {transactionType} transaction: {message}")
        {
            TransactionType = transactionType;
            TransactionAmount = amount;
        }

        public InvalidTransactionException(string message) : base(message) 
        { 
            TransactionType = "Unknown";
            TransactionAmount = 0;
        }

        public InvalidTransactionException(string message, Exception innerException)
            : base(message, innerException) 
        { 
            TransactionType = "Unknown";
            TransactionAmount = 0;
        }
    }

    /// <summary>
    /// Exception thrown when PIN authentication fails
    /// </summary>
    public class InvalidPinException : Exception
    {
        public int AttemptsRemaining { get; }

        public InvalidPinException(int attemptsRemaining)
            : base($"Invalid PIN. Attempts remaining: {attemptsRemaining}")
        {
            AttemptsRemaining = attemptsRemaining;
        }

        public InvalidPinException(string message) : base(message) { }
    }
}