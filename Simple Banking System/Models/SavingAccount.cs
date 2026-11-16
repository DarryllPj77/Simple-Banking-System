namespace Simple_Banking_System.Models
{
    // Savings account inherits the common BankAccount behavior.
    public class SavingsAccount : BankAccount // inherit from BankAccount
    {
        #region -- Property --
        // Stores the interest rate specific to savings accounts.
        public decimal InterestRate { get; private set; } = 0m;
        #endregion

        #region -- Constructor --
        // Inheriting the constructor of the parent class
        public SavingsAccount(int accountNumber, string ownerName, decimal interestRate) 
            : base(accountNumber, ownerName)
        {
            this.InterestRate = interestRate;
        }
        #endregion

        #region -- Methods --
        // Demonstrates access to a protected member from the base class.
        public void TestAccess()
        {
            Console.WriteLine(_testValue);
        }

        // Provides the account type required by BankAccount.
        public override string GetAccountType()
        {
            return "Savings Account";
        }




        #endregion
    }
}
