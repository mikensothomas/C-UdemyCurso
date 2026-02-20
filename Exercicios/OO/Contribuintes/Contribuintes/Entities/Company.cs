namespace Contribuintes.Entities {
    class Company : TaxPayer {
        public int NumberOfEmployee { get; set; }

        public Company() { }

        public Company(string name, double anualIncome, int numberOfEmployee) :
            base (name, anualIncome){
            NumberOfEmployee = numberOfEmployee;
        }

        public override double Tax() {

            double taxes = 0.0;

            if (NumberOfEmployee > 10) {
                taxes = AnualIncome * 0.14;
            } else {
                taxes = AnualIncome * 0.16;
            }


            return taxes;
        }
    }
}
