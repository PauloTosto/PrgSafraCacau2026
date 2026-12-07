using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using ClassFiltroEdite;

using System.Threading;
using System.Windows.Forms.Integration;
// MIGRADO v2: substituídos LiveCharts/LiveCharts.Wpf por LiveChartsCore
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;
using PrjSafraCacauNOVO.Graphics;

namespace PrjSafraCacauNOVO
{
    class ClassProducaoTipo
    {
        public BindingSource oSource;
        public DataSet DataSet1, DataSetProdutoTp ,  DataSetView;
        public ToolStripMenuItem MenuItem4, MenuItem5, menuItem_Arroba, menuItem_Percentual;
        //out2018
        public List<DataGridView> lstDGViewSetorProdutoTp = new List<DataGridView>();
        public List<StatusStrip> lstsbTotalSetorProdutoTp = new List<StatusStrip>();
        
        public List<System.Data.DataView> lstDisplaySetorProdutoTp = new List<DataView>();

        // MIGRADO v2: tipos específicos (PieChart e CartesianChart de LiveChartsCore.SkiaSharpView.WinForms)
        // substituem o List<ElementHost> da versão antiga (ElementHost era pai dos controles WPF-em-WinForms do LiveCharts v0).
        public List<LiveChartsCore.SkiaSharpView.WinForms.PieChart> lstGraphicos =
            new List<LiveChartsCore.SkiaSharpView.WinForms.PieChart>();
        public List<LiveChartsCore.SkiaSharpView.WinForms.CartesianChart> lstGraphicos_Outro =
            new List<LiveChartsCore.SkiaSharpView.WinForms.CartesianChart>();

        public AcessoSqlLib.PeriodoInfo operiodo;

        public AcessoSqlLib.PeriodosEnum oper;

        private string unidade;
        private string formate_numero;
        //out2018
        public List<MonteGrid> lstoSetorProdutoTp = new List<MonteGrid>();

        private Dictionary<string, string> Dictionary_Tipos;
        private Dictionary<string, string> Dictionary_TiposGerais;

        private DataSet returnedDataSet;

        //private System.ComponentModel.BackgroundWorker BackgroundWorker1;
        //          = new System.ComponentModel.BackgroundWorker();

        public AcessoSqlLib.AcessoDados acess;

        //  public TWinFormSafra oform;
        public const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        public const uint MOUSEEVENTF_LEFTUP = 0x04;
        public const uint MOUSEEVENTF_RIGHTDOWN = 0x08;
        public const uint MOUSEEVENTF_RIGHTUP = 0x10;

        public DataSet ReturnedDataSet { get => returnedDataSet; set => returnedDataSet = value; }

        
        
        public void ModeleTabelas(DataSet dataSet2)
        {

            try
            {
                Dictionary_TiposGerais = new Dictionary<string, string>();
                Dictionary_TiposGerais.Add("BULK", "BULK");
                Dictionary_TiposGerais.Add("FINO", "FINO");
                Dictionary_TiposGerais.Add("FINO_CATAR", "FINO");
                Dictionary_TiposGerais.Add("BULK_FN", "BULK");
                Dictionary_TiposGerais.Add("BK_FN_PEQ", "BULK");
                Dictionary_TiposGerais.Add("PO_FN", "PO");
                Dictionary_TiposGerais.Add("VASSOURA", "VASSOURA");
                Dictionary_TiposGerais.Add("FAPESB", "FINO");
                Dictionary_TiposGerais.Add("FAPESB/DESC", "FINO");
                Dictionary_TiposGerais.Add("DALTON", "DALTON");
                Dictionary_TiposGerais.Add("DALTON_CATAR", "DALTON");
                Dictionary_TiposGerais.Add("BULK_DLT", "BULK");
                Dictionary_TiposGerais.Add("BK_DLT_PEQ", "BULK");
                Dictionary_TiposGerais.Add("PO_DALTON", "PO");
                Dictionary_TiposGerais.Add("BK_FN_ARMZ", "BULK");
                Dictionary_TiposGerais.Add("BK_DLT_ARMZ", "BULK");
                Dictionary_TiposGerais.Add("PO_BULK", "PO");
                Dictionary_TiposGerais.Add("TIPO1", "TIPO1"); // cod 31 - grupo proprio no grafico

                /*
                
	            0	  1	BULK                     	0	0
	            1	  1	FINO                     	0	0
	            10	  1	FINO_CATAR               	0	0
	            2	  1	BULK_FN                  	0	0
	            3	  1	BK_FN_PEQ                	0	0
	            4	  1	PO_FN                    	0	0
	            21	  1	VASSOURA                 	0	0
	            61	  1	FAPESB                   	0	0
	            62	  1	FAPESB/DESC              	0	0
	            11	  1	DALTON                   	0	0
	            20	  1	DALTON_CATAR             	0	0
	            22	  1	BULK_DLT                 	0	0
	            23	  1	BK_DLT_PEQ               	0	0
	            24	  1	PO_DALTON                	0	0
	            5	  1	BK_FN_ARMZ               	0	0
	            25	  1	BK_DLT_ARMZ              	0	0
	            33	  1	PO_BULK                  	0	0
                            */
                Dictionary_Tipos = new Dictionary<string, string>();
                
                foreach (DataRow orow in acess.PegTipoProd().Select(""))
                {
                    Dictionary_Tipos.Add(orow["COD"].ToString(), orow["DESCRICAO"].ToString().TrimEnd());

                }
                DataSet1 = dataSet2.Copy();

                // NewClassificaProduto oclassifica = new NewClassificaProduto();
                MultiClassificaProduto oclassifica = new MultiClassificaProduto();
                oclassifica.DataSet1 = DataSet1;
                oclassifica.oper = oper;
                oclassifica.operiodo = operiodo;
                oclassifica.acess = acess;

        

                oSource = new BindingSource();

                

            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("INSUCESSO ao Carregar Tabelas", "",
           MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            }
        }

        public void CrieComponents()
        {
            lstGraphicos.Clear();
            lstGraphicos_Outro.Clear();
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                lstoSetorProdutoTp.Add(new MonteGrid());
                lstoSetorProdutoTp[i].Clear();
                lstoSetorProdutoTp[i].AddValores("Setor", "Setor", 6, "", false, 0, "");

                lstDGViewSetorProdutoTp.Add(new DataGridView());
                lstDGViewSetorProdutoTp[i].ReadOnly = true;
                lstDGViewSetorProdutoTp[i].AllowUserToAddRows = false;
                lstDGViewSetorProdutoTp[i].ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                lstDGViewSetorProdutoTp[i].Dock = System.Windows.Forms.DockStyle.Top;
                lstDGViewSetorProdutoTp[i].Location = new System.Drawing.Point(0,0);
                lstDGViewSetorProdutoTp[i].Margin = new System.Windows.Forms.Padding(4);
                lstDGViewSetorProdutoTp[i].Name = "DGViewSetorProdutoTp"+i.ToString();
                lstDGViewSetorProdutoTp[i].ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
                lstDGViewSetorProdutoTp[i].Size = new System.Drawing.Size(1202, 220);


                lstDisplaySetorProdutoTp.Add(new DataView());

                
                lstsbTotalSetorProdutoTp.Add(new StatusStrip());

                lstsbTotalSetorProdutoTp[i].Dock = System.Windows.Forms.DockStyle.Top;
                lstsbTotalSetorProdutoTp[i].Location = new System.Drawing.Point(4, 220);
                lstsbTotalSetorProdutoTp[i].Margin = new System.Windows.Forms.Padding(4);
                lstsbTotalSetorProdutoTp[i].Name = "sbTotalSetorProdutoTp"+i.ToString();
                lstsbTotalSetorProdutoTp[i].Size = new System.Drawing.Size(1202, 42);
                lstsbTotalSetorProdutoTp[i].SizingGrip = false;

            }


        }





        public void PrepareSetorProdutoTp()
        {

     
            formate_numero = "####,##0.00";

            if (menuItem_Arroba.Checked) { unidade = "@"; }
            else
            {
                unidade = "kgs";
                formate_numero = "##,###,##0";
            }


            DataSetView = DataSetProdutoTp.Copy();


            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                DataView otable = DataSetView.Tables["SetorSegue"+(i+1).ToString()].DefaultView; //
                    //.Select().Where(a => a.Field<Int16>("periodo") == (i + 1));
                lstDisplaySetorProdutoTp[i] = otable;
                   // CopyToDataTable().DefaultView;
                AtualizeSetorProdutoTp(lstDisplaySetorProdutoTp[i]);
                MonteGrids_SetorProdutoTp(lstoSetorProdutoTp[i], lstDisplaySetorProdutoTp[i]);
            }


           

            //  DisplaySetorProdutoTp = DataSetProdutoTp.Tables["SetorSegue"].DefaultView;

            //    AtualizeSetorProdutoTp(DisplaySetorProdutoTp);

            //rever MonteGrid...


            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                lstoSetorProdutoTp[i].oDataGridView = lstDGViewSetorProdutoTp[i];
                lstoSetorProdutoTp[i].oDataGridView.DataSource = DataSetView;// DisplaySetorProdutoTp;// oSource;
                lstoSetorProdutoTp[i].oDataGridView.DataMember = "SetorSegue"+(i+1).ToString();
                lstoSetorProdutoTp[i].ssTotal = lstsbTotalSetorProdutoTp[i];
                lstoSetorProdutoTp[i].ConfigureDBGridView();
                lstoSetorProdutoTp[i].ssTotal.Left = 44;

                lstoSetorProdutoTp[i].oDataGridView.Columns[0].Frozen = true;
                lstoSetorProdutoTp[i].oDataGridView.Columns[1].Frozen = true;

                DataView odata = lstDisplaySetorProdutoTp[i];
                DataRowView orow2 = odata[odata.Count-1];

                for (int j = 0; j < lstoSetorProdutoTp[i].LinhasCampo.Count; j++)
                {
                    if (lstoSetorProdutoTp[i].LinhasCampo[j].soma)
                    {
                        try
                        { lstoSetorProdutoTp[i].LinhasCampo[j].total = Convert.ToDouble(orow2.Row[lstoSetorProdutoTp[i].LinhasCampo[j].titulo]); }
                        catch
                        { }

                    }
                }
                orow2.Delete();
                lstoSetorProdutoTp[i].ColocaTotais();

                // MIGRADO v2: sem casts (lstGraphicos já é tipado), Series recebe ISeries[],
                // AxisY[0].Title -> YAxes[0].Name. Series* retornam ISeries[] em vez de SeriesCollection.
                lstGraphicos[i].Series = SeriesTipoProduto(i + 1, lstoSetorProdutoTp[i].oDataGridView);
                lstGraphicos_Outro[i].Series =
                    SeriesTipoProduto_Outro(i + 1, lstoSetorProdutoTp[i].oDataGridView,
                        lstGraphicos_Outro[i], true);
                if (lstGraphicos_Outro[i].YAxes != null && lstGraphicos_Outro[i].YAxes.Count() > 0)
                    lstGraphicos_Outro[i].YAxes.First().Name = "Produção por Tipo Cacau (%)";

                // FIX v2: forçar redraw após atribuir Series (corrige caso dos charts em sub-tabs
                // inativas — canvas SkiaSharp pode não inicializar até a tab ser ativada)
                lstGraphicos[i].Invalidate();
                lstGraphicos[i].Refresh();
                lstGraphicos_Outro[i].Invalidate();
                lstGraphicos_Outro[i].Refresh();

                // Repopular painéis de checkbox da legenda (se foram configurados via SetPainelLegenda)
                AtualizaPainelLegendaTipoProduto(i);
            }

        }

        // ==========================================================================================
        // MIGRADO v2: Painéis de legenda com CheckBox para os charts da janela Tipo de Produto.
        // Substituem o ControleLegendas WPF antigo; permitem ao usuário esconder tipos/setores.
        // O caller (button3_Click em WinFrmMain) registra os painéis via SetPainelLegenda
        // e mantém sincronia com a lista 'titulosRemovidos' compartilhada por gráfico.
        // ==========================================================================================

        private List<System.Windows.Forms.FlowLayoutPanel> lstPainelLegenda =
            new List<System.Windows.Forms.FlowLayoutPanel>();
        private List<System.Windows.Forms.FlowLayoutPanel> lstPainelLegenda_Outro =
            new List<System.Windows.Forms.FlowLayoutPanel>();

        // Listas de títulos removidos (uma por gráfico). Permitem que cada gráfico tenha estado próprio
        // de visibilidade — diferente do WinFrmMain onde uma lista é compartilhada entre 2 gráficos
        // que mostram os MESMOS setores. Aqui, Pie e Cartesian mostram dimensões diferentes
        // (Pie = tipos de cacau; Cartesian = setores), por isso são listas independentes.
        private List<List<string>> titulosRemovidosPorPie = new List<List<string>>();
        private List<List<string>> titulosRemovidosPorCart = new List<List<string>>();

        // HashSets que rastreiam quais charts ja foram recomputados na primeira ativacao do usuario.
        // Recomputar Series uma vez basta para forcar o v2 a renderizar corretamente.
        // Subsequentes invocacoes do Recomputa sao no-op (evita flicker / desperdicio).
        private HashSet<int> piesJaRecomputed = new HashSet<int>();
        private HashSet<int> cartsJaRecomputed = new HashSet<int>();

        /// <summary>
        /// Re-executa o calculo de Series para o PieChart no indice dado, na PRIMEIRA chamada.
        /// Chamadas subsequentes sao ignoradas. Usado pelo handler SelectedIndexChanged em
        /// WinFrmMain para forcar o chart a re-renderizar quando sua sub-tab fica visivel pela
        /// primeira vez (workaround para v2 cachear estado de chart inicializado em tab inativa).
        /// </summary>
        public void RecomputaSeriesPie(int indice)
        {
            if (piesJaRecomputed.Contains(indice)) return;
            if (indice < 0 || indice >= lstGraphicos.Count) return;
            if (indice >= lstoSetorProdutoTp.Count) return;
            if (lstoSetorProdutoTp[indice]?.oDataGridView == null) return;
            try
            {
                lstGraphicos[indice].Series = SeriesTipoProduto(indice + 1, lstoSetorProdutoTp[indice].oDataGridView);
                AtualizaPainelLegendaTipoProduto(indice);
                lstGraphicos[indice].Invalidate();
                lstGraphicos[indice].Refresh();
                piesJaRecomputed.Add(indice);
            }
            catch { /* defensivo - nao quebrar o handler de UI por erro de dados */ }
        }

        /// <summary>
        /// Re-executa o calculo de Series para o CartesianChart (Fazendas) no indice dado, na
        /// PRIMEIRA chamada. Chamadas subsequentes sao ignoradas.
        /// </summary>
        public void RecomputaSeriesCart(int indice)
        {
            if (cartsJaRecomputed.Contains(indice)) return;
            if (indice < 0 || indice >= lstGraphicos_Outro.Count) return;
            if (indice >= lstoSetorProdutoTp.Count) return;
            if (lstoSetorProdutoTp[indice]?.oDataGridView == null) return;
            try
            {
                lstGraphicos_Outro[indice].Series = SeriesTipoProduto_Outro(
                    indice + 1, lstoSetorProdutoTp[indice].oDataGridView,
                    lstGraphicos_Outro[indice], true);
                if (lstGraphicos_Outro[indice].YAxes != null && lstGraphicos_Outro[indice].YAxes.Count() > 0)
                    lstGraphicos_Outro[indice].YAxes.First().Name = "Produção por Tipo Cacau (%)";
                AtualizaPainelLegendaTipoProduto(indice);
                lstGraphicos_Outro[indice].Invalidate();
                lstGraphicos_Outro[indice].Refresh();
                cartsJaRecomputed.Add(indice);
            }
            catch { /* defensivo */ }
        }

        public void RegistraPainelLegenda(int indice,
            System.Windows.Forms.FlowLayoutPanel painelPie,
            System.Windows.Forms.FlowLayoutPanel painelCart)
        {
            // Garante capacidade nas listas
            while (lstPainelLegenda.Count <= indice) lstPainelLegenda.Add(null);
            while (lstPainelLegenda_Outro.Count <= indice) lstPainelLegenda_Outro.Add(null);
            while (titulosRemovidosPorPie.Count <= indice) titulosRemovidosPorPie.Add(new List<string>());
            while (titulosRemovidosPorCart.Count <= indice) titulosRemovidosPorCart.Add(new List<string>());

            lstPainelLegenda[indice] = painelPie;
            lstPainelLegenda_Outro[indice] = painelCart;
        }

        private void AtualizaPainelLegendaTipoProduto(int indice)
        {
            // PieChart: usar nosso PopulaLegendaCheckboxPie (porque PopulaLegendaCheckbox em
            // ClassGraficosV2 espera CartesianChart, não PieChart).
            if (indice < lstPainelLegenda.Count
                && lstPainelLegenda[indice] != null
                && indice < lstGraphicos.Count)
            {
                PopulaLegendaCheckboxPie(
                    lstGraphicos[indice],
                    lstPainelLegenda[indice],
                    titulosRemovidosPorPie[indice]);
            }

            // Cartesian (Fazendas): usar PopulaLegendaCheckbox padrão de ClassGraficosV2.
            // O callback toggle visibilidade das séries e força refresh.
            if (indice < lstPainelLegenda_Outro.Count
                && lstPainelLegenda_Outro[indice] != null
                && indice < lstGraphicos_Outro.Count)
            {
                int idxLocal = indice; // captura para closure
                ClassGraficosV2.PopulaLegendaCheckbox(
                    lstGraphicos_Outro[indice],
                    lstPainelLegenda_Outro[indice],
                    titulosRemovidosPorCart[indice],
                    () =>
                    {
                        SincronizaIsVisibleCart(idxLocal);
                        lstGraphicos_Outro[idxLocal].Invalidate();
                        lstGraphicos_Outro[idxLocal].Refresh();
                    });
            }
        }

        /// <summary>
        /// Popula um painel de legenda com checkboxes para as fatias de um PieChart v2.
        /// Cada checkbox usa a cor da própria fatia. Marcar/desmarcar toggleia IsVisible da série.
        /// </summary>
        private void PopulaLegendaCheckboxPie(
            LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChart,
            System.Windows.Forms.FlowLayoutPanel painel,
            List<string> titulosRemovidos)
        {
            if (painel == null || pieChart == null || pieChart.Series == null) return;
            painel.SuspendLayout();
            painel.Controls.Clear();

            foreach (var serie in pieChart.Series)
            {
                if (serie == null) continue;
                string titulo = serie.Name ?? "";
                if (string.IsNullOrWhiteSpace(titulo)) continue;

                // Cor: PieSeries<double> usa Fill como SolidColorPaint
                System.Drawing.Color corTexto = System.Drawing.Color.Black;
                if (serie is PieSeries<double> pie && pie.Fill is SolidColorPaint paint)
                {
                    var c = paint.Color;
                    corTexto = System.Drawing.Color.FromArgb(255, c.Red, c.Green, c.Blue);
                }

                bool isChecked = !titulosRemovidos.Contains(titulo);
                serie.IsVisible = isChecked;

                var cb = new System.Windows.Forms.CheckBox
                {
                    Text = titulo,
                    Tag = titulo,
                    Checked = isChecked,
                    AutoSize = true,
                    ForeColor = corTexto,
                    Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold),
                    Margin = new System.Windows.Forms.Padding(0, 1, 0, 1)
                };
                var serieRef = serie;
                var tituloRef = titulo;
                cb.CheckedChanged += (s, e) =>
                {
                    if (cb.Checked) titulosRemovidos.Remove(tituloRef);
                    else if (!titulosRemovidos.Contains(tituloRef)) titulosRemovidos.Add(tituloRef);
                    serieRef.IsVisible = cb.Checked;
                    pieChart.Invalidate();
                    pieChart.Refresh();
                };
                painel.Controls.Add(cb);
            }
            painel.ResumeLayout();
        }

        private void SincronizaIsVisibleCart(int indice)
        {
            if (indice >= lstGraphicos_Outro.Count) return;
            var chart = lstGraphicos_Outro[indice];
            if (chart?.Series == null) return;
            var removidos = titulosRemovidosPorCart[indice];
            foreach (var serie in chart.Series)
            {
                if (serie == null || string.IsNullOrEmpty(serie.Name)) continue;
                serie.IsVisible = !removidos.Contains(serie.Name);
            }
        }

        private void AtualizeSetorProdutoTp(DataView DisplayView)
        {
            int i;
           // List<string> campos = new List<string>() { "QUANT", "VALOR" };
            if (menuItem_Arroba.Checked)
            {
                for (i = 0; i <= (DisplayView.Table.Rows.Count - 1); i++)
                {

                    foreach (System.Data.DataColumn oculuna in DisplayView.Table.Columns)
                    {
                        if  (oculuna.ColumnName.ToString().Length > 5) //&& (oculuna.DataType == System.Single
                        {
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "QUANT")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  ConvertToArrobas(DisplayView.Table.Rows[i][oculuna.ColumnName]);
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "TOTAL")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  ConvertToArrobas(DisplayView.Table.Rows[i][oculuna.ColumnName]);

                        }

                    }
                }
            }
            else
            {
                for (i = 0; i <= (DisplayView.Table.Rows.Count - 1); i++)
                {

                    foreach (System.Data.DataColumn oculuna in DisplayView.Table.Columns)
                    {
                        if (oculuna.ColumnName.ToString().Length > 5) //&& (oculuna.DataType == System.Single
                        {
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "QUANT")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  DisplayView.Table.Rows[i][oculuna.ColumnName];
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "TOTAL")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  DisplayView.Table.Rows[i][oculuna.ColumnName];

                        }

                    }
                }
            }
        }
       




        private double ConvertToArrobas(object kilos)
        {
            int resto;

            double result;
            try
            {
                //     resto = Convert.ToInt32(kilos);
                result = Math.DivRem(Convert.ToInt32(kilos), 15, out resto);
                double frac = Convert.ToSingle(resto) / 100;
                result = result + frac;
            }
            catch
            {
                result = 0;
            }
            return result;

        }

        
        
        
        private void MonteGrids_SetorProdutoTp(MonteGrid oSetorProdutoTp, DataView DisplaySetorProdutoTp )
        {
            string unidade_propria = unidade;
            if (menuItem_Percentual.Checked)
            {
                unidade_propria = "%";
            }

            
            string avisounid = "  (Valores em " + unidade_propria + ")";
            oSetorProdutoTp.Clear();
            oSetorProdutoTp.AddValores("SETOR", "SETOR", 6, "", false, 0, "");
            oSetorProdutoTp.AddValores("Descricao", "DESCRICAO" + avisounid, 25, "", false, 0, "");

            for (int j = Convert.ToInt16(oper) + 1 ; (j >= 1); j--)
            {
                string MappingName, HeaderText;

                string campo_periodo = "TOTAL" + j.ToString();
                if (DisplaySetorProdutoTp.Table.Columns.Contains(campo_periodo))
                {
                    MappingName = campo_periodo;
                    if (menuItem_Percentual.Checked)
                        HeaderText = " TOTAL " + unidade;// + "\n";
                    else
                        HeaderText = " TOTAL ";//\n";

                   // HeaderText = HeaderText + "(" + (j).ToString() + ")";
                 
                    oSetorProdutoTp.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");
                }
            }
            string quant_percent = "QUANT";
            string formate_numero_percent = formate_numero;
            if (menuItem_Percentual.Checked)
            {
                quant_percent = "PERC";
                formate_numero_percent = "###,##0.00";
            }
            foreach (var opair in Dictionary_Tipos)
            {
                    string campo_periodo = quant_percent; // + j.ToString();
                    if (menuItem_Percentual.Checked)
                    {
                        campo_periodo = quant_percent; // tira periodo
                    }

                        string MappingName = campo_periodo + "_TP" + opair.Key;

                    if (DisplaySetorProdutoTp.Table.Columns.Contains(MappingName))
                    {
                        string HeaderText = "";
                        HeaderText = opair.Value; // + "  \n";
                       // HeaderText = HeaderText + "(" + (j).ToString() + ")";
                 
                        oSetorProdutoTp.AddValores(MappingName, HeaderText, 0, formate_numero_percent, true, 0, "");
                    }
               // }
            }
        }



        // MIGRADO v2: retorna ISeries[] com PieSeries<double> (LiveChartsCore).
        private ISeries[] SeriesTipoProduto(int periodo, DataGridView ogridView)
        {
            List<ISeries> series = new List<ISeries>();

            DataSet oSource = (ogridView.DataSource as DataSet);
            if (oSource == null || !oSource.Tables.Contains("SetorSegue" + periodo.ToString()))
                return series.ToArray();

            Dictionary<string, double> tipoProdQuant = new Dictionary<string, double>();
            foreach (DataRowView row in oSource.Tables["SetorSegue" + periodo.ToString()].AsDataView())
            {
                foreach (DataColumn ocol in row.Row.Table.Columns)
                {
                    if (ocol.DataType != typeof(string))
                    {
                        if (ocol.ColumnName.ToUpper().Contains("QUANT"))
                        {
                            string campogeral = RetornaTipoGeral(ocol.ColumnName);
                            if (campogeral != "")
                            {
                                double valor = Convert.ToDouble(row[ocol.ColumnName]);
                                if (menuItem_Arroba.Checked)
                                {
                                    valor = Utils.ConvertToKilos(valor);
                                }

                                if (tipoProdQuant.ContainsKey(campogeral))
                                    tipoProdQuant[campogeral] = tipoProdQuant[campogeral] + valor;
                                else
                                    tipoProdQuant.Add(campogeral, valor);
                            }
                        }
                    }
                }
            }

            foreach (var tipoQuant in tipoProdQuant)
            {
                double valor = tipoQuant.Value;
                if (menuItem_Arroba.Checked)
                {
                    valor = Utils.ConvertToArrobas(valor);
                    valor = Math.Round(valor, 2);
                }
                else
                    valor = Math.Round(valor, 0);

                var corSK = ClassGraficosV2.CorTipoProdSK(tipoQuant.Key);
                var pieSerie = new PieSeries<double>
                {
                    Name = tipoQuant.Key,
                    Values = new double[] { valor },
                    Fill = new SolidColorPaint(corSK),
                    Stroke = new SolidColorPaint(corSK) { StrokeThickness = 2 },
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 11,
                    // Equivalente ao LabelPoint do v0: "{valor} ({percentual%})"
                    DataLabelsFormatter = point =>
                        string.Format("{0:##,###,###.##} ({1:0.#%})",
                            point.Coordinate.PrimaryValue, point.StackedValue?.Share ?? 0)
                };
                series.Add(pieSerie);
            }

            return series.ToArray();
        }

        // MIGRADO v2: o overload de 3 args (sem 'tipoporSetor') foi removido por nao ser chamado em nenhum lugar.
        // Apenas o overload com 'bool tipoporSetor' eh usado em PrepareSetorProdutoTp.

        private ISeries[] SeriesTipoProduto_Outro(int periodo, DataGridView ogridView, LiveChartsCore.SkiaSharpView.WinForms.CartesianChart ochart, bool tipoporSetor)
        {
            // MIGRADO v2: retorna ISeries[] com StackedColumnSeries<double> normalizados em [0..100].
            // O StackMode.Percentage do v0 era automatico; em v2 normalizamos manualmente
            // calculando o total por setor e dividindo cada tipo por esse total (* 100).
            List<ISeries> series = new List<ISeries>();

            DataSet oSource = (ogridView.DataSource as DataSet);
            if (oSource == null || !oSource.Tables.Contains("SetorSegue" + periodo.ToString()))
                return series.ToArray();

            List<string> lstProduto = new List<string>();
            Dictionary<string, string> setorMnemonico = new Dictionary<string, string>();
            setorMnemonico.Add("2", "CM");
            setorMnemonico.Add("3", "PIM");
            setorMnemonico.Add("4", "SJ");
            setorMnemonico.Add("5", "LG");
            setorMnemonico.Add("6", "ITA");
            setorMnemonico.Add("8", "PETRO");
            setorMnemonico.Add("9", "PAIN");

            Dictionary<string, string> setorDescricao = new Dictionary<string, string>();
            Dictionary<string, double> tipoProdQuant = new Dictionary<string, double>();
            Dictionary<string, Dictionary<string, double>> fazendaTipoProdQuant = new Dictionary<string, Dictionary<string, double>>();

            foreach (DataRowView row in oSource.Tables["SetorSegue" + periodo.ToString()].AsDataView())
            {
                tipoProdQuant = new Dictionary<string, double>();
                fazendaTipoProdQuant.Add(row["DESCRICAO"].ToString().Trim(), tipoProdQuant);
                setorDescricao.Add(row["DESCRICAO"].ToString().Trim(), row["SETOR"].ToString().Trim());
                foreach (DataColumn ocol in row.Row.Table.Columns)
                {
                    if (ocol.DataType != typeof(string))
                    {
                        if (ocol.ColumnName.ToUpper().Contains("QUANT"))
                        {
                            string campogeral = RetornaTipoGeral(ocol.ColumnName);
                            if (campogeral != "")
                            {
                                if (!lstProduto.Contains(campogeral.Trim()))
                                    lstProduto.Add(campogeral.Trim());

                                double valor = Convert.ToDouble(row[ocol.ColumnName]);
                                if (menuItem_Arroba.Checked)
                                    valor = Utils.ConvertToKilos(valor);

                                if (tipoProdQuant.ContainsKey(campogeral))
                                    tipoProdQuant[campogeral] = tipoProdQuant[campogeral] + valor;
                                else
                                    tipoProdQuant.Add(campogeral, valor);
                            }
                        }
                    }
                }
            }

            // Eixo X: rotulos com mnemonicos dos setores (na mesma ordem do dicionario fazendaTipoProdQuant)
            List<string> setorMne = new List<string>();
            foreach (var fazendaTipo in fazendaTipoProdQuant)
            {
                if (setorDescricao.ContainsKey(fazendaTipo.Key))
                {
                    var codfaz = setorDescricao[fazendaTipo.Key];
                    if (setorMnemonico.ContainsKey(codfaz))
                        setorMne.Add(setorMnemonico[codfaz]);
                    else
                        setorMne.Add(fazendaTipo.Key); // fallback: nome da fazenda
                }
                else
                {
                    setorMne.Add(fazendaTipo.Key);
                }
            }

            // Configura eixos do chart v2 (substitui ochart.AxisX/AxisY do v0)
            ochart.XAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Setores",
                    Labels = setorMne.ToArray(),
                    NameTextSize = 12,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 11
                }
            };

            ochart.YAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Producao Cacau (%)",
                    NameTextSize = 12,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 11,
                    MinLimit = 0,
                    MaxLimit = 100,
                    Labeler = value => value.ToString("N0") + "%",
                    SeparatorsPaint = new SolidColorPaint(new SKColor(64, 79, 86, 60))
                    {
                        StrokeThickness = 0.5f,
                        PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 2, 2 })
                    }
                }
            };

            // Pre-calcular totais por fazenda (para normalizar como percentual do setor)
            // Cada coluna empilhada deve somar 100% por fazenda.
            Dictionary<string, double> totaisPorFazenda = new Dictionary<string, double>();
            foreach (var fazendaTipo in fazendaTipoProdQuant)
            {
                double total = 0;
                foreach (var kv in fazendaTipo.Value)
                {
                    double v = kv.Value;
                    if (menuItem_Arroba.Checked)
                        v = Utils.ConvertToArrobas(v);
                    total += v;
                }
                totaisPorFazenda[fazendaTipo.Key] = total;
            }

            // Constroi series: 1 por tipo de produto, com valores normalizados (0..100) por fazenda
            foreach (string otipo in lstProduto)
            {
                List<double> valor = new List<double>();
                foreach (var fazendaTipo in fazendaTipoProdQuant)
                {
                    var tipoQuant = fazendaTipo.Value;
                    double valNorm = 0;
                    if (tipoQuant.ContainsKey(otipo))
                    {
                        double val = tipoQuant[otipo];
                        if (menuItem_Arroba.Checked)
                            val = Utils.ConvertToArrobas(val);

                        double total = totaisPorFazenda.ContainsKey(fazendaTipo.Key) ? totaisPorFazenda[fazendaTipo.Key] : 0;
                        if (total > 0)
                            valNorm = (val / total) * 100.0;
                    }
                    valor.Add(valNorm);
                }

                var corSK = ClassGraficosV2.CorTipoProdSK(otipo);
                series.Add(new StackedColumnSeries<double>
                {
                    Name = otipo,
                    Values = valor.ToArray(),
                    Fill = new SolidColorPaint(corSK),
                    Stroke = new SolidColorPaint(corSK) { StrokeThickness = 2 }
                });
            }

            return series.ToArray();
        }


        public string RetornaTipoGeral(string mappingName)
        {
            string result = "";
            if (mappingName.ToUpper().Contains("_TP"))
            {
                int index = mappingName.ToUpper().IndexOf("_TP") + 3;
                string key = mappingName.Substring(index);
                if (Dictionary_Tipos.ContainsKey(key))
                {
                    string nomecampo = Dictionary_Tipos[key].ToUpper();
                    if (Dictionary_TiposGerais.ContainsKey(nomecampo))
                    { 
                      result = Dictionary_TiposGerais[nomecampo];
                    }
                }

            }
            return result;
        }


     
       
        







    }
}
