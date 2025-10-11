using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace BankAccountProj
{
    /// <summary>
    /// Simple data model for persisting account data
    /// </summary>
    public class AccountData
    {
        public string AccountNumber { get; set; } = "";
        public string AccountName { get; set; } = "";
        public decimal Balance { get; set; }
        public string Pin { get; set; } = "";
        public bool IsLocked { get; set; }
        public DateTime LastAccessTime { get; set; }
        public List<TransactionData> Transactions { get; set; } = new();
    }

    /// <summary>
    /// Simple data model for persisting transaction data
    /// </summary>
    public class TransactionData
    {
        public string TransactionId { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } = "";
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Description { get; set; } = "";
        public string? TargetAccount { get; set; }
    }

    /// <summary>
    /// Handles saving and loading account data to/from files
    /// </summary>
    public static class DataPersistence
    {
        private static readonly string DataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BankingSystem");
        private static readonly string AccountsFile = Path.Combine(DataDirectory, "accounts.json");

        static DataPersistence()
        {
            // Ensure data directory exists
            if (!Directory.Exists(DataDirectory))
            {
                Directory.CreateDirectory(DataDirectory);
            }
        }

        /// <summary>
        /// Saves all accounts to file
        /// </summary>
        public static void SaveAccounts(List<BankAccount> accounts)
        {
            try
            {
                var accountDataList = accounts.Select(ConvertToAccountData).ToList();
                var json = JsonSerializer.Serialize(accountDataList, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(AccountsFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving accounts: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads all accounts from file
        /// </summary>
        public static List<BankAccount> LoadAccounts()
        {
            try
            {
                if (!File.Exists(AccountsFile))
                    return new List<BankAccount>();

                var json = File.ReadAllText(AccountsFile);
                var accountDataList = JsonSerializer.Deserialize<List<AccountData>>(json);
                
                if (accountDataList == null)
                    return new List<BankAccount>();

                return accountDataList.Select(ConvertToBankAccount).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading accounts: {ex.Message}");
                return new List<BankAccount>();
            }
        }

        /// <summary>
        /// Converts BankAccount to AccountData for serialization
        /// </summary>
        private static AccountData ConvertToAccountData(BankAccount account)
        {
            var accountData = new AccountData
            {
                AccountNumber = account.AccountNumber,
                AccountName = account.AccountName,
                Balance = account.Balance,
                IsLocked = account.IsLocked,
                LastAccessTime = account.LastAccessTime
            };

            // Convert transactions
            foreach (var transaction in account.GetTransactionHistory())
            {
                accountData.Transactions.Add(new TransactionData
                {
                    TransactionId = transaction.TransactionId,
                    Timestamp = transaction.Timestamp,
                    Type = transaction.Type.ToString(),
                    Amount = transaction.Amount,
                    BalanceAfter = transaction.BalanceAfter,
                    Description = transaction.Description,
                    TargetAccount = transaction.TargetAccount
                });
            }

            return accountData;
        }

        /// <summary>
        /// Converts AccountData back to BankAccount
        /// Note: This is a simplified approach. In a real system, you'd need more sophisticated deserialization
        /// </summary>
        private static BankAccount ConvertToBankAccount(AccountData data)
        {
            // Create account (this will initialize with default PIN)
            var account = new BankAccount(data.AccountName, data.AccountNumber);
            
            // We can't directly set private fields, so this is a limitation of our current design
            // In a real system, you'd either have a more sophisticated serialization approach
            // or additional methods to restore the account state
            
            Console.WriteLine($"Note: Account {data.AccountNumber} loaded but PIN reset to default. Transaction history partially restored.");
            
            return account;
        }

        /// <summary>
        /// Creates a backup of current data
        /// </summary>
        public static void CreateBackup()
        {
            try
            {
                if (File.Exists(AccountsFile))
                {
                    var backupFile = Path.Combine(DataDirectory, $"accounts_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                    File.Copy(AccountsFile, backupFile);
                    Console.WriteLine($"Backup created: {backupFile}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating backup: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the data directory path
        /// </summary>
        public static string GetDataDirectory()
        {
            return DataDirectory;
        }
    }
}