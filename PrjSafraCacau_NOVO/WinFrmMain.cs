using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using AcessoSqlLib;
// MIGRAÇÃO PARA LIVECHARTCORE 2.0
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
// COMPATIBILIDADE: Manter imports v0 para método Series() obsoleto
using LiveCharts;
using LiveCharts.Wpf;

using PrjSafraCacauNOVO.ExcelApp;
using PrjSafraCacauNOVO.Models;
using PrjSafraCacauNOVO.Core;
using PrjSafraCacauNOVO.Servicos;
using PrjSafraCacauNOVO.Graphics;
using ClassFiltroEdite;
using SafraCacauMLSA;
//https://lvcharts.net/App/examples/Wpf/start

namespace PrjSafraCacauNOVO
{

    public partial class TWinFormSafra : Form
    {

        
        bool autenticado = false;
        //string servidor;
        AcessoSqlLib.PeriodoInfo operiodo;
        AcessoSqlLib.FrequenciaPeriodo freq;
        AcessoSqlLib.PeriodosEnum oper = new AcessoSqlLib.PeriodosEnum();
        AcessoSqlLib.FrequenciaPeriodoInfo periodos;
        AcessoSqlLib.AcessoDados acess;
        // Boolean NaoPegaPlantas;
        System.Data.DataTable dtDisponivel;

        ApiTimacDados apiTimac;

        DataView DisplayGleba, DisplayQuadra, DisplayQuadraSetor, DisplaySetor, DisplayTotal;

        ClassNovoDataGridView novoDATAGRIDVIEW;
        ClassProducaoTipo novoProducaoTipo;

        ClassProducaoMensal novoProducaoMensal;

        List<WinFrmTipoProduto> lstwinTipoProduto = new List<WinFrmTipoProduto>();
        List<WinFrmProdMensal> lstwinProdMensal = new List<WinFrmProdMensal>();

        public BindingSource bmSourceEntrada = new BindingSource();
        
        
        public string SERVIDOR_IP = "Servidor";

        // MIGRADO: Mudou de ElementHost (WPF) para CartesianChart (WinForms) direto
        List<LiveChartsCore.SkiaSharpView.WinForms.CartesianChart> lstGraphicos =
            new List<LiveChartsCore.SkiaSharpView.WinForms.CartesianChart>();

        // MIGRADO v2: Painel lateral por gráfico, contém os CheckBoxes que substituem o ControleLegendas WPF.
        // Indexes correspondem 1:1 com lstGraphicos.
        List<System.Windows.Forms.FlowLayoutPanel> lstPainelLegenda =
            new List<System.Windows.Forms.FlowLayoutPanel>();

        // MIGRADO v2: Lista de títulos de séries que o usuário desmarcou (persistida entre reconstruções)
        private List<string> SeriesRemovidasTitulos = new List<string>();

        // Flag de re-entrância: bloqueia OnLegendaToggled enquanto sincronizamos checkboxes
        // (atualizar cb.Checked dispara CheckedChanged que chamaria OnLegendaToggled de novo).
        private bool _suprimeHandlerLegenda = false;

        // Flag para garantir que o handler de SelectedIndexChanged do tabControl2 é anexado
        // apenas uma vez (ConstruaGraficos pode ser chamado várias vezes ao longo da sessão).
        private bool _handlerTabGraficoAttached = false;

        Int16 FiltroQuadra = 0;
        public AcessoSqlLib.PreparaTabelas oPrepara;

        public Dictionary<string, string> ListaCaminhos = new Dictionary<string, string>();
        System.Windows.Forms.CurrencyManager FCSetor;

      //  Boolean AcessoJson = true;
        private List<string> lstTitPlanilhas = new List<string>();

       // System.Data.DataView DisplaySetor, DisplayTotal, DisplayGleba, DisplayQuadra, DisplayQuadraSetor;

        DataGridViewPrinter oDataGridViewPrinter;

        Dictionary<int, string> Filtros;

        // TEMPORÁRIO: Comentado durante migração (relacionado a ControleLegendas WPF)
        // List<CustomSeriesViewModel> SeriesRemovidas;


        // BAckGround do Excel
        // private System.ComponentModel.BackgroundWorker BackgroundWorkerExcel;

        public TWinFormSafra()
        {
            
            //autenticado = false;
            novoDATAGRIDVIEW = new ClassNovoDataGridView();
            novoProducaoTipo = null;
           // novoDATAGRIDVIEW.PesquisaTipoPronta = false;

         //   NaoPegaPlantas = true;
            InitializeComponent();

            /*  retirar 
             FrmAutenticar frmAuth = new FrmAutenticar();
             if (frmAuth.ShowDialog() != DialogResult.OK)
             {
                 return;
             }
             else
             {
                 SERVIDOR_IP = frmAuth.SERVIDOR_IP;
                 autenticado = true;
             }
            */
            //ConexaoAtual.SERVIDOR_IP
            //autenticado = autenticadoGeral;


             // tabControl2.Width = 1100;
             //  tabControl2.Height = 500;
             Filtros = new Dictionary<int, string>();
            Filtros.Add(0, "TODAS");
            Filtros.Add(1, "SELECT");
            Filtros.Add(2, "SAF");
            Filtros.Add(4, "NSELECT");
            novoDATAGRIDVIEW.BotaoPesquise = btnProdTipo;

            dtData2.Value = DateTime.Now;
            if (dtData2.Value.Month > 3)
                dtData1.Value = Convert.ToDateTime("01/04/" + dtData2.Value.Year.ToString());
            else
                dtData1.Value = Convert.ToDateTime("01/04/" + (dtData2.Value.Year - 1).ToString());


            freq = FrequenciaPeriodo.nenhuma;

            oper = PeriodosEnum.Tres;
            operiodo = new PeriodoInfo();
            AcessoSqlLib.FrequenciaPeriodoInfo periodos = new FrequenciaPeriodoInfo(operiodo, freq);

             this.TabControl1.Visible = false;
        }
        




        private void MenuItem2_Click(object sender, EventArgs e)
        {
            WinFrmConfigura owinform;
            System.Windows.Forms.DialogResult result;
            owinform = new WinFrmConfigura();

            result = System.Windows.Forms.DialogResult.OK;
            if (owinform.ShowDialog() == result)
            {
                ListaCaminhos = owinform.ListaCaminhos;

            }
            /*else if (owinform.ShowDialog() == System.Windows.Forms.DialogResult.Cancel)
            {
                return;
            }*/
            owinform.Dispose();

            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                SERVIDOR_IP = ListaCaminhos["SERVIDOR_IP"];
            }
            else
            {
                ListaCaminhos = new Dictionary<string, string>();
                ListaCaminhos.Add("SERVIDOR_IP", SERVIDOR_IP);//13 10
                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }

            Boolean sucesso = false;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                sucesso = TestaConexao.CheckForInternetConnection();
                Cursor.Current = Cursors.Default;
                
            }
            catch
            {
            }
            if (!sucesso)
            {
                MessageBox.Show("Servidor Invalido!! Fechando Página");
                this.Close();
                //menuItem8.PerformClick();
            }
        }

        private async void Button1_Click(object ser, EventArgs e)
        {
            // preparação para o relatorio ProdutoTipo
            if (dtData2.Value.Date.CompareTo( dtData1.Value.Date.AddYears(1).AddDays(-1)) > 0)
            {
                MessageBox.Show("O periodo deve ser de no máx 1 ano!!! Verifique");
                return;
            }
            this.TabControl1.Visible = false;
            sbTotal.Visible = false;
            btnProdTipo.Enabled = false;
            novoProducaoTipo = null;
            btnMensal.Enabled = false;
            TabControl1.SelectedIndex = 0;
            if (dtData2.Value < dtData1.Value)
            {
                MessageBox.Show("Datas: DE > ATE??? ");
            }

            foreach (var winTipoProduto in lstwinTipoProduto)
            {
                if ((winTipoProduto != null) && (!winTipoProduto.IsDisposed))
                {
                    winTipoProduto.Close();
                }
            }
            lstwinTipoProduto.Clear();


            // preparação para a pagina principal
            ptDataGridView1.Columns.Clear();
            ptDataGridView1.DataSource = null;
            ptDataGridView1.Refresh();



            TabControl1.TabIndex = 0;


            operiodo.Inicio = dtData1.Value;
            operiodo.Fim = dtData2.Value;
            if (NumericUpDown1.Value == 1)
                oper = PeriodosEnum.Um;
            else if (NumericUpDown1.Value == 2)
                oper = PeriodosEnum.Dois;
            else if (NumericUpDown1.Value == 3)
                oper = PeriodosEnum.Tres;
            else if (NumericUpDown1.Value == 4)
                oper = PeriodosEnum.Quatro;
            else if (NumericUpDown1.Value == 5)
                oper = PeriodosEnum.Cinco;
            else if (NumericUpDown1.Value == 6)
                oper = PeriodosEnum.Seis;
            else if (NumericUpDown1.Value == 7)
                oper = PeriodosEnum.Sete;
            else if (NumericUpDown1.Value == 8)
                oper = PeriodosEnum.Oito;
            else if (NumericUpDown1.Value == 9)
                oper = PeriodosEnum.Nove;
            else if (NumericUpDown1.Value == 10)
                oper = PeriodosEnum.Dez;
            else if (NumericUpDown1.Value == 11)
                oper = PeriodosEnum.Onze;
            else
            {
                MessageBox.Show("Periodo Fora dos Padrões. Max = 11 anos ", "",
                            MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            };


            periodos = new FrequenciaPeriodoInfo(operiodo, freq);
            for (int i = 1; i < (int)oper + 1; i++)
            {
                periodos.PeriodoInfoColecao.Add(periodos[0].AddAnos(-1 * i));
            }
            


            // importante ao remover as tabelas é
            // remover adequadamente as constrainsts
            //DataSet2.Relations.Clear();
            dataSet2.BeginInit();
            for (int i = dataSet2.Tables.Count - 1; (i > -1); i--)
            {
                for (int iCount = dataSet2.Tables[i].ChildRelations.Count - 1; iCount >= 0; iCount--)
                {
                    dataSet2.Tables[i].ChildRelations[iCount].ChildTable.Constraints.Remove(dataSet2.Tables[i].ChildRelations[iCount].RelationName);
                    //DataSet2.Tables[i].ChildRelations.RemoveAt(iCount);
                }
                dataSet2.Tables[i].ChildRelations.Clear();
                dataSet2.Tables[i].ParentRelations.Clear();
                dataSet2.Tables[i].Constraints.Clear();
            }

            dataSet2.Relations.Clear();
            dataSet2.Tables.Clear();
            dataSet2.EndInit();

            //servidor = SERVIDOR_IP;
            // Path_Campo = UD_SERVER.Trim().ToLower() + "\\" + PATH_BASICO.Trim().ToLower();
            // SafraEstatistica

            // servidor = "25.99.228.216";

            acess = new AcessoDados(periodos, ConexaoAtual.SERVIDOR_IP, "", "", "  1");
            Cursor.Current = Cursors.WaitCursor;
            try
            {

                oPrepara = new PreparaTabelas(dataSet2, periodos, acess, FiltroQuadra);
                await oPrepara.ExecuteAsync();
            }
            finally
            {


            }
            Cursor.Current = Cursors.Default;

            btnMensal.Enabled = true;




            novoDATAGRIDVIEW.ptDataGridView1 = ptDataGridView1;
            novoDATAGRIDVIEW.DGViewGlebas = DGViewGlebas;
            novoDATAGRIDVIEW.DGViewQuadras = DGViewQuadras;
            novoDATAGRIDVIEW.DGViewQuadrasSetor = DGViewQuadrasSetor;
            // novoDATAGRIDVIEW.DGViewSetorProdutoTp = DGViewSetorProdutoTp;

            novoDATAGRIDVIEW.DisplayGleba = DisplayGleba;
            novoDATAGRIDVIEW.DisplayQuadra = DisplayQuadra;
            novoDATAGRIDVIEW.DisplayQuadraSetor = DisplayQuadraSetor;
            novoDATAGRIDVIEW.DisplaySetor = DisplaySetor;
            novoDATAGRIDVIEW.DisplayTotal = DisplayTotal;
            novoDATAGRIDVIEW.menuItem_Arroba = menuItem_Arroba;
            novoDATAGRIDVIEW.MenuItem4 = MenuItem4;
            novoDATAGRIDVIEW.MenuItem5 = MenuItem5;
            novoDATAGRIDVIEW.oper = oper;
            novoDATAGRIDVIEW.operiodo = operiodo;
            novoDATAGRIDVIEW.oSource = bmSourceEntrada;
            novoDATAGRIDVIEW.sbtotal_setor = sbTotal;
            novoDATAGRIDVIEW.menuItem_Percentual = menuItem_Percentual;

            // novoDATAGRIDVIEW.sbTotalSetorProdutoTp = sbTotalSetorProdutoTp;

            novoDATAGRIDVIEW.acess = acess;
            novoDATAGRIDVIEW.filtroQuadra = FiltroQuadra;
            novoDATAGRIDVIEW.ModeleTabelas(dataSet2);

            ptDataGridView1.ScrollBars = ScrollBars.Both;
            
            ptDataGridView1.Refresh();



            DataSet dsResult = null;
            //string str = "";
            List<string> lstquery = new List<string>();
            lstquery.Add("inicio=" + dtData1.Value.ToString("yyyy-MM-dd"));
            lstquery.Add("fim=" + dtData2.Value.ToString("yyyy-MM-dd"));
            lstquery.Add("prod=" + "  1");
            lstquery.Add("sp_numero=" + "210");

            //lstquery.Add(str);
            try
            {
                dsResult = await ApiServices.Api_QuerySP(lstquery);
            }
            catch (Exception)
            {
            }
            if ((dsResult != null) && (dsResult.Tables.Count == 4))
            {
                dtDisponivel = dsResult.Tables[3].Copy();
                dtDisponivel.TableName = "DISPONIVEL";
                /*tabMestre = dsResult.Tables[0].Copy();
                    tabMestre.TableName = "MESTRE";
                    qrMovest = dsResult.Tables[1].Copy();
                    qrMovest.TableName = "qrMOVEST";*/
            }

            this.TabControl1.Visible = true;


            ConstruaGraficos();


        }

        // MIGRADO: Novo método SeriesV2 para LiveChartsCore 2.0
        // Equivalente ao Series() v0 — retorna ISeries[] (LineSeries<double> / ColumnSeries<double> / StackedColumnSeries<double>)
        // tipo = 0 -> Line/Column (Geral)   |   tipo = 1 -> StackedColumn percentual (Participação)
        private ISeries[] SeriesV2(int tipo = 0, List<string> TitulosRemovidos = null)
        {
            List<ISeries> series = new List<ISeries>();

            BindingSource oSource = (novoDATAGRIDVIEW.ptDataGridView1.DataSource as BindingSource);
            if (oSource == null
                || !(oSource.DataSource is DataSet ds)
                || !ds.Tables.Contains("SETOR_SOMA"))
            {
                return series.ToArray();
            }

            // Para tipo == 1 precisamos dos totais por ano ANTES, para normalizar.
            // (StackedColumnSeries v2 não tem StackMode.Percentage nativo.)
            // Total considera APENAS setores visíveis (não em TitulosRemovidos), assim quando o usuário
            // desmarca um setor, os demais são re-normalizados e o stack continua somando 100%
            // — comportamento equivalente ao v0 com StackMode.Percentage.
            List<double> totaisPorAno = (tipo == 1) ? CalculaTotaisVisiveisPorAno(TitulosRemovidos) : null;

            foreach (DataRowView row in ds.Tables["SETOR_SOMA"].AsDataView())
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()
                };
                int cod = 0;
                try
                {
                    cod = Convert.ToInt16(row["SETOR"]);
                }
                catch (Exception) { }

                string MappingName = "";
                for (int i = (int)oper; i >= 0; i--)
                {
                    if (rbProducao.Checked)
                    {
                        if ((MenuItem4.Checked) & (i == 0))
                            MappingName = "QuantNovo";
                        else
                            MappingName = "Quant" + (i + 1).ToString();
                    }
                    else
                    {
                        if ((MenuItem4.Checked) & (i == 0))
                            MappingName = "ProdutivNovo";
                        else
                            MappingName = "Produtiv" + (i + 1).ToString();
                    }
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row[MappingName]), 0));
                }

                bool visibilidade = true;
                if ((TitulosRemovidos != null) && (TitulosRemovidos.Contains(omodel.local)))
                    visibilidade = false;

                if (tipo == 0) // Line ou Column
                {
                    if ((int)oper != 0)
                    {
                        // Múltiplos períodos -> linha
                        series.Add(new LineSeries<double>
                        {
                            Name = omodel.local,
                            Values = omodel.quant.ToArray(),
                            Fill = null, // Transparente (equivalente a Brushes.Transparent)
                            Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                            GeometrySize = 10,
                            GeometryFill = new SolidColorPaint(SKColors.White),
                            GeometryStroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                            IsVisible = visibilidade
                        });
                    }
                    else
                    {
                        // Apenas 1 período -> coluna
                        series.Add(new ColumnSeries<double>
                        {
                            Name = omodel.local,
                            Values = omodel.quant.ToArray(),
                            Fill = new SolidColorPaint(ClassGraficosV2.CorSetorASK(cod)),
                            Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                            IsVisible = visibilidade
                        });
                    }
                }
                else if (tipo == 1)
                {
                    // Stacked percentual: normalizar como % (0..100) do total VISÍVEL do ano.
                    // Usamos 0..100 (em vez de 0..1) porque o v2 renderiza melhor valores nessa magnitude.
                    // Calcular o total considerando apenas séries não removidas mantém o stack em 100% mesmo
                    // quando o usuário desmarca um setor (replicando o v0 StackMode.Percentage).
                    double[] valoresNormalizados = new double[omodel.quant.Count];
                    for (int i = 0; i < omodel.quant.Count; i++)
                    {
                        if (totaisPorAno != null && i < totaisPorAno.Count && totaisPorAno[i] > 0)
                            valoresNormalizados[i] = (omodel.quant[i] / totaisPorAno[i]) * 100.0;
                        else
                            valoresNormalizados[i] = 0;
                    }

                    series.Add(new StackedColumnSeries<double>
                    {
                        Name = omodel.local,
                        Values = valoresNormalizados,
                        Fill = new SolidColorPaint(ClassGraficosV2.CorSetorASK(cod)),
                        Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                        IsVisible = visibilidade
                    });
                }
            }

            // Série de Total / Media (somente para tipo == 0, replicando o comportamento do Series() v0)
            if (tipo == 0)
            {
                if (TitulosRemovidos == null)
                    TitulosRemovidos = new List<string>();

                List<double> total = ColocaTotaisSetorSoma();

                if ((int)oper != 0)
                {
                    if (rbProducao.Checked)
                    {
                        series.Add(new LineSeries<double>
                        {
                            Name = "Total",
                            Values = total.ToArray(),
                            Fill = null,
                            Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(21))
                            {
                                StrokeThickness = 2,
                                PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 4, 2 })
                            },
                            GeometrySize = 10,
                            GeometryFill = new SolidColorPaint(SKColors.White),
                            GeometryStroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(21)) { StrokeThickness = 2 },
                            IsVisible = !TitulosRemovidos.Contains("Total")
                        });
                    }
                    else
                    {
                        // Produtividade -> "Media" (no v0 era essencialmente invisível, usado como placeholder de label)
                        series.Add(new LineSeries<double>
                        {
                            Name = "Media",
                            Values = total.ToArray(),
                            Fill = new SolidColorPaint(new SKColor(0xFF, 0x00, 0x00, 0x20)),
                            Stroke = new SolidColorPaint(SKColors.Transparent) { StrokeThickness = 2 },
                            GeometrySize = 10,
                            GeometryFill = new SolidColorPaint(SKColors.Transparent),
                            GeometryStroke = new SolidColorPaint(SKColors.Transparent) { StrokeThickness = 2 },
                            IsVisible = !TitulosRemovidos.Contains("Media")
                        });
                    }
                }
                else
                {
                    // Apenas 1 período -> coluna
                    if (rbProducao.Checked)
                    {
                        series.Add(new ColumnSeries<double>
                        {
                            Name = "Total",
                            Values = total.ToArray(),
                            Fill = new SolidColorPaint(ClassGraficosV2.CorSetorASK(21)),
                            Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(21)) { StrokeThickness = 2 },
                            IsVisible = !TitulosRemovidos.Contains("Total")
                        });
                    }
                    else
                    {
                        series.Add(new ColumnSeries<double>
                        {
                            Name = "Media",
                            Values = total.ToArray(),
                            Fill = new SolidColorPaint(ClassGraficosV2.CorSetorASK(21)),
                            Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(21)) { StrokeThickness = 2 },
                            IsVisible = !TitulosRemovidos.Contains("Media")
                        });
                    }
                }
            }

            return series.ToArray();
        }

        /// Rotinas Graficos
        [Obsolete("Usar SeriesV2() - este método usa LiveCharts v0")]
        private LiveCharts.SeriesCollection Series(int tipo=0, List<string> TitulosRemovidos = null )
        {
            LiveCharts.SeriesCollection series =  new LiveCharts.SeriesCollection(); 
            
            BindingSource oSource = (novoDATAGRIDVIEW.ptDataGridView1.DataSource as BindingSource);
            List<double> total = new List<double>();
            for (int i = (int)oper; i >= 0; i--)
            {
                total.Add(0);
            }

            foreach (DataRowView row in (oSource.DataSource as DataSet).Tables["SETOR_SOMA"].AsDataView() )
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()

                };
                int cod = 0;
                try
                {
                    cod = Convert.ToInt16(row["SETOR"]);
                }
                catch (Exception)
                {
                }
                string MappingName = "";

                for (int i = (int)oper; i >= 0; i--)
                {
                    if (rbProducao.Checked)
                    {

                        if ((MenuItem4.Checked) & (i == 0))
                            MappingName = "QuantNovo";
                        else
                            MappingName = "Quant" + (i + 1).ToString();
                    }
                    else
                    {

                        if ((MenuItem4.Checked) & (i == 0))
                            MappingName = "ProdutivNovo";
                        else
                            MappingName = "Produtiv" + (i + 1).ToString();
                    }
                   
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row[MappingName]), 0));
                }

                bool visibilidade = true;
                if ((TitulosRemovidos != null) && (TitulosRemovidos.Contains(omodel.local)))
                     visibilidade = false;
                if (tipo == 0) // line e column (caso só uma)
                {
                    if ((int)oper != 0)
                    {
                        series.Add(new LineSeries()
                        {
                            Title = omodel.local,
                            Values = new ChartValues<double>(omodel.quant),
                            //Fill = ClassGraficos.CorSetorA(cod),
                            Fill = System.Windows.Media.Brushes.Transparent,
                            StrokeThickness = 2,
                            PointGeometrySize = 10,
                            PointForeground = System.Windows.Media.Brushes.White,
                            Stroke = ClassGraficos.CorSetor(cod),
                            //Fill = ClassGraficos.CorSetorA(cod),
                            //Visibility = visibilidade ? System.Windows.Visibility.Visible:
                            //System.Windows.Visibility.Hidden,
                        });
                    }
                    else
                    {
                        series.Add(new ColumnSeries()
                        {
                            Title = omodel.local,
                            Values = new ChartValues<double>(omodel.quant),
                            Fill = ClassGraficos.CorSetorA(cod),
                            StrokeThickness = 2,
                            // PointGeometrySize = 10           ,
                            //PointForeground = System.Windows.Media.Brushes.White              ,
                            Stroke = ClassGraficos.CorSetor(cod),
                          //  Visibility = visibilidade ? System.Windows.Visibility.Visible :
                          //  System.Windows.Visibility.Hidden,
                        });
                    }

                }
                else if (tipo == 1)
                {
                    series.Add(new StackedColumnSeries()
                    {
                        Title = omodel.local,
                        Values = new ChartValues<double>(omodel.quant),
                        Fill = ClassGraficos.CorSetorA(cod),
                        StrokeThickness = 2,
                        StackMode = StackMode.Percentage,
                        DataLabels = true,
                        
                        LabelPoint = point => "",
                       // Visibility = visibilidade ? System.Windows.Visibility.Visible :
                        //    System.Windows.Visibility.Hidden,
                        // PointGeometrySize = 10           ,
                        //PointForeground = System.Windows.Media.Brushes.White              ,
                        Stroke = ClassGraficos.CorSetor(cod)
                    });
                }
            }
            
            if (tipo == 0)
            {
                if (TitulosRemovidos == null)
                    TitulosRemovidos = new List<string>();   
                total = ColocaTotaisSetorSoma();
                if ((int)oper != 0)
                {
                    if (rbProducao.Checked)
                    {

                        series.Add(new LineSeries()
                        {
                            Title = "Total",
                            Values = new ChartValues<double>(total),
                            Fill = System.Windows.Media.Brushes.Transparent,
                            //Fill = ClassGraficos.CorSetorA(21),
                            StrokeThickness = 2,
                            PointGeometrySize = 10,
                            StrokeDashArray = new System.Windows.Media.DoubleCollection(2),
                            PointForeground = System.Windows.Media.Brushes.White,
                            Stroke = ClassGraficos.CorSetor(21),
                           // Visibility = (!TitulosRemovidos.Contains("Total")) ? System.Windows.Visibility.Visible :
                           // System.Windows.Visibility.Hidden,


                        });
                    }
                    else // produtividade 
                    {
                         series.Add(new LineSeries()
                        {
                            Title = "Media",
                            Values = new ChartValues<double>(total),
                            // Fill = System.Windows.Media.Brushes.Transparent,
                            Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x20, 0xFF, 0x00, 0x00)),
                            //Fill = ClassGraficos.CorSetorA(21),
                            StrokeThickness = 2,
                            StrokeDashArray = new System.Windows.Media.DoubleCollection(2),
                            PointGeometrySize = 10,
                            PointForeground = System.Windows.Media.Brushes.Transparent, // System.Windows.Media.Brushes.White,
                            Stroke = System.Windows.Media.Brushes.Transparent, //ClassGraficos.CorSetor(21),
                          //   Visibility =  (!TitulosRemovidos.Contains("Media")) ? System.Windows.Visibility.Visible :
                          //  System.Windows.Visibility.Hidden,
                         });

                    }

                }
                else
                {
                    if (rbProducao.Checked)
                    {

                        series.Add(new ColumnSeries()
                        {
                            Title = "Total",
                            Values = new ChartValues<double>(total),
                            Fill = ClassGraficos.CorSetorA(21),
                            StrokeThickness = 2,
                            // PointGeometrySize = 10           ,
                            //PointForeground = System.Windows.Media.Brushes.White              ,
                            Stroke = ClassGraficos.CorSetor(21),
                           // Visibility = (!TitulosRemovidos.Contains("Total")) ? System.Windows.Visibility.Visible :
                            //System.Windows.Visibility.Hidden,

                        });
                    }
                    else
                    {
                        series.Add(new ColumnSeries()
                        {
                            
                            Title = "Media",
                            Values = new ChartValues<double>(total),
                            Fill = ClassGraficos.CorSetorA(21),
                            StrokeThickness = 2,
                            // PointGeometrySize = 10           ,
                            //PointForeground = System.Windows.Media.Brushes.White              ,
                            Stroke = ClassGraficos.CorSetor(21),
                       //     Visibility = (!TitulosRemovidos.Contains("Media")) ? System.Windows.Visibility.Visible :
                        //    System.Windows.Visibility.Hidden,



                        });
                    }
                }

            }

            return series;
        }


        /// <summary>
        /// MIGRADO v2: calcula os totais por ano considerando apenas setores VISÍVEIS
        /// (i.e., não presentes em titulosRemovidos). Usado pela normalização do stacked %.
        /// Quando titulosRemovidos é null/vazio, equivale a somar todos os setores.
        /// </summary>
        private List<double> CalculaTotaisVisiveisPorAno(List<string> titulosRemovidos)
        {
            List<double> result = new List<double>();
            for (int i = (int)oper; i >= 0; i--) result.Add(0);

            BindingSource oSource = (novoDATAGRIDVIEW.ptDataGridView1.DataSource as BindingSource);
            if (oSource == null
                || !(oSource.DataSource is DataSet ds)
                || !ds.Tables.Contains("SETOR_SOMA"))
            {
                return result;
            }

            foreach (DataRowView row in ds.Tables["SETOR_SOMA"].AsDataView())
            {
                string descricao = row["DESCRICAO"]?.ToString() ?? "";
                if (titulosRemovidos != null && titulosRemovidos.Contains(descricao))
                    continue; // setor escondido pelo usuário não conta

                int idx = 0;
                for (int i = (int)oper; i >= 0; i--, idx++)
                {
                    string mappingName;
                    if (rbProducao.Checked)
                        mappingName = (MenuItem4.Checked && i == 0) ? "QuantNovo" : "Quant" + (i + 1).ToString();
                    else
                        mappingName = (MenuItem4.Checked && i == 0) ? "ProdutivNovo" : "Produtiv" + (i + 1).ToString();

                    try
                    {
                        result[idx] += Math.Round(Convert.ToDouble(row[mappingName]), 0);
                    }
                    catch { /* coluna pode não existir em alguns datasets - ignora */ }
                }
            }

            return result;
        }

        public List<double>  ColocaTotaisSetorSoma()
        {
            List<double> result = new List<double>();
            List<Campo> somecampos = new List<Campo>();
            foreach (Campo ocampo in novoDATAGRIDVIEW.oSetor.LinhasCampo)
            {
                if (!ocampo.soma) continue;
                somecampos.Add(ocampo);
                
            }

            string MappingName = "";
            for (int i = (int)oper; i >= 0; i--)
            {
                if (rbProducao.Checked)
                {

                    if ((MenuItem4.Checked) & (i == 0))
                        MappingName = "QuantNovo";
                    else
                        MappingName = "Quant" + (i + 1).ToString();
                }
                else
                {

                    if ((MenuItem4.Checked) & (i == 0))
                        MappingName = "ProdutivNovo";
                    else
                        MappingName = "Produtiv" + (i + 1).ToString();
                }
                Campo ocampo = somecampos.Where(a => a.titulo.Trim().ToUpper() == MappingName.Trim().ToUpper()).FirstOrDefault();
                if (ocampo != null)
                {
                    result.Add(ocampo.total);
                }
            }

            return result;

        }


        // MIGRADO: ConstruaGraficos para LiveChartsCore 2.0
        private void ConstruaGraficos()
        {
            tabControl2.Visible = false;
            if ((novoDATAGRIDVIEW.DisplaySetor == null) || (novoDATAGRIDVIEW.DisplaySetor.Count == 0))
            {
                lstGraphicos.Clear();
                return;
            }

            List<string> list = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                list.Add(ano.Inicio.Year.ToString());
            }

            // MIGRADO: Limpar controles antigos
            foreach (Control otab in tabControl2.Controls)
            {
                foreach (Control ocontrol in otab.Controls)
                {
                    if (ocontrol is LiveChartsCore.SkiaSharpView.WinForms.CartesianChart)
                    {
                        otab.Controls.Remove(ocontrol);
                    }
                }
                tabControl2.Controls.Remove(otab);
            }
            tabControl2.TabPages.Clear();

            // MIGRADO v2: limpar painéis de legenda anteriores (acompanham 1:1 lstGraphicos)
            lstPainelLegenda.Clear();

            // MIGRADO v2 (correção layout): usar TableLayoutPanel para garantir 2 colunas explícitas.
            // O Dock=Right + Dock=Fill funcionava na maior parte das vezes, mas em algumas situações
            // (ex.: 4 períodos na Participação) o painel se sobrepunha ao gráfico. TableLayoutPanel
            // separa explicitamente as áreas via ColumnStyles.

            // Criar primeiro gráfico (Geral)
            lstGraphicos.Clear();
            var chart0 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            chart0.Dock = DockStyle.Fill;
            chart0.LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
            lstGraphicos.Add(chart0);

            var painel0 = ClassGraficosV2.CriaPainelLegendaCheckbox();
            painel0.Dock = DockStyle.Fill; // dentro da célula do TableLayoutPanel
            lstPainelLegenda.Add(painel0);

            var tabGeral = new TabPage("Geral");
            tabGeral.Controls.Add(BuildLayoutGraficoLegenda(chart0, painel0));
            tabControl2.Controls.Add(tabGeral);

            ReconstruaGraficos0();
            ClassGraficosV2.PopulaLegendaCheckbox(chart0, painel0, SeriesRemovidasTitulos, OnLegendaToggled);
            tabGeral.Refresh();

            // Criar segundo gráfico (Participação)
            var chart1 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            chart1.Dock = DockStyle.Fill;
            chart1.LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
            lstGraphicos.Add(chart1);

            var painel1 = ClassGraficosV2.CriaPainelLegendaCheckbox();
            painel1.Dock = DockStyle.Fill;
            lstPainelLegenda.Add(painel1);

            var tabParticip = new TabPage("Participação");
            tabParticip.Controls.Add(BuildLayoutGraficoLegenda(chart1, painel1));
            tabControl2.Controls.Add(tabParticip);

            ReconstruaGraficos1();
            ClassGraficosV2.PopulaLegendaCheckbox(chart1, painel1, SeriesRemovidasTitulos, OnLegendaToggled);
            tabParticip.Refresh();

            tabControl2.Visible = true;

            // FIX: charts SkiaSharp em tabs inativas não renderizam Series até a tab ser ativada
            // pela primeira vez, e às vezes a primeira pintura não captura as Series atribuídas
            // durante a construção. Solução: anexar handler de SelectedIndexChanged que força refresh
            // toda vez que uma tab fica ativa, e fazer um warm-up alternando rapidamente entre tabs
            // para inicializar todos os canvases Skia já agora.
            if (!_handlerTabGraficoAttached)
            {
                tabControl2.SelectedIndexChanged += TabControl2_SelectedIndexChanged_RefreshChart;
                _handlerTabGraficoAttached = true;
            }

            // Warm-up: ativar cada tab brevemente para inicializar o canvas Skia.
            // Isso evita o caso de "primeira vez na Participação não aparece nada".
            int idxOriginal = tabControl2.SelectedIndex >= 0 ? tabControl2.SelectedIndex : 0;
            for (int i = tabControl2.TabPages.Count - 1; i >= 0; i--)
            {
                tabControl2.SelectedIndex = i;
                if (i < lstGraphicos.Count && lstGraphicos[i] != null)
                {
                    lstGraphicos[i].Invalidate();
                    lstGraphicos[i].Refresh();
                }
            }
            tabControl2.SelectedIndex = idxOriginal;
        }

        /// <summary>
        /// Handler do tabControl2.SelectedIndexChanged: garante que o chart da tab que ficou ativa
        /// seja redesenhado e que, no caso da Participação, os valores estejam recomputados.
        /// </summary>
        private void TabControl2_SelectedIndexChanged_RefreshChart(object sender, EventArgs e)
        {
            int idx = tabControl2.SelectedIndex;
            if (idx < 0 || idx >= lstGraphicos.Count) return;
            var chart = lstGraphicos[idx];
            if (chart == null) return;

            // Para Participação, recalcular valores caso o estado tenha mudado em outra tab.
            if (idx == 1)
            {
                try
                {
                    _suprimeHandlerLegenda = true;
                    RecomputaValoresGraficoParticipacao();
                }
                finally
                {
                    _suprimeHandlerLegenda = false;
                }
            }

            chart.Invalidate();
            chart.Refresh();
        }

        /// <summary>
        /// Cria um TableLayoutPanel docked-Fill com 2 colunas:
        /// coluna 0 = chart (preenche o restante)
        /// coluna 1 = painel de legenda (largura fixa = painel.Width).
        /// Usar TableLayoutPanel evita problemas de overlap que apareciam com Dock=Right + Fill.
        /// </summary>
        private static TableLayoutPanel BuildLayoutGraficoLegenda(Control chart, Control painelLegenda)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = System.Drawing.Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, painelLegenda.Width > 0 ? painelLegenda.Width : 150F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            chart.Dock = DockStyle.Fill;
            chart.Margin = new Padding(0);
            painelLegenda.Dock = DockStyle.Fill;
            painelLegenda.Margin = new Padding(0);

            layout.Controls.Add(chart, 0, 0);
            layout.Controls.Add(painelLegenda, 1, 0);
            return layout;
        }

        // Helper privado: atualiza a Series do gráfico idx e repopula o painel de checkboxes correspondente.
        // Centraliza a lógica para que todos os event handlers fiquem consistentes.
        private void AtualizaSeriesEPainel(int idx, int tipo)
        {
            if (idx < 0 || idx >= lstGraphicos.Count) return;
            lstGraphicos[idx].Series = SeriesV2(tipo, SeriesRemovidasTitulos);
            if (idx < lstPainelLegenda.Count)
                ClassGraficosV2.PopulaLegendaCheckbox(lstGraphicos[idx], lstPainelLegenda[idx], SeriesRemovidasTitulos, OnLegendaToggled);
        }

        /// <summary>
        /// Callback chamado quando o usuário marca/desmarca um checkbox no painel de legenda.
        /// Versão in-place (não destrói painéis nem substitui Series): apenas atualiza IsVisible
        /// nas Series existentes, recomputa Values do gráfico Participação, e sincroniza checkboxes
        /// no outro painel. Isso evita race conditions e glitches que apareciam ao recriar tudo.
        /// </summary>
        private void OnLegendaToggled()
        {
            if (_suprimeHandlerLegenda) return;
            try
            {
                _suprimeHandlerLegenda = true;

                // 1) Atualiza IsVisible em TODAS as séries de TODOS os gráficos com base em SeriesRemovidasTitulos.
                //    Isso garante que se o usuário desmarcou em um painel, ambos os gráficos refletem.
                SincronizaIsVisibleEntreCharts();

                // 2) O gráfico de Participação (idx 1) precisa de re-normalização dos valores
                //    quando setores são escondidos, para o stack continuar somando 100%.
                //    Atualizamos Values in-place (sem trocar Series) — preserva os closures dos checkboxes.
                RecomputaValoresGraficoParticipacao();

                // 3) Sincroniza estado dos checkboxes em todos os painéis (ex.: se o usuário desmarcou
                //    no painel da aba Geral, o checkbox correspondente na aba Participação também muda).
                SincronizaCheckboxesEntrePaineis();
            }
            finally
            {
                _suprimeHandlerLegenda = false;
            }
        }

        /// <summary>
        /// Para cada série em cada gráfico, define IsVisible com base em SeriesRemovidasTitulos.
        /// </summary>
        private void SincronizaIsVisibleEntreCharts()
        {
            foreach (var chart in lstGraphicos)
            {
                if (chart?.Series == null) continue;
                foreach (var serie in chart.Series)
                {
                    if (serie == null || string.IsNullOrEmpty(serie.Name)) continue;
                    serie.IsVisible = !SeriesRemovidasTitulos.Contains(serie.Name);
                }
            }
        }

        /// <summary>
        /// Atualiza os Values das StackedColumnSeries do gráfico de Participação considerando
        /// que setores em SeriesRemovidasTitulos não contam para o total. Não substitui as Series
        /// (preserva os closures dos checkboxes existentes).
        /// </summary>
        private void RecomputaValoresGraficoParticipacao()
        {
            if (lstGraphicos.Count <= 1) return;
            var chart = lstGraphicos[1];
            if (chart?.Series == null) return;

            BindingSource oSource = (novoDATAGRIDVIEW.ptDataGridView1.DataSource as BindingSource);
            if (oSource == null
                || !(oSource.DataSource is DataSet ds)
                || !ds.Tables.Contains("SETOR_SOMA"))
                return;

            var totaisVisiveis = CalculaTotaisVisiveisPorAno(SeriesRemovidasTitulos);
            int numPeriodos = (int)oper + 1;

            foreach (var serie in chart.Series.OfType<StackedColumnSeries<double>>())
            {
                var row = ds.Tables["SETOR_SOMA"].AsDataView().Cast<DataRowView>()
                    .FirstOrDefault(r => (r["DESCRICAO"]?.ToString() ?? "") == serie.Name);
                if (row == null) continue;

                var newValues = new double[numPeriodos];
                int idx = 0;
                for (int i = (int)oper; i >= 0; i--, idx++)
                {
                    string mappingName;
                    if (rbProducao.Checked)
                        mappingName = (MenuItem4.Checked && i == 0) ? "QuantNovo" : "Quant" + (i + 1).ToString();
                    else
                        mappingName = (MenuItem4.Checked && i == 0) ? "ProdutivNovo" : "Produtiv" + (i + 1).ToString();

                    try
                    {
                        double quant = Math.Round(Convert.ToDouble(row[mappingName]), 0);
                        if (idx < totaisVisiveis.Count && totaisVisiveis[idx] > 0)
                            newValues[idx] = (quant / totaisVisiveis[idx]) * 100.0;
                        else
                            newValues[idx] = 0;
                    }
                    catch { newValues[idx] = 0; }
                }

                serie.Values = newValues;
            }
        }

        /// <summary>
        /// Para cada CheckBox em cada painel, alinha o estado Checked com SeriesRemovidasTitulos.
        /// Usa Tag (= título) para identificar o checkbox; cai para Text se Tag não estiver setado.
        /// _suprimeHandlerLegenda já está true ao chamar isto, evitando recursão.
        /// </summary>
        private void SincronizaCheckboxesEntrePaineis()
        {
            foreach (var painel in lstPainelLegenda)
            {
                if (painel == null) continue;
                foreach (Control ctrl in painel.Controls)
                {
                    if (!(ctrl is CheckBox cb)) continue;
                    string titulo = (cb.Tag as string) ?? cb.Text;
                    bool deveriaEstarChecked = !SeriesRemovidasTitulos.Contains(titulo);
                    if (cb.Checked != deveriaEstarChecked)
                        cb.Checked = deveriaEstarChecked;
                }
            }
        }

        // MIGRADO: ReconstruaGraficos0 para LiveChartsCore 2.0
        private void ReconstruaGraficos0()
        {
            List<string> list = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                list.Add(ano.Inicio.Year.ToString());
            }

            // MIGRADO v2: passar SeriesRemovidasTitulos preserva séries desmarcadas pelo usuário
            var series = SeriesV2(0, SeriesRemovidasTitulos);
            ClassGraficosV2.ConstruaGrafico(lstGraphicos[0], 0, series);

            // MIGRADO: Configurar eixos com LiveChartsCore 2.0
            lstGraphicos[0].XAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Anos",
                    Labels = list.ToArray(),
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12
                }
            };

            // MIGRADO: Título do eixo Y dinâmico (kgs vs @)
            string yTitle = menuItem_Arroba.Checked ? "Produçao Cacau (@)" : "Produçao Cacau (kgs)";
            lstGraphicos[0].YAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = yTitle,
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    Labeler = value => value.ToString("N0")
                }
            };

            // MIGRADO v2: legenda interna escondida; o painel WinForms ao lado é a legenda interativa
            lstGraphicos[0].LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
        }

        // MIGRADO: ReconstruaGraficos1 para LiveChartsCore 2.0
        private void ReconstruaGraficos1()
        {
            List<string> list = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                list.Add(ano.Inicio.Year.ToString());
            }

            // MIGRADO v2: idem - preserva séries desmarcadas pelo usuário
            var series = SeriesV2(1, SeriesRemovidasTitulos);
            ClassGraficosV2.ConstruaGraficoPercent(lstGraphicos[1], 1, series);
            // Esconde legenda interna (substituída pelo painel WinForms)
            lstGraphicos[1].LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;

            // MIGRADO: Configurar eixos
            lstGraphicos[1].XAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Anos",
                    Labels = list.ToArray(),
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12
                }
            };

            // Eixo Y já configurado pelo ConstruaGraficoPercent
        }

        private void Ocontrollegenda_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            var legends = (sender as PrjSafraCacauNOVO.ControleLegendas.ControleLegendas).LegendEntries;
            if (legends != null)
            {
                var ultimalegenda = legends.LastOrDefault();
                if (ultimalegenda != null)
                {
                    ultimalegenda.IsVisible = false;
                }
            }
            
        }

        private void Ocontrollegenda_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {

        }



        private void dtData2_ValueChanged(object ser, EventArgs e)
        {
            if (dtData2.Value < dtData1.Value)
                dtData1.Value = dtData2.Value;
        }

        private void dtData1_ValueChanged(object ser, EventArgs e)
        {
            if (dtData1.Value > dtData2.Value)
                dtData2.Value = dtData1.Value;

        }
         private void MenuItem4_Click(object sender, EventArgs e)
        {
            if ((sender as System.Windows.Forms.ToolStripMenuItem).Checked == true)
                (sender as System.Windows.Forms.ToolStripMenuItem).Checked = false;
            else
                (sender as System.Windows.Forms.ToolStripMenuItem).Checked = true;

            if (dataSet2.Tables.Count > 1)
            {
                novoDATAGRIDVIEW.MenuItem4 = (sender as System.Windows.Forms.ToolStripMenuItem);
                
                novoDATAGRIDVIEW.Reconstrua();
                this.ptDataGridView1.Refresh();
                // MIGRADO v2: recriar séries + repopular painel de legenda
                AtualizaSeriesEPainel(0, 0);
                AtualizaSeriesEPainel(1, 1);
            }
        }

        private void menuItem_Kilo_Click(object sender, EventArgs e)
        {
            if (menuItem_Arroba.Checked)
                menuItem_Arroba.Checked = false;
            (sender as System.Windows.Forms.ToolStripMenuItem).Checked = true;
            if (dataSet2.Tables.Count == 0) { return; }
            novoDATAGRIDVIEW.DataSet1 = dataSet2.Copy();
            novoDATAGRIDVIEW.ReformeViews();

            if (winTipoProdAtivo())
            {
                novoProducaoTipo.PrepareSetorProdutoTp();
                novoProducaoTipo.lstDGViewSetorProdutoTp[0].Refresh();
            }

            ptDataGridView1.Refresh();
            if (lstGraphicos.Count > 0)
            {
                // MIGRADO v2: AtualizaSeriesEPainel + título Y dinâmico
                AtualizaSeriesEPainel(0, 0);
                if (lstGraphicos[0].YAxes != null && lstGraphicos[0].YAxes.Count() > 0)
                    lstGraphicos[0].YAxes.First().Name = "Produçao Cacau (kg)";
                AtualizaSeriesEPainel(1, 1);
            }
        }

        private void menuItem_Arroba_Click(object sender, EventArgs e)
        {
            if (menuItem_Kilo.Checked) menuItem_Kilo.Checked = false;
            (sender as System.Windows.Forms.ToolStripMenuItem).Checked = true;
            if (dataSet2.Tables.Count == 0) { return; }
            novoDATAGRIDVIEW.DataSet1 = dataSet2.Copy();
            novoDATAGRIDVIEW.ReformeViews();

            if (novoProducaoTipo != null)
            {
                if (winTipoProdAtivo())
                {
                    novoProducaoTipo.PrepareSetorProdutoTp();
                    novoProducaoTipo.lstDGViewSetorProdutoTp[0].Refresh();
                }
            }
            ptDataGridView1.Refresh();
            if (lstGraphicos.Count > 0)
            {
                // MIGRADO v2: AtualizaSeriesEPainel + título Y dinâmico
                AtualizaSeriesEPainel(0, 0);
                if (lstGraphicos[0].YAxes != null && lstGraphicos[0].YAxes.Count() > 0)
                    lstGraphicos[0].YAxes.First().Name = "Produçao Cacau (@)";
                AtualizaSeriesEPainel(1, 1);
            }
        }
        private void rbSelect_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as System.Windows.Forms.RadioButton).Checked == true)
            {
                FiltroQuadra = 1;
                if (!(dataSet2 is null)
                 && (dataSet2.Tables.Count > 1))
                {
                    oPrepara.Monte(FiltroQuadra);
                    novoDATAGRIDVIEW.filtroQuadra = 1;
                    novoDATAGRIDVIEW.ModeleTabelas(dataSet2);
                    novoDATAGRIDVIEW.Reconstrua();
                    this.ptDataGridView1.Refresh();
                    if (lstGraphicos.Count > 0)
                    {
                        SalvaSeries(0);
                        // MIGRADO v2: atualiza séries + repopula painel de legenda
                        AtualizaSeriesEPainel(1, 1);
                    }
                }
            }

        }

        private void rbTodas_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as System.Windows.Forms.RadioButton).Checked == true)
            {
                FiltroQuadra = 0;
                if (!(dataSet2 is null)
                 && (dataSet2.Tables.Count > 1))
                {
                    oPrepara.Monte(FiltroQuadra);
                    novoDATAGRIDVIEW.filtroQuadra = FiltroQuadra;
                    novoDATAGRIDVIEW.ModeleTabelas(dataSet2);
                    novoDATAGRIDVIEW.Reconstrua();
                    this.ptDataGridView1.Refresh();
                    
                    if (lstGraphicos.Count > 0)
                    {
                        SalvaSeries(0);
                        // MIGRADO v2: atualiza séries + repopula painel de legenda
                        AtualizaSeriesEPainel(1, 1);
                    }
                }
            }
        }

        private void rbProdutividade_CheckedChanged(object sender, EventArgs e)
        {
            if (dataSet2.Tables.Count == 0) { return; }
            if (lstGraphicos.Count > 0)
            {
                //ReconstruaGraficos();
                /* List<string> list = new List<string>();
                 foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
                 {
                     list.Add(ano.Inicio.Year.ToString());
                 }

                 ClassGraficos.ConstruaGrafico((lstGraphicos[0] as LiveCharts.WinForms.CartesianChart), 0
                         , Series(0));
                 (lstGraphicos[1] as LiveCharts.WinForms.CartesianChart).AxisX[0].Labels = list.ToArray();

                 //(lstGraphicos[0] as LiveCharts.WinForms.CartesianChart).Series = Series();

                 ClassGraficos.ConstruaGraficoPercent((lstGraphicos[1] as LiveCharts.WinForms.CartesianChart), 0
                         , Series(1));
                 (lstGraphicos[1] as LiveCharts.WinForms.CartesianChart).AxisX[0].Labels = list.ToArray();
                */

                SalvaSeries(0);
                List<string> list = new List<string>();
                foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
                {
                    list.Add(ano.Inicio.Year.ToString());
                }

                // MIGRADO v2: ConstruaGraficoPercent + AtualizaSeriesEPainel mantém checkboxes em sincronia
                if (lstGraphicos.Count > 1)
                {
                    ClassGraficosV2.ConstruaGraficoPercent(lstGraphicos[1], 0, SeriesV2(1, SeriesRemovidasTitulos));
                    lstGraphicos[1].LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
                    if (lstGraphicos[1].XAxes != null && lstGraphicos[1].XAxes.Count() > 0)
                        lstGraphicos[1].XAxes.First().Labels = list.ToArray();
                    if (lstPainelLegenda.Count > 1)
                        ClassGraficosV2.PopulaLegendaCheckbox(lstGraphicos[1], lstPainelLegenda[1], SeriesRemovidasTitulos);
                }
            }
        }

        private void rbProducao_CheckedChanged(object sender, EventArgs e)
        {
            if (dataSet2.Tables.Count == 0) { return; }
            if (dataSet2.Tables.Count == 0) { return; }
            if (lstGraphicos.Count > 0)
            {
                List<string> list = new List<string>();
                foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
                {
                    list.Add(ano.Inicio.Year.ToString());
                }

                // MIGRADO v2: ConstruaGraficoPercent + AtualizaSeriesEPainel mantém checkboxes em sincronia
                if (lstGraphicos.Count > 1)
                {
                    ClassGraficosV2.ConstruaGraficoPercent(lstGraphicos[1], 0, SeriesV2(1, SeriesRemovidasTitulos));
                    lstGraphicos[1].LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
                    if (lstGraphicos[1].XAxes != null && lstGraphicos[1].XAxes.Count() > 0)
                        lstGraphicos[1].XAxes.First().Labels = list.ToArray();
                    if (lstPainelLegenda.Count > 1)
                        ClassGraficosV2.PopulaLegendaCheckbox(lstGraphicos[1], lstPainelLegenda[1], SeriesRemovidasTitulos);
                }
            }
        }

        private void  SalvaSeries(int i = 0)
        {
           /* LiveCharts.WinForms.CartesianChart chart = (lstGraphicos[i] as LiveCharts.WinForms.CartesianChart);
           
            PrjSafraCacauNOVO.ControleLegendas.ControleLegendas ocontrollegenda =
            chart.Base.ChartLegend as PrjSafraCacauNOVO.ControleLegendas.ControleLegendas;
            List<string> listRemovidos = new List<string>();
            if ((i == 0) || (SeriesRemovidas == null) || (SeriesRemovidas.Count== 0))
            {
                SeriesRemovidas = ocontrollegenda.SeriesRemovidas;
                foreach(var remove in SeriesRemovidas)
                {
                    listRemovidos.Add(remove.Title);
                }
            }*/

            // MIGRADO v2: usa AtualizaSeriesEPainel para manter painel de legenda em sincronia
            AtualizaSeriesEPainel(0, 0);

           /* if ((SeriesRemovidas != null) && (SeriesRemovidas.Count > 0))
            {
                LiveCharts.Wpf.Charts.Base.Chart ownerChart = ocontrollegenda.GetOwnerChart();

                 

                // note: value only contains the visible series                
                // remove all entries which also have been removed from the chart
                var removedSeries = ocontrollegenda.LegendEntries.Where(x => (!ownerChart.Series.Any(s => s == x.View) 
                  || listRemovidos.Contains(x.Title) )  ).ToList();
                foreach (var rs in removedSeries)
                    ocontrollegenda.LegendEntries.Remove(rs);
                var value = ocontrollegenda.Series;
                foreach (var svm in value)
                {
                    // add entries which are new                                        
                    // The  instances are always new, so we have to compare using the title
                    if (!ocontrollegenda.LegendEntries.Any(x => x.Title == svm.Title))
                    {
                        // find the series' UIElement by title
                        var seriesView = ownerChart.Series.FirstOrDefault(x => x.Title == svm.Title);
                        ocontrollegenda.LegendEntries.Add(new CustomSeriesViewModel(svm, seriesView));
                    }
                }
            }*/
           

        }

        private void Ocontrollegenda_PropertyChanged1(object sender, PropertyChangedEventArgs e)
        {
           /*if  (e.PropertyName == nameof(Series))
           {
                
                var lstlegend = (sender as ControleLegendas.ControleLegendas).LegendEntries;
                if ((SeriesRemovidas != null) && (SeriesRemovidas.Count > 0))
                {
                    bool alterou = false;
                     foreach (var oser in lstlegend)
                    {
                        string titulo = oser.Title;
                        foreach (var item in SeriesRemovidas)
                        {
                            if (item.Title == titulo)
                            {
                                oser.IsVisible = false;
                                
                                alterou = true;
                            }
                        }
                    }
                     if (alterou)
                    {
                        var paiChart = (sender as ControleLegendas.ControleLegendas).GetOwnerChart();

                        
                    }
                }
           }*/
        }

        private void rbSaf_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as System.Windows.Forms.RadioButton).Checked == true)
            {
                FiltroQuadra = 2;
                if (!(dataSet2 is null)
                 && (dataSet2.Tables.Count > 1))
                {
                    oPrepara.Monte(FiltroQuadra);
                    novoDATAGRIDVIEW.filtroQuadra = FiltroQuadra;
                    novoDATAGRIDVIEW.ModeleTabelas(dataSet2);
                    novoDATAGRIDVIEW.Reconstrua();
                    this.ptDataGridView1.Refresh();
                    if (lstGraphicos.Count > 0)
                    {
                        SalvaSeries(0);
                        // MIGRADO v2: atualiza séries + repopula painel de legenda
                        AtualizaSeriesEPainel(1, 1);
                    }

                }
            }
        }

        private void rbNSelect_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as System.Windows.Forms.RadioButton).Checked == true)
            {
                FiltroQuadra = 4;
                if (!(dataSet2 is null)
                 && (dataSet2.Tables.Count > 1))
                {
                    oPrepara.Monte(FiltroQuadra);
                    novoDATAGRIDVIEW.filtroQuadra = FiltroQuadra;
                    novoDATAGRIDVIEW.ModeleTabelas(dataSet2);
                    novoDATAGRIDVIEW.Reconstrua();
                    this.ptDataGridView1.Refresh();
                    if (lstGraphicos.Count > 0)
                    {
                        SalvaSeries(0);
                        // MIGRADO v2: atualiza séries + repopula painel de legenda
                        AtualizaSeriesEPainel(1, 1);
                    }
                }
            }

        }


        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

            String setor;
            DataRowView drv;
            
            if ((sender as TabControl).SelectedIndex == 3)
            {

                try
                {
                    FCSetor = BindingContext[ptDataGridView1.DataSource, ptDataGridView1.DataMember] as CurrencyManager;
                }
                catch (Exception)
                {

                    return;
                }
               
                if (FCSetor.Count != 0)
                {
                    drv = (FCSetor.Current as DataRowView);
                    setor = drv["SETOR"].ToString();


                    DataView dv = novoDATAGRIDVIEW.DataSet1.Tables["Quadra_Soma"].DefaultView;
                    //          = (FCSetor. as DataView);
                    // DGViewQuadrasSetor.DataSource
                    dv.RowFilter = "(Setor = '" + setor + "')";
                    DGViewQuadrasSetor.DataMember = "";
                    DGViewQuadrasSetor.DataSource = dv;
                    //novoDATAGRIDVIEW.
                    novoDATAGRIDVIEW.oQuadrasSetor.TamanhoIdealDataGridView();
                }

            };
            if ((sender as TabControl).SelectedIndex == 2)
            {
                /*dv = novoDATAGRIDVIEW.DataSet1.Tables[DGViewQuadrasSetor.DataMember].DefaultView;

                dv.RowFilter = "";*/
            }
            if (((sender as TabControl).SelectedIndex == 4) && (novoDATAGRIDVIEW != null))
            {
               // novoDATAGRIDVIEW.PrepareSetorProdutoTp();
            }
        }

     


        private Microsoft.Office.Interop.Excel.Range Colunas_exc(string colunas, Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {
            string coluna1 = "";
            coluna1 = colunas.Trim();
            return oworksheet.get_Range(coluna1 + "1", coluna1 + "65536");
        }

        private void Bordas(Microsoft.Office.Interop.Excel.Range orange, Microsoft.Office.Interop.Excel.XlBorderWeight traco, Microsoft.Office.Interop.Excel.XlBordersIndex lado)
        {
            orange.Borders.get_Item(lado).Weight = traco;
            orange.Borders.get_Item(lado).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(lado).ColorIndex = Microsoft.Office.Interop.Excel.XlColorIndex.xlColorIndexAutomatic;
        }
        private void BordasGeral(Microsoft.Office.Interop.Excel.Range orange, Microsoft.Office.Interop.Excel.XlBorderWeight traco)
        {
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom).Weight = traco;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom).ColorIndex = Microsoft.Office.Interop.Excel.XlColorIndex.xlColorIndexAutomatic;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop).Weight = traco;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop).ColorIndex = Microsoft.Office.Interop.Excel.XlColorIndex.xlColorIndexAutomatic;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight).Weight = traco;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight).ColorIndex = Microsoft.Office.Interop.Excel.XlColorIndex.xlColorIndexAutomatic;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft).Weight = traco;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft).ColorIndex = Microsoft.Office.Interop.Excel.XlColorIndex.xlColorIndexAutomatic;

        }

        

        private void menuItem8_Click(object sender, EventArgs e)
        {
            //Sair
            this.Close();
        }

       
        private Boolean winTipoProdAtivo()
        {
            Boolean resp = false;
            foreach (var winTipoProduto in lstwinTipoProduto) {
                if ((winTipoProduto != null) && (!winTipoProduto.IsDisposed))
                {
                    resp = true;
                }
            }
            return resp;

        }


     
        private void Button2_Click(object sender, EventArgs e)
        {
            if (SetupThePrinting())
            {
                PrintPreviewDialog MyPrintPreviewDialog = new PrintPreviewDialog();
                MyPrintPreviewDialog.Document = printDocument1;
                MyPrintPreviewDialog.ShowDialog();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            lstwinTipoProduto.Add(new WinFrmTipoProduto());
            novoProducaoTipo = new ClassProducaoTipo();
            TabControl ocontrol = (TabControl)lstwinTipoProduto[lstwinTipoProduto.Count - 1].Controls["TabControl1"];
            ocontrol.TabPages.Clear();

            novoProducaoTipo.DataSetProdutoTp = novoDATAGRIDVIEW.ReturnedDataSet.Copy();
            novoProducaoTipo.menuItem_Arroba = menuItem_Arroba;
            novoProducaoTipo.MenuItem4 = MenuItem4;
            novoProducaoTipo.MenuItem5 = MenuItem5;
            novoProducaoTipo.oper = oper;
            novoProducaoTipo.operiodo = operiodo;
            novoProducaoTipo.oSource = bmSourceEntrada;
           // novoProducaoTipo.sbtotal_setor = sbTotal;
            novoProducaoTipo.menuItem_Percentual = menuItem_Percentual;

          //  novoProducaoTipo.sbTotalSetorProdutoTp = sbTotalSetorProdutoTp;

            novoProducaoTipo.acess = acess;

            novoProducaoTipo.CrieComponents();
            int j = Convert.ToInt16(oper) + 1;
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                j = i + 1;
                TabPage tabPage = new TabPage();
                tabPage.Name = "tab" + i.ToString();
               // tabPage.Text = "Periodo " + i.ToString();
                if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                    tabPage.Text = operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + " \n ";
                else
                    tabPage.Text = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString() + " a " + operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + " \n ";
                tabPage.AutoScroll = true;
                tabPage.Location = new System.Drawing.Point(4, 25);
                tabPage.Margin = new System.Windows.Forms.Padding(4);
                tabPage.Padding = new System.Windows.Forms.Padding(4);
                tabPage.Size = new System.Drawing.Size(1150, 580); 
                tabPage.UseVisualStyleBackColor = true;
                tabPage.BackColor = this.BackColor;
                
                Panel pnGrafic = new Panel();
                pnGrafic.AutoScroll = true;
                pnGrafic.Location = new System.Drawing.Point(580, 25);
                pnGrafic.Size = new System.Drawing.Size(1150, 310);
                pnGrafic.Dock = System.Windows.Forms.DockStyle.Bottom;
                pnGrafic.BackColor = Color.White;
                pnGrafic.AutoScroll = true;
               
                TabControl tabControlGrafic = new TabControl();
                tabControlGrafic.Name = "tabControlGrafic" + i.ToString();
                tabControlGrafic.Location = new System.Drawing.Point(178, 3);
                tabControlGrafic.Size = new System.Drawing.Size(900, 310);
                tabControlGrafic.BackColor = Color.White;
                pnGrafic.Controls.Add(tabControlGrafic);

                tabControlGrafic.TabPages.Add("Geral");
                novoProducaoTipo.lstGraphicos.Add(new LiveCharts.WinForms.PieChart());
                
                ClassGraficos.ConstruaGraficoPie((novoProducaoTipo.lstGraphicos[novoProducaoTipo.lstGraphicos.Count-1] as LiveCharts.WinForms.PieChart), i
                    , null
                    );
                tabControlGrafic.TabPages[tabControlGrafic.TabPages.Count-1].Controls.Add((novoProducaoTipo.lstGraphicos[novoProducaoTipo.lstGraphicos.Count - 1] as LiveCharts.WinForms.PieChart));
                tabControlGrafic.TabPages[tabControlGrafic.TabPages.Count - 1].AutoScroll = true;


                tabControlGrafic.TabPages.Add("Fazendas");
                novoProducaoTipo.lstGraphicos_Outro.Add(new LiveCharts.WinForms.CartesianChart());
                ClassGraficos.ConstruaGrafico((novoProducaoTipo.lstGraphicos_Outro[novoProducaoTipo.lstGraphicos_Outro.Count - 1]
                       as LiveCharts.WinForms.CartesianChart), i
                    , null
                    );
                tabControlGrafic.TabPages[tabControlGrafic.TabPages.Count - 1].Controls.Add(
                    (novoProducaoTipo.lstGraphicos_Outro[novoProducaoTipo.lstGraphicos_Outro.Count - 1] as LiveCharts.WinForms.CartesianChart));
                tabControlGrafic.TabPages[tabControlGrafic.TabPages.Count - 1].AutoScroll = true;
               


                tabPage.Controls.Add(pnGrafic);
                tabPage.Controls.Add(novoProducaoTipo.lstDGViewSetorProdutoTp[i]);
                tabPage.Controls.Add(novoProducaoTipo.lstsbTotalSetorProdutoTp[i]);
                ocontrol.TabPages.Add(tabPage);
            }
            novoProducaoTipo.ModeleTabelas(dataSet2);
            novoProducaoTipo.PrepareSetorProdutoTp();
            lstwinTipoProduto[lstwinTipoProduto.Count - 1].lstoSetorProdutoTp = novoProducaoTipo.lstoSetorProdutoTp;
           
            lstwinTipoProduto[lstwinTipoProduto.Count - 1].Show();
            lstwinTipoProduto[lstwinTipoProduto.Count - 1].Activate();
            novoProducaoTipo.lstDGViewSetorProdutoTp[0].Refresh();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            lstTitPlanilhas.Clear();
            if ((novoDATAGRIDVIEW.lstMonteGrid == null) || (novoDATAGRIDVIEW.lstMonteGrid.Count == 0)) return;
            try
            {
                Control tabcontrol = Controls.OfType<TabControl>().First();

                var tabpages = tabcontrol.Controls.OfType<TabPage>().ToList(); //   GetAllTabPageControls(tabcontrol);

                foreach (Control control in tabpages)
                {
                    if (control is TabPage)
                    {
                        lstTitPlanilhas.Add(control.Text.Trim().Replace("\n", "").Replace("/", " de "));
                    }
                }
                int i = 0;
                while ((i < novoDATAGRIDVIEW.lstMonteGrid.Count) && (lstTitPlanilhas.Count < novoDATAGRIDVIEW.lstMonteGrid.Count))
                {
                    string tit = novoDATAGRIDVIEW.lstMonteGrid[i].TituloExcel.Trim();
                    if (tit == "") { tit = "Planilha" + (i + 1).ToString(); }
                    lstTitPlanilhas.Add(novoDATAGRIDVIEW.lstMonteGrid[i].TituloExcel);
                    i++;
                }
                ExcelMulti excelMulti = new ExcelMulti();
                excelMulti.lstoSetorProdutoTp = novoDATAGRIDVIEW.lstMonteGrid;
                excelMulti.lstTitPlanilhas = lstTitPlanilhas;
                excelMulti.ExcelMestre();
                // ExcelMestre();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao tentar abrir tabela Excel: {ex.Message}\n\nDetalhes: {ex.ToString()}", "Erro Excel", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void Agrup_Select_Click(object sender, EventArgs e)
        {
       

        }

       
        private bool SetupThePrinting()
        {

            //  PrintDialog MyPrintDialog = new PrintDialog();
            printDialog1.AllowCurrentPage = false;
            printDialog1.AllowPrintToFile = false;
            printDialog1.AllowSelection = false;
            printDialog1.AllowSomePages = false;
            printDialog1.PrintToFile = false;
            printDialog1.ShowHelp = false;
            printDialog1.ShowNetwork = false;

            if (printDialog1.ShowDialog() != DialogResult.OK)
                return false;

            printDocument1.DocumentName = "Relatorio do Usuario";
            printDocument1.PrinterSettings =
                                printDialog1.PrinterSettings;
            printDocument1.DefaultPageSettings =
            printDialog1.PrinterSettings.DefaultPageSettings;
            printDocument1.DefaultPageSettings.Margins =
                             new System.Drawing.Printing.Margins(40, 40, 40, 40);



            DataGridView oescolhido = null;

            switch (TabControl1.SelectedIndex)
            {
                case 0:
                    oescolhido = ptDataGridView1;
                    break;
                case 1:
                    oescolhido = DGViewGlebas;
                    break;
                case 2:
                    oescolhido = DGViewQuadras;
                    break;
                case 3:
                    oescolhido = DGViewQuadrasSetor;
                    break;
            }
            if (oescolhido == null) return false;


            if (MessageBox.Show("Quer centralizar o relatorio",
                "Centralizar na Pagina", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
                oDataGridViewPrinter = new DataGridViewPrinter(oescolhido, printDocument1, true, true, "Relatorio Produção " + dtData1.Value.ToShortDateString() + " a " + dtData2.Value.ToShortDateString(), oescolhido.Font, Color.Black, true);

                  //  new DataGridViewPrinter(My*DataGridView,
            // MyPrintDocument, true, true, "Customers", new Font("Tahoma", 18,
            // FontStyle.Bold, GraphicsUnit.Point), Color.Black, true);
            else
                oDataGridViewPrinter = new DataGridViewPrinter(oescolhido, printDocument1, false, true, "Relatorio Produção " + dtData1.Value.ToShortDateString() + " a " + dtData2.Value.ToShortDateString(), oescolhido.Font, Color.AliceBlue, true);
            // oDataGridViewPrinter = new DataGridViewPrinter(MyDataGridView,
            // MyPrintDocument, false, true, "Customers", new Font("Tahoma", 18,
            // FontStyle.Bold, GraphicsUnit.Point), Color.Black, true);

            return true;

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // The PrintPage action for the PrintDocument control
            bool more = oDataGridViewPrinter.DrawDataGridView(e.Graphics);
            if (more == true)
                e.HasMorePages = true;
        }

        private  void  economicoExcelModeloTimacToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (Usuario.Privilegio <= 1)
                {
                    MessageBox.Show("Usuário não tem permissão para acessar este relatório ", "",
                               MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
                Cursor.Current = Cursors.WaitCursor;
                operiodo.Inicio = dtData1.Value;
                operiodo.Fim = dtData2.Value;
                if (NumericUpDown1.Value == 1)
                    oper = PeriodosEnum.Um;
                else if (NumericUpDown1.Value == 2)
                    oper = PeriodosEnum.Dois;
                else if (NumericUpDown1.Value == 3)
                    oper = PeriodosEnum.Tres;
                else if (NumericUpDown1.Value == 4)
                    oper = PeriodosEnum.Quatro;
                else if (NumericUpDown1.Value == 5)
                    oper = PeriodosEnum.Cinco;
                else if (NumericUpDown1.Value == 6)
                    oper = PeriodosEnum.Seis;
                else if (NumericUpDown1.Value == 7)
                    oper = PeriodosEnum.Sete;
                else if (NumericUpDown1.Value == 8)
                    oper = PeriodosEnum.Oito;
                else if (NumericUpDown1.Value == 9)
                    oper = PeriodosEnum.Nove;
                else if (NumericUpDown1.Value == 10)
                    oper = PeriodosEnum.Dez;
                else if (NumericUpDown1.Value == 11)
                    oper = PeriodosEnum.Onze;
                else
                {
                    MessageBox.Show("Periodo Fora dos Padrões. Max = 11 anos ", "",
                                MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                };


                periodos = new FrequenciaPeriodoInfo(operiodo, freq);
                for (int i = 1; i < (int)oper + 1; i++)
                {
                    periodos.PeriodoInfoColecao.Add(periodos[0].AddAnos(-1 * i));
                }

                //servidor = SERVIDOR_IP;
                economicoExcelModeloTimacToolStripMenuItem.Enabled = false;

                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    PreparaDados();
                }
                finally 
                {
                    Cursor.Current = Cursors.Default;

                }
               


                economicoExcelModeloTimacToolStripMenuItem.Enabled = true;


            }
            catch (Exception)
            {
                Cursor.Current = Cursors.Default;

                throw;
            }

        }

        private async void PreparaDados()
        {
            DateTime dataDe, dataAte;
            dataDe = periodos[0].Inicio;
            dataAte = periodos[0].Fim;
            ApiTimacDados ret = await ServicosApiRelatorios.ApiPesquisa_SP_InicialAsync(periodos);

            ModeloTimac modeloTimac = new ModeloTimac(dataDe, dataAte);
            modeloTimac.apiTimacDados = ret; 
                if ((modeloTimac.apiTimacDados == null) || (modeloTimac.apiTimacDados.apiResultados == null)
                || (modeloTimac.apiTimacDados.apiResultados.Count == 0)
                || (modeloTimac.apiTimacDados.apiProdutosCacaus == null)
                || (modeloTimac.apiTimacDados.apiProdutosCacaus.Count == 0)
                )
            {
                MessageBox.Show("Nenhum Resultado para a Pesquisa", "",
                            MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }

            modeloTimac.ExcelMestre();

        }



        private void button3_Click_1(object sender, EventArgs e)
        {
            var fbd = new FolderBrowserDialog();
            DialogResult result = fbd.ShowDialog();
            if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
            {
                
                foreach (Control control in tabControl2.SelectedTab.Controls)
                {
                    string categoria = "";
                    if (rbProducao.Checked)
                        categoria = "Prod";
                    else
                        categoria = "Produtiv";
                    string tipoquadra = "";
                    if (rbSelect.Checked)
                        tipoquadra = tipoquadra + rbSelect.Text;
                    if (rbNSelect.Checked)
                        tipoquadra = tipoquadra + rbNSelect.Text;
                    if (rbSaf.Checked)
                        tipoquadra = tipoquadra + rbSaf.Text;
                    if (rbTodas.Checked)
                        tipoquadra = tipoquadra + rbTodas.Text;


                    // MIGRADO v2: usar LiveChartsCore.SkiaSharpView.WinForms.CartesianChart e ClassGraficosV2.SaveImage
                    if (control is LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChartV2)
                    {
                        ClassGraficosV2.SaveImage(cartesianChartV2,
                            fbd.SelectedPath+"\\"+categoria+" " + tipoquadra+ " "+ tabControl2.SelectedTab.Text.Trim()
                                 +" de "+ dtData1.Value.Month.ToString()+"_"+dtData1.Value.Year.ToString()
                                 + " a " + dtData2.Value.Month.ToString() + "_" + dtData2.Value.Year.ToString()
                                 + " periodos_"+NumericUpDown1.Value.ToString() );
                    }
                }
            }
        }

            
        

        private void pnGraficos_Paint(object sender, PaintEventArgs e)
        {

        }


        private void menuAutentica_Click(object sender, EventArgs e)
        {
            FrmAutenticar frmAuth = new FrmAutenticar();
            if (frmAuth.ShowDialog() != DialogResult.OK)
            {
                MenuItem2.PerformClick();
            }

        }

        private void disponibilidadeEstoqueToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                if (Usuario.Privilegio <= 1)
                {
                    MessageBox.Show("Usuário não tem permissão para acessar este relatório ", "",
                               MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
                operiodo.Inicio = dtData1.Value;
                operiodo.Fim = dtData2.Value;

                FrmDisponivel frmDisponivel = new FrmDisponivel(dtData1.Value, dtData2.Value);
                frmDisponivel.Show();

            }
            catch (Exception)
            {

                throw;
            }



        }

        private void menu_ProdutoTp_Percenual_Click(object sender, EventArgs e)
        {
                if ((sender as System.Windows.Forms.ToolStripMenuItem).Checked == true)
                (sender as System.Windows.Forms.ToolStripMenuItem).Checked = false;
            else
                (sender as System.Windows.Forms.ToolStripMenuItem).Checked = true;
            if (TabControl1.SelectedIndex == 4)
            {
             ///  novoDATAGRIDVIEW.PrepareSetorProdutoTp();
            }
        }

        private void btnMensal_Click(object sender, EventArgs e)
        {
            lstwinProdMensal.Add(new WinFrmProdMensal());
            novoProducaoMensal = new ClassProducaoMensal();
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                TabControl ocontrol = (TabControl)lstwinProdMensal[lstwinProdMensal.Count - 1].Controls["TabControl1"];
               
                ocontrol.TabPages.Clear();
               // ocontrol.Dock = System.Windows.Forms.DockStyle.Top;
                

                string filtro = "";
                string unid = "Kgs";
                if (menuItem_Arroba.Checked)
                {
                    unid = "Arrobas";
                }
                if (FiltroQuadra != 0)
                    Filtros.TryGetValue(FiltroQuadra, out filtro);
                lstwinProdMensal[lstwinProdMensal.Count - 1].Titulo("RELATORIO MENSAL SETOR/QUADRAS " + filtro + " (" + unid + ") " + "  Periodo:" + 
                        periodos.PeriodoInfoColecao[0].Inicio.ToString("dd/MM/yyyy") +
                           
                    " a " + periodos.PeriodoInfoColecao[0].Fim.ToString("dd/MM/yyyy") + 
                     ((periodos.FrequenciaCount > 1) ? " +"+ (periodos.FrequenciaCount-1).ToString() +" periodo anterior"  : "") );


                novoProducaoMensal.menuItem_Arroba = menuItem_Arroba;
                novoProducaoMensal.MenuItem4 = MenuItem4;
                novoProducaoMensal.MenuItem5 = MenuItem5;
                novoProducaoMensal.oper = oper;
                novoProducaoMensal.operiodo = operiodo;
                novoProducaoMensal.oSource = bmSourceEntrada;

                novoProducaoMensal.menuItem_Percentual = menuItem_Percentual;
                novoProducaoMensal.acess = acess;
                try
                {
                    novoProducaoMensal.ModeleTabelas(oPrepara, periodos, FiltroQuadra);
                }
                catch (Exception)
                {
                    lstwinProdMensal.RemoveAt(lstwinProdMensal.Count - 1);
                    return;
                }
                novoProducaoMensal.CrieComponents();
                int j = Convert.ToInt16(oper) + 1;
                int ultimoi = 0;
                for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
                {
                    j = i + 1;
                    TabPage tabPage = new TabPage();
                    tabPage.Name = "Tab" + i.ToString();
                    // tabPage.Text = "Periodo " + i.ToString();
                    if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                        tabPage.Text = "SETORES " + operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + " \n ";
                    else
                        tabPage.Text = "SETORES " + operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString() + " a " + operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + " \n ";
                    
                    tabPage.AutoScroll = true; // tem que ser autoscrool true porque o montegrid testa esta situação(erro no montegrid)
                    tabPage.Location = new System.Drawing.Point(4, 25);
                    tabPage.Margin = new System.Windows.Forms.Padding(4);
                    tabPage.Padding = new System.Windows.Forms.Padding(4);
                    tabPage.Size = new System.Drawing.Size(2030, 1000);
                    
                    //tabPage.UseVisualStyleBackColor = true;
                    tabPage.BackColor = Color.AliceBlue;

                    
                    tabPage.Controls.Add(novoProducaoMensal.lstDGView[i]);
                    tabPage.Controls.Add(novoProducaoMensal.lstsbTotal[i]);
                    ocontrol.TabPages.Add(tabPage);
                    ultimoi = i;
                }






                ultimoi = ultimoi + 1;
                j = Convert.ToInt16(oper) + 1;
                for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
                {
                    j = i + 1;
                    int ilst = i + ultimoi;
                    TabPage tabPage = new TabPage();
                    tabPage.Name = "tab" + i.ToString();
                    // tabPage.Text = "Periodo " + i.ToString();
                    if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                        tabPage.Text = "QUADRAS " + operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + " \n ";
                    else
                        tabPage.Text = "QUADRAS " + operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString() + " a " + operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + " \n ";
                    tabPage.AutoScroll = true;
                    tabPage.Location = new System.Drawing.Point(4, 25);
                    tabPage.Margin = new System.Windows.Forms.Padding(4);
                    tabPage.Padding = new System.Windows.Forms.Padding(4);
                    tabPage.Size = new System.Drawing.Size(2030, 1000);
                   // tabPage.UseVisualStyleBackColor = true;
                   // tabPage.BackColor = this.BackColor;
                    tabPage.BackColor = Color.AliceBlue;
                    tabPage.Controls.Add(novoProducaoMensal.lstDGView[ilst]);
                    tabPage.Controls.Add(novoProducaoMensal.lstsbTotal[ilst]);
                    ocontrol.TabPages.Add(tabPage);
                }

                // Configure os DBGRIDVIEW que foram criados 
                for (int i = 0; i < novoProducaoMensal.lstDGView.Count; i++)
                {
                    novoProducaoMensal.lstDGView[i].ReadOnly = true;
                    novoProducaoMensal.lstDGView[i].AllowUserToAddRows = false;
                    novoProducaoMensal.lstDGView[i].ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                    novoProducaoMensal.lstDGView[i].Dock = System.Windows.Forms.DockStyle.Top;
                    novoProducaoMensal.lstDGView[i].Location = new System.Drawing.Point(0, 0);
                    novoProducaoMensal.lstDGView[i].Margin = new System.Windows.Forms.Padding(4);
                   // novoProducaoMensal.lstDGView[i].Name = "DGView_Mensal" + i.ToString();
                   // if (i < (Convert.ToInt16(oper) + 1))
                   // {
                        novoProducaoMensal.lstDGView[i].Size = new System.Drawing.Size(1202, 600);
                   // }
                   // else
                    //{
                        // this.ClientSize.Height
                       // int alturaPage = novoProducaoMensal.lstDGView[i].Parent.ClientSize.Height;
                       // alturaPage = alturaPage - 55; /// menos tam +- statusbar
                       // alturaPage = 500;
                      //  novoProducaoMensal.lstDGView[i].Size = new System.Drawing.Size(1202, 440);
                    //}
                }
                // Configure os Status Bar do Total que foram criados 
                for (int i = 0; i < novoProducaoMensal.lstsbTotal.Count; i++)
                {
                    novoProducaoMensal.lstsbTotal[i].Dock = System.Windows.Forms.DockStyle.Bottom;
                    novoProducaoMensal.lstsbTotal[i].Location = new System.Drawing.Point(4, 220);
                    novoProducaoMensal.lstsbTotal[i].Margin = new System.Windows.Forms.Padding(4);
                    novoProducaoMensal.lstsbTotal[i].Size = new System.Drawing.Size(1202, 42);
                    novoProducaoMensal.lstsbTotal[i].SizingGrip = false;
                }

                novoProducaoMensal.PrepareSetorMensal();
                lstwinProdMensal[lstwinProdMensal.Count - 1].lstMonteGrid = novoProducaoMensal.lstMonteGrid;
                
                lstwinProdMensal[lstwinProdMensal.Count - 1].WindowState = FormWindowState.Maximized;
                
                lstwinProdMensal[lstwinProdMensal.Count - 1].Show();
                lstwinProdMensal[lstwinProdMensal.Count - 1].Activate();
                novoProducaoMensal.lstDGView[0].Refresh();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            e.Cancel = !e.TabPage.Enabled;
        }


        


    }


}
