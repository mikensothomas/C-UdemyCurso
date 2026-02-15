using System.Globalization;

namespace Funcionario {
    internal class DadosFuncionario {
        public string? Nome;
        public double SalarioBruto;
        public double Imposto;

        public void AumentarSalario(double porcentagem) {
            double valorPorcentagem = SalarioBruto * porcentagem / 100.0;
            SalarioBruto += valorPorcentagem;
        }
        public override string ToString() {
            return "Funcionário: "
                + Nome
                + ","
                + " "
                + "$"
                + " "
                + (SalarioBruto - Imposto).ToString("F2", CultureInfo.InvariantCulture)
                ;
        }
    }
}
