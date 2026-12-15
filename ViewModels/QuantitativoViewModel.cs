using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using RefTab.Models;
using static RefTab.Norma.Nbr6118;

namespace RefTab.ViewModels
{
    /// <summary>Linha da tabela de ferros (posição N, bitola, quantidade e comprimento unitário).</summary>
    public sealed class BarraItem : ObservableObject
    {
        private int _n;
        private string _phi = "";
        private string _aco = "";
        private string _quantidade = "";
        private string _comprimento = "";

        public int N { get => _n; set => Set(ref _n, value); }
        public string Phi { get => _phi; set { if (Set(ref _phi, value)) Changed(); } }

        /// <summary>Vazio = automático (φ ≤ 5 mm → CA-60; demais → CA-50).</summary>
        public string Aco { get => _aco; set { if (Set(ref _aco, value)) Changed(); } }

        public string Quantidade { get => _quantidade; set { if (Set(ref _quantidade, value)) Changed(); } }

        /// <summary>Comprimento unitário em cm.</summary>
        public string Comprimento { get => _comprimento; set { if (Set(ref _comprimento, value)) Changed(); } }

        public double? PhiValor => TryParse(Phi, out var v) && v > 0 ? v : null;

        public string AcoEfetivo => !string.IsNullOrWhiteSpace(Aco)
            ? Aco.Trim().ToUpperInvariant()
            : PhiValor is { } p && p <= 5 ? "CA-60" : "CA-50";

        /// <summary>Comprimento total em metros.</summary>
        public double? Total =>
            TryParse(Quantidade, out var q) && TryParse(Comprimento, out var c) ? q * c / 100 : null;

        public string TotalTexto => Total is { } t ? F(t, 2) : "";

        public string PesoTexto => Total is { } t && PhiValor is { } p ? F(t * MassaLinear(p), 2) : "";

        private void Changed()
        {
            OnPropertyChanged(nameof(TotalTexto));
            OnPropertyChanged(nameof(PesoTexto));
        }
    }

    /// <summary>Quantitativo de aço: tabela de ferros, resumo por bitola e taxa de armadura.</summary>
    public sealed class QuantitativoViewModel : ObservableObject
    {
        private RefTable? _resumo;
        private string _volume = "";
        private string _resumoTexto = "";

        public QuantitativoViewModel()
        {
            Itens.CollectionChanged += OnItensChanged;
            for (var i = 0; i < 5; i++)
            {
                Itens.Add(new BarraItem());
            }

            AdicionarLinha = new RelayCommand(() => Itens.Add(new BarraItem()));
            Limpar = new RelayCommand(() =>
            {
                Itens.Clear();
                for (var i = 0; i < 5; i++)
                {
                    Itens.Add(new BarraItem());
                }
            });
        }

        public ObservableCollection<BarraItem> Itens { get; } = new();

        public RelayCommand AdicionarLinha { get; }
        public RelayCommand Limpar { get; }

        /// <summary>Volume de concreto (m³) para a taxa de armadura em kg/m³ (opcional).</summary>
        public string Volume { get => _volume; set { if (Set(ref _volume, value)) Recalcular(); } }

        public RefTable? Resumo { get => _resumo; private set => Set(ref _resumo, value); }

        private IReadOnlyList<Kpi> _destaques = Array.Empty<Kpi>();
        public IReadOnlyList<Kpi> Destaques { get => _destaques; private set => Set(ref _destaques, value); }

        /// <summary>Resumo em texto separado por tabulação (para colar no Excel).</summary>
        public string ResumoTexto => _resumoTexto;

        /// <summary>
        /// Cola linhas copiadas do Excel. Aceita "φ  Q  comp" ou "N  φ  Q  comp [...]" (como na planilha de apoio),
        /// separadas por tabulação ou ponto e vírgula.
        /// </summary>
        public int Colar(string texto)
        {
            var linhas = texto.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            var novos = new List<BarraItem>();
            foreach (var linha in linhas)
            {
                var c = linha.Split('\t', ';').Select(x => x.Trim()).ToArray();
                if (c.Length >= 4)
                {
                    c = c.Skip(1).Take(3).ToArray(); // N, φ, Q, comp. unit. [, comp. total...]
                }

                if (c.Length < 3 || !TryParse(c[0].Replace("Ø", "").Replace("φ", ""), out _) || !TryParse(c[1], out _) || !TryParse(c[2], out _))
                {
                    continue; // cabeçalho ou linha inválida
                }

                novos.Add(new BarraItem { Phi = c[0].Replace("Ø", "").Replace("φ", ""), Quantidade = c[1], Comprimento = c[2] });
            }

            if (novos.Count == 0)
            {
                return 0;
            }

            // Remove linhas vazias e acrescenta as coladas.
            foreach (var vazio in Itens.Where(i => string.IsNullOrWhiteSpace(i.Phi) && string.IsNullOrWhiteSpace(i.Quantidade)).ToList())
            {
                Itens.Remove(vazio);
            }

            foreach (var item in novos)
            {
                Itens.Add(item);
            }

            return novos.Count;
        }

        private void OnItensChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems is not null)
            {
                foreach (BarraItem item in e.NewItems)
                {
                    item.PropertyChanged += OnItemChanged;
                }
            }

            if (e.OldItems is not null)
            {
                foreach (BarraItem item in e.OldItems)
                {
                    item.PropertyChanged -= OnItemChanged;
                }
            }

            Renumerar();
            Recalcular();
        }

        private void OnItemChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(BarraItem.N) or nameof(BarraItem.TotalTexto) or nameof(BarraItem.PesoTexto))
            {
                return;
            }

            Recalcular();
        }

        private void Renumerar()
        {
            for (var i = 0; i < Itens.Count; i++)
            {
                Itens[i].N = i + 1;
            }
        }

        private void Recalcular()
        {
            var grupos = Itens
                .Where(i => i.PhiValor is not null && i.Total is not null)
                .GroupBy(i => (Aco: i.AcoEfetivo, Phi: i.PhiValor!.Value))
                .OrderBy(g => g.Key.Aco)
                .ThenBy(g => g.Key.Phi)
                .ToList();

            if (grupos.Count == 0)
            {
                Destaques = Array.Empty<Kpi>();
                Resumo = null;
                _resumoTexto = "";
                return;
            }

            var rows = new List<RefRow>();
            var texto = new StringBuilder("Aço\tφ (mm)\tComp. (m)\tPeso (kg)\n");
            var pesoTotal = 0.0;
            var kpis = new List<Kpi>();
            foreach (var porAco in grupos.GroupBy(g => g.Key.Aco))
            {
                rows.Add(RefRow.Section("Resumo " + porAco.Key));
                var pesoAco = 0.0;
                foreach (var g in porAco)
                {
                    var comp = g.Sum(i => i.Total!.Value);
                    var peso = Math.Ceiling(comp * MassaLinear(g.Key.Phi) - 1e-9); // arredonda para cima, como na planilha
                    pesoAco += peso;
                    rows.Add(RefRow.Of(Phi(g.Key.Phi), F(MassaLinear(g.Key.Phi), 3), F(comp, 2), F(peso, 0)));
                    texto.Append($"{porAco.Key}\t{Phi(g.Key.Phi)}\t{F(comp, 2)}\t{F(peso, 0)}\n");
                }

                rows.Add(RefRow.Highlight("Total " + porAco.Key, "", "", F(pesoAco, 0)));
                kpis.Add(new Kpi(porAco.Key, F(pesoAco, 0), "kg", $"{porAco.Count()} bitola(s)", Accent.Teal));
                pesoTotal += pesoAco;
            }

            rows.Add(RefRow.Highlight("PESO TOTAL", "", "", F(pesoTotal, 0) + " kg"));
            texto.Append($"PESO TOTAL\t\t\t{F(pesoTotal, 0)}\n");

            kpis.Insert(0, new Kpi("Peso total", F(pesoTotal, 0), "kg", "aço CA", Accent.Amber));
            if (TryParse(Volume, out var volume) && volume > 0)
            {
                kpis.Add(new Kpi("Taxa", F(pesoTotal / volume, 1), "kg/m³", $"{F(volume, 2)} m³ de concreto", Accent.Rose));
                rows.Add(RefRow.Highlight("Taxa de armadura", "", F(volume, 3) + " m³", F(pesoTotal / volume, 1) + " kg/m³"));
                texto.Append($"Taxa (kg/m³)\t\t\t{F(pesoTotal / volume, 1)}\n");
            }

            _resumoTexto = texto.ToString();
            Destaques = kpis;
            Resumo = new RefTable
            {
                Title = "Resumo do aço",
                Accent = Accent.Teal,
                Columns = new[] { "φ (mm)", "kg/m", "Comp. (m)", "Peso (kg)" },
                Rows = rows,
                Notes = "Massa linear = 7 850 kg/m³ × área nominal (NBR 7480). Peso por bitola arredondado para cima. " +
                        "Aço em branco: φ ≤ 5 mm → CA-60, demais → CA-50."
            };
        }
    }
}
