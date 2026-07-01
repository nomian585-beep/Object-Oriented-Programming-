using System;
using System.Collections.Generic;
using Unit4.CollectionsLib;

namespace ConsoleApp1
{
    public class BankService
    {
        private BasicAccount[] accounts; // מערך חשבונות בנק
        private int current;        // מספר חשבונות בפועל

        // Constructor
        public BankService(int maxAccounts)
        {
            this.accounts = new BasicAccount[maxAccounts];
            this.current = 0;
        }

        public BasicAccount[] RiskAccounts()
        {
            // Count how many accounts are at risk
            int riskCount = 0;
            for (int i = 0; i < this.current; i++)
            { 
                if (this.accounts[i].AtRisk())
                {
                    riskCount++;
                }
            }
            // Create result array
            BasicAccount[] result = new BasicAccount[riskCount];
            int resultIndex = 0;
            for (int i = 0; i < this.current; i++)
            {
                if (this.accounts[i].AtRisk())
                {
                    result[resultIndex++] = this.accounts[i];
                }
            }
            return result;
        }

        public BasicAccount[] GetAccounts()
        {
            return this.accounts;
        }

        public int GetCurrent()
        {
            return this.current; 
        }

        //  הוספת חשבון
        public bool Add(BasicAccount account)
        {   
            if (this.current< this.accounts.Length)
            {
                accounts[this.current] = account;
                this.current++;
                return true;
            }
            return false;
        }

        //  חיפוש חשבון לפי מספר חשבון
        public string FindAccountByNumber(int accountNumber)
        {
            for (int i = 0; i < this.current; i++)
            {
                if (accounts[i].GetAccountNumber() == accountNumber)
                    return accounts[i].ToString();
            }
            return "";
        }

        //  החזרת מספר חשבונות של בעל החשבון שמספרו מתקבל כפרמטר 
        public int NumAccounts(int accountNumber)
        {
            string ownerID = "";
            int i = 0;
            while (i < this.current && accounts[i].GetAccountNumber() != accountNumber)
            {
                i++;
            }
            if (i < this.current)
            {
                ownerID = accounts[i].GetOwnerID();
            }
            else
            {
                return 0; // אם לא נמצא חשבון עם מספר החשבון הנתון, מחזירים 0
            }
            int counter = 0;
            for (int j = 0; j < this.current; i++)
            {
                if (this.accounts[j].GetOwnerID() == ownerID)
                    counter++;
            }
            return counter;
        }

        // חיפוש כל החשבונות של ownerID מסוים
        public BasicAccount[] GetAccountsByOwnerID(string ownerID)
        {
            // ספירה ראשונה של החשבונות התואמים
            int matchCount = 0;
            for (int i = 0; i < this.current; i++)
            {
                if (this.accounts[i].GetOwnerID() == ownerID)
                {
                    matchCount++;
                }
            }


            // יצירת מערך התוצאות
            BasicAccount[] result = new BasicAccount[matchCount];
            int resultIndex = 0;

            // מילוי מערך התוצאות
            for (int i = 0; i < this.current; i++)
            {
                if (this.accounts[i].GetOwnerID() == ownerID)
                {
                    result[resultIndex] = this.accounts[i];
                    resultIndex++;
                }
            }

            return result;
        }

        // חיפוש ID עם היתרה הגדולה ביותר בבנק
        public string GetOwnerIDWithMaxBalance()
        {
            if (this.current == 0)
                return "";

            string maxOwnerID = "";
            double maxTotalBalance = 0;

            for (int i = 0; i < this.current; i++)
            {
                string currentOwnerID = this.accounts[i].GetOwnerID();
                double totalBalance = 0;

                // חישוב סך הכל יתרה לבעלים זה
                for (int j = 0; j < this.current; j++)
                {
                    if (this.accounts[j].GetOwnerID() == currentOwnerID)
                    {
                        totalBalance += this.accounts[j].GetBalance();
                    }
                }
                // עדכון המקסימום
                if (totalBalance > maxTotalBalance)
                {
                    maxTotalBalance = totalBalance;
                    maxOwnerID = currentOwnerID;
                }
            }

            return maxOwnerID;
        }
        public List<SavingsAccount> ZEroSavings()
        {
            List<SavingsAccount> savingsAccounts = new List<SavingsAccount>();
            for (int i = 0; i < this.current; i++)
            {
                if (this.accounts[i] is SavingsAccount)
                {
                    if (((SavingsAccount)this.accounts[i]).GetBalance() == 0)
                        savingsAccounts.Add((SavingsAccount)this.accounts[i]);
                }
            }
            return savingsAccounts;
        }
        public List<String> LoanSuggestion()
        {
            List<String> suggestions = new List<String>();
            for (int i = 0; i < this.current; i++)
            {
                if (this.accounts[i] is CheckingAccount ||
                    this.accounts[i] is BusinessAccount)
                {
                    
                    if (this.accounts[i].GetBalance() < 0  &&   (this.accounts[i].GetBalance())*(-1)>
                    ((CheckingAccount) this.accounts[i]).GetAllowedWithdrawal()/2)
                    {   suggestions.Add($"Type:{this.accounts[i].GetType()}, Num:{this.accounts[i].GetAccountNumber()}, ID:{this.accounts[i].GetOwnerID()}, Balance:{this.accounts[i].GetBalance()}");
                    }
                }
            }
            return suggestions;
        }
    }
}
