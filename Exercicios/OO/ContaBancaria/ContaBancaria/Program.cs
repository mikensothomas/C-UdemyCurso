using ContaBancaria.Entities;
using ContaBancaria.Entities.Exceptions;
using System.Globalization;

namespace ContaBancaria {
    internal class Program {
        static void Main(string[] args) {

            Console.WriteLine("Enter account data");
            Console.Write("Number: ");
            int numberAcount = int.Parse(Console.ReadLine()!);
            Console.Write("Holder: ");
            string name = Console.ReadLine()!;
            Console.Write("Incicial balance: ");
            double balance = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Withdraw limit: ");
            double limit = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Conta c = new Conta(numberAcount, name, balance, limit);

            Console.Write("Enter amount for withdraw: ");
            try {
                double withdraw = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                c.WithDraw(withdraw);
                Console.Write("New Balance: " + c.Balance.ToString("F2", CultureInfo.InvariantCulture));
            } catch (FormatException e) {
                Console.WriteLine("Error in format: " + e.Message);
            } catch (DomainExceptions e) {
                Console.WriteLine("Error in reservation: " + e.Message);
            } catch (Exception e) {
                Console.WriteLine("Unexpected error: " + e.Message);
            }
        }
    }
}
