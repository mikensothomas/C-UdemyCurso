using System.Globalization;
using System.Xml.Linq;

namespace Products.Entities {
    class UsedProduct : Product {
        public DateTime ManufactureDate { get; set; }

        public UsedProduct() { }

        public UsedProduct(DateTime manufactureDAte, string name, double price) : base
            (name, price) {
            ManufactureDate = manufactureDAte;
        }

        public override string PriceTag() {
            return " "
                + Name
                + " (used) "
                + Price.ToString("F2", CultureInfo.InvariantCulture)
                + " (Manufacture date: " 
                + ManufactureDate + " )" 
                ;
        }
    }
}
