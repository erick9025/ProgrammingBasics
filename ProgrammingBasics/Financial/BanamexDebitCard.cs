using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingBasics.Financial
{
    public class BanamexDebitCard : DebitCard //INHERITANCE
    {
        public DateTime Expiration;
        public string FirstName;
        public string LastName;

        public override void Withdraw(double amount)
        {
            if(amount < 0.01)
            {
                throw new Exception("El monto a retirar debe ser al menos 0.01");
            }

            base.Withdraw(amount);
            Console.WriteLine($"Después de retirar {amount}, el nuevo balance is: {Balance.ToString("C").Replace("$", "")} MXN");
        }

        public override void Deposit(double amount)
        {
            if (amount < 0.01)
            {
                throw new Exception("El monto a depositar debe ser al menos 0.01");
            }

            base.Deposit(amount);
            Console.WriteLine($"Después de depositar {amount}, el nuevo balance is: {Balance.ToString("C").Replace("$", "")} MXN");
        }
    }
}

