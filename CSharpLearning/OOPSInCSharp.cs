

using System;

namespace BankSystem
{
    // Abstracting common ATM functionalities
    public abstract class ATM
    {
        public abstract void Deposit(decimal amount);
        public abstract void Withdraw(decimal amount);
        public abstract void ShowBalance();
    }

    // Encapsulation: Hiding account details and securing data
    public class Account : ATM
    {
        // Private fields: Encapsulation
        private decimal _balance;
        private string _accountNumber;

        public Account(string accountNumber, decimal initialBalance)
        {
            _accountNumber = accountNumber;
            _balance = initialBalance;
        }

        // Overriding abstract methods
        public override void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid deposit amount.");
                return;
            }

            _balance += amount;
            Console.WriteLine($"Successfully deposited {amount:C}. Updated balance is {_balance:C}.");
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid withdrawal amount.");
                return;
            }

            if (amount > _balance)
            {
                Console.WriteLine("Insufficient funds.");
                return;
            }

            _balance -= amount;
            Console.WriteLine($"Successfully withdrew {amount:C}. Remaining balance is {_balance:C}.");
        }

        public override void ShowBalance()
        {
            // Encapsulation: Securely displaying balance
            Console.WriteLine($"Your current balance is {_balance:C}.");
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            // Creating an account
            Account account = new Account("1234567890", 1000m);

            // Using ATM functionalities (Abstraction)
            account.ShowBalance();
            account.Deposit(500);
            account.Withdraw(300);
            account.Withdraw(1500); // Should trigger "Insufficient funds"
            account.ShowBalance();
        }
    }
}

//using System;

//namespace CSharpLearning
//{
//    class OOPSInCSharp
//    {


//        static void Main()
//        {
//            //OOPS concepts in C# - Object Oriented Programming Structure
//            //1-Inheritance - 
//            //2-Polymorphism -
//            //3-Abstraction -
//            //4-Encapsulation -

//            //2-Polymorphism :-
//            //A- Compile time polymorphism,Early,Static Binding - Method Overloading - Console.WriteLine();
//            //B- Run time polymorphism, Late, Dynamic Bining - Method Overriding - abstract method and virtual method


//        }
//    }
//}
