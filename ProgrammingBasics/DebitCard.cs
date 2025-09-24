using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingBasics
{
    public class DebitCard : Card //INHERITANCE
    {
        public new double Balance { get; private set; } //ENCAPSULATION (balance can be read (GET) from anywhere, but can be updated (SET) only here on this class)

        public override void Withdraw(double amount)
        {
            Balance = Balance - amount;
        }

        public override void Deposit(double amount)
        {
            this.Balance = this.Balance + amount;
        }
    }
}
