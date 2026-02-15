using System;
using System.Globalization;

namespace Retangulo {
    internal class DadosRetangulo {
        public double altura;
        public double largura;

        public double CalcularArea() {
            return altura * largura;
        }

        public double CalcularPerimetro() {
             return 2 * (altura + largura);
        }

        public double CalcularDiagonal() {
            return Math.Sqrt(Math.Pow(altura, 2) + Math.Pow(largura, 2));
        }

        public override string ToString() {
            return "AREA: " 
                + CalcularArea().ToString("F2", CultureInfo.InvariantCulture)
                + "\nPERIMETRO: "
                + CalcularPerimetro().ToString("F2", CultureInfo.InvariantCulture)
                + "\nDIAGONAL: "
                + CalcularDiagonal().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
