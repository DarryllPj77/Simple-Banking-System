namespace Simple_Banking_System.Models
{
    // Checking account inherits common behavior and customizes fees.
    public class CheckingAccount : BankAccount
    {
        #region
        // Stores the extra amount available through overdraft.
        public decimal OverdraftLimit { get; private set; }
        #endregion


        #region -- Methods --
        // Initializes checking account data and the inherited account data.
        public CheckingAccount(int accountNumber, string ownerName, decimal overdraftLimit)
            : base(accountNumber, ownerName)
        {
            this.OverdraftLimit = overdraftLimit;
        }

        // Provides the account type required by BankAccount.
        public override string GetAccountType()
        {
            return "Checking Account";
        }

        // Overrides the default fee for checking accounts.
        public override decimal GetWithdrawalFee()
        {
            return 15m;
        }

        #endregion

        #region -- Implement the Interface Contracts -- 

        public override string GetAccountSummary()
        {
            return $"Account Type: {GetAccountType()}\n" +
                   $"Account Number: {AccountNumber} \n" +
                   $"Owner Name: {OwnerName}\n" +
                   $"Balance: {Balance:C}\n" +
                   $"Overdraft Limit: {OverdraftLimit:C}\n";

            //throw new NotImplementedException();
        }


        #endregion


    }
}
