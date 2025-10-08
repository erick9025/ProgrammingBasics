using ProgrammingBasics.Animals;
using ProgrammingBasics.Employee;
using ProgrammingBasics.Financial;

namespace TestBasics
{
    public class Tests
    {
        [Test, Category("Financial")]
        public void Test_DebitCards_AffectBalance()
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

        [Test, Category("Financial")]
        public void Test_BankDebitCards_Polymorphism()
        {
            DebitCard d3 = new BanamexDebitCard(); //POLYMORPHISM you can disguise your card as the parent class (the real object type below is BanamexDebitCard)
            DebitCard d4 = new CitibankDebitCard(); //POLYMORPHISM you can disguise your card as the parent class (the real object type below is CitibankDebitCard)
            CitibankDebitCard d5 = new CitibankDebitCard();

            //POLYMORPHISM both objects (d3 & d4) are declared as DebitCard but they behave differently (change of language)
            d3.Deposit(1550); 
            d4.Deposit(1550);
        }

        [Test, Category("Animals")]
        public void Test_Animals_Polymorphism()
        {
            // Declare 3 animals
            IAnimal animal1;
            IAnimal animal2;
            IAnimal animal3;

            // Each of the 3 animals with be instantiated differently (3 different Classes that IMPLEMENTS IAnimal interface)
            animal1 = new Dog();
            animal2 = new Cat();
            animal3 = new Duck();

            // Make the 3 animals make their sound (EACH ONE WILL HAVE A DIFFERENT ONE)
            animal1.MakeSound();
            animal2.MakeSound();
            animal3.MakeSound();

            // Make the 3 animals move (EACH ONE WILL BEHAVE DIFFERENTLY)
            animal1.Move();
            animal2.Move();
            animal3.Move();

            // Attempt to make each animal do a Cat specific behavior, will give errors, unless you change declaration on lines 41-43 (only possible for 2nd)
            //animal1.FightOnTheRoofs();
            //animal2.FightOnTheRoofs();
            //animal3.FightOnTheRoofs();
        }

        [Test, Category("Financial")]
        public void Test_Banamex_IfElse()
        {
            BanamexDebitCard bnmx1 = new BanamexDebitCard
            {
                FirstName = "Erick",
                LastName = "Jiménez",
                Expiration = new DateTime(2028, 06, 25),
                //Balance = 99524.99 //Encapsulation prevents me from doing this
            };
            bnmx1.Deposit(99524.99);

            BanamexDebitCard bnmx2 = new BanamexDebitCard();
            bnmx2.FirstName = "Jane";
            bnmx2.LastName = "Doe";
            bnmx2.Expiration = new DateTime(2025, 06, 25);

            BanamexDebitCard bnmx3 = new BanamexDebitCard();
            bnmx3.FirstName = "Natalia";
            bnmx3.LastName = "Rodríguez";
            bnmx3.Expiration = DateTime.Today.AddDays(40);

            bnmx1.PrintCardDetails();
            bnmx2.PrintCardDetails();
            bnmx3.PrintCardDetails();

        }

        [Test, Category("Company")]
        public void Test_Employees()
        {
            BanamexDebitCard bnmx1 = new BanamexDebitCard
            {
                FirstName = "Erick",
                LastName = "Jiménez",
                Expiration = new DateTime(2028, 06, 25),
            };

            Employee e1 = new Employee("Erick", "Jiménez", new DateTime(2017, 11, 19)); //November
            Employee e2 = new Employee("Luis", "Osuna", new DateTime(2016, 2, 10)); //February
            Employee e3 = new Employee("Stepfanie", "García", new DateTime(2015, 6, 30)); //June
            
            e1.PrintHiringDetails();
            e2.PrintHiringDetails();
            e3.PrintHiringDetails();

            Console.WriteLine();

            // Assign EMPLOYE 1 with the debit card created
            e1.PayrollCard = bnmx1;
            e1.PayrollCard.PrintCardDetails();
        }
    }
}