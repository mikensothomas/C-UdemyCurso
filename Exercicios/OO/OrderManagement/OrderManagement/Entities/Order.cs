using System.Globalization;

namespace OrderManagement.Entities {
    internal class Order {
        public DateTime Moment { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Orders { get; set; } = new List<OrderItem>();

        public Order() { 
        }

        public Order(DateTime moment, OrderStatus status ) {
            Moment = moment;
            Status = status;
        }

        public void AddItem(OrderItem item) {
            Orders.Add(item);
        }

        public void RemoveItem(OrderItem item) {
            Orders.Remove(item);
        }

        public double Total() {
            double sum = 0;

            foreach (OrderItem item in Orders) {
                sum += item.SubTotal();
            }

            return sum;
        }
    }
}
