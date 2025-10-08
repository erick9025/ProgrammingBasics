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

        public void PrintCardDetails()
        {
            TimeSpan timeDifference = this.Expiration - DateTime.Today;
            int daysToExpire = timeDifference.Days;

            Console.WriteLine("******* INFORMACIÓN DE LA TARJETA *******");
            Console.WriteLine("... Saldo: " + Balance);
            Console.WriteLine("... Nombre: " + FirstName);
            Console.WriteLine("... Apellido: " + LastName);
            Console.WriteLine("... Fecha de expiración: " + Expiration.ToString("yyyy/MM/dd"));

            if(daysToExpire <= 0)
            {
                Console.WriteLine("Tu tarjeta está EXPIRADA. Llama al 1-800-5500-1234 para solicitar un plástico nuevo.");
            }
            else if (daysToExpire <= 60)
            {
                Console.WriteLine("Tu tarjeta expirará pronto.");
            }
            else
            {
                Console.WriteLine("Que tengas buen día!");
            }

            Console.WriteLine("*****************************************");
            Console.WriteLine("");
        }
    }
}

