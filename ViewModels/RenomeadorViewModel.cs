using System.Collections.ObjectModel;
using System.IO;
using System.Text;

namespace RefTab.ViewModels
{
    public sealed class RenomeItem : ObservableObject
    {
        private string _novo = "";
        private string _status = "";

        public required string Antigo { get; init; }

        /// <summary>Nome novo (editável manualmente na grade).</summary>
        public string Novo { get => _novo; set => Set(ref _novo, value); }

        public string Status { get => _status; set => Set(ref _status, value); }
    }

    /// <summary>
    /// Renomeador de arquivos (equivalente à aba "Renomeador de arquivos" da planilha de apoio,
    /// mas renomeando direto, sem precisar colar comandos "ren" no cmd).
    /// </summary>
    public sealed class RenomeadorViewModel : ObservableObject
    {
        private string _pasta = "";
        private string _filtro = "*.*";
        private string _localizar = "";
        private string _substituir = "";
        private string _prefixo = "";
        private string _sufixo = "";
        private string _extensao = "";
        private string _mensagem = "Escolha uma pasta para listar os arquivos.";

        public ObservableCollection<RenomeItem> Itens { get; } = new();

        public string Pasta { get => _pasta; set { if (Set(ref _pasta, value)) Carregar(); } }
        public string Filtro { get => _filtro; set { if (Set(ref _filtro, value)) Carregar(); } }
        public string Localizar { get => _localizar; set { if (Set(ref _localizar, value)) Aplicar(); } }
        public string Substituir { get => _substituir; set { if (Set(ref _substituir, value)) Aplicar(); } }
        public string Prefixo { get => _prefixo; set { if (Set(ref _prefixo, value)) Aplicar(); } }

        /// <summary>Texto acrescentado ao fim do nome, antes da extensão (ex.: "-00" para revisão).</summary>
        public string Sufixo { get => _sufixo; set { if (Set(ref _sufixo, value)) Aplicar(); } }

        /// <summary>Nova extensão (vazio = manter).</summary>
        public string Extensao { get => _extensao; set { if (Set(ref _extensao, value)) Aplicar(); } }

        public string Mensagem { get => _mensagem; private set => Set(ref _mensagem, value); }

        public int Alterados => Itens.Count(i => !string.IsNullOrWhiteSpace(i.Novo) && i.Novo != i.Antigo);

        public void Carregar()
        {
            Itens.Clear();
            if (string.IsNullOrWhiteSpace(Pasta) || !Directory.Exists(Pasta))
            {
                Mensagem = "Pasta não encontrada.";
                return;
            }

            try
            {
                var filtro = string.IsNullOrWhiteSpace(Filtro) ? "*.*" : Filtro.Trim();
                foreach (var arquivo in Directory.GetFiles(Pasta, filtro).Select(Path.GetFileName).OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
                {
                    Itens.Add(new RenomeItem { Antigo = arquivo! });
                }

                Aplicar();
            }
            catch (Exception ex)
            {
                Mensagem = "Erro ao listar: " + ex.Message;
            }
        }

        private void Aplicar()
        {
            foreach (var item in Itens)
            {
                var nome = Path.GetFileNameWithoutExtension(item.Antigo);
                var ext = Path.GetExtension(item.Antigo);

                if (!string.IsNullOrEmpty(Localizar))
                {
                    nome = nome.Replace(Localizar, Substituir ?? "", StringComparison.OrdinalIgnoreCase);
                }

                nome = Prefixo + nome + Sufixo;

                if (!string.IsNullOrWhiteSpace(Extensao))
                {
                    ext = "." + Extensao.Trim().TrimStart('.');
                }

                item.Novo = nome + ext;
                item.Status = "";
            }

            Mensagem = $"{Itens.Count} arquivo(s) · {Alterados} com nome novo. Os nomes novos podem ser editados na grade.";
        }

        /// <summary>Gera os comandos "ren" (como na planilha) para colar no cmd.</summary>
        public string Comandos()
        {
            var sb = new StringBuilder();
            foreach (var item in Itens.Where(i => !string.IsNullOrWhiteSpace(i.Novo) && i.Novo != i.Antigo))
            {
                sb.AppendLine($"ren \"{item.Antigo}\" \"{item.Novo}\"");
            }

            return sb.ToString();
        }

        /// <summary>Renomeia os arquivos. Não sobrescreve arquivos existentes.</summary>
        public void Renomear()
        {
            var ok = 0;
            var falhas = 0;
            var destinos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in Itens)
            {
                if (string.IsNullOrWhiteSpace(item.Novo) || item.Novo == item.Antigo)
                {
                    continue;
                }

                if (item.Novo.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    item.Status = "Nome inválido";
                    falhas++;
                    continue;
                }

                var origem = Path.Combine(Pasta, item.Antigo);
                var destino = Path.Combine(Pasta, item.Novo);
                var mudaSoCaixa = string.Equals(item.Antigo, item.Novo, StringComparison.OrdinalIgnoreCase);

                if (!destinos.Add(item.Novo) || (File.Exists(destino) && !mudaSoCaixa))
                {
                    item.Status = "Já existe";
                    falhas++;
                    continue;
                }

                try
                {
                    File.Move(origem, destino);
                    item.Status = "✔ Renomeado";
                    ok++;
                }
                catch (Exception ex)
                {
                    item.Status = ex.Message;
                    falhas++;
                }
            }

            Mensagem = $"{ok} renomeado(s)" + (falhas > 0 ? $", {falhas} com problema (veja a coluna Status)." : ".");
        }
    }
}
