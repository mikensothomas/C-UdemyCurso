using OrderManagement.Entities;
using System.Globalization;

namespace OrderManagement {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Enter cliente data: ");

            Console.Write("Name: ");
            string name = Console.ReadLine()!;

            Console.Write("Email: ");
            string email = Console.ReadLine()!;

            Console.Write("Birthdate (DD/MM/YYYY): ");
            DateTime birthdate = DateTime.Parse(Console.ReadLine()!);
            Client client = new Client(name, email, birthdate);

            Console.Write("Status: ");
            OrderStatus status = Enum.Parse<OrderStatus>(Console.ReadLine()!);
            

            Console.Write("How many items to this order? ");
            int n = int.Parse(Console.ReadLine()!);

            Order order = new Order(DateTime.Now, status);

            for (int i = 1; i <= n; i++) {
                Console.WriteLine($"Enter #{i} item data: ");
                Console.Write("Product name: ");
                string productName = Console.ReadLine()!;

                Console.Write("Product price: ");
                double price = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

                Console.Write("Quantity: ");
                int quantity = int.Parse(Console.ReadLine()!);

                Product product = new Product(productName, price);

                OrderItem item = new OrderItem(quantity, product.Price, product);

                order.AddItem(item);
            }

            Console.WriteLine("ORDER SUMMARY: ");
            Console.WriteLine("Order moment: " + order.Moment);
            Console.WriteLine("Order status: " + order.Status);
            Console.WriteLine("Cliente: " 
                + client.Name + " "
                + (client.BirthDay) + " - "
                + client.Email
            );
            Console.WriteLine("Order items: ");

            foreach (OrderItem item in order.Orders) {
                Console.WriteLine("" + item.Product.Name +
                    " Quantity: " + item.Quantity +
                    " Subtotal: " + item.SubTotal().ToString("F2", CultureInfo.InvariantCulture)
                 );
            }

            Console.Write("Total price: " + order.Total().ToString("F2", CultureInfo.InvariantCulture));
        }
    }
}
