using Simple_Banking_System.Models;
using Simple_Banking_System.Service;
using Simple_Banking_System.Interfaces;
namespace Simple_Banking_System
{
    // Application entry point used to test the banking classes.
    public class Program
    {
        // Creates account objects and demonstrates their behavior.
        static void Main(string[] args)
        {
            Console.WriteLine("Entry Point");
            // One service manages all registered accounts.
            BankService bankservice = new BankService();

            
            // Practice: an abstract BankAccount cannot be created directly.
            // BankAccount account1 = new BankAccount(123456789, "Darryll Pajaganas");

            // Practice: a parent-type reference can point to a child object.
            // Parent type  variable       child object
            // A parent reference can point to a derived account object.
            BankAccount account1 = new SavingsAccount(123456789, "Darryll Pajaganas", 0.03m); // Allowed test

            SavingsAccount account2 = new SavingsAccount(123456789, "Darryll Pajaganas", 3);

            #region -- Parent Reference Practice --
            // Practice: both child objects can be stored in BankAccount references.
            //BankAccount savingsAccount1 = new SavingsAccount(123456789, "Darryll Pajaganas", 0.03m);
            //BankAccount checkingAccount1 = new CheckingAccount(123456789, "Darryll Pajaganas", 5000.0m);
            #endregion

            BankAccount savingsAccount1 = new SavingsAccount(123456789, "Darryll Pajaganas", 0.03m);
            BankAccount checkingAccount1 = new CheckingAccount(32134356, "Celeine Pike", 5000.0m);

            // Both derived account types can be stored by BankService.
            bool savingsAdded = bankservice.AddAccount(savingsAccount1);
            bool checkingAdded = bankservice.AddAccount(checkingAccount1);

            decimal depositAmount = 5000m;
            decimal withdrawalAmount = 500m;

            // Practice: register accounts with the BankService.
            //bankservice.AddAccount(account1);
            //bankservice.AddAccount(account2);

            // Practice: deposit, display, and withdraw from one account.
            //account1.Deposit(1000);
            //Console.WriteLine(DisplayAccountInfo.GetAccountInfo(account1));
            //account1.Withdraw(500);
            //Console.WriteLine();

            #region -- Scenario for SavingsAccount Object --
            // Practice: use SavingsAccount members and inherited BankAccount methods.
            //account2.Deposit(depositAmount);
            //Console.WriteLine($"Deposit Amount: {depositAmount}");
            ////Console.WriteLine(account2.Deposit(1000));
            //Console.WriteLine(DisplayAccountInfo.GetAccountInfo(account2));
            //account2.Withdraw(withdrawalAmount);
            //Console.WriteLine($"Withdraw Amount: {withdrawalAmount}");
            //Console.WriteLine(DisplayAccountInfo.GetAccountInfo(account2));
            //Console.WriteLine($"Interest Rate: {account2.InterestRate}");
            #endregion

            // Scenario for SavingsAccount and CheckingAccount

            #region -- Manual Testing --
            // Practice: manually test both account types and their balances.
            //savingsAccount1.Deposit(depositAmount);
            //Console.WriteLine($"Deposit Amount: {depositAmount}");
            //savingsAccount1.Withdraw(withdrawalAmount);
            //Console.WriteLine(DisplayAccountInfo.GetAccountInfo(savingsAccount1));

            //Console.WriteLine(savingsAccount1.OverdraftLimit);
            //checkingAccount1.Deposit(depositAmount);
            //Console.WriteLine($"Deposit Amount: {depositAmount}");
            //checkingAccount1.Withdraw(withdrawalAmount);
            //Console.WriteLine(DisplayAccountInfo.GetAccountInfo(checkingAccount1));


            //Console.WriteLine($"Savings account added: {savingsAdded}");
            //Console.WriteLine($"Checkings account added: {checkingAdded}");

            #endregion

            savingsAccount1.Deposit(depositAmount);
            savingsAccount1.Withdraw(withdrawalAmount);

            // Practice: find and display accounts through BankService.
            //DisplayAccountInfo.DisplayAccountByNumber(bankservice, 123456789);
            //DisplayAccountInfo.DisplayAccountByNumber(bankservice, 32134356);

            #region -- Test Abstract Method Behavior --
            // Practice: call the abstract method through BankAccount references.
            //BankAccount savingTest = new SavingsAccount(101, "Dar", 0.03m);
            //BankAccount checkingTest = new CheckingAccount(102, "Selin", 400);

            //Console.WriteLine("Account Type");
            //Console.WriteLine(savingTest.GetAccountType());
            //Console.WriteLine(checkingTest.GetAccountType());
            #endregion


            #region -- Testing Override : Withdrawal Fee with virtual modifier --
            // Practice: compare the default and overridden withdrawal fees.
            BankAccount withDrawSaving = new SavingsAccount(201, "Celeine", 0.04m);
            BankAccount withDrawCheking = new CheckingAccount(202, "Darryll", 1000m);

            //Console.WriteLine($"Savings Account Withdrawal Fee: {withDrawSaving.GetWithdrawalFee()}"); // 0
            //Console.WriteLine($"Checking Account Withdrawal Fee: {withDrawCheking.GetWithdrawalFee()}");// 15

            #endregion

            #region -- Test Runtime Polymorphism --
            // Practice: let each actual account type provide its own behavior.
            // The same BankAccount reference calls each object's implementation.
            //bankservice.AddAccount(savingsAccount1);
            //bankservice.AddAccount(checkingAccount1);

            //IReadOnlyList<BankAccount> registeredAccounts = bankservice.GetAllAccounts();
            //// The collection can contain SavingsAccount and CheckingAccount objects.
            //foreach (BankAccount account in registeredAccounts)
            //{
            //    Console.WriteLine(account.AccountNumber);
            //    Console.WriteLine(account.GetAccountType());
            //    Console.WriteLine(account.GetWithdrawalFee());
            //}


            Console.WriteLine(account2.InterestRate);
            Console.WriteLine("Withdraw fee: " + withDrawCheking.GetWithdrawalFee());
            Console.WriteLine("Withdraw fee: " + withDrawSaving.GetWithdrawalFee());
            #endregion

            #region -- Interface Polymorphism -- 

            IAccountSummary savingsIAccount = new SavingsAccount(3001, "Darryll", 0.05m);
            IAccountSummary checkingIAccount = new CheckingAccount(3002, "Celeine", 500m);

            //Console.WriteLine(savingsIAccount.GetAccountSummary());
            //Console.WriteLine(checkingIAccount.GetAccountSummary());

            #endregion

            #region -- Multiple Interface References --
            SavingsAccount savingsTest = new SavingsAccount(4001, "Darryll", 0.05m);
            IAccountSummary ref1 = savingsTest;
            ITransaction ref2 = savingsTest;

            Console.WriteLine("Multiple Interface Reference Testing");
            Console.WriteLine(ref2.Deposit(5000m));
            Console.WriteLine(ref2.Withdraw(500));
            Console.WriteLine(ref1.GetAccountSummary());

            #endregion

            #region -- Test Interface Return Type --

            bankservice.AddAccount(savingsTest);

            IAccountSummary? result = bankservice.GetAccountSummaryByNumber(0000);

            Console.WriteLine("=== INTERFACE RETURN TYPE TEST ===");
            if(result != null)
            {

                Console.WriteLine(result.GetAccountSummary()); 
            }
            else
            {
                Console.WriteLine("Account not found!");
            }

            #endregion
        }

    }
}
