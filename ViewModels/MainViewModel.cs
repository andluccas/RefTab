using RefTab.Models;
using RefTab.Norma;

namespace RefTab.ViewModels
{
    public sealed class MainViewModel : ObservableObject
    {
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
