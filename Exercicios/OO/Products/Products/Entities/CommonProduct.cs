using System.Globalization;

namespace Products.Entities {
    class CommonProduct : Product {
        
        public CommonProduct() { }

        public CommonProduct(string name, double price) : base
            (name, price) {
        }

        public override string PriceTag() {
            return " "
                + Name
                + " $ "
                + Price.ToString("F2", CultureInfo.InvariantCulture)
                ;
        }
    }
}
