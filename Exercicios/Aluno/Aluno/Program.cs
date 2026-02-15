using System.Globalization;

namespace Aluno {
    internal class Program {
        static void Main(string[] args) {

            DadosDoAluno a = new DadosDoAluno();

            Console.Write("Digite o nome do aluno: ");
            a.Nome = Console.ReadLine();

            Console.Write("Primeira nota: ");
            a.Nota1 = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Segunda nota: ");
            a.Nota2 = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Terceira nota: ");
            a.Nota3 = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine(a.ToString());
        }
    }
}
