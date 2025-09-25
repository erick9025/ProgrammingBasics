namespace ProgrammingBasics.Financial
{
    public abstract class Card //ABSTRACTION (cannot create an object directly, serves only as a blueprint)
    {
        public double Balance;

        public abstract void Withdraw(double amount); //ABSTRACTION (no implementation, just declare)

        public abstract void Deposit(double amount); //ABSTRACTION (no implementation, just declare)
    }
}
