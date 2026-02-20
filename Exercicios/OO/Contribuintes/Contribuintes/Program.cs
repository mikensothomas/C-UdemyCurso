using Contribuintes.Entities;
using System.Globalization;

namespace Contribuintes {
    internal class Program {
        static void Main(string[] args) {

            List<TaxPayer> list = new List<TaxPayer>();

            Console.Write("Enter the number of tax payers: ");
            int n = int.Parse(Console.ReadLine()!);

            for (int i = 1; i <= n; i++) {
                Console.WriteLine($"Tax payer #{i} data: ");
                Console.Write("Individual or company (i/c)? ");
                char personType = char.Parse(Console.ReadLine()!);

                if (personType == 'i' || personType == 'I') {
                    Console.Write("Name: ");
                    string name = Console.ReadLine()!;
                    Console.Write("Anual income: ");
                    double income = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.Write("Health expenditures: ");
                    double health = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                    list.Add(new Individual(name, income, health));
                    
                } else {
                    Console.Write("Name: ");
                    string name = Console.ReadLine()!;
                    Console.Write("Anual income: ");
                    double income = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.Write("Number of employees: ");
                    int employee = int.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
                    list.Add(new Company(name, income, employee));
                }
            }

            double totalTax = 0.0;

            Console.WriteLine("TAXES PAID: ");
            foreach (TaxPayer payer in list) {
                Console.WriteLine("" + payer.Name + ": $ " + " " + payer.Tax().ToString("F2", CultureInfo.InvariantCulture));
                totalTax += payer.Tax();

                Console.WriteLine();

                Console.WriteLine("Total Taxe: $ " + totalTax.ToString("F2", CultureInfo.InvariantCulture));
            }
        }
    }
}
