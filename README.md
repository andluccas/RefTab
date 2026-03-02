  📌 RefTab — Tabelas de Referência para Cálculos Estruturais

RefTab é uma aplicação desktop WPF (Windows) compacta que disponibiliza tabelas de referência de engenharia estrutural e utilitários de conversão de forma rápida e acessível. Foi desenvolvida em C# (.NET 10), focada em produtividade para engenheiros civis — especialmente para consulta de dados tabulares com rapidez durante projetos.

  Principais funções:

 - Armaduras para laje

 - Comprimento de ancoragem (Lb)

 - Tabela de bitolas

 - Conversão de unidades

 - Janela com auto-hide / auto-show e sempre no topo

As tabelas são carregadas internamente e exibidas via interface leve, sem necessidade de conexão com banco externo ou internet.

  Problemas que resolve:

RefTab é voltado para situações em que engenheiros precisam:

📊 Consultar tabelas normativas ou de projeto rapidamente, sem abrir grandes relatórios ou PDFs;

⚡ Evitar troca constante entre documentos externos e ambiente de trabalho, mantendo a referência sempre acessível;

🧮 Executar conversões de unidades ou acessar bitolas e comprimentos de ancoragem sem erro de digitação;

🖥️ Manter uma ferramenta leve, sem dependências de serviços externos.

Em resumo: reduz o tempo de procura manual e diminui distrações durante o fluxo de projeto estrutural.


  🛠️ Como funciona (arquitetura e lógica)
  📌 Estrutura geral do projeto
Componente	Responsabilidade
MainWindow.xaml	Interface gráfica principal (UI + comportamento)
MainWindow.xaml.cs	Lógica de interação, visibilidade automática da janela
ViewModels/MainViewModel.cs	Gerencia dados e bindings para a UI
Models/*.cs	Representa as linhas e colunas das tabelas (modelos de dados)
RefTab.csproj	Projeto .NET 10 configurado para WPF Windows

  Fluxo de execução resumido:

 - Ao iniciar a aplicação, o MainWindow é carregado com modo Always On Top.

 - A UI se conecta ao ViewModel, que injeta os dados tabulares (em memória).

 - A janela auto-oculta e expande de acordo com posição do cursor (mouse proximity).

 - Tabelas são renderizadas e permitem consulta/cópia de valores conforme necessidade.


  🧩 Requisitos e uso

  Requisitos de desenvolvimento:

Windows (desktop)

.NET 10 SDK (ou preview compatível com net10.0-windows)

  Como rodar localmente:

dotnet run

  Como compilar/publish:

dotnet build -c Release

dotnet publish -c Release -r win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true

Resultado: um único executável (RefTab.exe) auto-contido, sem necessidade de instalação de .NET Runtime.


🤖 Sobre uso de Inteligência Artificial

Este projeto foi desenvolvido com suporte de ferramentas de IA (assistência de código e organização de lógica), e todo o conteúdo foi revisado e corrigido por mim — Lucas Andrade — Engenheiro Civil.

Objetivo dessa integração: acelerar a prototipação e reduzir tarefas repetitivas (como layout, organização de classes e textos explicativos), mantendo precisão técnica e aderência às práticas de engenharia estrutural.


  📈 Possíveis próximos passos (sugestões)

📘 Adicionar dados normativos completos (NBR 6118 / tabelas estruturais).

🔄 Sincronização com arquivos IFC ou exportação em formatos CAD/BIM.

📦 Publicação de releases automatizados (GitHub Actions).

🧪 Testes automatizados de regressão para UI e lógica de dados.
