using System;
using System.Collections.Generic;


namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankService bank = new BankService(5);




            bank.Add(new BusinessAccount(123, 456, 790, "987654321", "My Business", 1000));
            bank.GetAccounts()[0].Withdraw(990);

            bank.Add(new SavingsAccount(123, 456, 791, "987654322", new Date(31, 12, 2026)));
            bank.GetAccounts()[1].Deposit(500);
            ((SavingsAccount)bank.GetAccounts()[1]).Withdraw(new Date(1, 1, 2027));

            bank.Add(new CheckingAccount(123, 456, 792, "123456780", 300));
            bank.GetAccounts()[2].Withdraw(100);

            List<string> strings = bank.LoanSuggestion();
            Console.WriteLine("Accounts that may be eligible for a loan:");
            for (int i = 0; i < strings.Count; i++)
            {
                Console.WriteLine(strings[i]);

            }
            List<SavingsAccount> savingsAccounts = bank.ZEroSavings(); 
            Console.WriteLine("Savings accounts with zero balance:");
            for (int i = 0; i < savingsAccounts.Count; i++)
            {
                Console.WriteLine(savingsAccounts[i].ToString());
            }
        }
    }
}
