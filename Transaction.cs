using System;

namespace BankAccountProj
{
    /// <summary>
    /// Represents different types of bank transactions
    /// </summary>
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer,
        Interest,
        Fee
    }

    /// <summary>
    /// Represents a single bank transaction
    /// </summary>
    public class Transaction
    {
        public string TransactionId { get; }
        public DateTime Timestamp { get; }
        public TransactionType Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }
        public string Description { get; }
        public string? TargetAccount { get; } // For transfers

        public Transaction(TransactionType type, decimal amount, decimal balanceAfter, string description, string? targetAccount = null)
        {
            TransactionId = Guid.NewGuid().ToString("N")[..8].ToUpper(); // Short ID
            Timestamp = DateTime.Now;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Description = description;
            TargetAccount = targetAccount;
        }

        public override string ToString()
        {
            string typeSymbol = Type switch
            {
                TransactionType.Deposit => "+",
                TransactionType.Withdrawal => "-",
                TransactionType.Transfer => "→",
                TransactionType.Interest => "+",
                TransactionType.Fee => "-",
                _ => "?"
            };

            string targetInfo = !string.IsNullOrEmpty(TargetAccount) ? $" to {TargetAccount}" : "";
            
            return $"[{TransactionId}] {Timestamp:MM/dd/yyyy HH:mm} | {Type} {typeSymbol}${Amount:F2}{targetInfo} | Balance: ${BalanceAfter:F2} | {Description}";
        }

        /// <summary>
        /// Returns a formatted string for transaction history display
        /// </summary>
        public string ToDisplayString()
        {
            string typeDisplay = Type switch
            {
                TransactionType.Deposit => "DEPOSIT  ",
                TransactionType.Withdrawal => "WITHDRAW ",
                TransactionType.Transfer => "TRANSFER ",
                TransactionType.Interest => "INTEREST ",
                TransactionType.Fee => "FEE      ",
                _ => "UNKNOWN  "
            };

            string amountDisplay = Type == TransactionType.Withdrawal || Type == TransactionType.Fee 
                ? $"-${Amount:F2}" 
                : $"+${Amount:F2}";

            return $"{Timestamp:MM/dd/yy HH:mm} | {typeDisplay} | {amountDisplay,10} | ${BalanceAfter:F2,10} | {Description}";
        }
    }
}