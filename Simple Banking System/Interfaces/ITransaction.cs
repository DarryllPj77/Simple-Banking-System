namespace Simple_Banking_System.Interfaces
{
    public interface ITransaction
    {
        bool Deposit(decimal amount);
        bool Withdraw(decimal amount);
    }
}
