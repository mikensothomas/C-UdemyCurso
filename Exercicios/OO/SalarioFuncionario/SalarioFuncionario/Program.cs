//Fazer um programa que leia o número de um funcionário, seu número de horas trabalhadas, o valor que recebe por 
//hora e calcula o salário desse funcionário. A seguir, mostre o número e o salário do funcionário, com duas casas 
//decimais.

using System;
using System.Globalization;

namespace MyApp {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Digite o número do funcionário: ");
            int numeroFuncionario = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Horas trabalhadas: ");
            int horasTrabalhadas = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Valor recebido por horas: ");
            double valorRecebido = Convert.ToDouble(Console.ReadLine()!);

            double salario = horasTrabalhadas * valorRecebido;

            Console.WriteLine($"Number: {numeroFuncionario}");
            Console.WriteLine("Salary: " + salario.ToString("F2", CultureInfo.InvariantCulture));
        }
    }
}