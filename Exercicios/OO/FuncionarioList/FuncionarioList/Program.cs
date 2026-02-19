using System.Collections.Generic;
using System.Globalization;

namespace FuncionarioList {
    internal class Program {
        static void Main(string[] args) {
            List<Funcionario> employee = new List<Funcionario>();

            Console.Write("How many employees will be registered? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++) {
                Console.WriteLine($"Emplyoee #{i}:");
                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string name = (Console.ReadLine());
                Console.Write("Salary: ");
                double salary = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                employee.Add(new Funcionario(id, name, salary));
                Console.WriteLine();
            }

            Console.WriteLine("Enter the employee id that will have salary increase: ");
            int idEmployee = int.Parse(Console.ReadLine());

            Funcionario idFind = employee.Find(x => x.Id == idEmployee);

            if (idFind != null) {
                Console.Write("Enterthe percentage: ");
                double percentage = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                idFind.IncreaseSalary(percentage);
            } else {
                Console.Write("This id does not exist!");
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("Updatedlistofemployees: ");
            foreach (Funcionario emp in employee) {
                Console.WriteLine(emp);
            }
        }
    }
}