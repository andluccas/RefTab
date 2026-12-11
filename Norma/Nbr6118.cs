using System.Globalization;

namespace RefTab.Norma
{
    /// <summary>
    /// Expressões da ABNT NBR 6118:2026 usadas pelas tabelas e calculadoras.
    /// Unidades: MPa, mm (salvo indicação em contrário).
    /// </summary>
    public static class Nbr6118
    {
        public static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

        public const double GammaC = 1.4;   // Tabela 12.1 – combinações normais
        public const double GammaS = 1.15;  // Tabela 12.1 – combinações normais
        public const double Es = 210_000;   // 8.3.5 (MPa)
        public const double SteelDensity = 7850; // 8.3.3 (kg/m3)

        /// <summary>Classes de resistência abrangidas pela norma (8.2.1): C20 a C90.</summary>
        public static readonly int[] ConcreteClasses = { 20, 25, 30, 35, 40, 45, 50, 55, 60, 65, 70, 75, 80, 85, 90 };

        /// <summary>Bitolas comerciais (NBR 7480): fio CA-60 4,2 e 5,0 mm e barras.</summary>
        public static readonly double[] Bars = { 4.2, 5, 6.3, 8, 10, 12.5, 16, 20, 22, 25, 32, 40 };

        // ---------------------------------------------------------------- 8.2.5 Resistência à tração
        public static double Fctm(double fck) =>
            fck <= 50 ? 0.3 * Math.Pow(fck, 2.0 / 3.0) : 2.12 * Math.Log(1 + 0.1 * (fck + 8));

        public static double FctkInf(double fck) => 0.7 * Fctm(fck);
        public static double FctkSup(double fck) => 1.3 * Fctm(fck);
        public static double Fctd(double fck, double gammaC = GammaC) => FctkInf(fck) / gammaC;
        public static double Fcd(double fck, double gammaC = GammaC) => fck / gammaC;

        // ---------------------------------------------------------------- 8.2.8 Módulo de elasticidade
        public static double Eci(double fck, double alphaE = 1.0) =>
            fck <= 50
                ? alphaE * 5600 * Math.Sqrt(fck)
                : 21.5e3 * alphaE * Math.Pow(fck / 10 + 1.25, 1.0 / 3.0);

        public static double AlphaI(double fck) => Math.Min(0.8 + 0.2 * fck / 80, 1.0);
        public static double Ecs(double fck, double alphaE = 1.0) => AlphaI(fck) * Eci(fck, alphaE);
        public static double Gc(double fck, double alphaE = 1.0) => Ecs(fck, alphaE) / 2.4; // 8.2.9

        // ---------------------------------------------------------------- 8.2.10.1 Diagrama parábola-retângulo
        public static double EtaC(double fck) => fck <= 40 ? 1.0 : Math.Pow(40 / fck, 1.0 / 3.0);
        public static double ExpoenteN(double fck) => fck <= 50 ? 2.0 : 1.4 + 23.4 * Math.Pow((90 - fck) / 100, 4);
        public static double EpsC2(double fck) => fck <= 50 ? 2.0 : 2.0 + 0.085 * Math.Pow(fck - 50, 0.53); // ‰
        public static double EpsCu(double fck) => fck <= 50 ? 3.5 : 2.6 + 35 * Math.Pow((90 - fck) / 100, 4);  // ‰

        // ---------------------------------------------------------------- 17.2.2 Diagrama retangular
        public static double Lambda(double fck) => fck <= 50 ? 0.8 : 0.8 - (fck - 50) / 400;
        public static double AlphaC(double fck) => fck <= 50 ? 0.85 : 0.85 * (1.0 - (fck - 50) / 200);

        // ---------------------------------------------------------------- 14.6.4.3 Dutilidade
        public static double XdLim(double fck) => fck <= 50 ? 0.45 : 0.35;

        // ---------------------------------------------------------------- Tabela 17.3 (valores da norma)
        public static double RhoMin(double fck)
        {
            var table = new Dictionary<int, double>
            {
                [20] = 0.150, [25] = 0.150, [30] = 0.150, [35] = 0.164, [40] = 0.179, [45] = 0.194, [50] = 0.208,
                [55] = 0.211, [60] = 0.219, [65] = 0.226, [70] = 0.233, [75] = 0.239, [80] = 0.245, [85] = 0.251, [90] = 0.256
            };
            return table.TryGetValue((int)fck, out var v) ? v : double.NaN;
        }

        // ---------------------------------------------------------------- 12.3.3 Evolução da resistência
        public static double Beta1(double tDias, double s) => Math.Exp(s * (1 - Math.Sqrt(28 / tDias)));

        // ---------------------------------------------------------------- Aço
        public static double Fyk(string aco) => aco switch
        {
            "CA-25" => 250,
            "CA-60" => 600,
            _ => 500
        };

        public static double Fyd(string aco) => Fyk(aco) / GammaS;

        /// <summary>Tabela 8.2 (NBR 6118:2026). Na edição 2014 o CA-60 entalhado tinha η1 = 1,4.</summary>
        public static double Eta1(string aco) => aco == "CA-50" ? 2.25 : 1.0;

        public static double Eta3(double phi) => phi < 32 ? 1.0 : (132 - phi) / 100;

        public static double BarArea(double phiMm) => Math.PI * phiMm * phiMm / 4 / 100; // cm2

        /// <summary>Massa linear nominal (kg/m) = 7 850 kg/m³ × área (coincide com a NBR 7480).</summary>
        public static double MassaLinear(double phiMm) => Math.Round(BarArea(phiMm) * 1e-4 * SteelDensity, 3);

        // ---------------------------------------------------------------- 9.3.2.1 / 9.4.2 Ancoragem
        public static double Fbd(double fck, string aco, bool boaAderencia, double phi) =>
            Eta1(aco) * (boaAderencia ? 1.0 : 0.7) * Eta3(phi) * Fctd(fck);

        /// <summary>Comprimento de ancoragem básico lb (mm), já com lb ≥ 25φ.</summary>
        public static double Lb(double fck, string aco, bool boaAderencia, double phi)
        {
            var lb = phi * Fyd(aco) / (4 * Fbd(fck, aco, boaAderencia, phi));
            return Math.Max(lb, 25 * phi);
        }

        public static double LbMin(double lb, double phi) => Math.Max(Math.Max(0.3 * lb, 10 * phi), 100);

        /// <summary>Tabela 9.4 – coeficiente α0t em função da % de barras emendadas na mesma seção.</summary>
        public static double Alpha0t(double percentual) => percentual switch
        {
            <= 20 => 1.2,
            <= 25 => 1.4,
            <= 33 => 1.6,
            <= 50 => 1.8,
            _ => 2.0
        };

        // ---------------------------------------------------------------- Formatação
        public static string F(double value, int decimals = 2) =>
            double.IsNaN(value) ? "–" : value.ToString("F" + decimals, PtBr);

        public static string Phi(double phi) => phi.ToString("0.#", PtBr);

        public static bool TryParse(string? text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            var normalized = text.Trim().Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }
}
