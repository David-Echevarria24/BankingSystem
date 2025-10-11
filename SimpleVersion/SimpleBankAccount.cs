using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccountProj
{
    
    /// Simple Bank Account - Easy to understand version
    /// Everything bank account related is in this one class
    
    public class SimpleBankAccount
    {
        
        public string AccountNumber { get; private set; }
        public string AccountName { get; private set; }
        public decimal Balance { get; private set; }
        
        
        private string _pin;
        private int _failedPinAttempts;
        private bool _isLocked;
        private const int MAX_PIN_ATTEMPTS = 3;
        
        
        private List<SimpleTransaction> _transactions;
        public DateTime LastAccessTime { get; private set; }
        
    
        public SimpleBankAccount(string name, string accountNumber, string pin)
        {
            AccountName = name;
            AccountNumber = accountNumber;
            Balance = 0.00m;
            _pin = pin;
            _failedPinAttempts = 0;
            _isLocked = false;
            _transactions = new List<SimpleTransaction>();
            LastAccessTime = DateTime.Now;
        }

        
        public bool CheckPin(string enteredPin)
        {
            if (_isLocked)
            {
                throw new Exception("Account is locked due to too many failed attempts!");
            }

            if (_pin == enteredPin)
            {
                _failedPinAttempts = 0;
                LastAccessTime = DateTime.Now;
                return true;
            }
            else
            {
                _failedPinAttempts++;
                if (_failedPinAttempts >= MAX_PIN_ATTEMPTS)
                {
                    _isLocked = true;
                    throw new Exception("Account locked! Too many failed PIN attempts.");
                }
                throw new Exception($"Wrong PIN! {MAX_PIN_ATTEMPTS - _failedPinAttempts} attempts left.");
            }
        }

        
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new Exception("Deposit amount must be positive!");
            
            Balance += amount;
            
            
            var transaction = new SimpleTransaction(
                "Deposit", 
                amount, 
                Balance, 
                $"Deposited ${amount:F2}"
            );
            _transactions.Add(transaction);
            
            LastAccessTime = DateTime.Now;
            return true;
        }

       
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new Exception("Withdrawal amount must be positive!");
            
            if (amount > Balance)
                throw new Exception($"Not enough money! You only have ${Balance:F2}");
            
            Balance -= amount;
            
            // Record this transaction
            var transaction = new SimpleTransaction(
                "Withdrawal", 
                amount, 
                Balance, 
                $"Withdrew ${amount:F2}"
            );
            _transactions.Add(transaction);
            
            LastAccessTime = DateTime.Now;
            return true;
        }

        
        public bool TransferTo(SimpleBankAccount otherAccount, decimal amount, string description = "")
        {
            if (amount <= 0)
                throw new Exception("Transfer amount must be positive!");
            
            if (amount > Balance)
                throw new Exception($"Not enough money! You only have ${Balance:F2}");
            
            if (otherAccount.AccountNumber == this.AccountNumber)
                throw new Exception("Can't transfer to the same account!");
            
            
            Balance -= amount;
            
            
            otherAccount.Balance += amount;
            
            
            var sendTransaction = new SimpleTransaction(
                "Transfer Out", 
                amount, 
                Balance, 
                $"Transfer to {otherAccount.AccountName} ({otherAccount.AccountNumber})"
            );
            _transactions.Add(sendTransaction);
            
            var receiveTransaction = new SimpleTransaction(
                "Transfer In", 
                amount, 
                otherAccount.Balance, 
                $"Transfer from {this.AccountName} ({this.AccountNumber})"
            );
            otherAccount._transactions.Add(receiveTransaction);
            
            LastAccessTime = DateTime.Now;
            otherAccount.LastAccessTime = DateTime.Now;
            
            return true;
        }

        
        public bool ChangePin(string oldPin, string newPin)
        {
            if (!CheckPin(oldPin))
                return false;
                
            if (string.IsNullOrWhiteSpace(newPin) || newPin.Length != 4 || !newPin.All(char.IsDigit))
                throw new Exception("New PIN must be exactly 4 digits!");
            
            _pin = newPin;
            LastAccessTime = DateTime.Now;
            return true;
        }

        
        public List<SimpleTransaction> GetTransactionHistory()
        {
            return _transactions.OrderByDescending(t => t.Timestamp).ToList();
        }

        // Check if account is locked
        public bool IsLocked => _isLocked;
        
        // Get number of transactions
        public int TransactionCount => _transactions.Count;
    }

    /// <summary>
    /// Simple Transaction - just the basic info we need
    /// </summary>
    public class SimpleTransaction
    {
        public string Id { get; }
        public DateTime Timestamp { get; }
        public string Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }
        public string Description { get; }

        public SimpleTransaction(string type, decimal amount, decimal balanceAfter, string description)
        {
            Id = GenerateId();
            Timestamp = DateTime.Now;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Description = description;
        }

        private string GenerateId()
        {
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public override string ToString()
        {
            return $"{Timestamp:MM/dd/yyyy HH:mm} | {Type,-12} | ${Amount,8:F2} | ${BalanceAfter,8:F2} | {Description}";
        }
    }
}