using RefTab.Models;
using static RefTab.Norma.Nbr6118;

namespace RefTab.Norma
{
    /// <summary>Tabelas de referência baseadas na ABNT NBR 6118:2026.</summary>
    public static class Tabelas
    {
        private const string N = "NBR 6118:2026";

        // ==================================================================== ARMADURAS
        public static RefTable ArmaduraLaje()
        {
            double[] phis = { 5, 6.3, 8, 10, 12.5, 16, 20, 25 };
            var rows = new List<RefRow>();
            for (var s = 5; s <= 30; s++)
            {
                var cells = new List<string> { s.ToString() };
                cells.AddRange(phis.Select(phi => F(BarArea(phi) * 100 / s)));
                rows.Add(s == 20 ? RefRow.Highlight(cells.ToArray()) : RefRow.Of(cells.ToArray()));
            }

            return new RefTable
            {
                Title = "Armaduras para laje – As (cm²/m)",
                Keywords = "armadura laje espaçamento bitola área de aço por metro",
                Reference = "As = Aφ · 100 / s",
                Accent = Accent.Blue,
                Groups = new[] { new HeaderGroup("", 1), new HeaderGroup("φ (mm)", phis.Length) },
                Columns = new[] { "c/ (cm)" }.Concat(phis.Select(Phi)).ToArray(),
                Rows = rows,
                Notes = "Espaçamento máx. da armadura principal: menor entre 2h e 20 cm (φ ≥ 20 mm: 15φ). " +
                        "Secundária: ≥ 20 % da principal, ≥ 0,9 cm²/m e s ≤ 33 cm (20.1 e Tabela 19.1). φ ≤ h/8."
            };
        }

        public static RefTable Bitolas()
        {
            var rows = Bars.Select(phi =>
            {
                var area = BarArea(phi);
                return RefRow.Of(
                    Phi(phi),
                    F(area, 3),
                    F(Math.PI * phi / 10, 2),
                    F(area * 1e-4 * SteelDensity, 3),
                    phi < 6 ? "CA-60 (fio)" : phi >= 32 ? "CA-50 *" : "CA-50");
            }).ToList();

            return new RefTable
            {
                Title = "Tabela de bitolas",
                Keywords = "diâmetro barra fio massa peso perímetro",
                Reference = "NBR 7480 / " + N + " 8.3.3",
                Accent = Accent.Teal,
                Columns = new[] { "φ (mm)", "Área (cm²)", "Perím. (cm)", "Massa (kg/m)", "Uso" },
                Rows = rows,
                Notes = "Massa calculada com ρaço = 7 850 kg/m³ (8.3.3). * φ ≥ 32 mm: η3 = (132 − φ)/100 na aderência; " +
                        "traspasse não permitido para φ > 32 mm (9.5.2)."
            };
        }

        public static RefTable AreaPorNumeroDeBarras()
        {
            double[] phis = { 5, 6.3, 8, 10, 12.5, 16, 20, 25, 32 };
            var rows = new List<RefRow>();
            for (var n = 1; n <= 12; n++)
            {
                var cells = new List<string> { n.ToString() };
                cells.AddRange(phis.Select(phi => F(BarArea(phi) * n)));
                rows.Add(RefRow.Of(cells.ToArray()));
            }

            return new RefTable
            {
                Title = "Área de aço por número de barras (cm²)",
                Keywords = "viga pilar quantidade de barras",
                Accent = Accent.Teal,
                Groups = new[] { new HeaderGroup("", 1), new HeaderGroup("φ (mm)", phis.Length) },
                Columns = new[] { "nº" }.Concat(phis.Select(Phi)).ToArray(),
                Rows = rows
            };
        }

        // ==================================================================== ANCORAGEM
        public static RefTable Ancoragem()
        {
            string[] acos = { "CA-25", "CA-50", "CA-60" };
            var rows = ConcreteClasses.Select(fck =>
            {
                var cells = new List<string> { "C" + fck };
                foreach (var aco in acos)
                {
                    cells.Add(LbPhi(fck, aco, true));
                    cells.Add(LbPhi(fck, aco, false));
                }

                return RefRow.Of(cells.ToArray());
            }).ToList();

            return new RefTable
            {
                Title = "Comprimento de ancoragem básico lb (em φ)",
                Keywords = "ancoragem aderência boa má lb comprimento CA-50 CA-60 CA-25",
                Reference = N + " 9.4.2.4",
                Accent = Accent.Amber,
                Groups = new[]
                {
                    new HeaderGroup("Concreto", 1), new HeaderGroup("CA-25 (η1 = 1,0)", 2),
                    new HeaderGroup("CA-50 (η1 = 2,25)", 2), new HeaderGroup("CA-60 (η1 = 1,0)", 2)
                },
                Columns = new[] { "", "Boa", "Má", "Boa", "Má", "Boa", "Má" },
                Rows = rows,
                Notes = "lb = φ·fyd / (4·fbd) ≥ 25φ; fbd = η1·η2·η3·fctd; γc = 1,4; γs = 1,15; φ < 32 mm; valores arredondados para cima. " +
                        "Atenção: na NBR 6118:2026 (Tabela 8.2) o CA-60 passou a ter η1 = 1,00 (era 1,4 na edição de 2014), " +
                        "o que aumenta o lb do CA-60. Sem ganchos e As,calc = As,ef. Use a calculadora abaixo para lb,nec e traspasse."
            };
        }

        private static string LbPhi(double fck, string aco, bool boa)
        {
            const double phi = 10; // resultado em φ independe de φ para φ < 32 mm
            return Math.Ceiling(Lb(fck, aco, boa, phi) / phi - 1e-9).ToString();
        }

        public static RefTable Alpha0t() => new()
        {
            Title = "Coeficiente α0t – emendas por traspasse",
            Keywords = "traspasse emenda transpasse",
            Reference = N + " Tabela 9.4",
            Accent = Accent.Amber,
            Columns = new[] { "Barras emendadas na mesma seção", "≤ 20 %", "25 %", "33 %", "50 %", "> 50 %" },
            Widths = new[] { 2.6, 1, 1, 1, 1, 1 },
            Rows = new[] { RefRow.Of("α0t", "1,2", "1,4", "1,6", "1,8", "2,0") },
            Notes = "ℓ0t = α0t·ℓb,nec ≥ ℓ0t,mín = máx(0,3·α0t·ℓb; 15φ; 200 mm). Comprimidas: ℓ0c = ℓb,nec ≥ máx(0,6·ℓb; 15φ; 200 mm). " +
                    "Mesma seção: extremidades a menos de 0,2·ℓ0. Distância livre > 4φ: somar a distância livre."
        };

        public static RefTable ProporcaoEmendas() => new()
        {
            Title = "Proporção máxima de barras tracionadas emendadas",
            Reference = N + " Tabela 9.3",
            Accent = Accent.Amber,
            Groups = new[] { new HeaderGroup("Tipo de barra", 1), new HeaderGroup("Situação", 1), new HeaderGroup("Carregamento", 2) },
            Columns = new[] { "", "", "Estático", "Dinâmico" },
            Widths = new[] { 1.2, 1.6, 1, 1 },
            Rows = new[]
            {
                RefRow.Of("Alta aderência", "Em uma camada", "100 %", "100 %"),
                RefRow.Of("Alta aderência", "Mais de uma camada", "50 %", "50 %"),
                RefRow.Of("Lisa", "φ < 16 mm", "50 %", "25 %"),
                RefRow.Of("Lisa", "φ ≥ 16 mm", "25 %", "25 %")
            },
            Notes = "Armadura permanentemente comprimida ou de distribuição: todas podem ser emendadas na mesma seção."
        };

        public static RefTable PinosDobramento() => new()
        {
            Title = "Diâmetro dos pinos de dobramento (D)",
            Keywords = "gancho dobra dobramento estribo pino",
            Reference = N + " Tabelas 9.1 e 9.2",
            Accent = Accent.Amber,
            Groups = new[] { new HeaderGroup("Elemento", 1), new HeaderGroup("Bitola (mm)", 1), new HeaderGroup("Tipo de aço", 3) },
            Columns = new[] { "", "", "CA-25", "CA-50", "CA-60" },
            Widths = new[] { 1.6, 1.2, 1, 1, 1 },
            Rows = new[]
            {
                RefRow.Of("Ganchos (long.)", "φ < 20", "4φ", "5φ", "6φ"),
                RefRow.Of("Ganchos (long.)", "φ ≥ 20", "5φ", "8φ", "–"),
                RefRow.Of("Estribos", "φt ≤ 10", "3φt", "3φt", "3φt"),
                RefRow.Of("Estribos", "10 < φt < 20", "4φt", "5φt", "–"),
                RefRow.Of("Estribos", "φt ≥ 20", "5φt", "8φt", "–")
            },
            Notes = "Ganchos (9.4.2.3): semicircular ponta ≥ 2φ; 45° ponta ≥ 4φ; 90° ponta ≥ 8φ (lisas: só semicircular). " +
                    "Estribos (9.4.6.1): 135°/semicircular ponta 5φt ≥ 5 cm; 90° ponta 10φt ≥ 7 cm. Solda no trecho curvo: D ≥ 20φ."
        };

        // ==================================================================== CONCRETO
        public static RefTable PropriedadesConcreto(double alphaE, string agregado)
        {
            var rows = ConcreteClasses.Select(fck => RefRow.Of(
                "C" + fck,
                F(Fcd(fck)),
                F(Fctm(fck)),
                F(FctkInf(fck)),
                F(FctkSup(fck)),
                F(Fctd(fck)),
                F(Eci(fck, alphaE) / 1000, 1),
                F(AlphaI(fck), 3),
                F(Ecs(fck, alphaE) / 1000, 1),
                F(Gc(fck, alphaE) / 1000, 1))).ToList();

            return new RefTable
            {
                Title = $"Propriedades do concreto – agregado: {agregado} (αE = {F(alphaE, 1)})",
                Reference = N + " 8.2",
                Accent = Accent.Green,
                Groups = new[] { new HeaderGroup("", 1), new HeaderGroup("Resistências (MPa)", 5), new HeaderGroup("Módulos (GPa)", 4) },
                Columns = new[] { "Classe", "fcd", "fct,m", "fctk,inf", "fctk,sup", "fctd", "Eci", "αi", "Ecs", "Gc" },
                Rows = rows,
                Notes = "fct,m = 0,3·fck^(2/3) (fck ≤ 50) ou 2,12·ln[1 + 0,1(fck + 8)]; fctk,inf = 0,7 fct,m; fctk,sup = 1,3 fct,m; " +
                        "fcd = fck/1,4; fctd = fctk,inf/1,4. Eci = αE·5600√fck (fck ≤ 50) ou 21,5·10³·αE·(fck/10 + 1,25)^(1/3); " +
                        "Ecs = αi·Eci; Gc = Ecs/2,4; ν = 0,2."
            };
        }

        public static RefTable ParametrosElu()
        {
            var rows = ConcreteClasses.Select(fck => RefRow.Of(
                "C" + fck,
                F(EtaC(fck), 3),
                F(AlphaC(fck), 3),
                F(Lambda(fck), 3),
                F(ExpoenteN(fck), 2),
                F(EpsC2(fck), 2),
                F(EpsCu(fck), 2),
                F(0.85 * EtaC(fck) * Fcd(fck)),
                F(XdLim(fck)),
                F(RhoMin(fck), 3))).ToList();

            return new RefTable
            {
                Title = "Parâmetros para o ELU (diagramas e dutilidade)",
                Reference = N + " 8.2.10 / 17.2.2 / 17.3.5",
                Accent = Accent.Green,
                Columns = new[] { "Classe", "ηc", "αc", "λ", "n", "εc2 ‰", "εcu ‰", "0,85ηc·fcd", "x/d lim", "ρmín %" },
                Rows = rows,
                Notes = "ηc = 1 (fck ≤ 40) ou (40/fck)^(1/3) – fator de fragilidade. Retangular: y = λx com tensão αc·ηc·fcd " +
                        "(0,9·αc·ηc·fcd se a largura diminuir em direção à borda comprimida). x/d ≤ 0,45 (fck ≤ 50) ou 0,35 (14.6.4.3). " +
                        "ρmín (Tabela 17.3): CA-50, d/h = 0,8, γc = 1,4, γs = 1,15, seção retangular; mínimo absoluto 0,15 %."
            };
        }

        public static RefTable Beta1()
        {
            int[] dias = { 3, 7, 14, 21, 28 };
            (string Cimento, double S)[] tipos =
            {
                ("CP III e CP IV", 0.38),
                ("CP I e CP II", 0.25),
                ("CP V-ARI / ≥ C60", 0.20)
            };

            return new RefTable
            {
                Title = "Evolução da resistência – β1 = fckj / fck",
                Reference = N + " 12.3.3",
                Accent = Accent.Green,
                Groups = new[] { new HeaderGroup("Cimento", 1), new HeaderGroup("s", 1), new HeaderGroup("Idade t (dias)", dias.Length) },
                Columns = new[] { "", "" }.Concat(dias.Select(d => d.ToString())).ToArray(),
                Widths = new[] { 2.0, 0.8, 1, 1, 1, 1, 1 },
                Rows = tipos.Select(t => RefRow.Of(new[] { t.Cimento, F(t.S) }.Concat(dias.Select(d => F(Nbr6118.Beta1(d, t.S), 3))).ToArray())).ToList(),
                Notes = "β1 = exp{ s·[1 − (28/t)^½] }; fcd = β1·fck/γc para verificações antes de 28 dias."
            };
        }

        public static RefTable FluenciaRetracao() => new()
        {
            Title = "Fluência φ(t∞,t0) e retração εcs(t∞,t0)",
            Reference = N + " Tabela 8.1",
            Accent = Accent.Green,
            Groups = new[]
            {
                new HeaderGroup("Umidade ambiente (%)", 2), new HeaderGroup("40", 2), new HeaderGroup("55", 2),
                new HeaderGroup("75", 2), new HeaderGroup("90", 2)
            },
            Columns = new[] { "Grandeza", "t0 (dias)", "20", "60", "20", "60", "20", "60", "20", "60" },
            Widths = new[] { 1.6, 0.9, 1, 1, 1, 1, 1, 1, 1, 1 },
            Rows = new[]
            {
                RefRow.Section("Espessura fictícia 2Ac/u (cm) nas colunas: 20 | 60"),
                RefRow.Of("φ C20–C45", "5", "4,6", "3,8", "3,9", "3,3", "2,8", "2,4", "2,0", "1,9"),
                RefRow.Of("φ C20–C45", "30", "3,4", "3,0", "2,9", "2,6", "2,2", "2,0", "1,6", "1,5"),
                RefRow.Of("φ C20–C45", "60", "2,9", "2,7", "2,5", "2,3", "1,9", "1,8", "1,4", "1,4"),
                RefRow.Of("φ C50–C90", "5", "2,7", "2,4", "2,4", "2,1", "1,9", "1,8", "1,6", "1,5"),
                RefRow.Of("φ C50–C90", "30", "2,0", "1,8", "1,7", "1,6", "1,4", "1,3", "1,1", "1,1"),
                RefRow.Of("φ C50–C90", "60", "1,7", "1,6", "1,5", "1,4", "1,2", "1,2", "1,0", "1,0"),
                RefRow.Of("εcs ‰", "5", "−0,53", "−0,47", "−0,48", "−0,43", "−0,36", "−0,32", "−0,18", "−0,15"),
                RefRow.Of("εcs ‰", "30", "−0,44", "−0,45", "−0,41", "−0,41", "−0,33", "−0,31", "−0,17", "−0,15"),
                RefRow.Of("εcs ‰", "60", "−0,39", "−0,43", "−0,36", "−0,40", "−0,30", "−0,31", "−0,17", "−0,15")
            },
            Notes = "Interpolação linear permitida. Válida para tensões < 0,5 fc no primeiro carregamento, concretos plásticos " +
                    "e cimento Portland comum, temperatura de 0 °C a 40 °C."
        };

        public static RefTable ConstantesMateriais() => new()
        {
            Title = "Constantes dos materiais",
            Reference = N + " 8.2 / 8.3",
            Accent = Accent.Green,
            Columns = new[] { "Propriedade", "Valor", "Item" },
            Widths = new[] { 2.4, 1.6, 0.8 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Of("Massa específica – concreto simples", "2 400 kg/m³", "8.2.2"),
                RefRow.Of("Massa específica – concreto armado", "2 500 kg/m³", "8.2.2"),
                RefRow.Of("Coef. dilatação térmica (concreto e aço)", "10⁻⁵ /°C", "8.2.3"),
                RefRow.Of("Coeficiente de Poisson ν", "0,2", "8.2.9"),
                RefRow.Of("Módulo transversal Gc", "Ecs / 2,4", "8.2.9"),
                RefRow.Of("Módulo de elasticidade do aço Es", "210 GPa", "8.3.5"),
                RefRow.Of("Massa específica do aço", "7 850 kg/m³", "8.3.3"),
                RefRow.Of("fyk CA-25 / CA-50 / CA-60", "250 / 500 / 600 MPa", "8.3"),
                RefRow.Of("fyd CA-25 / CA-50 / CA-60", "217,4 / 434,8 / 521,7 MPa", "8.3"),
                RefRow.Of("εyd CA-25 / CA-50 / CA-60", "1,04 / 2,07 / 2,48 ‰", "8.3.6"),
                RefRow.Of("αE basalto/diabásio · granito/gnaisse", "1,2 · 1,0", "8.2.8"),
                RefRow.Of("αE calcário · arenito", "0,9 · 0,7", "8.2.8"),
                RefRow.Of("Classes abrangidas", "C20 a C90 (CA ≥ C20; CP ≥ C25)", "8.2.1")
            }
        };

        // ==================================================================== DURABILIDADE
        public static RefTable ClassesConsequencia() => new()
        {
            Title = "Classes de consequência (avaliação técnica de projeto)",
            Reference = N + " Tabela 5.1",
            Accent = Accent.Rose,
            Columns = new[] { "Classe", "Casos típicos" },
            Widths = new[] { 0.6, 4 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Of("CC3", "Arquibancadas, salas de concerto, cinemas, teatros, hospitais, escolas, ginásios, arenas, shopping centers, " +
                                 "edifícios residenciais e comerciais com mais de 5 pavimentos habitáveis, subsolos de qualquer tipo, " +
                                 "muros de contenção > 2,5 m de empuxo, estações, aeroportos, pontes, viadutos, passarelas, obras industriais, " +
                                 "portuárias, de mineração, telecomunicações e energia, estádios, reformas com eliminação de pilares, barragens, " +
                                 "marquises, silos, balanços > 3 m e estruturas protendidas."),
                RefRow.Of("CC2", "Edifícios residenciais multifamiliares e comerciais com até 5 pavimentos habitáveis, muros de contenção " +
                                 "até 2,5 m de empuxo, pequenas reformas sem eliminação de pilares e acréscimos de carga ≤ 5 % do total."),
                RefRow.Of("CC1", "Residências unifamiliares com até 2 pavimentos habitáveis, edifícios agrícolas normalmente não ocupados " +
                                 "permanentemente por pessoas.")
            },
            Notes = "ATP obrigatória em todos os projetos (5.3.1). CC3: modelos e análises independentes pelo avaliador. " +
                    "CC1/CC2: análise do memorial; ATP pode ser dispensada em comum acordo formalizado (5.3.5). Na dúvida, adotar CC3."
        };

        public static RefTable ClassesAgressividade() => new()
        {
            Title = "Classes de agressividade ambiental (CAA)",
            Reference = N + " Tabela 6.1",
            Accent = Accent.Rose,
            Columns = new[] { "CAA", "Agressividade", "Ambiente", "Risco de deterioração" },
            Widths = new[] { 0.6, 1.2, 2.2, 1.4 },
            Rows = new[]
            {
                RefRow.Of("I", "Fraca", "Rural / Submerso", "Insignificante"),
                RefRow.Of("II", "Moderada", "Urbano ᵃ ᵇ", "Pequeno"),
                RefRow.Of("III", "Forte", "Marinho ᵃ / Industrial ᵃ ᵇ", "Grande"),
                RefRow.Of("IV", "Muito forte", "Industrial ᵃ ᶜ / Respingos de maré", "Elevado")
            },
            Notes = "a) Ambientes internos secos (salas, dormitórios, banheiros, cozinhas, áreas de serviço) ou concreto revestido com " +
                    "argamassa e pintura: pode-se admitir uma classe mais branda. b) Clima seco (UR ≤ 65 %) ou partes protegidas de chuva: " +
                    "uma classe mais branda. c) Ambientes quimicamente agressivos (tanques industriais, galvanoplastia, celulose, " +
                    "fertilizantes, indústrias químicas, solo/água contaminados)."
        };

        public static RefTable QualidadeConcreto() => new()
        {
            Title = "Qualidade do concreto × agressividade",
            Reference = N + " Tabela 7.1",
            Accent = Accent.Rose,
            Groups = new[] { new HeaderGroup("Concreto", 1), new HeaderGroup("Tipo", 1), new HeaderGroup("Classe de agressividade", 4) },
            Columns = new[] { "", "", "I", "II", "III", "IV" },
            Widths = new[] { 1.8, 0.7, 1, 1, 1, 1 },
            Rows = new[]
            {
                RefRow.Of("Relação a/c (massa)", "CA", "≤ 0,65", "≤ 0,60", "≤ 0,55", "≤ 0,45"),
                RefRow.Of("Relação a/c (massa)", "CP", "≤ 0,60", "≤ 0,55", "≤ 0,50", "≤ 0,45"),
                RefRow.Of("Classe (NBR 8953)", "CA", "≥ C20", "≥ C25", "≥ C30", "≥ C40"),
                RefRow.Of("Classe (NBR 8953)", "CP", "≥ C25", "≥ C30", "≥ C35", "≥ C40")
            },
            Notes = "CA = concreto armado; CP = concreto protendido. Consumo mínimo de cimento conforme NBR 12655. " +
                    "Proibidos aditivos à base de cloreto (7.4.4)."
        };

        public static RefTable Cobrimentos() => new()
        {
            Title = "Cobrimento nominal cnom (mm) – Δc = 10 mm",
            Keywords = "cobrimento cnom laje viga pilar solo",
            Reference = N + " Tabela 7.2",
            Accent = Accent.Rose,
            Groups = new[] { new HeaderGroup("Estrutura", 1), new HeaderGroup("Elemento", 1), new HeaderGroup("Classe de agressividade", 4) },
            Columns = new[] { "", "", "I", "II", "III", "IV ᶜ" },
            Widths = new[] { 1.3, 1.6, 1, 1, 1, 1 },
            Rows = new[]
            {
                RefRow.Of("Concreto armado", "Laje ᵇ", "20", "25", "35", "45"),
                RefRow.Of("Concreto armado", "Viga ᵇ / Pilar", "25", "30", "40", "50"),
                RefRow.Of("Concreto armado", "Em contato com o solo ᵈ", "30", "30", "40", "50"),
                RefRow.Of("Protendido ᵃ", "Laje", "25", "30", "40", "50"),
                RefRow.Of("Protendido ᵃ", "Viga / Pilar", "30", "35", "45", "55")
            },
            Notes = "cnom = cmín + Δc. Δc = 5 mm (redução de 5 mm) só com controle rigoroso explícito em projeto (7.4.7.4). " +
                    "Concreto de classe superior à mínima: redução de até 5 mm. cnom ≥ φbarra, ≥ φfeixe, ≥ 0,5φbainha; dmáx ≤ 1,2·cnom. " +
                    "a) Cobrimento da bainha/cabos; passiva segue CA. b) Face superior com contrapiso/revestimento: cnom ≥ 15 mm. " +
                    "c) Reservatórios, ETA/ETE, esgoto: usar CAA IV. d) Pilares junto às fundações: cnom ≥ 45 mm."
        };

        public static RefTable Fissuracao() => new()
        {
            Title = "Exigências de durabilidade – fissuração",
            Keywords = "fissura fissuração abertura wk protendido",
            Reference = N + " Tabela 13.4",
            Accent = Accent.Rose,
            Columns = new[] { "Concreto", "Protensão", "CAA", "Exigência", "Combinação" },
            Widths = new[] { 1.4, 1, 1.1, 1.5, 1.3 },
            Rows = new[]
            {
                RefRow.Of("Simples", "–", "I a IV", "Não há", "–"),
                RefRow.Of("Armado", "–", "I", "ELS-W wk ≤ 0,4 mm", "Frequente"),
                RefRow.Of("Armado", "–", "II e III", "ELS-W wk ≤ 0,3 mm", "Frequente"),
                RefRow.Of("Armado", "–", "IV", "ELS-W wk ≤ 0,2 mm", "Frequente"),
                RefRow.Section("Protendido nível 1 (parcial)"),
                RefRow.Of("Nível 1", "Pré-tração", "I", "ELS-W wk ≤ 0,2 mm", "Frequente"),
                RefRow.Of("Nível 1", "Pós-tração", "I e II", "ELS-W wk ≤ 0,2 mm", "Frequente"),
                RefRow.Section("Protendido nível 2 (limitada) – verificar as duas condições"),
                RefRow.Of("Nível 2", "Pré-tração", "I e II", "ELS-F", "Frequente"),
                RefRow.Of("Nível 2", "Pós-tração", "I a IV", "ELS-D ᵃ", "Quase permanente"),
                RefRow.Section("Protendido nível 3 (completa) – verificar as duas condições"),
                RefRow.Of("Nível 3", "Pré-tração", "I a IV", "ELS-F", "Rara"),
                RefRow.Of("Nível 3", "Pós-tração", "I a IV", "ELS-D ᵃ", "Frequente")
            },
            Notes = "a) A critério do projetista, ELS-D pode ser substituído por ELS-DP com ap = 50 mm. Lajes protendidas: basta ELS-F " +
                    "na combinação frequente. CAA III e IV: cordoalhas não aderentes com proteção especial nas ancoragens."
        };

        public static RefTable DiametroEspacamentoFissuracao() => new()
        {
            Title = "Controle de fissuração sem cálculo de wk",
            Reference = N + " Tabela 17.2",
            Accent = Accent.Rose,
            Groups = new[] { new HeaderGroup("Tensão", 1), new HeaderGroup("Sem armadura ativa", 2), new HeaderGroup("Com armadura ativa", 2) },
            Columns = new[] { "σs (MPa)", "φmáx (mm)", "smáx (cm)", "φmáx (mm)", "smáx (cm)" },
            Rows = new[]
            {
                RefRow.Of("160", "32", "30", "25", "20"),
                RefRow.Of("200", "25", "25", "16", "15"),
                RefRow.Of("240", "20", "20", "12,5", "10"),
                RefRow.Of("280", "16", "15", "8", "5"),
                RefRow.Of("320", "12,5", "10", "6", "–"),
                RefRow.Of("360", "10", "5", "–", "–"),
                RefRow.Of("400", "8", "–", "–", "–")
            },
            Notes = "Barras de alta aderência; σsi no estádio II (αe = 15). Atende wk ≈ 0,3 mm (CA) e 0,2 mm (CP)."
        };

        // ==================================================================== AÇÕES E SEGURANÇA
        public static RefTable GammaF() => new()
        {
            Title = "Coeficiente γf = γf1·γf3 (ELU)",
            Keywords = "gama majoração coeficiente de ponderação ações",
            Reference = N + " Tabela 11.1",
            Accent = Accent.Violet,
            Groups = new[]
            {
                new HeaderGroup("Combinação", 1), new HeaderGroup("Permanentes (g)", 2), new HeaderGroup("Variáveis (q)", 2),
                new HeaderGroup("Protensão (p)", 2), new HeaderGroup("Recalque/retração", 2)
            },
            Columns = new[] { "", "D", "F", "G", "T", "D", "F", "D", "F" },
            Widths = new[] { 1.8, 1, 1, 1, 1, 1, 1, 1, 1 },
            Rows = new[]
            {
                RefRow.Of("Normais", "1,4 ᵃ", "1,0", "1,4", "1,2", "1,2", "0,9", "1,2", "0"),
                RefRow.Of("Especiais/construção", "1,3", "1,0", "1,2", "1,0", "1,2", "0,9", "1,2", "0"),
                RefRow.Of("Excepcionais", "1,2", "1,0", "1,0", "0", "1,2", "0,9", "0", "0")
            },
            Notes = "D = desfavorável; F = favorável; G = variáveis em geral; T = temperatura. a) Permanentes de pequena variabilidade " +
                    "(ex.: peso próprio de pré-moldados): 1,3. Pilares/pilares-parede e lajes em balanço com espessura < 19 cm: multiplicar por γn."
        };

        public static RefTable GammaF2() => new()
        {
            Title = "Fatores de combinação ψ0 e de redução ψ1, ψ2",
            Reference = N + " Tabela 11.2",
            Accent = Accent.Violet,
            Columns = new[] { "Ações", "ψ0", "ψ1", "ψ2" },
            Widths = new[] { 3.4, 0.7, 0.7, 0.7 },
            Rows = new[]
            {
                RefRow.Section("Cargas de utilização de edificações"),
                RefRow.Of("Sem predominância de equipamentos fixos nem elevada concentração de pessoas (residencial, hospedagem)", "0,5", "0,4", "0,3"),
                RefRow.Of("Com predominância de equipamentos fixos ou elevada concentração de pessoas (comercial, escritórios, público)", "0,7", "0,6", "0,4"),
                RefRow.Of("Bibliotecas, arquivos, oficinas e garagens", "0,8", "0,7", "0,6"),
                RefRow.Section("Outras ações"),
                RefRow.Of("Vento – pressão dinâmica (geral)", "0,6", "0,3", "0"),
                RefRow.Of("Temperatura – variações uniformes", "0,6", "0,5", "0,3")
            },
            Notes = "ELS: γf2 = 1 (rara), ψ1 (frequente), ψ2 (quase permanente). Pontes e fadiga: ver Seção 23.",
            LeftAligned = true
        };

        public static RefTable Combinacoes() => new()
        {
            Title = "Combinações de ações (resumo)",
            Reference = N + " 11.8",
            Accent = Accent.Violet,
            Columns = new[] { "Combinação", "Expressão" },
            Widths = new[] { 1.4, 3.6 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Of("ELU normal", "Fd = γg·Fgk + γεg·Fεgk + γq·(Fq1k + Σψ0j·Fqjk) + γεq·ψ0ε·Fεqk"),
                RefRow.Of("ELS quase perm.", "Fd,ser = ΣFgi,k + Σψ2j·Fqj,k"),
                RefRow.Of("ELS frequente", "Fd,ser = ΣFgi,k + ψ1·Fq1,k + Σψ2j·Fqj,k"),
                RefRow.Of("ELS rara", "Fd,ser = ΣFgi,k + Fq1,k + Σψ1j·Fqj,k")
            },
            Notes = "Fq1k = ação variável principal. Flecha de longa duração: combinação quase permanente (13.3, Nota 5)."
        };

        public static RefTable GammaCS() => new()
        {
            Title = "Coeficientes de ponderação das resistências",
            Keywords = "gama minoração gamac gamas concreto aço",
            Reference = N + " Tabela 12.1",
            Accent = Accent.Violet,
            Columns = new[] { "Combinações", "Concreto γc", "Aço γs" },
            Widths = new[] { 2.0, 1, 1 },
            Rows = new[]
            {
                RefRow.Of("Normais", "1,4", "1,15"),
                RefRow.Of("Especiais ou de construção", "1,2", "1,15"),
                RefRow.Of("Excepcionais", "1,2", "1,0")
            },
            Notes = "Condições desfavoráveis de execução: γc × 1,1. Testemunhos extraídos: γc / 1,1. CA-25 sem controle (obras pequenas): γs × 1,1. " +
                    "ELS: γm = 1,0. Pré-moldados: NBR 9062."
        };

        public static RefTable GammaN() => new()
        {
            Title = "Coeficiente adicional γn = 1,95 − 0,05·b",
            Reference = N + " Tabelas 13.1 e 13.2",
            Accent = Accent.Violet,
            Columns = new[] { "b ou h (cm)", "≥ 19", "18", "17", "16", "15", "14", "13", "12", "11", "10" },
            Widths = new[] { 2.2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            Rows = new[]
            {
                RefRow.Of("Pilares / pilares-parede", "1,00", "1,05", "1,10", "1,15", "1,20", "1,25", "–", "–", "–", "–"),
                RefRow.Of("Lajes em balanço", "1,00", "1,05", "1,10", "1,15", "1,20", "1,25", "1,30", "1,35", "1,40", "1,45")
            },
            Notes = "Pilares: menor dimensão ≥ 19 cm (14 a 19 cm com γn) e área ≥ 360 cm². Lajes em balanço: h ≥ 10 cm. " +
                    "γn majora os esforços solicitantes finais de cálculo."
        };

        // ==================================================================== LIMITES / DETALHAMENTO
        public static RefTable DimensoesMinimas() => new()
        {
            Title = "Dimensões-limites",
            Keywords = "dimensão mínima espessura largura laje viga pilar furo abertura nervurada",
            Reference = N + " 13.2",
            Accent = Accent.Blue,
            Columns = new[] { "Elemento", "Limite", "Item" },
            Widths = new[] { 2.2, 2.6, 0.7 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Of("Vigas – largura", "≥ 12 cm (excepcional: ≥ 10 cm)", "13.2.2"),
                RefRow.Of("Vigas-parede – largura", "≥ 15 cm (excepcional: ≥ 10 cm)", "13.2.2"),
                RefRow.Of("Pilares e pilares-parede", "≥ 19 cm (14–19 cm com γn); Ac ≥ 360 cm²", "13.2.3"),
                RefRow.Of("Laje maciça de cobertura (não balanço)", "h ≥ 7 cm", "13.2.4.1"),
                RefRow.Of("Laje maciça de piso (não balanço)", "h ≥ 8 cm", "13.2.4.1"),
                RefRow.Of("Laje em balanço", "h ≥ 10 cm (com γn)", "13.2.4.1"),
                RefRow.Of("Laje c/ veículos ≤ 30 kN", "h ≥ 10 cm", "13.2.4.1"),
                RefRow.Of("Laje c/ veículos > 30 kN", "h ≥ 12 cm", "13.2.4.1"),
                RefRow.Of("Laje protendida apoiada em vigas", "h ≥ 15 cm; ≥ ℓ/42 (biapoiada), ≥ ℓ/50 (contínua)", "13.2.4.1"),
                RefRow.Of("Laje lisa / laje-cogumelo", "h ≥ 16 cm / h ≥ 14 cm (fora do capitel)", "13.2.4.1"),
                RefRow.Of("Nervurada – mesa", "≥ ℓ0/15 e ≥ 4 cm; tubos φ ≤ 10 mm: ≥ 5 cm; φ > 10: 4 cm + φ (cruzamento: 4 cm + 2φ)", "13.2.4.2"),
                RefRow.Of("Nervurada – nervura", "bw ≥ 5 cm; < 8 cm sem armadura de compressão", "13.2.4.2"),
                RefRow.Of("Nervurada – entre eixos", "≤ 65 cm: dispensa flexão da mesa; 65–110 cm: verificar mesa e nervura como viga; > 110 cm: mesa como laje maciça", "13.2.4.2"),
                RefRow.Of("Furos em vigas (dispensa)", "≤ 12×12 cm ou φ12,5 cm e ≤ h/3; a ≥ 2h do apoio; entre furos ≥ 2h; face ≥ 5 cm e ≥ 2c", "13.2.5.1"),
                RefRow.Of("Aberturas em lajes (dispensa)", "≤ ℓx/10; a ≥ ℓ/4 do apoio; entre aberturas > ℓx/2 (não vale p/ lisas/cogumelo)", "13.2.5.2")
            }
        };

        public static RefTable Deslocamentos() => new()
        {
            Title = "Limites para deslocamentos",
            Keywords = "flecha deslocamento deformação contraflecha",
            Reference = N + " Tabela 13.3",
            Accent = Accent.Blue,
            Columns = new[] { "Efeito / exemplo", "Deslocamento a considerar", "Limite" },
            Widths = new[] { 2.3, 2.1, 1.4 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Section("Aceitabilidade sensorial"),
                RefRow.Of("Visual – elementos estruturais", "Total", "ℓ/250"),
                RefRow.Of("Vibrações sentidas no piso", "Cargas variáveis de utilização", "ℓ/350"),
                RefRow.Section("Efeitos estruturais em serviço"),
                RefRow.Of("Coberturas e varandas (drenar água)", "Total", "ℓ/250 ᵃ"),
                RefRow.Of("Pavimentos que devem permanecer planos", "Total", "ℓ/350 + contraflecha ᵇ"),
                RefRow.Of("Ginásios e pistas de boliche", "Após a construção do piso", "ℓ/600"),
                RefRow.Of("Equipamentos sensíveis (laboratórios)", "Após nivelamento do equipamento", "Fabricante"),
                RefRow.Section("Elementos não estruturais"),
                RefRow.Of("Alvenaria, caixilhos e revestimentos", "Após a construção da parede", "ℓ/500 ᶜ e 10 mm"),
                RefRow.Of("Divisórias leves e caixilhos telescópicos", "Após a instalação da divisória", "ℓ/250 ᶜ e 25 mm"),
                RefRow.Of("Movimento lateral de edifícios", "Vento, comb. frequente (ψ1 = 0,30)", "H/1700 e Hi/850 ᵈ"),
                RefRow.Of("Movimentos térmicos verticais", "Diferença de temperatura", "ℓ/400 e 15 mm"),
                RefRow.Of("Movimentos térmicos horizontais", "Diferença de temperatura", "Hi/500"),
                RefRow.Of("Forros – revestimentos colados", "Após a construção do forro", "ℓ/350"),
                RefRow.Of("Forros – pendurados ou com juntas", "Após a construção do forro", "ℓ/175"),
                RefRow.Of("Pontes rolantes – desalinhamento", "Ações de frenação", "H/400")
            },
            Notes = "Balanços: ℓ = 2 × comprimento do balanço. Elementos de superfície: ℓ = menor vão (paredes: direção da parede, ≤ 2 × vão menor). " +
                    "a) Inclinação ou contraflecha para não acumular água. b) Contraflecha isolada não pode gerar desvio > ℓ/350. " +
                    "c) ℓ na direção da parede. d) H = altura total; Hi = desnível entre pavimentos. Flecha diferida: comb. quase permanente."
        };

        public static RefTable DetalhamentoVigas() => new()
        {
            Title = "Detalhamento – vigas",
            Keywords = "viga estribo armadura mínima máxima pele espaçamento",
            Reference = N + " 17.3 / 17.4 / 18.3",
            Accent = Accent.Blue,
            Columns = new[] { "Item", "Requisito", "Ref." },
            Widths = new[] { 1.6, 3.4, 0.7 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Of("As,mín", "Md,mín = 0,8·W0·fctk,sup, com ρ ≥ 0,15 % (ou Tabela 17.3)", "17.3.5.2.1"),
                RefRow.Of("As + A's máx", "≤ 4 % Ac (fora das emendas)", "17.3.5.2.4"),
                RefRow.Of("Armadura de pele", "h > 60 cm: 0,10 % Ac,alma por face, s ≤ 20 cm, CA-50/60, ≤ 5 cm²/m por face", "17.3.5.2.3"),
                RefRow.Of("Espaçamento livre horizontal ah", "≥ 20 mm; ≥ φ (barra, feixe ou luva); ≥ 1,2·dmáx", "18.3.2.2"),
                RefRow.Of("Espaçamento livre vertical av", "≥ 20 mm; ≥ φ (barra, feixe ou luva); ≥ 0,5·dmáx", "18.3.2.2"),
                RefRow.Of("Estribo mínimo", "ρsw = Asw/(bw·s·senα) ≥ 0,2·fct,m/fywk", "17.4.1.1.1"),
                RefRow.Of("Diâmetro do estribo", "5 mm ≤ φt ≤ bw/10 (lisa ≤ 12 mm; tela ≥ 4,2 mm)", "18.3.3.2"),
                RefRow.Of("Espaçamento longitudinal", "Vd ≤ 0,67VRd2: s ≤ 0,6d ≤ 300 mm; senão s ≤ 0,3d ≤ 200 mm", "18.3.3.2"),
                RefRow.Of("Espaçamento transversal ramos", "Vd ≤ 0,20VRd2: ≤ d ≤ 800 mm; senão ≤ 0,6d ≤ 350 mm", "18.3.3.2"),
                RefRow.Of("Ancoragem (extremidade)", "Prolongar ≥ 10φ além do ponto teórico de tensão nula", "18.3.2.3.1")
            }
        };

        public static RefTable DetalhamentoPilares() => new()
        {
            Title = "Detalhamento – pilares",
            Keywords = "pilar estribo armadura mínima máxima espaçamento",
            Reference = N + " 17.3.5.3 / 18.4",
            Accent = Accent.Blue,
            Columns = new[] { "Item", "Requisito", "Ref." },
            Widths = new[] { 1.6, 3.4, 0.7 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Of("As,mín", "0,15·Nd/fyd ≥ 0,4 % Ac", "17.3.5.3.1"),
                RefRow.Of("As,máx", "8 % Ac (inclusive nas emendas)", "17.3.5.3.2"),
                RefRow.Of("Barras longitudinais", "10 mm ≤ φ ≤ b/8; ≥ 1 barra por vértice; circulares ≥ 6 barras", "18.4.2"),
                RefRow.Of("Espaçamento livre", "≥ 20 mm; ≥ φ (barra, feixe ou luva); ≥ 1,2·dmáx", "18.4.2.2"),
                RefRow.Of("Espaçamento entre eixos", "≤ 2 × menor dimensão e ≤ 400 mm", "18.4.2.2"),
                RefRow.Of("Diâmetro do estribo", "φt ≥ 5 mm e ≥ φ/4 (ou φn/4 do feixe)", "18.4.3"),
                RefRow.Of("Espaçamento dos estribos", "≤ 200 mm; ≤ menor dimensão; ≤ 24φ (CA-25) / 12φ (CA-50)", "18.4.3"),
                RefRow.Of("Se φt < φ/4", "smáx = 90 000·(φt²/φ)·(1/fyk)  [mm, MPa]", "18.4.3"),
                RefRow.Of("C55 a C90", "Recomenda-se reduzir smáx dos estribos em 50 % e ganchos a 135°", "18.4.3"),
                RefRow.Of("Pilar-parede", "Maior dimensão > 5 × menor dimensão", "18.5")
            }
        };

        public static RefTable DetalhamentoLajes() => new()
        {
            Title = "Detalhamento – lajes",
            Keywords = "laje armadura mínima negativa positiva espaçamento",
            Reference = N + " 19.3.3 / 20",
            Accent = Accent.Blue,
            Columns = new[] { "Item", "Requisito", "Ref." },
            Widths = new[] { 1.6, 3.4, 0.7 },
            LeftAligned = true,
            Rows = new[]
            {
                RefRow.Of("Diâmetro máximo", "φ ≤ h/8", "20.1"),
                RefRow.Of("Espaçamento principal", "≤ 2h e ≤ 20 cm (φ ≥ 20 mm: ≤ 15φ)", "20.1"),
                RefRow.Of("Armadura secundária", "≥ 20 % da principal; s ≤ 33 cm", "20.1"),
                RefRow.Of("Armadura positiva", "Levar toda até os apoios (sem escalonamento) e ≥ 4 cm além do eixo do apoio", "20.1"),
                RefRow.Of("Negativa – ρs", "≥ ρmín (sem armadura ativa)", "Tab. 19.1"),
                RefRow.Of("Negativa de borda s/ continuidade", "ρs ≥ 0,67ρmín, estendida ≥ 0,15·ℓmenor a partir da face", "Tab. 19.1"),
                RefRow.Of("Positiva – armada em 2 direções", "ρs ≥ 0,67ρmín", "Tab. 19.1"),
                RefRow.Of("Positiva principal – 1 direção", "ρs ≥ ρmín", "Tab. 19.1"),
                RefRow.Of("Positiva secundária – 1 direção", "≥ 20 % da principal; ≥ 0,9 cm²/m; ρs ≥ 0,5ρmín", "Tab. 19.1"),
                RefRow.Of("Estribos em nervuradas", "s ≤ 20 cm", "20.1"),
                RefRow.Of("Lisa/cogumelo c/ ativa não aderente", "Negativa passiva As ≥ 0,00075·h·ℓ", "19.3.3.2")
            },
            Notes = "ρs = As/(bw·h); ρmín conforme 17.3.5.2.1 / Tabela 17.3."
        };

        // ==================================================================== UNIDADES
        public static RefTable Conversao() => new()
        {
            Title = "Conversão de unidades",
            Reference = "g ≈ 10 m/s²",
            Accent = Accent.Violet,
            Columns = new[] { "Tendo", "Multiplicar por", "Obtém" },
            Rows = new[]
            {
                RefRow.Section("Forças"),
                RefRow.Of("tf", "10", "kN"),
                RefRow.Of("kgf", "1/100", "kN"),
                RefRow.Of("kgf", "10", "N"),
                RefRow.Of("tf/m", "10", "kN/m"),
                RefRow.Section("Momentos"),
                RefRow.Of("tf·m", "10", "kN·m"),
                RefRow.Of("kgf·m", "1/100", "kN·m"),
                RefRow.Of("kN·m", "100", "kN·cm"),
                RefRow.Section("Tensões e pressões"),
                RefRow.Of("kgf/cm²", "1/10", "MPa"),
                RefRow.Of("kgf/cm²", "100", "kN/m²"),
                RefRow.Of("kgf/cm²", "1/10", "MN/m²"),
                RefRow.Of("kgf/cm²", "10", "N/cm²"),
                RefRow.Of("kgf/cm²", "1/100", "kN/cm²"),
                RefRow.Of("tf/m²", "10", "kN/m²"),
                RefRow.Of("tf/m²", "1/100", "MPa"),
                RefRow.Of("tf/m²", "1/10", "kgf/cm²"),
                RefRow.Of("MPa", "1000", "kN/m²"),
                RefRow.Of("MPa", "1", "MN/m² = N/mm²"),
                RefRow.Of("MPa", "1/10", "kN/cm²"),
                RefRow.Section("Pesos específicos"),
                RefRow.Of("tf/m³", "10", "kN/m³"),
                RefRow.Of("kgf/m³", "1/100", "kN/m³"),
                RefRow.Highlight("Obtém", "Dividir por", "Tendo")
            },
            Notes = "Conversões de força aproximadas com g ≈ 10 m/s² (exato: 1 kgf = 9,80665 N). Última linha: operação inversa."
        };
    }
}
