using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{


    class InsufficientFundsException : Exception
    {
        public decimal Required { get; }
        public decimal Balance { get; }
        

        public InsufficientFundsException(decimal r, decimal b)
            : base($"Balans kifayet deyil!")
        {
            Required = r;
            Balance = b;
        }   
    }


    internal class BankAccount
    {
        public decimal Balance { get; set; }
        public string AccountNumber { get; set; }

        public BankAccount(string accountNumber, decimal balance)
        {
            AccountNumber = accountNumber;
            Balance = balance;
        }

        public void Money(decimal amount)
        {
            if (amount > Balance)
            {
                throw new InsufficientFundsException(amount, Balance);
            }
            Balance -= amount;
            Console.WriteLine($"Ugurla cixarildi. Cari balans: {Balance}");
        }


    }
}
