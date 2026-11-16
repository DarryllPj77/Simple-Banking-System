using Simple_Banking_System.Models;

namespace Simple_Banking_System.Service
{
    // Manages the collection of registered bank accounts.
    public class BankService
    {
        // Keeps account storage private and controlled by service methods.
        private List<BankAccount> _accounts = new List<BankAccount>();

        // Adds an account only when its account number is not already registered.
        public bool AddAccount(BankAccount account)
        {
            BankAccount? existingAccount = GetAccountByNumber(account.AccountNumber);

            // Prevent duplicate account numbers
            if (existingAccount is not null)
            {
                return false;
            }

            _accounts.Add(account);
            return true;
        }

        // Finds an account by number or returns null when no match exists.
        public BankAccount? GetAccountByNumber(int accountNumber)
        {
            foreach (BankAccount account in _accounts)
            {
                if (account.AccountNumber == accountNumber)
                {
                    return account;
                }
            }

            return null;
        }

        // Returns accounts for reading without exposing the editable list.
        public IReadOnlyList<BankAccount> GetAllAccounts()
        {
            return _accounts.AsReadOnly();
        }
        
    }
}