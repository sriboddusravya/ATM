using System;
namespace AtmProject
{
    class program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer();
            customer.deposit(1000);

            Console.WriteLine($"Current Balance: {customer.Balance}");
            customer.withdraw(200);
            Console.WriteLine($"Current Balance: {customer.Balance}");
            customer.fundTransfer(12345, 300);
            Console.WriteLine($"Current Balance: {customer.Balance}");
        }
    }
        public interface ICustomer
    {
        double Balance { get; set; }
        bool deposit(double amount);
        bool withdraw(double amount);
        bool fundTransfer(int destid, double amount);
    }
    public class Customer : ICustomer
    {
        public double Balance { get; set; }
        public bool deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                return true;
            }
            return false;
        }
        public bool withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
        public bool fundTransfer(int destid, double amount)
        {
            // For simplicity, we will just simulate a fund transfer
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Transferred {amount} to account {destid}");
                return true;
            }
            return false;
        }
    }
}