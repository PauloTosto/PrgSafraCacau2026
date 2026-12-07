using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using ClassFiltroEdite;

namespace PrjSafraCacauNOVO
{

    public static class TabPageExtension
    {
        public static void ScrollRight(this TabPage p, int pos)
        {
            //pos passed in should be positive
            using (Control c = new Control() { Parent = p, Width = 1, Left = p.ClientSize.Width + pos })
            {
                p.ScrollControlIntoView(c);
            }
        }
        public static void ScrollLeft(this TabPage p, int pos)
        {
            //pos passed in should be negative
            using (Control c = new Control() { Parent = p, Width = 1, Left = pos })
            {
                p.ScrollControlIntoView(c);
            }
        }
    }

    public static class Utils
    {
        public static double ConvertToArrobas(object kilos)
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

        public static int ConvertToKilos(double arrobas)
        {

            int result;
            try
            {
                //     resto = Convert.ToInt32(kilos);

                result = System.Convert.ToInt32(System.Math.Floor(arrobas));
                int kilos = Convert.ToInt32((arrobas - Convert.ToDouble(result)) * 100);
                result = result * 15 + kilos;
            }
            catch
            {
                result = 0;
            }
            return result;

        }



    }

    class ClassNovoDataGridView
    {

        // public List<DataGridView> lstDataGridView;
        public List<MonteGrid> lstMonteGrid;
        // public List<DataView> lstDataView;

        public DataGridView ptDataGridView1, DGViewQuadras, DGViewQuadrasSetor, DGViewGlebas;
        public System.Data.DataView DisplaySetor, DisplayGleba, DisplayQuadra, DisplayQuadraSetor, DisplayTotal;
        public MonteGrid oSetor, oGleba, oQuadra, oQuadrasSetor;

        public BindingSource oSource;


        //out2018
        // public DataGridView  DGViewSetorProdutoTp;
        public DataSet DataSet1;

        public Boolean PesquisaTipoPronta;
        public Button BotaoPesquise;



        public StatusStrip sbtotal_setor;

        public AcessoSqlLib.PeriodoInfo operiodo;

        public AcessoSqlLib.PeriodosEnum oper;

       
       

        //dez2021
        
        public ToolStripMenuItem MenuItem4, MenuItem5, menuItem_Arroba, menuItem_Percentual;

        private string unidade;
        private string formate_numero;

        //out2018
        // private MonteGrid oSetorProdutoTp;

        private Dictionary<string, string> Dictionary_Tipos;

        private DataSet returnedDataSet;
        // MARÇO 2019
        public Int16 filtroQuadra = 0; 
        private System.ComponentModel.BackgroundWorker BackgroundWorker1;
        //          = new System.ComponentModel.BackgroundWorker();

        public AcessoSqlLib.AcessoDados acess;

        //  public TWinFormSafra oform;
        public const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        public const uint MOUSEEVENTF_LEFTUP = 0x04;
        public const uint MOUSEEVENTF_RIGHTDOWN = 0x08;
        public const uint MOUSEEVENTF_RIGHTUP = 0x10;

        // propriedades
        public DataSet ReturnedDataSet { get => returnedDataSet; set => returnedDataSet = value; }

        // construtor
        public ClassNovoDataGridView()
        {
            // lstDataGridView = new List<DataGridView>();
            lstMonteGrid = new List<MonteGrid>();
            // lstDataView = new List<DataView>();

        }



        private void InitializeBackgroundWorker()
        {
            // Attach event handlers to the BackgroundWorker object.

        }

        private void BackgroundWorker1_DoWork(
            object sender,
            System.ComponentModel.DoWorkEventArgs e)
        {

            MultiClassificaProduto oclassifica = (MultiClassificaProduto)e.Argument;
            this.PesquisaTipoPronta = false;
            this.BotaoPesquise.Enabled = false;

            System.ComponentModel.BackgroundWorker worker = sender as System.ComponentModel.BackgroundWorker;

            /*if ((worker.CancellationPending == true))
            {
                e.Cancel = true;

            }*/


            oclassifica.worker = worker;
            e.Result = oclassifica.Monte_Quadra_Segue();


        }

        // public delegate void myMethodDelegate(TabPage opage, ScrollEventArgs oe);

        public delegate void myMethodDelegate(ScrollEventArgs oe);

        private void BackgroundWorker1_RunWorkerCompleted(
            object sender,
            System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
           
            ReturnedDataSet = (DataSet)e.Result;
           
            this.PesquisaTipoPronta = true;
            this.BotaoPesquise.Enabled = true;
        }

        public void ModeleTabelas(DataSet dataSet2)
        {

            try
            {
                BotaoPesquise.Enabled = false;
                if (ReturnedDataSet != null)
                    ReturnedDataSet = null;
                Dictionary_Tipos = new Dictionary<string, string>();
                foreach (DataRow orow in acess.PegTipoProd().Select(""))
                {
                    Dictionary_Tipos.Add(orow["COD"].ToString(), orow["DESCRICAO"].ToString().TrimEnd());
                }
                
               /* if (filtroQuadra != 0 )
                {
                    try
                    {

                        DataTable produto = dataSet2.Tables["PRODUTO"].Copy();
                        DataTable filProducao = produto.Clone();
                        DataRow[] orows = dataSet2.Tables["PRODUTO"].Copy().Select("Filtro = " + filtroQuadra.ToString());
                        // ("Filtro = "+filtroQuadra.ToString());
                        foreach (DataRow orow in orows)
                         {
                            DataRow filRow = filProducao.NewRow();
                            filRow.ItemArray = orow.ItemArray;
                            filProducao.Rows.Add(filRow);
                        }
                        filProducao.AcceptChanges();

                        DataSet1 = dataSet2.Copy();
                        if (DataSet1.Tables.CanRemove(DataSet1.Tables["PRODUTO"]))
                        {
                            DataSet1.Tables.Remove(DataSet1.Tables["PRODUTO"]);
                        }
                        DataSet1.Tables.Add(filProducao);

                       /* DataSet1 = new DataSet();
                        DataSet DataSetFiltro = dataSet2.Copy();*/
                       // Produto


                        //DataSet1.Tables.Add(filProducao);
                        // ProdutoEmCurso
                        /* DataTable filProducaoEmCurso = DataSetFiltro.Tables[1].Clone();
                         orows = DataSetFiltro.Tables[1].Copy().Select("Filtro = " + filtroQuadra.ToString());
                         foreach (DataRow orow in orows)
                         { filProducaoEmCurso.Rows.Add(orow); }
                         DataSet1.Tables.Add(filProducaoEmCurso);
                         // areas
                         DataTable Areas = DataSetFiltro.Tables[2].Clone();
                         orows = DataSetFiltro.Tables[2].Copy().Select("Filtro = " + filtroQuadra.ToString());
                         foreach (DataRow orow in orows)
                         { Areas.Rows.Add(orow); }
                         DataSet1.Tables.Add(Areas);
                         // cadastrocultura
                         DataSet1.Tables.Add(DataSetFiltro.Tables[3].Copy());

                         DataTable Plantio = DataSetFiltro.Tables[4].Clone();
                         orows = DataSetFiltro.Tables[4].Copy().Select("Filtro =" + filtroQuadra.ToString());
                         foreach (DataRow orow in orows)
                         { Plantio.Rows.Add(orow); }
                         DataSet1.Tables.Add(Plantio);
                    }
                    catch (Exception e)
                    {
                        string men = e.Message;
                        DataSet1 = dataSet2.Copy();
                  //      throw;
                    }
                }
                else*/
                DataSet1 = dataSet2.Copy();

                if (BackgroundWorker1 == null)
                {
                    BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();

                    BackgroundWorker1.DoWork +=
                    new System.ComponentModel.DoWorkEventHandler(BackgroundWorker1_DoWork);
                    BackgroundWorker1.RunWorkerCompleted +=
                        new System.ComponentModel.RunWorkerCompletedEventHandler(BackgroundWorker1_RunWorkerCompleted);
                    BackgroundWorker1.WorkerSupportsCancellation = true;
                }

                //InitializeBackgroundWorker();
                MultiClassificaProduto oclassifica = new MultiClassificaProduto();
                oclassifica.DataSet1 = DataSet1;
                oclassifica.oper = oper;
                oclassifica.operiodo = operiodo;
                oclassifica.acess = acess;

                // Start the asynchronous operation.
                if (BackgroundWorker1.IsBusy != true)
                {

                    BackgroundWorker1.RunWorkerAsync(oclassifica);
                }

                //troquei por..

                ReformeViews();


            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("INSUCESSO ao Carregar Tabelas", "",
           MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            }
        }


        private void RelacoesDataSet()
        {
            // Relacoes de DATASET
            DataColumn[] parentColumn = new DataColumn[1];

            DataColumn[] childColumn = new DataColumn[1];
            DataRelation[] myDataRelation = new DataRelation[7];
            if (DataSet1.Tables.Count == 0)
            {
                return;
            }
            parentColumn[0] = DataSet1.Tables["Setor_Soma"].Columns["Setor"];
            childColumn[0] = DataSet1.Tables["Gleba_Soma"].Columns["Setor"];
            myDataRelation[0] = new DataRelation("SetorGlebas_Soma", parentColumn, childColumn, true);

            parentColumn[0] = DataSet1.Tables["Gleba_Soma"].Columns["Gleba"];
            childColumn[0] = DataSet1.Tables["Quadra_Soma"].Columns["Gleba"];
            myDataRelation[1] = new DataRelation("GlebaQuadra_Soma", parentColumn, childColumn, true);
       
            parentColumn[0] = DataSet1.Tables["Setor_Soma"].Columns["Setor"];
            childColumn[0] = DataSet1.Tables["Quadra_Soma"].Columns["Setor"];
            myDataRelation[2] = new DataRelation("SetorQuadras_Soma", parentColumn, childColumn, true);


             parentColumn[0] = DataSet1.Tables["Quadra_Soma"].Columns["Quadra"];
             childColumn[0] = DataSet1.Tables["QuadraPlantas"].Columns["Quadra"];
             myDataRelation[3] = new DataRelation("Quadra_Plantio", parentColumn, childColumn, true);

            /* parentColumn[0] = DataSet1.Tables["Gleba_Soma"].Columns["Gleba"];
             childColumn[0] = DataSet1.Tables["GlebaPlantas"].Columns["Gleba"];
             myDataRelation[4] = new DataRelation("Gleba_Plantio", parentColumn, childColumn, true);*/

             parentColumn[0] = DataSet1.Tables["Setor_Soma"].Columns["Setor"];
             childColumn[0] = DataSet1.Tables["SetorPlantas"].Columns["Setor"];
             myDataRelation[4] = new DataRelation("Setor_Plantio", parentColumn, childColumn, true);

             parentColumn[0] = DataSet1.Tables["Total_Soma"].Columns["Setor"];
             childColumn[0] = DataSet1.Tables["TotalPlantas"].Columns["Setor"];
             myDataRelation[5] = new DataRelation("Total_Plantio", parentColumn, childColumn, true);


            // campo calculado densidade
            DataSet1.Tables["Setor_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");
            DataSet1.Tables["Gleba_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");
            DataSet1.Tables["Quadra_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");
            DataSet1.Tables["Total_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");
            try
            {
                DataSet1.Relations.AddRange(myDataRelation);

                DisplaySetor = DataSet1.Tables["Setor_Soma"].DefaultView;
                DisplayGleba = DataSet1.Tables["Gleba_Soma"].DefaultView;
                DisplayTotal = DataSet1.Tables["Total_Soma"].DefaultView;
                DisplayQuadra = DataSet1.Tables["Quadra_Soma"].DefaultView;
                DisplayQuadraSetor = DataSet1.Tables["Quadra_Soma"].DefaultView;

            }
            catch (Exception E)
            {
                System.Windows.Forms.MessageBox.Show(E.Message, "",
                 MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                throw;
            }
           

        }


        public void ReformeViews()
        {
            try
            {
                oSource = new BindingSource();
                RelacoesDataSet();
                if (DisplaySetor == null)
                {
                    System.Windows.Forms.MessageBox.Show("Nenhum Registro Encontrado", "",
                                           MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                    return;
                }
                AtualizeDefaultView(DisplaySetor);
                AtualizeDefaultView(DisplayTotal);
                AtualizeDefaultView(DisplayGleba);
                AtualizeDefaultView(DisplayQuadra);
                Reconstrua();
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("INSUCESSO ao Carregar Tabelas", "",
           MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            }
        }



        public void Reconstrua()
        {
            formate_numero = "####,##0.00";
            if (menuItem_Arroba.Checked) { unidade = "@"; }
            else
            {
                unidade = "kgs";
                formate_numero = "##,###,##0";
            }

            lstMonteGrid.Clear();
            oSetor = new MonteGrid();
            oQuadra = new MonteGrid();
            oGleba = new MonteGrid();
            oQuadrasSetor = new MonteGrid();
            // out2018
            lstMonteGrid.Add(oSetor);
            lstMonteGrid.Add(oGleba);
            lstMonteGrid.Add(oQuadra);
            lstMonteGrid.Add(oQuadrasSetor);

            // Configurações DataGridView
            ptDataGridView1.ReadOnly = true;
            DGViewQuadras.ReadOnly = true;
            DGViewQuadrasSetor.ReadOnly = true;
            DGViewGlebas.ReadOnly = true;

            ptDataGridView1.AllowUserToAddRows = false;
            DGViewQuadras.AllowUserToAddRows = false;
            DGViewQuadrasSetor.AllowUserToAddRows = false;
            DGViewGlebas.AllowUserToAddRows = false;

            MonteGrids();

            oSource.DataSource = DataSet1;

            oSetor.oDataGridView = ptDataGridView1;
            oSetor.oDataGridView.DataSource = oSource;
            oSetor.oDataGridView.DataMember = "SETOR_SOMA";
            oSetor.ssTotal = sbtotal_setor;
            oSetor.ConfigureDBGridView();
            oSetor.oDataGridView.CellFormatting += new DataGridViewCellFormattingEventHandler(oDataGridView_CellFormatting_Setor);
            oSetor.oDataGridView.Columns[0].Frozen = true;
            oSetor.oDataGridView.Columns[1].Frozen = true;
            // pega os totais....
            DataRowView orow = DisplayTotal[0];
            for (int i = 0; i < oSetor.LinhasCampo.Count; i++)
            {
                if (oSetor.LinhasCampo[i].soma)
                {
                    try
                    { oSetor.LinhasCampo[i].total = Convert.ToDouble(orow.Row[oSetor.LinhasCampo[i].titulo]); }
                    catch
                    { }

                }
            }
            oSetor.ColocaTotais();

            oGleba.oDataGridView = DGViewGlebas;

            oGleba.oDataGridView.DataSource = oSource;
            oGleba.oDataGridView.DataMember = "GLEBA_SOMA";
            //oGleba.sbTotal = sbtotal_setor;
            oGleba.ConfigureDBGridView();
            oGleba.oDataGridView.CellFormatting += new DataGridViewCellFormattingEventHandler(oDataGridView_CellFormatting_Setor);

            oGleba.TamanhoIdealDataGridView();
            
            oQuadra.oDataGridView = DGViewQuadras;


            oQuadra.oDataGridView.DataSource = oSource;
            oQuadra.oDataGridView.DataMember = "QUADRA_SOMA";
            //oQuadra.sbTotal = sbtotal_setor;
            oQuadra.ConfigureDBGridView();
            oQuadra.oDataGridView.CellFormatting += new DataGridViewCellFormattingEventHandler(oDataGridView_CellFormatting_Setor);
            oQuadra.TamanhoIdealDataGridView();


            oQuadrasSetor.oDataGridView = DGViewQuadrasSetor;


            oQuadrasSetor.oDataGridView.DataSource = oSource;
            oQuadrasSetor.oDataGridView.DataMember = "QUADRA_SOMA";
            //oQuadra.sbTotal = sbtotal_setor;
            oQuadrasSetor.ConfigureDBGridView();
            oQuadrasSetor.oDataGridView.CellFormatting += new DataGridViewCellFormattingEventHandler(oDataGridView_CellFormatting_Setor);
            oQuadrasSetor.TamanhoIdealDataGridView();

        }


        private void AtualizeDefaultView(DataView DisplayView)
        {
            int i, j;
            if (menuItem_Arroba.Checked)
            {
                for (i = 0; i <= (DisplayView.Table.Rows.Count - 1); i++)
                {
                    DisplayView.Table.Rows[i]["QuantNovo"] =
                    Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["QuantNovo"]);

                    DisplayView.Table.Rows[i]["ProdutivNovo"] =
                      Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["ProdutivNovo"]);

                    DisplayView.Table.Rows[i]["ProdPlantNovo"] =
                     Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["ProdPlantNovo"]);

                    DisplayView.Table.Rows[i]["ProdVir"] =
                     Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["ProdVir"]);

                    DisplayView.Table.Rows[i]["ProdVir_DALTON"] =
                     Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["ProdVir_DALTON"]);

                    DisplayView.Table.Rows[i]["ProdVir_FINO"] =
                   Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["ProdVir_FINO"]);

                    DisplayView.Table.Rows[i]["ProdVir_Tipo1"] =
                     Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["ProdVir_Tipo1"]);



                    for (j = 1; j <= (Convert.ToInt16(oper) + 1); j++)
                    {
                        DisplayView.Table.Rows[i]["Quant" + j.ToString()] =
                        Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["Quant" + j.ToString()]);

                        DisplayView.Table.Rows[i]["Produtiv" + j.ToString()] =
                        Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["Produtiv" + j.ToString()]);

                        DisplayView.Table.Rows[i]["ProdPlant" + j.ToString()] =
                        Utils.ConvertToArrobas(DisplayView.Table.Rows[i]["ProdPlant" + j.ToString()]);
                    }
                }
            }
        }



        

        private void MonteGrids()
        {

            oSetor.Clear();
            oSetor.AddValores("Setor", "Setor", 6, "", false, 0, "");
            oSetor.AddValores("Descricao", "Descricao", 20, "", false, 0, "");

            PrepareMonteGridPadrao(oSetor);

            oGleba.Clear();
            oGleba.AddValores("Gleba", "Gleba", 6, "", false, 0, "");
            oGleba.AddValores("Setor", "Setor", 6, "", false, 0, "");

            PrepareMonteGridPadrao(oGleba);


            oQuadra.Clear();
            oQuadra.AddValores("Quadra", "Quadra", 6, "", false, 0, "");
            oQuadra.AddValores("Setor", "Setor", 6, "", false, 0, "");

            PrepareMonteGridPadrao(oQuadra);


            oQuadrasSetor.Clear();
            oQuadrasSetor.AddValores("Quadra", "Quadra", 6, "", false, 0, "");

            PrepareMonteGridPadrao(oQuadrasSetor);
        }

        private void PrepareMonteGridPadrao(MonteGrid oMonte)
        {

            int j;
            oMonte.AddValores("Plantas", "Plantas", 0, "####,##0", true, 0, "");
            oMonte.AddValores("Novas", "Novas", 0, "###,##0", true, 0, "");
            oMonte.AddValores("Area", "Area(ha)", 0, "###,##0.00", true, 0, "");
            oMonte.AddValores("Densidade", "(pls/ha)", 0, "##,##0", true, 0, "");

            for (j = Convert.ToInt16(oper) + 1; (j >= 1); j--)
            {
                //TextCol = new DataGridTextBoxColumn();

                /*string periodo = "";
                if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                    periodo = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString().PadLeft(2, '0') +"-"+ operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString()
                        + "/"
                        + operiodo.AddAnos(-(j - 1)).Fim.Month.ToString().PadLeft(2, '0') + "-" +  operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + "\n (" + unidade + "/pl) ";
                else
                    periodo = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString().PadLeft(2, '0') + " a " +
                        operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + "\n  (" + unidade + "/pl) ";
                */
                string MappingName, HeaderText;
                if ((MenuItem4.Checked) & (j == 1))
                    MappingName = "QuantNovo";
                else
                    MappingName = "Quant" + j.ToString();
                if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                    HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" +
                                 operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + " \n  " + "(" + unidade + ")";
                else
                    HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString().PadLeft(2,'0') + " a " +
                        operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + "\n  (" + unidade + ") ";
                
                //HeaderText = periodo;
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

            }

            if (MenuItem4.Checked)
            {
                string MappingName = "ProdVir";

                string HeaderText = "Proc(BK)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

                MappingName = "ProdVir_FINO";

                HeaderText = "Proc(FN)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

                MappingName = "ProdVir_DALTON";

                HeaderText = "Proc(DLT)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

                MappingName = "ProdVir_Tipo1";

                HeaderText = "Proc(T1)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

            }

            for (j = Convert.ToInt16(oper) + 1; j >= 1; j--)
            {
                // utilizei uma classe herdada para alterar o comportamento do paint
                
                string MappingName, HeaderText;
                if (MenuItem5.Checked)
                {
                    MappingName = "ProdPlant" + j.ToString();
                    if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                        HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() 
                            + "/" 
                            + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + "\n (" + unidade + "/pl) ";
                    else
                        HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString().PadLeft(2, '0') + " a " + 
                            operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + "\n  (" + unidade + "/pl) ";


                }
                else
                {
                    MappingName = "Produtiv" + j.ToString();
                    if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                        HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + "\n  (" + unidade + "/ha) ";
                    else
                        HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString().PadLeft(2, '0') + " a " + 
                            operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + "\n  (" + unidade + "/ha) ";

                }
                if ((MenuItem4.Checked) & (j == 1))
                {
                    if (MenuItem5.Checked)
                        MappingName = "ProdPlantNovo";
                    else
                        MappingName = "ProdutivNovo";
                }

                oMonte.AddValores(MappingName, HeaderText, 0, "##,##0.00", true, 0, "");
            }
        }

        void oDataGridView_CellFormatting_Setor(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex > -1)
            {

                string nomecampo = ((DataGridView)sender).Columns[e.ColumnIndex].Name.ToString().ToUpper();
                if ((nomecampo.Length > 8) &&
                   ((nomecampo.Substring(0, 8) == "PRODUTIV") ||
                     (nomecampo.Substring(0, 8) == "PRODPLAN")))
                {
                    Single valor;
                    Single media;
                    try
                    {
                        media = Convert.ToSingle(DisplayTotal[0].Row[((DataGridView)sender).Columns[e.ColumnIndex].Name.ToString()]);
                        valor = Convert.ToSingle(e.Value);// as Single;//Convert.ToSingle(odataview[e.RowIndex][e.ColumnIndex]);
                    }
                    catch
                    {
                        valor = 0;
                        media = 0;
                    }
                    if (valor < media)
                    {
                        e.CellStyle.ForeColor = Color.Red;// Color.RosyBrown;

                    }
                    else if (valor > media)
                    {
                        //e.CellStyle.BackColor = Color.BlanchedAlmond;
                        e.CellStyle.ForeColor = Color.Blue;

                    }
                }

            }
        }



        /*
        private DataGridTableStyle TableStylePlantio(string tablename)
        {
            DataGridTableStyle odatagrid = new DataGridTableStyle();
            DataGridTextBoxColumn TextCol;
            // DataGrid

            odatagrid.MappingName = tablename;



            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Cult_desc";
            TextCol.HeaderText = "Cultura";
            TextCol.Width = 80;
            odatagrid.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Var_desc";
            TextCol.HeaderText = "Variedade";
            TextCol.Width = 120;
            odatagrid.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Novas";
            TextCol.HeaderText = "Novas";
            TextCol.Width = 70;
            (TextCol as DataGridTextBoxColumn).Format = "###,##0";
            odatagrid.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Adultas";
            TextCol.HeaderText = "Adultas";
            TextCol.Width = 70;
            (TextCol as DataGridTextBoxColumn).Format = "###,##0";
            odatagrid.GridColumnStyles.Add(TextCol);

            odatagrid.ReadOnly = true;



            return odatagrid;
        }
        */

    }
}


