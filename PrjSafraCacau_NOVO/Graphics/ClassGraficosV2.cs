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

            // Atribuir séries
            cartesianChart.Series = series;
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
                    // Formatação percentual: multiplica por 100
                    Labeler = value => (100 * value).ToString("N1") + "%",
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
