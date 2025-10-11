using System;
using System.Collections.Generic;

namespace BankAccountProj
{
    /// <summary>
    /// Simple Program - Easy to understand entry point
    /// Just creates an account and starts the menu - that's it!
    /// </summary>
    class SimpleProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🏦 Welcome to Simple Banking System!");
            Console.WriteLine("This is the easy-to-understand version.\n");
            
            
            var allAccounts = new List<SimpleBankAccount>();
            
            
            var account = SimpleUI.CreateAccount();
            allAccounts.Add(account);
            
            
            SimpleUI.ShowMenu(account, allAccounts);
            
            Console.WriteLine("Thanks for using Simple Banking System!");
        }
    }
}