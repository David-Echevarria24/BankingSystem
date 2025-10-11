using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccountProj
{
    /// <summary>
    /// Manages bank accounts and account operations
    /// Follows Single Responsibility Principle - only handles account management
    /// </summary>
    public class AccountManager : IAccountManager
    {
        private readonly List<IBankAccount> _accounts;
        private readonly IDataPersistence _dataPersistence;
        private readonly IAuthenticationService _authenticationService;
        private readonly ITransactionProcessor _transactionProcessor;
        private readonly Random _random;

        public AccountManager(
            IDataPersistence dataPersistence, 
            IAuthenticationService authenticationService,
            ITransactionProcessor transactionProcessor)
        {
            _accounts = new List<IBankAccount>();
            _dataPersistence = dataPersistence ?? throw new ArgumentNullException(nameof(dataPersistence));
            _authenticationService = authenticationService ?? throw new ArgumentNullException(nameof(authenticationService));
            _transactionProcessor = transactionProcessor ?? throw new ArgumentNullException(nameof(transactionProcessor));
            _random = new Random();
        }

        public IBankAccount CreateAccount(string name, string pin)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidAccountException("Account name cannot be empty");

            if (string.IsNullOrWhiteSpace(pin) || pin.Length != 4 || !pin.All(char.IsDigit))
                throw new InvalidAccountException("PIN must be exactly 4 digits");

            var accountNumber = GenerateUniqueAccountNumber();
            var account = new BankAccountSOLID(name, accountNumber, _transactionProcessor);
            
            // Set up authentication for the account
            account.SetAuthenticationService(_authenticationService);
            
            // Initialize authentication data
            if (_authenticationService is AuthenticationService authService)
            {
                authService.InitializeAccount(accountNumber, pin);
            }

            _accounts.Add(account);
            return account;
        }

        public IBankAccount? FindAccount(string accountNumber)
        {
            return _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
        }

        public IReadOnlyList<IBankAccount> GetAllAccounts()
        {
            return _accounts.AsReadOnly();
        }

        public void AddAccount(IBankAccount account)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            if (_accounts.Any(a => a.AccountNumber == account.AccountNumber))
                throw new InvalidAccountException("Account with this number already exists");

            _accounts.Add(account);
        }

        public void SaveAllAccounts()
        {
            _dataPersistence.SaveAccounts(_accounts);
        }

        public void LoadAllAccounts()
        {
            var loadedAccounts = _dataPersistence.LoadAccounts();
            _accounts.Clear();
            
            foreach (var account in loadedAccounts)
            {
                if (account is BankAccountSOLID bankAccount)
                {
                    bankAccount.SetAuthenticationService(_authenticationService);
                }
                _accounts.Add(account);
            }
        }

        public string GenerateUniqueAccountNumber()
        {
            string accountNumber;
            do
            {
                accountNumber = _random.Next(10000, 99999).ToString();
            } while (_accounts.Any(a => a.AccountNumber == accountNumber));

            return accountNumber;
        }

        public bool DeleteAccount(string accountNumber, string pin)
        {
            try
            {
                var account = FindAccount(accountNumber);
                if (account == null)
                {
                    throw new InvalidAccountException($"Account {accountNumber} not found");
                }

                // Verify PIN before deletion
                if (!_authenticationService.ValidatePin(account.AccountNumber, pin))
                {
                    throw new InvalidPinException("Invalid PIN. Account deletion cancelled.");
                }

                // Check if account has balance
                if (account.Balance > 0)
                {
                    throw new InvalidTransactionException("Delete", account.Balance, 
                        "Cannot delete account with remaining balance. Please withdraw all funds first.");
                }

                // Remove from accounts list
                _accounts.Remove(account);
                
                // Save the updated account list
                SaveAllAccounts();
                
                return true;
            }
            catch (Exception)
            {
                // Re-throw to let the controller handle the error display
                throw;
            }
        }
    }
}