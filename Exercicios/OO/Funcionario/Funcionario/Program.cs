using System.Globalization;

namespace Funcionario {
    internal class Program {
        static void Main(string[] args) {

            DadosFuncionario f = new DadosFuncionario();

            Console.Write("Digite o nome: ");
            f.Nome = Console.ReadLine();

            Console.Write("Digite o salário bruto: ");
            f.SalarioBruto = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Digite o imposto: ");
            f.Imposto = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine(f.ToString());

            Console.WriteLine();

            Console.Write("Adicionar aumento: ");
            double porcentagem = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
            f.AumentarSalario(porcentagem);

            Console.WriteLine("Dados atualizados");
            Console.WriteLine(f.ToString());
        }
    }
}
