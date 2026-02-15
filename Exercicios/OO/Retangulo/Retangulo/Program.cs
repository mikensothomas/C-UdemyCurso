using System.Globalization;

namespace Retangulo {
    internal class Program {
        static void Main(string[] args) {

            DadosRetangulo r = new DadosRetangulo();

            Console.Write("Digite a altura: ");
            r.altura = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Digite a largura: ");
            r.largura = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine(r.ToString());
        }
    }
}
