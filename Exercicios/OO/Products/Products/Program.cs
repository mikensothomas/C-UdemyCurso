using Products.Entities;
using System.Globalization;

namespace Products {
    internal class Program {
        static void Main(string[] args) {
            Console.Write("Enter the number of products: ");
            int n = int.Parse(Console.ReadLine()!);

            List<Product> list = new List<Product>();

            for (int i = 1; i <= n; i++) {
                Console.WriteLine($"Product #{i} data: ");
                Console.Write("Common, used or imported (c/u/i)? ");
                char choose = char.Parse(Console.ReadLine()!); 

                if (choose == 'c' || choose == 'C') {
                    Console.Write("Name: ");
                    string name = Console.ReadLine()!;
                    Console.Write("Price: ");
                    double price = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                    list.Add(new CommonProduct(name, price));
                } else if (choose == 'u' || choose == 'U') {
                    Console.Write("Name: ");
                    string name = Console.ReadLine()!;
                    Console.Write("Price: ");
                    double price = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.Write("Manufacture date (DD/MM/YYYY): ");
                    DateTime manufactureDate = DateTime.Parse(Console.ReadLine()!);
                    list.Add(new UsedProduct(manufactureDate, name, price));
                } else {
                    Console.Write("Name: ");
                    string name = Console.ReadLine()!;
                    Console.Write("Price: ");
                    double price = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.Write("Customs fee: ");
                    double customsFee = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                    list.Add(new ImportedProduct(customsFee, name, price));
                }
            }

            Console.WriteLine("PRICE TAGS: ");

            foreach (Product prod in list) {
                Console.WriteLine(prod.PriceTag());
            }
        }
    }
}
