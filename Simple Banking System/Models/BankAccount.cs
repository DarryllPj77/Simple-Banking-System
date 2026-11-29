using Simple_Banking_System.Interfaces;

namespace Simple_Banking_System.Models
{
    // Abstract base class shared by all account types.
    public abstract class BankAccount : IAccountSummary, ITransaction
    {
        #region -- Field --
        protected int _testValue = 100;

        #endregion

        #region -- Properties --
        // Account data can be read publicly but changed only inside this class.
        public int AccountNumber { get; private set; } = 0;
        public string OwnerName { get; private set; } = "";
        public decimal Balance { get; private set; } = 0m;
        #endregion

        #region -- Constructors --
        // Initializes the common account information.
        public BankAccount(int accountnumber, string ownername)
        {
            this.AccountNumber = accountnumber;
            this.OwnerName = ownername;
        }
        #endregion

        #region -- Methods --
        // Adds a valid amount to the account balance.
        public bool Deposit(decimal amount)
        {
            if(amount <= 0)
            {
                return false;
            }

            Balance += amount;
            return true;
        }

        // Removes a valid amount when enough balance is available.
        public virtual bool Withdraw(decimal amount)
        {
            if(amount <= 0)
            {
                return false;
            }

            if(Balance >= amount)
            {
                Balance -= amount;
                return true;
            }

            return false;
        }

        // Each derived account must provide its own account type.
        public abstract string GetAccountType();

        // Provides the default withdrawal fee for an account.
        public virtual decimal GetWithdrawalFee()
        {
            return 0m;
        }

        #endregion

        #region -- Implementation of Interface

        public abstract string GetAccountSummary();

        #endregion
    }
}
