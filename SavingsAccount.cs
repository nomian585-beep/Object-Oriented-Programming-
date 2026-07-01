namespace ConsoleApp1
{
    public class SavingsAccount : BasicAccount
    {
        private Date endDate;

        // Constructor
        public SavingsAccount(int bankNumber, int branchNumber, int accountNumber, 
                              string ownerID, Date endDate)
            : base(bankNumber, branchNumber, accountNumber, ownerID)
        {
            this.endDate = new Date(endDate);
        }

        // Get method
        public Date GetEndDate()
        {
            return new Date(this.endDate);
        }

        // Set method
        public void SetEndDate(Date endDate)
        {
            this.endDate = endDate;
        }

        public bool Withdraw(Date withdrawDate)
        {
            if (withdrawDate.CompareTo(this.endDate) >= 0)
            {
                base.balance = 0;
                return true;
            }
            return false;
        }
        public override bool AtRisk()
        {
            return base.balance==0;
        }
        // ToString method
        public override string ToString()
        {
            return base.ToString() +
                   " , endDate: "+endDate;
        }
    }
}   