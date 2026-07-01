namespace ConsoleApp1
{
    public class BusinessAccount: CheckingAccount
    {
        private string nameB;    // שם העסק
        // Constructors
        //public 
        public BusinessAccount(int bankNumber, int branchNumber, int accountNumber, 
                               string ownerID, string nameB,double allowedWithdrawal):
            base(bankNumber, branchNumber, accountNumber, ownerID, allowedWithdrawal) 
        {
            this.nameB = nameB;
        }

        // Get methods
        public string GetNameB()
        {
            return this.nameB;
        }
        //Set methods
        public void SetNameB(string nameB)
        {
            this.nameB = nameB;
        }   


        // תשלום משכורת לחשבון עו"ש
        public bool DepositToChecking(double amount, BasicAccount cA)
        {
            if (this.Withdraw(amount))
            {
                cA.Deposit(amount);
                return true;
            }
            return false;

        }
        public override bool AtRisk()
        {
            return this.balance <0 && (-1)*this.balance> 0.9 * this.allowedWithdrawal;
        }

        // ToString method
        public override string ToString()
        {
            return $"Business Account:\n" +base.ToString() + $" , Business Name: {nameB}";
        }
    }
}