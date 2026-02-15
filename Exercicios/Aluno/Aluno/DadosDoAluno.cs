using System.Globalization;

namespace Aluno {
    internal class DadosDoAluno {
        public string? Nome;
        public double Nota1;
        public double Nota2;
        public double Nota3;

        public double CalcularNotaFinal() {

            double media1, media2, media3, mediaTotal, mediaFalta;

            media1 = Nota1 * 0.30;
            media2 = Nota2 * 0.35;
            media3 = Nota3 * 0.35;

            mediaTotal = media1 + media2 + media3;

            if (mediaTotal >= 60) {
                Console.WriteLine("Aprovado");
            } else {
                Console.WriteLine("Reprovado");
                mediaFalta = 60.0 - mediaTotal;
                Console.WriteLine($"Faltam {mediaFalta.ToString("F2")} pontos para ser aprovado");
            }
            return mediaTotal;
        }

        public override string ToString() {
            return "Nota final: "
                + CalcularNotaFinal().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
