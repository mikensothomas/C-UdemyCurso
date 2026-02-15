using System.Globalization;

namespace ContaBancaria {
    public class DadosContaBancaria {

        public int Numero { get; private set; }
        public string? Nome { get; set; }
        public double SaldoInicial { get; set; }

        public DadosContaBancaria(int numero, string? nome) {
            Numero = numero;
            Nome = nome;
        }

        public DadosContaBancaria(double saldoInicial, int numero, string nome) : this(numero, nome) {
            SaldoInicial = saldoInicial;
        }

        public void Deposito(double valorDeposito) {
            SaldoInicial += valorDeposito;
        }

        public void Saque(double valorSaque) {
            SaldoInicial -= valorSaque + 5.0;
        }

        public override string ToString() {
            return "Conta "
                    + Numero
                    + ", Titular: "
                    + Nome
                    + ", Saldo: $ "
                    + SaldoInicial.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
