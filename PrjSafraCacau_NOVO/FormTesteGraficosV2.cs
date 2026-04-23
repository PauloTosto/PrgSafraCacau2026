using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using PrjSafraCacauNOVO.Graphics;

namespace PrjSafraCacauNOVO
{
    /// <summary>
    /// Form de Teste para validar ClassGraficosV2 (LiveChartsCore 2.0)
    /// </summary>
    public partial class FormTesteGraficosV2 : Form
    {
        public FormTesteGraficosV2()
        {
            InitializeComponent();
        }

        private void FormTesteGraficosV2_Load(object sender, EventArgs e)
        {
            // Carrega teste básico ao abrir o form
            btnTesteBasico_Click(sender, e);
        }

        /// <summary>
        /// Teste 1: Gráfico Básico - Uma linha simples
        /// </summary>
        private void btnTesteBasico_Click(object sender, EventArgs e)
        {
            try
            {
                var series = new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Name = "Produção 2024",
                        Values = new double[] { 100, 150, 180, 220, 280, 350, 420 },
                        Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 3 },
                        Fill = null,
                        GeometrySize = 15,
                        GeometryFill = new SolidColorPaint(SKColors.White),
                        GeometryStroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 2 }
                    }
                };

                ClassGraficosV2.ConstruaGrafico(cartesianChartV2, 1, series);

                MessageBox.Show(
                    "✅ Teste Básico carregado!\n\n" +
                    "Você deve ver:\n" +
                    "- Uma linha azul\n" +
                    "- 7 pontos de dados\n" +
                    "- Eixo X: Anos\n" +
                    "- Eixo Y: Produção Cacau\n" +
                    "- Legenda à direita",
                    "Teste Básico",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Erro no Teste Básico:\n\n{ex.Message}\n\n{ex.StackTrace}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Teste 2: Múltiplas Linhas com Cores Diferentes
        /// </summary>
        private void btnTesteLinhas_Click(object sender, EventArgs e)
        {
            try
            {
                var series = new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Name = "Setor A",
                        Values = new double[] { 100, 120, 140, 160, 180, 200 },
                        Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 3 },
                        Fill = null,
                        GeometrySize = 12
                    },
                    new LineSeries<double>
                    {
                        Name = "Setor B",
                        Values = new double[] { 80, 110, 95, 130, 150, 170 },
                        Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 3 },
                        Fill = null,
                        GeometrySize = 12
                    },
                    new LineSeries<double>
                    {
                        Name = "Setor C",
                        Values = new double[] { 60, 70, 85, 100, 120, 140 },
                        Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 3 },
                        Fill = null,
                        GeometrySize = 12
                    }
                };

                ClassGraficosV2.ConstruaGrafico(cartesianChartV2, 2, series);

                MessageBox.Show(
                    "✅ Teste Linhas carregado!\n\n" +
                    "Você deve ver:\n" +
                    "- 3 linhas (Azul, Vermelha, Verde)\n" +
                    "- 3 séries na legenda\n" +
                    "- Interação: clique na legenda para ocultar/mostrar",
                    "Teste Linhas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Erro no Teste Linhas:\n\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Teste 3: Gráfico de Colunas
        /// </summary>
        private void btnTesteColunas_Click(object sender, EventArgs e)
        {
            try
            {
                var series = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Name = "Produção Anual",
                        Values = new double[] { 1200, 1350, 1180, 1520, 1680, 1890, 2100 },
                        Fill = new SolidColorPaint(SKColors.CornflowerBlue),
                        Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 2 }
                    },
                    new ColumnSeries<double>
                    {
                        Name = "Meta",
                        Values = new double[] { 1000, 1100, 1200, 1300, 1400, 1500, 1600 },
                        Fill = new SolidColorPaint(SKColors.LightGreen),
                        Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 2 }
                    }
                };

                ClassGraficosV2.ConstruaGrafico(cartesianChartV2, 3, series);

                MessageBox.Show(
                    "✅ Teste Colunas carregado!\n\n" +
                    "Você deve ver:\n" +
                    "- Colunas azuis (Produção)\n" +
                    "- Colunas verdes (Meta)\n" +
                    "- Hover mostra valores exatos",
                    "Teste Colunas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Erro no Teste Colunas:\n\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Teste 4: Gráfico Misto (Linha + Coluna)
        /// </summary>
        private void btnTesteMisto_Click(object sender, EventArgs e)
        {
            try
            {
                var series = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Name = "Volume (Colunas)",
                        Values = new double[] { 500, 600, 550, 700, 800, 900 },
                        Fill = new SolidColorPaint(SKColors.LightBlue.WithAlpha(150))
                    },
                    new LineSeries<double>
                    {
                        Name = "Tendência (Linha)",
                        Values = new double[] { 520, 580, 610, 680, 750, 850 },
                        Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 4 },
                        Fill = null,
                        GeometrySize = 18,
                        GeometryFill = new SolidColorPaint(SKColors.White),
                        GeometryStroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 2 }
                    }
                };

                ClassGraficosV2.ConstruaGrafico(cartesianChartV2, 4, series);

                MessageBox.Show(
                    "✅ Teste Misto carregado!\n\n" +
                    "Você deve ver:\n" +
                    "- Colunas azuis ao fundo\n" +
                    "- Linha vermelha na frente\n" +
                    "- Combinação típica de Volume + Tendência",
                    "Teste Misto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Erro no Teste Misto:\n\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Teste 5: Gráfico com Cores do Sistema (CorSetorSK)
        /// </summary>
        private void btnTesteComCores_Click(object sender, EventArgs e)
        {
            try
            {
                // Usando as funções de cores do ClassGraficosV2
                var series = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Name = "Setor 2 (Orange)",
                        Values = new double[] { 100, 120, 110, 130, 150 },
                        Fill = new SolidColorPaint(ClassGraficosV2.CorSetorSK(2))
                    },
                    new ColumnSeries<double>
                    {
                        Name = "Setor 3 (YellowGreen)",
                        Values = new double[] { 80, 90, 95, 100, 110 },
                        Fill = new SolidColorPaint(ClassGraficosV2.CorSetorSK(3))
                    },
                    new ColumnSeries<double>
                    {
                        Name = "Setor 4 (BlueViolet)",
                        Values = new double[] { 60, 70, 75, 85, 90 },
                        Fill = new SolidColorPaint(ClassGraficosV2.CorSetorSK(4))
                    },
                    new ColumnSeries<double>
                    {
                        Name = "Setor 6 (Green)",
                        Values = new double[] { 50, 60, 65, 70, 80 },
                        Fill = new SolidColorPaint(ClassGraficosV2.CorSetorSK(6))
                    }
                };

                ClassGraficosV2.ConstruaGrafico(cartesianChartV2, 5, series);

                MessageBox.Show(
                    "✅ Teste Com Cores carregado!\n\n" +
                    "Você deve ver:\n" +
                    "- 4 colunas com cores diferentes\n" +
                    "- Cores: Orange, YellowGreen, BlueViolet, Green\n" +
                    "- Cores vêm dos métodos CorSetorSK() do ClassGraficosV2\n\n" +
                    "✨ Isso demonstra a compatibilidade com o sistema de cores existente!",
                    "Teste Com Cores",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Erro no Teste Com Cores:\n\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
