namespace ConsoleApp1
{
    public class BasicAccount
    {
        protected int bankNumber;        // מס בנק
        protected int branchNumber;      // מס סניף
        protected int accountNumber;     // מס חשבון
        protected string ownerID;        // תעודת זהות של הבעלים
        protected double balance;        // יתרה

        // Constructor
        public BasicAccount(int bankNumber, int branchNumber, 
                           int accountNumber, string ownerID)
        {
            this.bankNumber = bankNumber;
            this.branchNumber = branchNumber;
            this.accountNumber = accountNumber;
            this.ownerID = ownerID;
            this.balance = 0;
        }
        public virtual bool AtRisk()
        {
            return false;
        }
        // Get methods
        public int GetBankNumber()
        {
            return this.bankNumber;
        }

        public int GetBranchNumber()
        {
            return this.branchNumber;
        }

        public int GetAccountNumber()
        {
            return this.accountNumber;
        }

        public string GetOwnerID()
        {
            return this.ownerID;
        }

        public double GetBalance()
        {
            return this.balance;
        }


        // הפקדה
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
        }

        // משיכה
        public virtual bool Withdraw(double amount)
        {
            if (amount > 0 && this.balance >= amount)
            {
                balance -= amount;
                return true;
            }
            return false;
        }

        // ToString method
        public override string ToString()
        {
            return $"Bank: {bankNumber}, Branch: {branchNumber}, Account: {accountNumber}, " +
                   $"Owner ID: {ownerID}, Balance: {balance:F2}";
        }
    }
}