  📌 RefTab — Tabelas de Referência para Cálculos Estruturais (ABNT NBR 6118:2026)

RefTab é uma aplicação desktop WPF (Windows) compacta que fica na **área de notificação (bandeja)**, como o OneDrive: um clique no ícone abre um painel com as tabelas e calculadoras da NBR 6118:2026; clicar fora (ou Esc) oculta o painel. Foi desenvolvida em C# (.NET 10), focada em produtividade para engenheiros civis.

  Principais funções (abas):

 - **Armaduras** – escolha rápida de armadura (φ c/ s para lajes, nº de barras para vigas/pilares), As,mín de lajes (Tabela 19.1), As (cm²/m) por φ e espaçamento, tabela de bitolas e área por nº de barras

 - **Ancoragem** – calculadora de ℓb, ℓb,nec, traspasse ℓ0t/ℓ0c e ganchos/dobra; tabela de ℓb (C20 a C90), α0t (Tab. 9.4), proporção de emendas (Tab. 9.3), pinos de dobramento (Tab. 9.1/9.2)

 - **Concreto** – propriedades por classe (fcd, fct,m, fctk, fctd, Eci, Ecs, Gc) com escolha do agregado (αE), parâmetros do ELU (ηc, αc, λ, εc2, εcu, x/d lim, ρmín), β1 (12.3.3), fluência/retração (Tab. 8.1) e constantes dos materiais

 - **Durabilidade** – CAA (Tab. 6.1), qualidade do concreto (Tab. 7.1), cobrimentos (Tab. 7.2), fissuração (Tab. 13.4 e 17.2), classes de consequência (Tab. 5.1, novidade da 2026) e calculadora de σsi limite para wk (17.3.3.2)

 - **Ações/Segurança** – γf (Tab. 11.1), ψ0/ψ1/ψ2 (Tab. 11.2), combinações, γc/γs (Tab. 12.1), γn (Tab. 13.1/13.2)

 - **Limites/Detalhamento** – dimensões mínimas (13.2), deslocamentos-limites (Tab. 13.3), regras de detalhamento de vigas, pilares e lajes

 - **Quantitativo** – tabela de ferros (N, φ, Q, comprimento), colar do Excel, resumo de peso por bitola e taxa kg/m³

 - **Renomeador** – renomeia arquivos de uma pasta (localizar/substituir, prefixo, sufixo de revisão, extensão) ou gera os comandos `ren` para o cmd

 - **Unidades** – conversão de unidades

  Ícone na bandeja:

 - Clique esquerdo: abre/fecha o painel (ancorado junto à barra de tarefas, em qualquer borda da tela)
 - Clique direito: Abrir tabelas · Manter aberto (fixar) · Iniciar com o Windows · Sair
 - Com o painel fixado, ele não se oculta ao clicar fora e pode ser arrastado pelo cabeçalho
 - No Windows 11, arraste o ícone para fora do menu "^" para deixá-lo sempre visível na barra
 - Instância única: abrir o executável de novo só mostra o painel

  Interface:

 - Visual no padrão do Deck Builder (lateral azul-marinho, cartões brancos) com **modo escuro** (botão lua/sol na barra superior; a escolha fica salva)
 - Tabelas começam **recolhidas** (só o título); clique no título para abrir. Botões ⌄/⌃ expandem ou recolhem todas. Resultados das calculadoras e da busca já aparecem abertos
 - Busca global (Ctrl+F), zoom (A−/A+ ou Ctrl+roda), leitura linha × coluna ao passar o mouse e clique para copiar

  Revisão em relação à NBR 6118:2026 (correções nas tabelas antigas):

 - CA-60: η1 = 1,00 na Tabela 8.2 da edição 2026 (era 1,4 na 2014) → ℓb do CA-60 aumentou ~40 %
 - ℓb agora respeita ℓb ≥ 25φ (valores antigos de C50+ para CA-50 ficavam abaixo) e usa a expressão de fct,m para fck > 50 MPa; valores arredondados para cima
 - Tabela de bitolas: perímetro e massa recalculados (7 850 kg/m³ × área nominal), coincidindo com a NBR 7480
 - Armaduras de laje: recalculadas com a área exata (ex.: φ5 c/6 = 3,27 cm²/m; φ20 c/29 = 10,83 cm²/m)

  🛠️ Arquitetura

Componente	Responsabilidade
App.xaml.cs	Inicialização, instância única, ícone da bandeja
Services/TrayIcon.cs	NotifyIcon + menu de contexto + "Iniciar com o Windows"
MainWindow.xaml(.cs)	Painel flyout (posicionamento junto à bandeja, animação, abas)
Norma/Nbr6118.cs	Expressões da norma (fctm, Eci, ηc, fbd, ℓb, α0t, β1...)
Norma/Tabelas.cs	Definição de todas as tabelas de referência
Controls/RefTableView.cs	Renderização genérica das tabelas
ViewModels/*	Calculadoras, quantitativo e renomeador

  🧩 Requisitos e uso

Windows (desktop) com .NET 10 SDK.

dotnet run

dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true

Resultado: um único executável (RefTab.exe) auto-contido. Para compilar fora do Windows (apenas verificação), use `dotnet build -p:EnableWindowsTargeting=true`.


🤖 Sobre uso de Inteligência Artificial

Este projeto foi desenvolvido com suporte de ferramentas de IA (assistência de código e organização de lógica), e todo o conteúdo foi revisado e corrigido por mim — Lucas Andrade — Engenheiro Civil.
