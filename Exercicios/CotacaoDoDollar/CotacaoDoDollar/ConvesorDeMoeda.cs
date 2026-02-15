using System.Globalization;

namespace CotacaoDoDollar {
    public class ConvesorDeMoeda {
        public double CotacaoDollar;
        public double ValorAComprar;
        public double CalculaValorAPagar() {

            double valorAPagar = CotacaoDollar * ValorAComprar;
            double valorComIOF = valorAPagar * 0.06;
            double valorAtualizadoComIof = valorAPagar + valorComIOF;

            return valorAtualizadoComIof;
        }

        public override string ToString() {
            return "O valor a ser pago em reais: "
                + CalculaValorAPagar().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
