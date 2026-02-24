using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Test3
{
    public class BankTransaction
    {
        public double Balance = 0;
        // Method to deposit a specified amount
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount. Deposit failed.");
                return;
            }
            Balance += amount;
            Console.WriteLine($"Deposited {amount:C} in cash. New balance: {Balance:C}");
        }
        // Method to deposit a specified amount using a cheque
        public void Deposit(double amount, int chequeNo)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount. Deposit failed.");
                return;
            }
            if (chequeNo <= 0)
            {
                Console.WriteLine("Invalid cheque number. Deposit failed.");
                return;
            }
            Balance += amount;
            Console.WriteLine($"Deposited {amount:C} using cheque #{chequeNo}. New balance: {Balance:C}");
        }
        // Method to deposit a specified amount using a credit/debit card
        public void Deposit(double amount, string cardNo)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount. Deposit failed.");
                return;
            }

            
        if (string.IsNullOrWhiteSpace(cardNo) || cardNo.Length < 4)
            {
                Console.WriteLine("Invalid card number. Deposit failed.");
                return;
            }
            Balance += amount;
            Console.WriteLine($"Deposited {amount:C} using card ending in {cardNo[^4..]}. New balance:{ Balance: C} ");
        }
        // Display balance
        public void DisplayBalance()
        {
            Console.WriteLine($"Current Balance: {Balance:C}");
        }
        // Main method for demonstration
       
    }
}