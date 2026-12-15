using RefTab.Models;
using static RefTab.Norma.Nbr6118;

namespace RefTab.ViewModels
{
    /// <summary>Calculadora de ancoragem (9.4.2) e emendas por traspasse (9.5.2) – NBR 6118:2026.</summary>
    public sealed class AncoragemCalcViewModel : ObservableObject
    {
        private string _fck = "30";
        private string _phi = "12,5";
        private string _relacaoAs = "1";
        private string _aco = "CA-50";
        private string _aderencia = "Boa";
        private string _tipo = "Reta";
        private string _emendadas = "50";
        private RefTable? _resultado;

        public AncoragemCalcViewModel() => Recalcular();

        public string Fck { get => _fck; set { if (Set(ref _fck, value)) Recalcular(); } }
        public string Phi { get => _phi; set { if (Set(ref _phi, value)) Recalcular(); } }
        public string RelacaoAs { get => _relacaoAs; set { if (Set(ref _relacaoAs, value)) Recalcular(); } }
        public string Aco { get => _aco; set { if (Set(ref _aco, value)) Recalcular(); } }
        public string Aderencia { get => _aderencia; set { if (Set(ref _aderencia, value)) Recalcular(); } }
        public string Tipo { get => _tipo; set { if (Set(ref _tipo, value)) Recalcular(); } }
        public string Emendadas { get => _emendadas; set { if (Set(ref _emendadas, value)) Recalcular(); } }

        public RefTable? Resultado { get => _resultado; private set => Set(ref _resultado, value); }

        private IReadOnlyList<Kpi> _destaques = Array.Empty<Kpi>();

        /// <summary>Resultados principais em destaque (ℓb, ℓb,nec, ℓ0t, ℓ0c).</summary>
        public IReadOnlyList<Kpi> Destaques { get => _destaques; private set => Set(ref _destaques, value); }

        private static double AlphaAncoragem(string tipo) => tipo switch
        {
            "Gancho" => 0.7,
            "Barra" => 0.7,
            "Gancho+Barra" => 0.5,
            _ => 1.0
        };

        /// <summary>Tabela 9.1 – múltiplo de φ para o diâmetro do pino (0 = não previsto).</summary>
        private static double PinoDobramento(string aco, double phi) => aco switch
        {
            "CA-25" => phi < 20 ? 4 : 5,
            "CA-60" => phi < 20 ? 6 : 0,
            _ => phi < 20 ? 5 : 8
        };

        private void Recalcular()
        {
            var erros = new List<string>();
            if (!TryParse(Fck, out var fck) || fck < 20 || fck > 90)
            {
                erros.Add("fck deve estar entre 20 e 90 MPa (8.2.1).");
            }

            if (!TryParse(Phi, out var phi) || phi <= 0 || phi > 40)
            {
                erros.Add("φ deve estar entre 0 e 40 mm.");
            }

            if (!TryParse(RelacaoAs, out var relacao) || relacao <= 0 || relacao > 1)
            {
                erros.Add("As,calc/As,ef deve estar entre 0 e 1.");
            }

            if (!TryParse(Emendadas, out var pct) || pct <= 0 || pct > 100)
            {
                erros.Add("% de barras emendadas deve estar entre 0 e 100.");
            }

            if (erros.Count > 0)
            {
                Destaques = Array.Empty<Kpi>();
                Resultado = new RefTable
                {
                    Title = "Resultado",
                    Accent = Accent.Rose,
                    Columns = new[] { "Verifique os dados" },
                    LeftAligned = true,
                    Rows = erros.Select(e => RefRow.Of(e)).ToList()
                };
                return;
            }

            var boa = Aderencia == "Boa";
            var fctm = Fctm(fck);
            var fctd = Fctd(fck);
            var eta1 = Eta1(Aco);
            var eta2 = boa ? 1.0 : 0.7;
            var eta3 = Eta3(phi);
            var fbd = Fbd(fck, Aco, boa, phi);
            var fyd = Fyd(Aco);
            var lbCalc = phi * fyd / (4 * fbd);
            var lb = Math.Max(lbCalc, 25 * phi);
            var alpha = AlphaAncoragem(Tipo);
            var lbMin = LbMin(lb, phi);
            var lbNec = Math.Max(alpha * lb * relacao, lbMin);
            var a0t = Alpha0t(pct);
            var l0tMin = Math.Max(Math.Max(0.3 * a0t * lb, 15 * phi), 200);
            var l0t = Math.Max(a0t * lbNec, l0tMin);
            var l0cMin = Math.Max(Math.Max(0.6 * lb, 15 * phi), 200);
            var l0c = Math.Max(lbNec, l0cMin);

            string Mm(double v) => $"{F(v / 10, 1)} cm  ({F(v / phi, 1)}φ)";

            var rows = new List<RefRow>
            {
                RefRow.Section("Aderência (9.3.2.1)"),
                RefRow.Of("fct,m / fctd", $"{F(fctm)} / {F(fctd)} MPa", "8.2.5"),
                RefRow.Of("η1 · η2 · η3", $"{F(eta1)} · {F(eta2, 1)} · {F(eta3)}", "Tab. 8.2"),
                RefRow.Of("fbd", $"{F(fbd, 3)} MPa", "9.3.2.1"),
                RefRow.Of("fyd", $"{F(fyd, 1)} MPa", "12.4"),
                RefRow.Section("Ancoragem (9.4.2)"),
                RefRow.Highlight("ℓb básico", Mm(lb) + (lbCalc < 25 * phi ? "  ← 25φ governa" : ""), "9.4.2.4"),
                RefRow.Of("α (tipo de ancoragem)", F(alpha, 1), "9.4.2.5"),
                RefRow.Of("ℓb,mín = máx(0,3ℓb; 10φ; 100 mm)", Mm(lbMin), "9.4.2.5"),
                RefRow.Highlight("ℓb,nec", Mm(lbNec), "9.4.2.5"),
                RefRow.Section("Emendas por traspasse (9.5.2)"),
                RefRow.Of("α0t", F(a0t, 1), "Tab. 9.4"),
                RefRow.Of("ℓ0t,mín = máx(0,3α0tℓb; 15φ; 200 mm)", Mm(l0tMin), "9.5.2.2"),
                RefRow.Highlight("ℓ0t (tracionadas)", Mm(l0t), "9.5.2.2"),
                RefRow.Highlight("ℓ0c (comprimidas)", Mm(l0c), "9.5.2.3")
            };

            // Ganchos (9.4.2.3) – pino de dobramento conforme Tabela 9.1
            var kPino = PinoDobramento(Aco, phi);
            if (kPino > 0)
            {
                var d = kPino * phi;                 // diâmetro interno do pino
                var rEixo = (d + phi) / 2;           // raio no eixo da barra
                double Gancho(double anguloGraus, double ponta) => Math.PI * rEixo * anguloGraus / 180 + ponta;

                rows.Add(RefRow.Section("Ganchos e dobra (9.4.2.3 / Tabela 9.1)"));
                rows.Add(RefRow.Of("Pino D / raio interno", $"{F(d / 10, 1)} cm ({F(kPino, 0)}φ) / {F(d / 20, 1)} cm", "Tab. 9.1"));
                rows.Add(RefRow.Of("Gancho 90° – ponta 8φ", $"ponta {F(8 * phi / 10, 1)} cm · desenv. {F(Gancho(90, 8 * phi) / 10, 1)} cm", "9.4.2.3"));
                rows.Add(RefRow.Of("Gancho 45° (int.) – ponta 4φ", $"ponta {F(4 * phi / 10, 1)} cm · desenv. {F(Gancho(135, 4 * phi) / 10, 1)} cm", "9.4.2.3"));
                rows.Add(RefRow.Of("Semicircular – ponta 2φ", $"ponta {F(2 * phi / 10, 1)} cm · desenv. {F(Gancho(180, 2 * phi) / 10, 1)} cm", "9.4.2.3"));
                rows.Add(RefRow.Of("Pata 90° (raio int. + 8φ)", $"{F((d / 2 + 8 * phi) / 10, 1)} cm", "9.4.2.3"));
            }
            else
            {
                rows.Add(RefRow.Section("Ganchos: CA-60 com φ ≥ 20 mm não previsto na Tabela 9.1"));
            }

            var avisos = new List<string>();
            if (phi > 32)
            {
                avisos.Add("Traspasse não permitido para φ > 32 mm (9.5.2).");
            }

            if (phi > 32 && Tipo.Contains("Gancho"))
            {
                avisos.Add("Gancho não recomendado para φ > 32 mm (9.4.2.1).");
            }

            if (Aco == "CA-25" && !Tipo.Contains("Gancho"))
            {
                avisos.Add("Barras lisas (CA-25) tracionadas: gancho obrigatório (9.4.2.1).");
            }

            string Cm(double v) => F(Math.Ceiling(v / 10 - 1e-9), 0);
            string Phis(double v) => $"{F(v / phi, 1)}φ";
            Destaques = new[]
            {
                new Kpi("ℓb básico", Cm(lb), "cm", Phis(lb) + " · 9.4.2.4", Accent.Blue),
                new Kpi("ℓb,nec", Cm(lbNec), "cm", Phis(lbNec) + $" · α = {F(alpha, 1)}", Accent.Amber),
                new Kpi("Traspasse ℓ0t", Cm(l0t), "cm", Phis(l0t) + $" · α0t = {F(a0t, 1)}", Accent.Rose),
                new Kpi("Traspasse ℓ0c", Cm(l0c), "cm", Phis(l0c) + " · comprimidas", Accent.Teal)
            };

            Resultado = new RefTable
            {
                Title = $"Memória de cálculo – C{F(fck, 0)} · {Aco} · φ{Phi(phi)} · {Aderencia} aderência",
                Accent = Accent.Amber,
                Columns = new[] { "Parâmetro", "Valor", "Item" },
                Widths = new[] { 2.4, 2.2, 0.8 },
                Rows = rows,
                Notes = "Combinações normais (γc = 1,4; γs = 1,15). Desenvolvimento do gancho = arco no eixo da barra + ponta reta (a partir do fim do trecho reto). Distância livre entre barras emendadas > 4φ: somar essa distância a ℓ0t." +
                        (avisos.Count > 0 ? "\n⚠ " + string.Join("\n⚠ ", avisos) : string.Empty)
            };
        }
    }
}
