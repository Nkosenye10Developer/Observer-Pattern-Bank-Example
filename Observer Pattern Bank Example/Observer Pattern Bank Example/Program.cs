using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Pattern_Bank_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ConcreteBank bank = new ConcreteBank();

            Account account1 = new Account("John Doe");
            Account account2 = new Account("Jane Doe");

            bank.Attach(account1);
            bank.Attach(account2);

            bank.PerformTransaction(1000.0);

            account1.DisplayBalance();
            account2.DisplayBalance();

            bank.PerformTransaction(-500.0);

            account1.DisplayBalance();
            account2.DisplayBalance();

            bank.Detach(account2);

            bank.PerformTransaction(200.0);

            account1.DisplayBalance();
            account2.DisplayBalance(); // This account is detached and won't receive update

            Console.ReadLine();
        }

        // Observer interface(ObserverBase)
        public interface IObserver
        {
            void Update(string transactionDetails);
        }

        // Subject abstract class
        public abstract class Bank
        {
            private List<IObserver> accounts = new List<IObserver>();

            public void Attach(IObserver account)
            {
                accounts.Add(account);
            }

            public void Detach(IObserver account)
            {
                accounts.Remove(account);
            }

            public void Notify(string transactionDetails)
            {
                foreach (var account in accounts)
                {
                    account.Update(transactionDetails);
                }
            }

            public abstract void PerformTransaction(double amount);
        }

        // ConcreteSubject class
        public class ConcreteBank : Bank
        {
            private double balance;

            public double Balance
            {
                get { return balance; }
            }

            public override void PerformTransaction(double amount)
            {
                balance += amount;
                Notify($"Transaction: +{amount:C}, New Balance: {Balance:C}");
            }
        }

        // ConcreteObserver class
        public class Account : IObserver
        {
            private string accountHolder;
            private double accountBalance;

            public Account(string accountHolder)
            {
                this.accountHolder = accountHolder;
            }

            public void Update(string transactionDetails)
            {
                Console.WriteLine($"{accountHolder}'s account received an update: {transactionDetails}");
            }

            public void DisplayBalance()
            {
                Console.WriteLine($"{accountHolder}'s current balance: {accountBalance:C}");
            }

            public void UpdateBalance(double newBalance)
            {
                accountBalance = newBalance;
            }
        }
    }
}
