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
using LiveCharts;
using LiveCharts.Wpf;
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

        public List<ElementHost> lstGraphicos = new List<ElementHost>();
        public List<ElementHost> lstGraphicos_Outro = new List<ElementHost>();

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

                (lstGraphicos[i] as LiveCharts.WinForms.PieChart).Series = SeriesTipoProduto(i + 1, lstoSetorProdutoTp[i].oDataGridView); 
                (lstGraphicos_Outro[i] as LiveCharts.WinForms.CartesianChart).Series = 
                    SeriesTipoProduto_Outro(i + 1, lstoSetorProdutoTp[i].oDataGridView, 
                    (lstGraphicos_Outro[i] as LiveCharts.WinForms.CartesianChart), true);
                (lstGraphicos_Outro[i] as LiveCharts.WinForms.CartesianChart).AxisY[0].Title = "Produção por Tipo Cacau (%)";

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



        private LiveCharts.SeriesCollection SeriesTipoProduto(int periodo, DataGridView ogridView)
        {
            LiveCharts.SeriesCollection series = new LiveCharts.SeriesCollection();

            DataSet oSource = (ogridView.DataSource as DataSet);
            // List<double> total = new List<double>();

            // List<GraficoModelo> lstoGrafico = new List<GraficoModelo>();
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
                                {
                                    tipoProdQuant[campogeral] = tipoProdQuant[campogeral] + valor;
                                }
                                else
                                {
                                    tipoProdQuant.Add(campogeral, valor);
                                }
                            }
                        }
                    }
                }
            }
            Func<ChartPoint, string> labelPoint = chartPoint =>
               string.Format("{0:##,###,###.##} ({1:0.#%})", chartPoint.Y, chartPoint.Participation);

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

                series.Add(new PieSeries()
                {
                    Title = tipoQuant.Key,
                    Values = new ChartValues<double>() { valor },
                    //Fill = ClassGraficos.CorSetorA(cod),
                    //Fill = System.Windows.Media.Brushes.Transparent,
                    // StrokeThickness = 2,
                    Stroke = ClassGraficos.CorTipoProd(tipoQuant.Key),
                    Fill = ClassGraficos.CorTipoProd(tipoQuant.Key),
                    //Fill = ClassGraficos.CorSetorA(cod),
                    DataLabels = true,
                    LabelPoint = labelPoint
                });
            }
        
            return series;
        }

        private LiveCharts.SeriesCollection SeriesTipoProduto_Outro(int periodo, DataGridView ogridView, LiveCharts.WinForms.CartesianChart ochart)
        {
            LiveCharts.SeriesCollection series = new LiveCharts.SeriesCollection();

            DataSet oSource = (ogridView.DataSource as DataSet);
            // List<double> total = new List<double>();

            // List<GraficoModelo> lstoGrafico = new List<GraficoModelo>();
            List<string> lstProduto = new List<string>();
            Dictionary<string, string> setorDescricao = new Dictionary<string, string>();
            Dictionary<string, double> tipoProdQuant = new Dictionary<string, double>();
            Dictionary<string, Dictionary<string, double>> fazendaTipoProdQuant = new Dictionary<string, Dictionary<string, double>>();
            foreach (DataRowView row in oSource.Tables["SetorSegue" + periodo.ToString()].AsDataView())
            {
                tipoProdQuant = new Dictionary<string, double>();
                fazendaTipoProdQuant.Add(row["DESCRICAO"].ToString(), tipoProdQuant);
                setorDescricao.Add(row["DESCRICAO"].ToString().Trim(), row["SETOR"].ToString());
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
                                {
                                    lstProduto.Add(campogeral.Trim());
                                }
                                double valor = Convert.ToDouble(row[ocol.ColumnName]);
                                if (menuItem_Arroba.Checked)
                                {
                                    valor = Utils.ConvertToKilos(valor);
                                }

                                if (tipoProdQuant.ContainsKey(campogeral))
                                {
                                    tipoProdQuant[campogeral] = tipoProdQuant[campogeral] + valor;
                                }
                                else
                                {
                                    tipoProdQuant.Add(campogeral, valor);
                                }
                            }
                        }
                    }
                }

            }
            Func<ChartPoint, string> labelPoint = chartPoint =>
               string.Format("{0:##,###,###.##} ({1:###.#%})", chartPoint.Y, chartPoint.Participation);

            ochart.AxisX.Clear();
            ochart.AxisY.Clear();
            ochart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Tipos Produto",
                Labels = lstProduto.ToArray(),
                Separator = new LiveCharts.Wpf.Separator()
                {
                    Step = 1.0,
                    IsEnabled = false
                }
            }
             );



            ochart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau",
                LabelFormatter = value => value.ToString("N0"),
                MinValue = 0,
                Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(2),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(64, 79, 86))
                }

            }
            );


           
            foreach(var fazendaTipo in fazendaTipoProdQuant)
            {
                tipoProdQuant = fazendaTipo.Value;
                List<double> valor = new List<double>();
                foreach(var tipo in tipoProdQuant)
                {
                    double val = tipo.Value;
                    if (menuItem_Arroba.Checked)
                    {
                        val = Utils.ConvertToArrobas(val);
                        val = Math.Round(val, 2);
                    }
                    else
                        val = Math.Round(val, 0);

                    valor.Add(val);
                }
                int cod = 0;
                if (setorDescricao.ContainsKey(fazendaTipo.Key.Trim()))
                    cod = Convert.ToInt32(setorDescricao[fazendaTipo.Key.Trim()].Trim());

                series.Add(new StackedColumnSeries()
                {
                    Title = fazendaTipo.Key,
                    Values = new ChartValues<double>(valor),
                    Fill = ClassGraficos.CorSetorA(cod),
                    StrokeThickness = 2,
                    // PointGeometrySize = 10           ,
                    //PointForeground = System.Windows.Media.Brushes.White              ,
                    Stroke = ClassGraficos.CorSetor(cod),
                    //DataLabels = true,
                    LabelPoint = labelPoint
                });
            }

          
            return series;
        }

        private LiveCharts.SeriesCollection SeriesTipoProduto_Outro(int periodo, DataGridView ogridView, LiveCharts.WinForms.CartesianChart ochart, bool tipoporSetor)
        {
            LiveCharts.SeriesCollection series = new LiveCharts.SeriesCollection();

            DataSet oSource = (ogridView.DataSource as DataSet);
            // List<double> total = new List<double>();

            // List<GraficoModelo> lstoGrafico = new List<GraficoModelo>();
            List<string> lstProduto = new List<string>();
            
            Dictionary<string,string> setorMnemonico = new Dictionary<string,string>();
            
             setorMnemonico.Add("2","CM");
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
                                {
                                    lstProduto.Add(campogeral.Trim());
                                }
                                double valor = Convert.ToDouble(row[ocol.ColumnName]);
                                if (menuItem_Arroba.Checked)
                                {
                                    valor = Utils.ConvertToKilos(valor);
                                }

                                if (tipoProdQuant.ContainsKey(campogeral))
                                {
                                    tipoProdQuant[campogeral] = tipoProdQuant[campogeral] + valor;
                                }
                                else
                                {
                                    tipoProdQuant.Add(campogeral, valor);
                                }
                            }
                        }
                    }
                }

            }
            Func<ChartPoint, string> labelPoint = chartPoint =>
            string.Format("{0:##,###,###.##} ({1:P})", chartPoint.Y, chartPoint.Participation);
            //Func<ChartPoint, string> labelPoint = chartPoint => string.Format("{0} ({1:P})", chartPoint.Y, chartPoint.Participation);

            ochart.AxisX.Clear();
            ochart.AxisY.Clear();
            List<String> setorMne = new List<string>();
            foreach (var fazendaTipo in fazendaTipoProdQuant)
            {
                if (setorDescricao.ContainsKey(fazendaTipo.Key))
                {
                    var codfaz = setorDescricao[fazendaTipo.Key];
                    if (setorMnemonico.ContainsKey(codfaz))
                    {
                        setorMne.Add(setorMnemonico[codfaz]);

                    }
                }
            }
            ochart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Setores",
                Labels = setorMne.ToArray(),
                //LabelFormatter = value => value.ToString("P"),
                Separator = new LiveCharts.Wpf.Separator()
                {
                    Step = 1.0,
                    IsEnabled = false
                },
                
            }
             );

            ochart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau",
                LabelFormatter = value => value.ToString("N"),
                MinValue = 0,

                Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(2),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(64, 79, 86))
                },
               // LabelsRotation = 13
            }
            );

            foreach (string otipo in lstProduto)
            {
                List<double> valor = new List<double>();
                foreach (var fazendaTipo in fazendaTipoProdQuant)
                {
                    var tipoQuant = fazendaTipo.Value;
                    if (tipoQuant.ContainsKey(otipo))
                    {
                        double val = tipoQuant[otipo];
                        if (menuItem_Arroba.Checked)
                        {
                            val = Utils.ConvertToArrobas(val);
                        }
                        valor.Add(val);
                    }
                }

                series.Add(new StackedColumnSeries()
                {
                    Title = otipo,
                    Values = new ChartValues<double>(valor),
                    Fill = ClassGraficos.CorTipoProd(otipo),
                    StrokeThickness = 2,
                    // PointGeometrySize = 10           ,
                    //PointForeground = System.Windows.Media.Brushes.White              ,
                    Stroke = ClassGraficos.CorTipoProd(otipo),
                    DataLabels = true,
                    StackMode = StackMode.Percentage,
                    
                    LabelPoint =  point => ""
                  // point => //point.Y + "," + point.StackedParticipation
                   // string.Format("{0:0.#%}", point.Participation),
                   

                });
            }
            return series;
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
