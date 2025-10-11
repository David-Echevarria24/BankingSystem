using System;
using System.Linq;

namespace BankAccountProj
{
    /// <summary>
    /// Handles transaction processing and validation
    /// Follows Single Responsibility Principle - only handles transaction logic
    /// </summary>
    public class TransactionProcessor : ITransactionProcessor
    {
        private const decimal MINIMUM_DEPOSIT = 0.01m;
        private const decimal MAXIMUM_DAILY_WITHDRAWAL = 1000.00m;

        public void ProcessTransaction(IBankAccount account, Transaction transaction)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));
            
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            // This would typically update the account's transaction history
            // In our current design, this is handled by the BankAccount itself
            // But in a more advanced system, this could handle complex transaction processing
        }

        public bool ValidateTransaction(IBankAccount account, TransactionType type, decimal amount)
        {
            switch (type)
            {
                case TransactionType.Deposit:
                    return ValidateDeposit(account, amount);
                
                case TransactionType.Withdrawal:
                    return ValidateWithdrawal(account, amount);
                
                case TransactionType.Transfer:
                    return ValidateTransfer(account, amount);
                
                default:
                    return true;
            }
        }

        public decimal GetDailyWithdrawalTotal(IBankAccount account)
        {
            var today = DateTime.Today;
            return account.GetTransactionHistory()
                .Where(t => t.Type == TransactionType.Withdrawal && t.Timestamp.Date == today)
                .Sum(t => t.Amount);
        }

        private bool ValidateDeposit(IBankAccount account, decimal amount)
        {
            if (amount < MINIMUM_DEPOSIT)
                throw new InvalidTransactionException("Deposit", amount, $"Amount must be at least ${MINIMUM_DEPOSIT}");

            if (amount > decimal.MaxValue - account.Balance)
                throw new InvalidTransactionException("Deposit", amount, "Deposit would cause account balance to overflow");

            return true;
        }

        private bool ValidateWithdrawal(IBankAccount account, decimal amount)
        {
            if (amount <= 0)
                throw new InvalidTransactionException("Withdrawal", amount, "Amount must be greater than zero");

            if (amount > account.Balance)
                throw new InsufficientFundsException(amount, account.Balance);

            var todaysWithdrawals = GetDailyWithdrawalTotal(account);
            if (todaysWithdrawals + amount > MAXIMUM_DAILY_WITHDRAWAL)
                throw new InvalidTransactionException("Withdrawal", amount, 
                    $"Daily withdrawal limit of ${MAXIMUM_DAILY_WITHDRAWAL} exceeded");

            return true;
        }

        private bool ValidateTransfer(IBankAccount account, decimal amount)
        {
            if (amount <= 0)
                throw new InvalidTransactionException("Transfer", amount, "Transfer amount must be greater than zero");

            if (amount > account.Balance)
                throw new InsufficientFundsException(amount, account.Balance);

            return true;
        }
    }
}