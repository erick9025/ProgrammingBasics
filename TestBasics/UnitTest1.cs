using ProgrammingBasics;

namespace TestBasics
{
    public class Tests
    {
        [Test]
        public void Test_DebitCards()
        {
            //Card c1 = new Card(); // If uncommented throws error due to ABSTRACTION
            DebitCard d1 = new DebitCard();

            Console.WriteLine("Balance after creating card: " + d1.Balance);

            d1.Deposit(99);
            Console.WriteLine("Balance after depositing: " + d1.Balance);

            d1.Withdraw(25);
            Console.WriteLine("Balance after withdrawing: " + d1.Balance);

            //d1.Balance = 9876; //If uncommented throws error due to ENCAPSULATION. It prevents me from directly updating the new value (only possible tru deposit & withdraw methods)
        }

        [Test]
        public void Test_BankDebitCards()
        {
            DebitCard d3 = new BanamexDebitCard(); //POLYMORPHISM you can disguise your card as the parent class
            DebitCard d4 = new CitibankDebitCard(); //POLYMORPHISM you can disguise your card as the parent class
            CitibankDebitCard d5 = new CitibankDebitCard();

            d3.Deposit(1550); //POLYMORPHISM both objects (d3 & d4) are declared as DebitCard but they behave differently (change of language)
            d4.Deposit(1550); //POLYMORPHISM both objects (d3 & d4) are declared as DebitCard but they behave differently (change of language)
        }
    }
}