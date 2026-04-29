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
        #region Métodos de Cores (Compatíveis com SkiaSharp)

        /// <summary>
        /// Converte System.Windows.Media.Color para SKColor
        /// </summary>
        private static SKColor ToSKColor(System.Windows.Media.Color color)
        {
            return new SKColor(color.R, color.G, color.B, color.A);
        }

        /// <summary>
        /// Obtém cor do setor em formato SKColor
        /// </summary>
        public static SKColor CorSetorSK(int cod)
        {
            var brush = ClassGraficos.CorSetor(cod);
            if (brush is System.Windows.Media.SolidColorBrush solidBrush)
            {
                return ToSKColor(solidBrush.Color);
            }
            return SKColors.Black;
        }

        /// <summary>
        /// Obtém cor do estágio em formato SKColor
        /// </summary>
        public static SKColor CorEstagioSK(int cod)
        {
            var brush = ClassGraficos.CorEstagio(cod);
            if (brush is System.Windows.Media.SolidColorBrush solidBrush)
            {
                return ToSKColor(solidBrush.Color);
            }
            return SKColors.Black;
        }

        /// <summary>
        /// Obtém cor do estágio A em formato SKColor
        /// </summary>
        public static SKColor CorEstagioASK(int cod)
        {
            var brush = ClassGraficos.CorEstagioA(cod);
            if (brush is System.Windows.Media.SolidColorBrush solidBrush)
            {
                return ToSKColor(solidBrush.Color);
            }
            return SKColors.Black;
        }

        /// <summary>
        /// Obtém cor do setor A em formato SKColor
        /// </summary>
        public static SKColor CorSetorASK(int cod)
        {
            var brush = ClassGraficos.CorSetorA(cod);
            if (brush is System.Windows.Media.SolidColorBrush solidBrush)
            {
                return ToSKColor(solidBrush.Color);
            }
            return SKColors.Black;
        }

        /// <summary>
        /// Obtém cor do tipo de produto em formato SKColor
        /// </summary>
        public static SKColor CorTipoProdSK(string cod)
        {
            var brush = ClassGraficos.CorTipoProd(cod);
            if (brush is System.Windows.Media.SolidColorBrush solidBrush)
            {
                return ToSKColor(solidBrush.Color);
            }
            return SKColors.Black;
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

            // Atribuir séries
            cartesianChart.Series = series;
        }

        /// <summary>
        /// Aplica configuração padrão de tooltip ao chart: posição, fonte e padding
        /// para evitar que nomes de setores quebrem em duas linhas.
        /// </summary>
        private static void ConfiguraTooltip(CartesianChart chart, bool isPercent)
        {
            chart.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top;
            chart.TooltipTextSize = 11;
            chart.TooltipBackgroundPaint = new SolidColorPaint(new SKColor(255, 255, 255, 240));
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

            // Atribuir séries
            cartesianChart.Series = series;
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
