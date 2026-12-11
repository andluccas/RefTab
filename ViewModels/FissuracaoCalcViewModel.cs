using RefTab.Models;
using static RefTab.Norma.Nbr6118;

namespace RefTab.ViewModels
{
    /// <summary>
    /// Tensão máxima na armadura (estádio II) para atender a uma abertura de fissura wk,
    /// invertendo a 1ª expressão de 17.3.3.2: wk = φ/(12,5·η1) · σsi/Esi · 3σsi/fct,m.
    /// </summary>
    public sealed class FissuracaoCalcViewModel : ObservableObject
    {
        private static readonly double[] Phis = { 5, 6.3, 8, 10, 12.5, 16, 20, 25, 32 };

        private string _fck = "30";
        private string _wk = "0,3";
        private RefTable? _resultado;

        public FissuracaoCalcViewModel() => Recalcular();

        public string Fck { get => _fck; set { if (Set(ref _fck, value)) Recalcular(); } }
        public string Wk { get => _wk; set { if (Set(ref _wk, value)) Recalcular(); } }
        public RefTable? Resultado { get => _resultado; private set => Set(ref _resultado, value); }

        private void Recalcular()
        {
            if (!TryParse(Fck, out var fck) || fck < 20 || fck > 90 || !TryParse(Wk, out var wk) || wk <= 0)
            {
                Resultado = null;
                return;
            }

            var fctm = Fctm(fck);
            const double eta1 = 2.25; // CA-50 (barras nervuradas)
            var rows = Phis.Select(phi =>
            {
                var sigma = Math.Sqrt(wk * 12.5 * eta1 * Es * fctm / (3 * phi));
                return RefRow.Of(Phi(phi), F(sigma, 0), F(sigma / Fyd("CA-50") * 100, 0) + " %");
            }).ToList();

            Resultado = new RefTable
            {
                Title = $"σsi limite – C{F(fck, 0)}, wk = {F(wk, 2)} mm (CA-50)",
                Reference = "NBR 6118:2026 17.3.3.2",
                Accent = Accent.Rose,
                Columns = new[] { "φ (mm)", "σsi máx (MPa)", "σsi / fyd" },
                Rows = rows,
                Notes = "σsi = √(wk·12,5·η1·Es·fct,m / (3φ)), com η1 = 2,25 e Es = 210 GPa. Como wk é o menor valor entre as " +
                        "duas expressões da norma, limitar a 1ª é suficiente (a 2ª, com ρri, pode permitir tensão maior). " +
                        "σsi calculada no estádio II sob combinação frequente."
            };
        }
    }
}
