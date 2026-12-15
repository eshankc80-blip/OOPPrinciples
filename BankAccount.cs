using System.Runtime.CompilerServices;
using System.Threading.Tasks.Dataflow;

namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private string accountNumber; private double balance;
        private string accountNumber;
        private double balance;
        // TODO 2: constructor taking accountNumber and opening balance (validate balance)
        public BankAccount(string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;
            if (openingBalance <= 0)
            {
                Console.WriteLine("Opening balance must be positive. Setting balance to 0.");
                balance = 0; ;
            }
            else
            {
                balance = openingBalance;
            }
        }
        // TODO 3: public string AccountNumber { get; }
        public string AccountNumber
        {
            get
            {
                return accountNumber;
            }
        }
        // TODO 4: public double Balance { get; private set; } with validation in set
        public double Balance
        {
            get
            {
                return balance;
            }
            private set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Rejected: balance cannot be negative or zero.");
                }
                else
                {
                    balance = value;
                }
            }
        }

        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit Rejected! Deposit amount must be positive");
                return;
            }
            else
            {
                balance += amount;
                Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal rejected! Amount must be positive");
                return;
            }
            if (amount > balance)
            {
                Console.WriteLine("Withdrawn Rejected! You don't have sufficient balance");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn {amount:C}. New balance: {balance:C}");
            }

        }
    }
}