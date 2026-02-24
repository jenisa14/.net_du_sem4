using System.ComponentModel.DataAnnotations;

namespace Test3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter case number which you want to dispay:");
            int i = int.Parse(Console.ReadLine());

            switch (i)
            {

                case 1:
                    Product p1 = new Product("mo1", "mobail", 1000000);
                    p1.DisplayProductDetails();

                    break;

                case 2:

                    Car c1 = new Car();
                    c1.start();
                    c1.stop();
                    break;

                case 3:
                    BankTransaction transaction = new BankTransaction();
                    // Deposit in cash
                    transaction.Deposit(500);
                    transaction.DisplayBalance();
                    // Deposit using a cheque
                    transaction.Deposit(1000, 12345);
                    transaction.DisplayBalance();
                    // Deposit using a credit card
                    transaction.Deposit(1500, "1234567890123456");
                    transaction.DisplayBalance();
                    break;

                case 4:
                    Student s1= new Student();
                    s1.displaydict();
                    break;

                case 5:
                    MatrixDiagonalSum m1=new MatrixDiagonalSum();
                    m1.display();
                    break;

                default:
                    Console.WriteLine("case is not match!!");

                    break;
            }
        }
    }
}
