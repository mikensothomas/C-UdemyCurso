namespace Contribuintes.Entities {
    class Individual : TaxPayer {
        public double HealthExpenditures { get; set; }

        public Individual() { }

        public Individual(string name, double anualIncome, double healthExpenditures) :
            base(name, anualIncome) {
            HealthExpenditures = healthExpenditures;
        }

        public override double Tax() {

            double taxes = 0.0;

            if (AnualIncome < 20000.0) {
                taxes = AnualIncome * 0.15;
            } else if (AnualIncome >= 20000.0) {
                taxes = AnualIncome * 0.25;
            }

            taxes -= HealthExpenditures * 0.5;

            return taxes;
        }
    }
}
