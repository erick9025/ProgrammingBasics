using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingBasics
{
    public class CitibankDebitCard : DebitCard //INHERITANCE
    {
        public DateTime Expiration;
        public string FirstName;
        public string LastName;

        public override void Withdraw(double amount)
        {
            if(amount < 0.01)
            {
                throw new Exception("Withdraw amount should be equal or greater than 0.01");
            }

            base.Withdraw(amount);
            Console.WriteLine($"After withdrawing {amount}, the new balance is: {this.Balance.ToString("C")}");
        }

        public override void Deposit(double amount)
        {
            if (amount < 0.01)
            {
                throw new Exception("Deposit amount should be equal or greater than 0.01");
            }

            base.Deposit(amount);
            Console.WriteLine($"After depositing {amount}, the new balance is: {this.Balance.ToString("C")}");
        }
    }
}

