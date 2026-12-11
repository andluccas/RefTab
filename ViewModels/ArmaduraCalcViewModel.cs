using RefTab.Models;
using static RefTab.Norma.Nbr6118;

namespace RefTab.ViewModels
{
    /// <summary>Escolha rápida de bitola/espaçamento (lajes) e número de barras (vigas e pilares).</summary>
    public sealed class ArmaduraCalcViewModel : ObservableObject
    {
        private static readonly double[] LajePhis = { 5, 6.3, 8, 10, 12.5, 16, 20 };
        private static readonly double[] VigaPhis = { 6.3, 8, 10, 12.5, 16, 20, 22, 25, 32 };

        private string _asLaje = "3,5";
        private string _h = "10";
        private string _asViga = "6";
        private string _fck = "30";
        private RefTable? _laje;
        private RefTable? _lajeMinima;
        private RefTable? _viga;

        public ArmaduraCalcViewModel()
        {
            RecalcularLaje();
            RecalcularViga();
        }

        public string AsLaje { get => _asLaje; set { if (Set(ref _asLaje, value)) RecalcularLaje(); } }
        public string H { get => _h; set { if (Set(ref _h, value)) RecalcularLaje(); } }
        public string Fck { get => _fck; set { if (Set(ref _fck, value)) RecalcularLaje(); } }
        public RefTable? LajeMinima { get => _lajeMinima; private set => Set(ref _lajeMinima, value); }
        public string AsViga { get => _asViga; set { if (Set(ref _asViga, value)) RecalcularViga(); } }

        public RefTable? Laje { get => _laje; private set => Set(ref _laje, value); }
        public RefTable? Viga { get => _viga; private set => Set(ref _viga, value); }

        private void RecalcularLaje()
        {
            RecalcularMinimas();

            if (!TryParse(AsLaje, out var As) || As <= 0)
            {
                Laje = null;
                return;
            }

            var hasH = TryParse(H, out var h) && h > 0;
            var rows = new List<RefRow>();
            foreach (var phi in LajePhis)
            {
                var area = BarArea(phi);
                var sCalc = area * 100 / As;
                // 20.1: s ≤ 2h e ≤ 20 cm; para φ ≥ 20 mm o limite de 20 cm passa a 15φ.
                var sLimite = phi >= 20 ? 15 * phi / 10 : 20;
                var sMax = hasH ? Math.Min(2 * h, sLimite) : sLimite;

                var sAdot = Math.Floor(Math.Min(sCalc, sMax) * 2) / 2; // múltiplo de 0,5 cm
                var phiMaxOk = !hasH || phi <= h * 10 / 8;
                if (sAdot < 5)
                {
                    rows.Add(RefRow.Of(Phi(phi), F(sCalc, 1), "< 5", "–", "Espaçamento pequeno"));
                    continue;
                }

                var asEf = area * 100 / sAdot;
                var obs = !phiMaxOk ? "φ > h/8 (20.1)" : sCalc > sMax ? $"smáx = {F(sMax, 0)} cm governa" : "OK";
                var row = new[] { Phi(phi), F(sCalc, 1), F(sAdot, 1), F(asEf), obs };
                rows.Add(obs == "OK" ? RefRow.Highlight(row) : RefRow.Of(row));
            }

            Laje = new RefTable
            {
                Title = $"Laje – As = {F(As)} cm²/m" + (hasH ? $", h = {F(h, 0)} cm" : string.Empty),
                Accent = Accent.Blue,
                Columns = new[] { "φ (mm)", "s calc. (cm)", "s adot. (cm)", "As,ef (cm²/m)", "Observação" },
                Widths = new[] { 0.8, 1, 1, 1.1, 1.8 },
                Rows = rows,
                Notes = "s adotado arredondado para baixo a cada 0,5 cm e limitado a 2h e 20 cm (20.1). " +
                        "Verifique também As,mín (Tabela 19.1) e a armadura secundária (≥ 20 %, ≥ 0,9 cm²/m, s ≤ 33 cm)."
            };
        }

        /// <summary>Armaduras mínimas de lajes sem armadura ativa – Tabela 19.1 (ρs = As / (b·h)).</summary>
        private void RecalcularMinimas()
        {
            if (!TryParse(H, out var h) || h <= 0 || !TryParse(Fck, out var fck) || double.IsNaN(RhoMin(Math.Round(fck))))
            {
                LajeMinima = null;
                return;
            }

            var rho = RhoMin(Math.Round(fck)); // %
            string As(double fator) => F(fator * rho / 100 * 100 * h);   // cm²/m (b = 100 cm)
            var principal = rho / 100 * 100 * h;

            LajeMinima = new RefTable
            {
                Title = $"As,mín de laje – C{F(fck, 0)}, h = {F(h, 0)} cm (ρmín = {F(rho, 3)} %)",
                Reference = "NBR 6118:2026 Tabela 19.1",
                Accent = Accent.Blue,
                Columns = new[] { "Armadura", "ρs", "As,mín (cm²/m)" },
                Widths = new[] { 2.6, 1, 1.2 },
                Rows = new[]
                {
                    RefRow.Of("Negativa", "≥ ρmín", As(1)),
                    RefRow.Of("Negativa de borda sem continuidade", "≥ 0,67ρmín", As(0.67)),
                    RefRow.Of("Positiva – laje armada em 2 direções", "≥ 0,67ρmín", As(0.67)),
                    RefRow.Of("Positiva principal – armada em 1 direção", "≥ ρmín", As(1)),
                    RefRow.Of("Positiva secundária – 1 direção", "≥ 0,5ρmín", F(Math.Max(Math.Max(0.5 * principal, 0.9), 0.2 * principal)) + " ¹")
                },
                Notes = "fck deve ser uma classe da Tabela 17.3 (C20 a C90, de 5 em 5). " +
                        "¹ Também ≥ 20 % da armadura principal efetiva e ≥ 0,9 cm²/m (valor mostrado usa a principal mínima)."
            };
        }

        private void RecalcularViga()
        {
            if (!TryParse(AsViga, out var As) || As <= 0)
            {
                Viga = null;
                return;
            }

            var rows = VigaPhis.Select(phi =>
            {
                var area = BarArea(phi);
                var n = (int)Math.Ceiling(As / area - 1e-9);
                n = Math.Max(n, 2);
                return RefRow.Of(Phi(phi), n.ToString(), F(n * area), F((n * area / As - 1) * 100, 0) + " %");
            }).ToList();

            Viga = new RefTable
            {
                Title = $"Viga / pilar – As = {F(As)} cm²",
                Accent = Accent.Teal,
                Columns = new[] { "φ (mm)", "nº barras", "As,ef (cm²)", "Excesso" },
                Rows = rows,
                Notes = "Mínimo de 2 barras. Vigas: As + A's ≤ 4 % Ac. Pilares: 10 mm ≤ φ ≤ b/8; 0,4 % Ac ≤ As ≤ 8 % Ac."
            };
        }
    }
}
