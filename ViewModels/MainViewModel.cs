using System.Globalization;
using System.Text;
using RefTab.Models;
using RefTab.Norma;

namespace RefTab.ViewModels
{
    /// <summary>Tabela encontrada pela busca global, com a aba onde ela está.</summary>
    public sealed record SearchHit(string Categoria, RefTable Table);

    public sealed class MainViewModel : ObservableObject
    {
        private string _busca = "";
        private IReadOnlyList<SearchHit> _resultados = Array.Empty<SearchHit>();

        /// <summary>Texto da busca global (título, referência, colunas, células e notas).</summary>
        public string Busca
        {
            get => _busca;
            set
            {
                if (!Set(ref _busca, value ?? ""))
                {
                    return;
                }

                Resultados = Buscar(_busca);
                OnPropertyChanged(nameof(Buscando));
                OnPropertyChanged(nameof(ResumoBusca));
            }
        }

        public bool Buscando => !string.IsNullOrWhiteSpace(_busca);

        public IReadOnlyList<SearchHit> Resultados { get => _resultados; private set => Set(ref _resultados, value); }

        public string ResumoBusca => Resultados.Count == 0
            ? $"Nenhuma tabela encontrada para “{_busca.Trim()}”."
            : $"{Resultados.Count} tabela(s) encontrada(s) para “{_busca.Trim()}”";

        private IReadOnlyList<SearchHit> Buscar(string termo)
        {
            if (string.IsNullOrWhiteSpace(termo))
            {
                return Array.Empty<SearchHit>();
            }

            var palavras = Normalizar(termo).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var fontes = new (string Categoria, IEnumerable<RefTable> Tabelas)[]
            {
                ("Armaduras", Armaduras),
                ("Ancoragem", Ancoragem),
                ("Concreto", new[] { PropriedadesConcreto }.Concat(Concreto)),
                ("Durabilidade", Durabilidade),
                ("Ações/Segurança", Seguranca),
                ("Limites/Detalhamento", Limites),
                ("Unidades", Unidades)
            };

            return fontes
                .SelectMany(f => f.Tabelas.Select(t => new SearchHit(f.Categoria, t)))
                .Select(h => (Hit: h, Score: Pontuar(h.Table, palavras)))
                .Where(x => x.Score > 0)
                .OrderByDescending(x => x.Score)
                .Select(x => x.Hit)
                .ToList();
        }

        /// <summary>Todas as palavras devem aparecer; acertos no título valem mais.</summary>
        private static int Pontuar(RefTable t, string[] palavras)
        {
            var titulo = Normalizar(t.Title + " " + t.Reference + " " + t.Keywords);
            var corpo = Normalizar(string.Join(' ', t.Columns) + " " +
                                   string.Join(' ', t.Groups?.Select(g => g.Text) ?? Array.Empty<string>()) + " " +
                                   string.Join(' ', t.Rows.SelectMany(r => r.Cells)) + " " + t.Notes);
            var score = 0;
            foreach (var p in palavras)
            {
                if (titulo.Contains(p))
                {
                    score += 10;
                }
                else if (corpo.Contains(p))
                {
                    score += 1;
                }
                else
                {
                    return 0;
                }
            }

            return score;
        }

        /// <summary>Minúsculas e sem acentos, para buscar "agressividade" ou "aderencia" sem se preocupar com acentos.</summary>
        private static string Normalizar(string? texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return "";
            }

            var sb = new StringBuilder(texto.Length);
            foreach (var ch in texto.ToLowerInvariant().Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }

        private string _agregado = "Granito";
        private RefTable _propriedadesConcreto = Tabelas.PropriedadesConcreto(1.0, "granito/gnaisse");

        public AncoragemCalcViewModel AncoragemCalc { get; } = new();
        public ArmaduraCalcViewModel ArmaduraCalc { get; } = new();
        public FissuracaoCalcViewModel FissuracaoCalc { get; } = new();
        public QuantitativoViewModel Quantitativo { get; } = new();
        public RenomeadorViewModel Renomeador { get; } = new();

        // Aba "Armaduras"
        public IReadOnlyList<RefTable> Armaduras { get; } = new[]
        {
            Tabelas.ArmaduraLaje(),
            Tabelas.Bitolas(),
            Tabelas.AreaPorNumeroDeBarras()
        };

        // Aba "Ancoragem"
        public IReadOnlyList<RefTable> Ancoragem { get; } = new[]
        {
            Tabelas.Ancoragem(),
            Tabelas.Alpha0t(),
            Tabelas.ProporcaoEmendas(),
            Tabelas.PinosDobramento()
        };

        // Aba "Concreto"
        public string Agregado
        {
            get => _agregado;
            set
            {
                if (!Set(ref _agregado, value))
                {
                    return;
                }

                var (alpha, nome) = value switch
                {
                    "Basalto" => (1.2, "basalto/diabásio"),
                    "Calcario" => (0.9, "calcário"),
                    "Arenito" => (0.7, "arenito"),
                    _ => (1.0, "granito/gnaisse")
                };
                PropriedadesConcreto = Tabelas.PropriedadesConcreto(alpha, nome);
            }
        }

        public RefTable PropriedadesConcreto
        {
            get => _propriedadesConcreto;
            private set => Set(ref _propriedadesConcreto, value);
        }

        public IReadOnlyList<RefTable> Concreto { get; } = new[]
        {
            Tabelas.ParametrosElu(),
            Tabelas.Beta1(),
            Tabelas.FluenciaRetracao(),
            Tabelas.ConstantesMateriais()
        };

        // Aba "Durabilidade"
        public IReadOnlyList<RefTable> Durabilidade { get; } = new[]
        {
            Tabelas.ClassesAgressividade(),
            Tabelas.QualidadeConcreto(),
            Tabelas.Cobrimentos(),
            Tabelas.Fissuracao(),
            Tabelas.DiametroEspacamentoFissuracao(),
            Tabelas.ClassesConsequencia()
        };

        // Aba "Segurança"
        public IReadOnlyList<RefTable> Seguranca { get; } = new[]
        {
            Tabelas.GammaF(),
            Tabelas.GammaF2(),
            Tabelas.Combinacoes(),
            Tabelas.GammaCS(),
            Tabelas.GammaN()
        };

        // Aba "Limites"
        public IReadOnlyList<RefTable> Limites { get; } = new[]
        {
            Tabelas.DimensoesMinimas(),
            Tabelas.Deslocamentos(),
            Tabelas.DetalhamentoVigas(),
            Tabelas.DetalhamentoPilares(),
            Tabelas.DetalhamentoLajes()
        };

        // Aba "Unidades"
        public IReadOnlyList<RefTable> Unidades { get; } = new[]
        {
            Tabelas.Conversao()
        };
    }
}
