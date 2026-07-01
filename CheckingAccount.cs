using System;

namespace ConsoleApp1
{
    public class CheckingAccount : BasicAccount
    {

        protected double allowedWithdrawal;//סכום משיכה מותר

        // Constructor
        public CheckingAccount(int bankNumber, int branchNumber,
            int accountNumber, string ownerID) : base(bankNumber, branchNumber, accountNumber, ownerID)
        {

            this.allowedWithdrawal = 0;
        }
        public CheckingAccount(int bankNumber, int branchNumber,
                    int accountNumber, string ownerID, double allowedWithdrawal) : base(bankNumber, branchNumber, accountNumber, ownerID)
        {
            this.allowedWithdrawal = allowedWithdrawal;

        }
        // Get methods

        public double GetAllowedWithdrawal()
        {
            return this.allowedWithdrawal;
        }

        // Set methods


        public void SetAllowedWithdrawal(double allowedWithdrawal)
        {
            if (allowedWithdrawal >= 0)
                this.allowedWithdrawal = allowedWithdrawal;
        }


        // משיכה
        public override bool Withdraw(double amount)
        {
            if (amount > 0 && this.balance - amount >= (-1) * this.allowedWithdrawal)
            {
                balance -= amount;
                return true;
            }
            return false;
        }


        // ToString method
        public override string ToString()
        {
            return base.ToString() +
                   $"Allowed Withdrawal: {allowedWithdrawal:F2}";
        }

        public override bool AtRisk()
        {
            return this.balance < 0;
        }
    }
}