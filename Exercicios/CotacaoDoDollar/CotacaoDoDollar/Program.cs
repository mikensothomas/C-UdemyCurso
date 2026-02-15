using System.Globalization;

namespace CotacaoDoDollar {
    internal class Program {
        static void Main(string[] args) {

            ConvesorDeMoeda dollar = new ConvesorDeMoeda();

            Console.Write("Qual é a contacão do dollar? ");
            dollar.CotacaoDollar = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Quantos dollares você vai comprar? ");
            dollar.ValorAComprar = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine(dollar.ToString());
        }
    }
}
