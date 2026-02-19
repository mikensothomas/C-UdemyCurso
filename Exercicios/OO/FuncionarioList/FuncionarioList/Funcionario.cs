using System.Globalization;

namespace FuncionarioList {
    public class Funcionario {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; private set; }

        public Funcionario(int id, string name, double salary) {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public void IncreaseSalary(double percentage) {
            double increase = (Salary * percentage) / 100.0;
            Salary += increase;
        }

        public override string ToString() {
            return Id
                    + ", "
                    + Name
                    + ", "
                    + Salary.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}

//Updatedlistofemployees:
//333, Maria Brown, 4000.00
//536, Alex Grey, 3000.00
