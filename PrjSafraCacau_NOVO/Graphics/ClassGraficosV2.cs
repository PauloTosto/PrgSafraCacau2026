using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using AcessoSqlLib;
using SkiaSharp;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using PrjSafraCacauNOVO.Models;

namespace PrjSafraCacauNOVO.Graphics
{
    /// <summary>
    /// ClassGraficosV2 - Migrado para LiveChartsCore 2.0
    /// Usa LiveChartsCore.SkiaSharpView para renderização moderna
    /// </summary>
    internal class ClassGraficosV2
    {
        #region Métodos de Cores (paleta SKColor — self-contained, sem dependência de WPF/LiveCharts v0)

        // Cores nomeadas usadas nas paletas. Mantidas inline para não depender de SKColors.Brushes
        // (algumas cores nomeadas como YellowGreen, BlueViolet, Chocolate não existem em SKColors.X).
        private static readonly SKColor _Orange       = new SKColor(0xFF, 0xA5, 0x00);
        private static readonly SKColor _YellowGreen  = new SKColor(0x9A, 0xCD, 0x32);
        private static readonly SKColor _BlueViolet   = new SKColor(0x8A, 0x2B, 0xE2);
        private static readonly SKColor _Chocolate    = new SKColor(0xD2, 0x69, 0x1E);
        private static readonly SKColor _Green        = new SKColor(0x00, 0x80, 0x00);
        private static readonly SKColor _Red          = new SKColor(0xFF, 0x00, 0x00);
        private static readonly SKColor _Blue         = new SKColor(0x00, 0x00, 0xFF);
        private static readonly SKColor _DarkGray40   = new SKColor(0x40, 0x40, 0x40);
        private static readonly SKColor _DarkBlue     = new SKColor(0x00, 0x00, 0x8B);
        private static readonly SKColor _Coral        = new SKColor(0xFF, 0x7F, 0x50);
        private static readonly SKColor _DarkOrange   = new SKColor(0xFF, 0x8C, 0x00);
        private static readonly SKColor _Cornflower   = new SKColor(0x64, 0x95, 0xED);
        private static readonly SKColor _Azure        = new SKColor(0xF0, 0xFF, 0xFF);
        private static readonly SKColor _CadetBlue    = new SKColor(0x5F, 0x9E, 0xA0);
        private static readonly SKColor _DarkCyan     = new SKColor(0x00, 0x8B, 0x8B);
        private static readonly SKColor _DarkRed      = new SKColor(0x8B, 0x00, 0x00);
        private static readonly SKColor _ForestGreen  = new SKColor(0x22, 0x8B, 0x22);
        private static readonly SKColor _Gold         = new SKColor(0xFF, 0xD7, 0x00);
        private static readonly SKColor _LightBlue    = new SKColor(0xAD, 0xD8, 0xE6);
        private static readonly SKColor _LightCoral   = new SKColor(0xF0, 0x80, 0x80);
        private static readonly SKColor _Gray         = new SKColor(0x80, 0x80, 0x80);

        /// <summary>Cor do setor (versão "forte" — usado em Stroke).</summary>
        public static SKColor CorSetorSK(int cod)
        {
            switch (cod)
            {
                case 2: return _Orange;
                case 3: return _YellowGreen;
                case 4: return _BlueViolet;
                case 5: return _Chocolate;
                case 6: return _Green;
                case 8: return _Red;
                case 9: return _Blue;
                case 21: return _DarkGray40;
                default: return SKColors.Black;
            }
        }

        /// <summary>Cor do setor com transparência alpha 0x40 (versão "fraca" — usado em Fill).</summary>
        public static SKColor CorSetorASK(int cod)
        {
            switch (cod)
            {
                case 2: return _Orange.WithAlpha(0x40);
                case 3: return _YellowGreen.WithAlpha(0x40);
                case 4: return _BlueViolet.WithAlpha(0x40);
                case 5: return _Chocolate.WithAlpha(0x40);
                case 6: return _Green.WithAlpha(0x40);
                case 8: return _Red.WithAlpha(0x40);
                case 9: return _Blue.WithAlpha(0x40);
                case 13: return _YellowGreen;
                case 21: return _DarkGray40.WithAlpha(0x40);
                default: return SKColors.Black.WithAlpha(0x40);
            }
        }

        /// <summary>Cor do estágio (versão forte).</summary>
        public static SKColor CorEstagioSK(int cod)
        {
            switch (cod)
            {
                case 0: return _DarkBlue;
                case 1: return _Coral;
                case 2: return _BlueViolet;
                case 3: return _YellowGreen;
                case 4: return _Chocolate;
                case 5: return _DarkOrange;
                case 6: return _Green;
                case 7: return _Cornflower;
                case 8: return _Red;
                case 9: return _Blue;
                case 10: return _DarkGray40;
                case 11: return _Azure;
                case 12: return _CadetBlue;
                case 13: return _DarkCyan;
                case 14: return _DarkRed;
                case 15: return _ForestGreen;
                case 16: return _DarkBlue;
                case 17: return _Gold;
                default: return SKColors.Black;
            }
        }

        /// <summary>Cor do estágio (versão "A" — alguns índices têm cor mais clara).</summary>
        public static SKColor CorEstagioASK(int cod)
        {
            switch (cod)
            {
                case 0: return _LightBlue;
                case 1: return _LightCoral;
                case 2: return _BlueViolet;
                case 3: return _YellowGreen;
                case 4: return _Chocolate;
                case 5: return _DarkOrange;
                case 6: return _Green;
                case 7: return _Cornflower;
                case 8: return _Red;
                case 9: return _Blue;
                case 10: return _DarkGray40;
                case 11: return _Azure;
                case 12: return _CadetBlue;
                case 13: return _DarkCyan;
                case 14: return _DarkRed;
                case 15: return _ForestGreen;
                case 16: return _DarkBlue;
                case 17: return _Gold;
                default: return SKColors.Black;
            }
        }

        /// <summary>Cor do tipo de produto (BULK / FINO / DALTON / PO).</summary>
        public static SKColor CorTipoProdSK(string cod)
        {
            switch (cod)
            {
                case "FINO":   return new SKColor(0x00, 0x00, 0xFF, 0x80);
                case "BULK":   return new SKColor(0xFF, 0x00, 0x00, 0x80);
                case "DALTON": return new SKColor(0x00, 0x80, 0x00, 0x80);
                case "PO":     return _Gray;
                case "TIPO1":  return new SKColor(0xFF, 0xA5, 0x00, 0x80); // laranja
                default:       return SKColors.Black;
            }
        }

        #endregion

        #region Métodos de Construção de Gráficos

        /// <summary>
        /// Constrói um gráfico cartesiano básico com LiveChartsCore 2.0
        /// MIGRADO de: ConstruaGrafico (LiveCharts v0)
        /// </summary>
        /// <param name="cartesianChart">CartesianChart do LiveChartsCore.SkiaSharpView.WinForms</param>
        /// <param name="ordem">Número de ordem do gráfico</param>
        /// <param name="series">Array de séries ISeries[]</param>
        public static void ConstruaGrafico(CartesianChart cartesianChart, int ordem, ISeries[] series)
        {
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Dock = System.Windows.Forms.DockStyle.Fill;

            // Configuração de eixos
            cartesianChart.XAxes = new[]
            {
                new Axis
                {
                    Name = "Anos",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(50))
                    {
                        StrokeThickness = 0.5f,
                        PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 4, 4 })
                    }
                }
            };

            cartesianChart.YAxes = new[]
            {
                new Axis
                {
                    Name = "Produção Cacau",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    Labeler = value => value.ToString("N0"),
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(50))
                    {
                        StrokeThickness = 0.5f,
                        PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 4, 4 })
                    }
                }
            };

            // Configuração de legenda
            cartesianChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            cartesianChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);
            cartesianChart.LegendTextSize = 12;

            // Background branco
            cartesianChart.BackColor = System.Drawing.Color.White;

            // Tooltip compacto (uma linha por série, fonte menor para não quebrar nomes longos)
            ConfiguraTooltip(cartesianChart, isPercent: false);

            // Atribuir séries (defensivo contra null - caller pode chamar antes de ter dados)
            cartesianChart.Series = series ?? new ISeries[0];
        }

        /// <summary>
        /// Aplica configuração padrão de tooltip ao chart: posição, fonte e padding
        /// para evitar que nomes de setores quebrem em duas linhas.
        /// </summary>
        private static void ConfiguraTooltip(CartesianChart chart, bool isPercent)
        {
            chart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top;
            chart.TooltipTextSize = 12;
            // Fundo opaco (alpha 255) - sem transparência, texto fica muito mais legível
            // sobre cores fortes do chart. StrokeThickness desenha uma borda fina cinza.
            chart.TooltipBackgroundPaint = new SolidColorPaint(new SKColor(250, 250, 250, 255));
            chart.TooltipTextPaint = new SolidColorPaint(SKColors.Black);

            // Animações desligadas: mudanças de visibilidade/valores ficam instantâneas, sem
            // glitches de transição quando o usuário clica nos checkboxes de legenda em sequência.
            chart.AnimationsSpeed = TimeSpan.Zero;
        }

        /// <summary>
        /// Constrói um gráfico com valores percentuais
        /// MIGRADO de: ConstruaGraficoPercent (LiveCharts v0)
        /// </summary>
        public static void ConstruaGraficoPercent(CartesianChart cartesianChart, int ordem, ISeries[] series)
        {
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Dock = System.Windows.Forms.DockStyle.Fill;

            // Configuração de eixos
            cartesianChart.XAxes = new[]
            {
                new Axis
                {
                    Name = "Anos",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(50))
                    {
                        StrokeThickness = 0.5f,
                        PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 4, 4 })
                    }
                }
            };

            cartesianChart.YAxes = new[]
            {
                new Axis
                {
                    Name = "Produção Cacau (%)",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    MaxLimit = 100, // valores já estão em escala 0..100
                    // Formatação percentual: valor já é %
                    Labeler = value => value.ToString("N0") + "%",
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(50))
                    {
                        StrokeThickness = 0.5f,
                        PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 4, 4 })
                    }
                }
            };

            // Configuração de legenda
            cartesianChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            cartesianChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);
            cartesianChart.LegendTextSize = 12;

            // Background branco
            cartesianChart.BackColor = System.Drawing.Color.White;

            // Tooltip compacto (formato % adequado para Participação)
            ConfiguraTooltip(cartesianChart, isPercent: true);

            // Atribuir séries (defensivo contra null)
            cartesianChart.Series = series ?? new ISeries[0];
        }

        /// <summary>
        /// Constrói um gráfico misto (linha + coluna)
        /// MIGRADO de: ConstruaGraficoMisto (LiveCharts v0)
        /// </summary>
        public static void ConstruaGraficoMisto(CartesianChart cartesianChart, int ordem, DataView view,
            FrequenciaPeriodoInfo periodos, PeriodosEnum oper)
        {
            cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Size = new System.Drawing.Size(1000, 400);

            // Preparar labels dos anos
            List<string> labels = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                labels.Add(ano.Inicio.Year.ToString());
            }

            // Configuração de eixos
            cartesianChart.XAxes = new[]
            {
                new Axis
                {
                    Name = "Anos",
                    Labels = labels.ToArray(),
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12
                }
            };

            cartesianChart.YAxes = new[]
            {
                new Axis
                {
                    Name = "Produção Cacau",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    Labeler = value => value.ToString("N0"),
                    SeparatorsPaint = new SolidColorPaint(new SKColor(64, 79, 86, 50))
                    {
                        StrokeThickness = 0.5f,
                        PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 2, 2 })
                    }
                }
            };

            cartesianChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            cartesianChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);
            cartesianChart.BackColor = System.Drawing.Color.White;

            // Construir séries
            List<ISeries> seriesList = new List<ISeries>();

            foreach (DataRowView row in view)
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()
                };

                if (omodel.local.Trim().ToUpper() != "PAINEIRAS")
                    continue;

                for (int i = (int)oper; i >= 0; i--)
                {
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row["QUANT" + (i + 1).ToString()]), 0));
                }

                // Série de linha
                var lineSerie = new LineSeries<double>
                {
                    Name = omodel.local,
                    Values = omodel.quant.ToArray(),
                    Fill = null, // Transparente
                    Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 4 },
                    GeometrySize = 20,
                    GeometryFill = new SolidColorPaint(SKColors.White),
                    GeometryStroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 2 }
                };

                // Série de coluna
                var columnSerie = new ColumnSeries<double>
                {
                    Name = omodel.local + " (Colunas)",
                    Values = omodel.quant.ToArray(),
                    Fill = new SolidColorPaint(SKColors.Blue.WithAlpha(100))
                };

                seriesList.Add(columnSerie);
                seriesList.Add(lineSerie);
            }

            cartesianChart.Series = seriesList.ToArray();

            // Tooltip compartilhado (similar ao TooltipSelectionMode.SharedYValues)
            cartesianChart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top;
        }

        /// <summary>
        /// Constrói um gráfico de colunas
        /// MIGRADO de: ConstruaGraficoColuna (LiveCharts v0)
        /// </summary>
        public static void ConstruaGraficoColuna(CartesianChart cartesianChart, int ordem, DataView view,
            FrequenciaPeriodoInfo periodos, PeriodosEnum oper)
        {
            cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Size = new System.Drawing.Size(1000, 400);

            // Preparar labels dos anos
            List<string> labels = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                labels.Add(ano.Inicio.Year.ToString());
            }

            // Configuração de eixos
            cartesianChart.XAxes = new[]
            {
                new Axis
                {
                    Name = "Anos",
                    Labels = labels.ToArray(),
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12
                }
            };

            cartesianChart.YAxes = new[]
            {
                new Axis
                {
                    Name = "Produção Cacau",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    Labeler = value => value.ToString("")
                }
            };

            cartesianChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            cartesianChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);

            // Construir séries
            List<ISeries> seriesList = new List<ISeries>();

            foreach (DataRowView row in view)
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()
                };

                for (int i = (int)oper; i >= 0; i--)
                {
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row["QUANT" + (i + 1).ToString()]), 0));
                }

                var columnSerie = new ColumnSeries<double>
                {
                    Name = omodel.local,
                    Values = omodel.quant.ToArray()
                };

                seriesList.Add(columnSerie);
            }

            cartesianChart.Series = seriesList.ToArray();
        }

        /// <summary>
        /// Constrói um gráfico empilhado (stack)
        /// MIGRADO de: ConstruaGraficoStack (LiveCharts v0)
        /// </summary>
        public static void ConstruaGraficoStack(CartesianChart cartesianChart, int ordem, DataView view,
            FrequenciaPeriodoInfo periodos, PeriodosEnum oper)
        {
            cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Size = new System.Drawing.Size(1000, 400);

            // Preparar labels dos anos
            List<string> labels = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                labels.Add(ano.Inicio.Year.ToString());
            }

            // Configuração de eixos
            cartesianChart.XAxes = new[]
            {
                new Axis
                {
                    Name = "Anos",
                    Labels = labels.ToArray(),
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12
                }
            };

            cartesianChart.YAxes = new[]
            {
                new Axis
                {
                    Name = "Produção Cacau",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    Labeler = value => value.ToString("N0")
                }
            };

            cartesianChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            cartesianChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);

            // Construir séries empilhadas
            List<ISeries> seriesList = new List<ISeries>();

            foreach (DataRowView row in view)
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()
                };

                for (int i = (int)oper; i >= 0; i--)
                {
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row["QUANT" + (i + 1).ToString()]), 0));
                }

                // StackedColumnSeries para empilhamento
                var stackedColumnSerie = new StackedColumnSeries<double>
                {
                    Name = omodel.local,
                    Values = omodel.quant.ToArray()
                };

                seriesList.Add(stackedColumnSerie);
            }

            cartesianChart.Series = seriesList.ToArray();
        }

        /// <summary>
        /// Configura um PieChart v2: legenda à direita, tooltip compacto, animações desligadas.
        /// MIGRADO de: ClassGraficos.ConstruaGraficoPie (LiveCharts v0).
        /// </summary>
        public static void ConstruaGraficoPie(
            LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChart,
            int ordem,
            ISeries[] series)
        {
            pieChart.Name = "pieChart" + ordem.ToString();
            pieChart.Dock = System.Windows.Forms.DockStyle.Fill;
            pieChart.BackColor = System.Drawing.Color.White;

            pieChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            pieChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);
            pieChart.LegendTextSize = 11;

            // Tooltip enxuto e legível (mesma config dos cartesianos): fundo opaco + texto preto
            pieChart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top;
            pieChart.TooltipTextSize = 12;
            pieChart.TooltipBackgroundPaint = new SolidColorPaint(new SKColor(250, 250, 250, 255));
            pieChart.TooltipTextPaint = new SolidColorPaint(SKColors.Black);

            // Sem animação: evita glitches em refresh rápido
            pieChart.AnimationsSpeed = TimeSpan.Zero;

            pieChart.Series = series ?? new ISeries[0];
        }

        #endregion

        #region Legenda com CheckBox (substituto WinForms para o ControleLegendas v0)

        /// <summary>
        /// Cria um FlowLayoutPanel preparado para servir como painel lateral de legenda interativa.
        /// Use junto com PopulaLegendaCheckbox para listar as séries de um CartesianChart como
        /// CheckBoxes que, ao serem desmarcados, escondem a respectiva série.
        /// </summary>
        public static System.Windows.Forms.FlowLayoutPanel CriaPainelLegendaCheckbox(int width = 150)
        {
            return new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Right,
                Width = width,
                FlowDirection = System.Windows.Forms.FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                // Fundo branco igual ao chart -> integração visual sem "moldura"
                BackColor = System.Drawing.Color.White,
                Padding = new System.Windows.Forms.Padding(2, 8, 4, 8),
                Margin = new System.Windows.Forms.Padding(0),
                // Sem borda: mantém aspecto contínuo com a área do gráfico
                BorderStyle = System.Windows.Forms.BorderStyle.None
            };
        }

        /// <summary>
        /// Popula (ou repopula) o painel com um CheckBox por série do gráfico.
        /// O texto do CheckBox usa a cor da série (Stroke para Line; Fill para Column/StackedColumn).
        /// titulosRemovidos é mantida em sincronia: títulos desmarcados são adicionados,
        /// remarcados são removidos. Passe a MESMA referência usada em SeriesV2(...) para que
        /// o estado de visibilidade persista entre reconstruções do gráfico.
        /// </summary>
        public static void PopulaLegendaCheckbox(
            CartesianChart cartesianChart,
            System.Windows.Forms.FlowLayoutPanel painel,
            List<string> titulosRemovidos,
            System.Action onToggled = null)
        {
            if (painel == null) return;
            painel.SuspendLayout();
            painel.Controls.Clear();

            if (cartesianChart?.Series == null)
            {
                painel.ResumeLayout();
                return;
            }

            if (titulosRemovidos == null) titulosRemovidos = new List<string>();

            foreach (var serie in cartesianChart.Series)
            {
                if (serie == null) continue;
                string titulo = serie.Name ?? "";
                if (string.IsNullOrWhiteSpace(titulo)) continue;

                // Determina a cor do checkbox a partir da paint da série
                SolidColorPaint paint = null;
                if (serie is LineSeries<double> lineS)
                    paint = lineS.Stroke as SolidColorPaint;
                else if (serie is StackedColumnSeries<double> stkS)
                    paint = stkS.Fill as SolidColorPaint;
                else if (serie is ColumnSeries<double> colS)
                    paint = colS.Fill as SolidColorPaint;

                System.Drawing.Color corTexto = System.Drawing.Color.Black;
                if (paint != null)
                {
                    var c = paint.Color;
                    // Se cor for muito clara (alpha baixo), usa preto pra não sumir
                    byte alpha = c.Alpha == 0 ? (byte)255 : c.Alpha;
                    corTexto = System.Drawing.Color.FromArgb(255, c.Red, c.Green, c.Blue);
                    _ = alpha; // descartável
                }

                bool isChecked = !titulosRemovidos.Contains(titulo);
                serie.IsVisible = isChecked; // garante consistência inicial

                var cb = new System.Windows.Forms.CheckBox
                {
                    Text = titulo,
                    Tag = titulo, // chave usada por SincronizaCheckboxesEntrePaineis no caller
                    Checked = isChecked,
                    AutoSize = true,
                    ForeColor = corTexto,
                    Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold),
                    Margin = new System.Windows.Forms.Padding(0, 1, 0, 1),
                    Padding = new System.Windows.Forms.Padding(0)
                };

                // Captura por closure
                var serieRef = serie;
                var tituloRef = titulo;
                cb.CheckedChanged += (s, e) =>
                {
                    // Apenas atualiza o conjunto de títulos removidos. A propagação real (IsVisible em
                    // todos os charts, recomputo de valores percentuais e sincronia entre painéis) é
                    // responsabilidade do callback — ver OnLegendaToggled em WinFrmMain.
                    if (cb.Checked)
                        titulosRemovidos.Remove(tituloRef);
                    else if (!titulosRemovidos.Contains(tituloRef))
                        titulosRemovidos.Add(tituloRef);

                    onToggled?.Invoke();
                };

                painel.Controls.Add(cb);
            }

            painel.ResumeLayout();
        }

        /// <summary>
        /// Cria um TableLayoutPanel docked-Fill com 2 colunas: chart à esquerda (Percent 100%)
        /// e painel de legenda com checkboxes à direita (Absolute, largura do painel).
        /// Usar TableLayoutPanel evita problemas de overlap que apareciam com Dock=Right + Dock=Fill.
        /// </summary>
        public static System.Windows.Forms.TableLayoutPanel BuildLayoutGraficoLegenda(
            System.Windows.Forms.Control chart,
            System.Windows.Forms.Control painelLegenda)
        {
            var layout = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new System.Windows.Forms.Padding(0),
                Padding = new System.Windows.Forms.Padding(0),
                BackColor = System.Drawing.Color.White
            };
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(
                System.Windows.Forms.SizeType.Absolute,
                painelLegenda.Width > 0 ? painelLegenda.Width : 150F));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            chart.Dock = System.Windows.Forms.DockStyle.Fill;
            chart.Margin = new System.Windows.Forms.Padding(0);
            painelLegenda.Dock = System.Windows.Forms.DockStyle.Fill;
            painelLegenda.Margin = new System.Windows.Forms.Padding(0);

            layout.Controls.Add(chart, 0, 0);
            layout.Controls.Add(painelLegenda, 1, 0);
            return layout;
        }

        #endregion

        #region Exportação de Imagem

        /// <summary>
        /// Salva o conteúdo do CartesianChart como JPEG.
        /// MIGRADO de: ClassGraficos.saveImage (LiveCharts v0 - usava RenderTargetBitmap WPF)
        /// Em LiveChartsCore v2 usamos SKCartesianChart (in-memory, baseado em SkiaSharp).
        /// </summary>
        /// <param name="cartesianChart">Chart de origem (mantém Series/Axes/Legenda)</param>
        /// <param name="nomecompletoArquivo">Caminho completo SEM extensão (a função adiciona .JPEG)</param>
        public static void SaveImage(CartesianChart cartesianChart, string nomecompletoArquivo)
        {
            try
            {
                nomecompletoArquivo = nomecompletoArquivo + ".JPEG";

                int width = cartesianChart.Width > 0 ? cartesianChart.Width : 1200;
                int height = cartesianChart.Height > 0 ? cartesianChart.Height : 600;

                // SKCartesianChart é o helper oficial do LiveChartsCore v2 para renderização off-screen.
                // Reaproveitamos Series/Axes/Legenda do chart visível para gerar a imagem com a mesma aparência.
                var skChart = new LiveChartsCore.SkiaSharpView.SKCharts.SKCartesianChart
                {
                    Width = width,
                    Height = height,
                    Series = cartesianChart.Series,
                    XAxes = cartesianChart.XAxes,
                    YAxes = cartesianChart.YAxes,
                    LegendPosition = cartesianChart.LegendPosition,
                    Background = SKColors.White
                };

                skChart.SaveImage(nomecompletoArquivo, SkiaSharp.SKEncodedImageFormat.Jpeg, 90);
            }
            catch (Exception E)
            {
                System.Windows.Forms.MessageBox.Show(E.Message);
            }
        }

        #endregion

        #region Modelos de Dados

        /// <summary>
        /// Modelo de dados para gráficos
        /// </summary>
        public class GraficoModelo
        {
            public string local { get; set; }
            public List<double> quant { get; set; } = new List<double>();
        }

        #endregion
    }
}
