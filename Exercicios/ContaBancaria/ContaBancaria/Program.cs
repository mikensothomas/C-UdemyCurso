using System.Globalization;

namespace ContaBancaria {
    internal class Program {
        static void Main(string[] args) {

            DadosContaBancaria conta;

            Console.Write("Entre o número da conta: ");
            int numero = int.Parse(Console.ReadLine()!);

            Console.Write("Entre o titular da conta: ");
            string? nome = Console.ReadLine();

            Console.Write("Haverá depósito inicial (s/n): ");
            char resposta = char.Parse(Console.ReadLine()!);

            if (resposta == 's' || resposta == 'S') {
                Console.Write("Entre o valor de depósito inicial: ");
                double depositiInicial = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
                conta = new DadosContaBancaria(depositiInicial, numero, nome!);
            } else {
                conta = new DadosContaBancaria(numero, nome);
            }

            Console.WriteLine();
            Console.WriteLine("Dados da conta: ");
            Console.WriteLine(conta.ToString());

            Console.WriteLine();
            Console.Write("Entre o valor para depósito: ");
            double deposito = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
            conta.Deposito(deposito);
            Console.WriteLine("Dados atualizados: ");
            Console.WriteLine(conta.ToString());

            Console.WriteLine();
            Console.Write("Entre o valor para saque: ");
            double saque = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
            conta.Saque(saque);
            Console.WriteLine("Dados atualizados: ");
            Console.WriteLine(conta.ToString());
        }
    }
}
