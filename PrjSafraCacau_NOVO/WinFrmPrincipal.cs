using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using System.Data.OleDb;
//using System.Data.Odbc;
//using Borland.Delphi;
using Microsoft.Office.Interop.Excel;
using System.IO;
using SafraEstatisticaLib;
using Microsoft.CSharp.RuntimeBinder;
using JSonDataSnap;
using System.Globalization;
using System.Threading;



namespace PrjSafraCacau1
{

    public partial class TWinFormSafra : Form
    {
        string Path_Campo;
        string servidor;
        SafraEstatisticaLib.PeriodoInfo operiodo;
        SafraEstatisticaLib.FrequenciaPeriodo freq;
        SafraEstatisticaLib.PeriodosEnum oper = new PeriodosEnum();
        SafraEstatisticaLib.FrequenciaPeriodoInfo periodos;

        Boolean NaoPegaPlantas;

        ClassOldDATAGRID ooldDATAGRID;
    
        
        
        string UD_SERVER = "D:";
        string PATH_BASICO = @"SISTEMAS\NOVO";
        string SERVIDOR_IP = "Servidor";

        string UD_MAPCLIENTE = @"X:\SYS\NOVO";

        public Dictionary<string, string> ListaCaminhos = new Dictionary<string, string>();
        System.Windows.Forms.CurrencyManager FCSetor;

        Boolean AcessoJson = true;


        System.Data.DataView DisplaySetor, DisplayTotal, DisplayGleba, DisplayQuadra, DisplayQuadraSetor;
        public TWinFormSafra()
        {

            NaoPegaPlantas = true;
            InitializeComponent();
            
            dtData2.Value = DateTime.Now;
            if (dtData2.Value.Month > 3)
                dtData1.Value = Convert.ToDateTime("01/04/" + dtData2.Value.Year.ToString());
            else
                dtData1.Value = Convert.ToDateTime("01/04/" + (dtData2.Value.Year - 1).ToString());


            freq = FrequenciaPeriodo.nenhuma;

            oper = PeriodosEnum.Tres;
            operiodo = new PeriodoInfo();
            SafraEstatisticaLib.FrequenciaPeriodoInfo periodos = new FrequenciaPeriodoInfo(operiodo, freq);

            //Environment.SpecialFolder.LocalApplicationData
            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                SERVIDOR_IP = ListaCaminhos["SERVIDOR_IP"];
                UD_SERVER = ListaCaminhos["UD_SERVER"];
                PATH_BASICO = ListaCaminhos["PATH_BASICO"];
                UD_MAPCLIENTE = ListaCaminhos["UD_MAPCLIENTE"];

            }
            else
            {
                ListaCaminhos = new Dictionary<string, string>();
                ListaCaminhos.Add("SERVIDOR_IP", SERVIDOR_IP);//13 10
                ListaCaminhos.Add("UD_SERVER", UD_SERVER);
                ListaCaminhos.Add("PATH_BASICO", PATH_BASICO);
                ListaCaminhos.Add("UD_MAPCLIENTE", UD_MAPCLIENTE);
                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }
            // teste se o servidor existe...e se o caminho no servidor existe
            Boolean chama_winconfigure = false;
            try
            {
                System.Net.IPHostEntry entry = System.Net.Dns.GetHostEntry(SERVIDOR_IP);
                if (!(JSonDataSnap.MetodoExposto.DiretorioExiste(SERVIDOR_IP, UD_SERVER.Trim().ToLower() + "\\" + PATH_BASICO.Trim().ToLower())))
                    chama_winconfigure = true;

            }
            catch
            {
                chama_winconfigure = true;
                MessageBox.Show("Servidor/Caminho Invalido");

            }

            if (chama_winconfigure) // chame o configura se servidor e/ou caminho forem invalidos
                MenuItem2.PerformClick();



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
            owinform.Dispose();

            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                SERVIDOR_IP = ListaCaminhos["SERVIDOR_IP"];
                UD_SERVER = ListaCaminhos["UD_SERVER"];
                PATH_BASICO = ListaCaminhos["PATH_BASICO"];
                UD_MAPCLIENTE = ListaCaminhos["UD_MAPCLIENTE"];

            }
            else
            {
                ListaCaminhos = new Dictionary<string, string>();
                ListaCaminhos.Add("SERVIDOR_IP", SERVIDOR_IP);//13 10
                ListaCaminhos.Add("UD_SERVER", UD_SERVER);
                ListaCaminhos.Add("PATH_BASICO", PATH_BASICO);
                ListaCaminhos.Add("UD_MAPCLIENTE", UD_MAPCLIENTE);
                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }

            Boolean sucesso = false;
            try
            {
                string diretorio = UD_SERVER.Trim().ToLower() + "\\" + PATH_BASICO.Trim().ToLower();

                System.Net.IPHostEntry entry = System.Net.Dns.GetHostEntry(SERVIDOR_IP);
                if (JSonDataSnap.MetodoExposto.DiretorioExiste(SERVIDOR_IP, diretorio))
                    sucesso = true;

            }
            catch
            {

            }
            if (!sucesso)
            {
                MessageBox.Show("Servidor ou Diretorio Invalido!! Encerrando Aplicativo");
                menuItem8.PerformClick();
            }

        }



        private void Button1_Click(object ser, EventArgs e)
        {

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

            Datagrid1.DataSource = null;
            this.Datagrid1.Refresh();

            DGTotal.DataSource = null;

            DGTotal.Refresh();

            // importante ao remover as tabelas é
            // remover adequadamente as constrainsts
            //DataSet2.Relations.Clear();
            dataSet2.BeginInit();
           for (int i = dataSet2.Tables.Count - 1; (i > -1);  i--)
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

            servidor = SERVIDOR_IP;
            Path_Campo = UD_SERVER.Trim().ToLower() + "\\" + PATH_BASICO.Trim().ToLower();
            // SafraEstatistica
            SafraEstatisticaLib.AcessoDados acess = new AcessoDados(periodos, servidor, Path_Campo, "", "", "  1");

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                SafraEstatisticaLib.PreparaTabelas oPrepara = new PreparaTabelas(dataSet2, periodos, acess);
                oPrepara.Execute();
            }
            finally
            {

                Cursor.Current = Cursors.Default;
            }
           
            
            // Crie as relaçoes entre as tabelas do dataset:  
            // chaves primarias existentes (já criadas)
            //  Set_DataTable ("Setor")
            //  Gle_DataTable ("Setor","Gleba")
            // Qua_DataTable ("Quadra")
            // Total_DataTable
            //QuaPlanta_DT;
            //GlePlanta_DT;
            //SetPlanta_DT;
            //TotPlanta_DT;


            ooldDATAGRID = new ClassOldDATAGRID();
            ooldDATAGRID.Datagrid1 = Datagrid1;
            ooldDATAGRID.DGGlebas = DGGlebas;
            ooldDATAGRID.DGQuadras = DGQuadras;
            ooldDATAGRID.DGQuadrasSetor = DGQuadrasSetor;
            ooldDATAGRID.DGTotal = DGTotal;
            ooldDATAGRID.DisplayGleba = DisplayGleba;
            ooldDATAGRID.DisplayQuadra = DisplayQuadra;
            ooldDATAGRID.DisplayQuadraSetor = DisplayQuadraSetor;
            ooldDATAGRID.DisplaySetor = DisplaySetor;
            ooldDATAGRID.DisplayTotal = DisplayTotal;
            ooldDATAGRID.menuItem_Arroba = menuItem_Arroba;
            ooldDATAGRID.MenuItem4 = MenuItem4;
            ooldDATAGRID.MenuItem5 = MenuItem5;
            ooldDATAGRID.oper = oper;
            ooldDATAGRID.operiodo = operiodo;
            ooldDATAGRID.ModeleTabelas(dataSet2);

            ooldDATAGRID.AddCustomDataTableStyle();
            Datagrid1.Refresh();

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
            if ((sender as System.Windows.Forms.MenuItem).Checked == true)
                (sender as System.Windows.Forms.MenuItem).Checked = false;
            else
                (sender as System.Windows.Forms.MenuItem).Checked = true;

            if (ooldDATAGRID.DataSet1.Tables.Count > 1)
            {
                ooldDATAGRID.MenuItem4 = (sender as System.Windows.Forms.MenuItem);
                
                ooldDATAGRID.AddCustomDataTableStyle();
                this.Datagrid1.Refresh();
            }

        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

            String setor;
            DataRowView drv;
            DataView dv;
            if ((sender as TabControl).SelectedIndex == 3)
            {
                dv =  ooldDATAGRID.DataSet1.Tables[DGQuadrasSetor.TableStyles[0].MappingName].DefaultView;
                
                FCSetor = BindingContext[Datagrid1.DataSource] as CurrencyManager;
                drv = (FCSetor.Current as DataRowView);
                setor = drv["SETOR"].ToString();
                dv.RowFilter = "(Setor = '" + setor + "')";
            };
            if ((sender as TabControl).SelectedIndex == 2)
            {
                dv = ooldDATAGRID.DataSet1.Tables[DGQuadrasSetor.TableStyles[0].MappingName].DefaultView;

                dv.RowFilter = "";
            }

        }

        private void Button2_Click(object sender, EventArgs e)
        {

            String otext;
            DataGrid dgimp;
            if (TabControl1.SelectedIndex == 0)
            {
                dgimp = Datagrid1;
                otext = "Produção por Setor " +
                   dtData1.Text + " a " + dtData2.Text;
            }
            else if (TabControl1.SelectedIndex == 1)
            {
                dgimp = DGGlebas;
                otext = "Produção por Gleba " +
                   dtData1.Text + " a " + dtData2.Text;
            }
            else if (TabControl1.SelectedIndex == 2)
            {
                dgimp = DGQuadras;
                otext = "Produção por Quadra " +
                   dtData1.Text + " a " + dtData2.Text;
            }
            else if (TabControl1.SelectedIndex == 3)
            {
                dgimp = DGQuadrasSetor;
                otext = "Produção por Quadra " +
                   dtData1.Text + " a " + dtData2.Text;
            }
            else
                return;

            WinFrmImprime owinform = new WinFrmImprime();

            owinform.Empresa = new System.Windows.Forms.Label();
            owinform.Empresa.Font = new System.Drawing.Font("Arial", 12);
            owinform.Empresa.Text = "M.Libanio Agricola S.A.";

            owinform.Titulo_Relatorio = new System.Windows.Forms.Label();
            owinform.Titulo_Relatorio.Font = new System.Drawing.Font("Arial", 12);
            owinform.Titulo_Relatorio.Text = otext;


            owinform.DGimp = dgimp;
            owinform.meudataview = DataSet1.Tables[dgimp.TableStyles[0].MappingName].DefaultView;
            try
            {
                owinform.linhaTotal = DataSet1.Tables["Total_Soma"].DefaultView[0];
            }
            catch { };

            owinform.ShowDialog();
            owinform.Dispose();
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

        private System.Data.DataTable PegParceirosnaData(System.DateTime odata)
        {
            if (odata > DateTime.Now)
                odata = DateTime.Now;
            System.Data.DataTable oTable = new System.Data.DataTable("Parceiros");
            DataColumn myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "CODIGO";
            myDataColumn.MaxLength = 6;
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "NOME";
            myDataColumn.MaxLength = 50;
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "GLEBA";
            myDataColumn.MaxLength = 4;
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.DateTime");
            myDataColumn.ColumnName = "Inicio";
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.DateTime");
            myDataColumn.ColumnName = "Fim";
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            if (AcessoJson)
            {
                try
                {
                    string diretorio = UD_SERVER.Trim().ToLower() + "\\" + PATH_BASICO.Trim().ToLower();
                    string oprod = "  1";
                    CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
                    Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
                    Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "-";

                    string strSql = "SELECT distinct parceiro.cod as CODIGO, prgarea.ncontra, prgarea.cod, prgarea.gleba , parceiro.nome, prgarea.inicio, prgarea.fim" +
                      " FROM PARCEIRO, PRGAREA " +
                      "WHERE   (PROD = '" + oprod + "') AND( prgarea.cod = parceiro.cod) AND (CTOD('" + odata.ToShortDateString() + "') " +
                       " BETWEEN prgarea.inicio AND prgarea.fim)";
                    Thread.CurrentThread.CurrentCulture = currentCulture;

                    System.Data.DataTable minhatabela = MetodoExposto.DevolveDataTable("", SERVIDOR_IP, diretorio, strSql);
                    DataRow odatarow;
                    foreach (DataRow orow in minhatabela.AsEnumerable())
                    {
                        odatarow = oTable.NewRow();
                        odatarow["codigo"] = orow["codigo"];
                        odatarow["NOME"] = orow["Nome"];
                        odatarow["Gleba"] = orow["Gleba"];
                        odatarow["Inicio"] = orow["inicio"];
                        odatarow["fim"] = orow["fim"];

                        oTable.Rows.Add(odatarow);
                    }

                    return oTable;
                }
                catch (Exception Ex)
                {
                    throw Ex;
                }
            }

            else
            {
                oTable = TDataControlReduzido.Get_ParceirosPeriodo(odata);
                return oTable;
            }
        }

        //using Microsoft.Office.Interop.Excel;
        private void btnExporta_Click(object sender, EventArgs e)
        {



            Char[] Letras = new Char[16] {'A','B','C','D','E','F','G','H','I','J','K',
                                  'L','M','N','O','P'};
            Int16[] Colunas = new Int16[16] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
            System.Windows.Forms.DialogResult result;// = System.Windows.Forms.DialogResult.OK;

            String setor;
            DataRowView drv;
            DataView dvglebas, dvquadras;



            if (NumericUpDown1.Value != 3)
            {
                MessageBox.Show("Periodo Comparação Deve Ser = 3");
                return;

            }

            if (FCSetor == null)
            {
                MessageBox.Show("Use Consulta");
                return;

            }
            FCSetor = BindingContext[Datagrid1.DataSource] as CurrencyManager;
            drv = (FCSetor.Current as DataRowView);
            setor = drv["SETOR"].ToString();

            if (setor.Trim() == "")
                return;

            System.Data.DataTable oTable = PegParceirosnaData(dtData2.Value);
            dvglebas = DataSet1.Tables["Gleba_Soma"].DefaultView;
            dvglebas.RowFilter = "(Setor = '" + setor + "')";
            dvglebas.Sort = "Gleba";
            dvquadras = DataSet1.Tables["Quadra_Soma"].DefaultView;

            /* result = FolderBrowserDialog1.ShowDialog();
             string relatorio = FolderBrowserDialog1.SelectedPath + "\\Rel_" + setor + "_" + dtData1.Value.Year.ToString() + "_" + dtData2.Value.Year.ToString();
             this.Refresh();
             if (result == System.Windows.Forms.DialogResult.OK)
             {*/
            Cursor.Current = Cursors.WaitCursor;
            var ExcelObj = new Microsoft.Office.Interop.Excel.Application();


            try
            {
                if (ExcelObj == null)
                {
                    MessageBox.Show("ERROR: EXCEL não pôde ser iniciado!");
                    return;
                }
                Microsoft.Office.Interop.Excel.Workbook oWorkbook = ExcelObj.Workbooks.Add();//Open(relatorio, 0, false, 5,
                //   Microsoft.Office.Core.
                //  Microsoft.Office.Core.DocumentProperties odoc = (Microsoft.Office.Core.DocumentProperties)oWorkbook.BuiltinDocumentProperties;
                // oWorkbook.BuiltinDocumentProperties
                //  Microsoft.OfficeCore.DocumentProperties.Item

                try
                {
                    Microsoft.Office.Interop.Excel.Sheets sheets = oWorkbook.Worksheets;
                    //sheets.
                    double[] gleba_prod = new double[Convert.ToInt16(oper) + 1];
                    double[] gleba_produtiv = new double[Convert.ToInt16(oper) + 1];
                    while (sheets.Count > 1)
                    {
                        ((Microsoft.Office.Interop.Excel._Worksheet)sheets[sheets.Count]).Delete();
                    }
                    int numcol = 0;
                    int linhas = 1;
                    string linhastr = linhas.ToString();
                    ExcelObj.Visible = true;
                    for (int i = 0; i < dvglebas.Count; i++)
                    {
                        DataRowView odatarow = dvglebas[i];
                        if (odatarow == null) continue;
                        Microsoft.Office.Interop.Excel._Worksheet oworksheet;
                        if (i == 0)
                        {
                            oworksheet = (Microsoft.Office.Interop.Excel.Worksheet)sheets[1];
                        }
                        else
                        {
                            oworksheet =
                               (Microsoft.Office.Interop.Excel.Worksheet)sheets.Add(Type.Missing, sheets.get_Item(sheets.Count), Type.Missing, Type.Missing);
                        }
                        oworksheet.Activate();
                        //configura pagina
                        oworksheet.PageSetup.Orientation = XlPageOrientation.xlLandscape;
                        oworksheet.PageSetup.LeftMargin = oworksheet.PageSetup.Application.InchesToPoints(0.78740157480315);
                        oworksheet.PageSetup.RightMargin = oworksheet.PageSetup.Application.InchesToPoints(0.196850393700787);
                        oworksheet.PageSetup.TopMargin = oworksheet.PageSetup.Application.InchesToPoints(0.393700787401575);
                        oworksheet.PageSetup.BottomMargin = oworksheet.PageSetup.Application.InchesToPoints(0.393700787401575);
                        oworksheet.PageSetup.HeaderMargin = oworksheet.PageSetup.Application.InchesToPoints(0.590551181102362);
                        oworksheet.PageSetup.FooterMargin = oworksheet.PageSetup.Application.InchesToPoints(0.590551181102362);





                        oworksheet.Name = odatarow["Gleba"].ToString();
                        oTable.DefaultView.RowFilter = "Gleba = '" + odatarow["Gleba"].ToString() + "'";
                        string oparc = "Glebista";
                        if (oTable.DefaultView.Count > 0)
                        { oparc = oTable.DefaultView[0]["Nome"].ToString(); }
                        numcol = 0;
                        Colunas_exc(Letras[numcol].ToString(), oworksheet).ColumnWidth = 7;
                        numcol = 1;
                        Colunas_exc(Letras[numcol].ToString(), oworksheet).ColumnWidth = 7;
                        numcol = 2;
                        Colunas_exc(Letras[numcol].ToString(), oworksheet).ColumnWidth = 7;
                        for (numcol = 3; numcol < 9; numcol++)
                            Colunas_exc(Letras[numcol].ToString(), oworksheet).ColumnWidth = 7;

                        numcol = 9;
                        Colunas_exc(Letras[numcol].ToString(), oworksheet).ColumnWidth = 3.71;
                        numcol = 10;

                        Colunas_exc(Letras[numcol].ToString(), oworksheet).ColumnWidth = 64.0;
                        //acerto da coluna comentarios
                        linhas = 2;
                        linhastr = linhas.ToString();
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Observações:";
                        linhas = 5;
                        linhastr = linhas.ToString();
                        Bordas(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr), Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin, XlBordersIndex.xlEdgeBottom);
                        for (int s = 1; s < 17; s++)
                        {
                            linhas += 2;
                            linhastr = linhas.ToString();
                            Bordas(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr), Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin, XlBordersIndex.xlEdgeBottom);
                        }
                        linhas = 1;
                        numcol = 0;
                        linhastr = linhas.ToString();
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 14;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = true;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Resultado das Glebas";
                        linhas += 1;
                        linhastr = linhas.ToString();
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "de " + dtData1.Value.ToShortDateString() + " a " + dtData2.Value.ToShortDateString();
                        linhas += 5;
                        linhastr = linhas.ToString();
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = true;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Gleba " + odatarow["Gleba"] + " - " + oparc;
                        linhas += 1;
                        linhastr = linhas.ToString();

                        dvquadras = DataSet1.Tables["Quadra_Soma"].DefaultView;

                        dvquadras.RowFilter = "(Setor = '" + setor + "') and (Gleba = '" + odatarow["Gleba"] + "')";
                        if (dvquadras.Count < 1) continue;
                        numcol = 3;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = true;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "         PRODUÇÃO ";
                        BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + Convert.ToInt16(periodos.PeriodoInfoColecao.Count)] + (linhas).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium);
                        numcol = 3 + Convert.ToInt16(periodos.PeriodoInfoColecao.Count);
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = true;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "      PRODUTIVIDADE ";
                        BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + Convert.ToInt16(periodos.PeriodoInfoColecao.Count) - 1] + (linhas).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium);

                        linhas += 1;
                        linhastr = linhas.ToString();
                        numcol = 0;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 8] + linhas.ToString()).Interior.ColorIndex = 15;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 8] + linhas.ToString()).Interior.Pattern = Microsoft.Office.Interop.Excel.XlPattern.xlPatternSolid;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 8] + linhas.ToString()).Interior.PatternColorIndex = Microsoft.Office.Interop.Excel.XlColorIndex.xlColorIndexAutomatic;

                        for (int t = 0; t < 8; t++)
                        {
                            for (int p = numcol; p < (numcol + 9); p++)
                            {
                                BordasGeral(oworksheet.get_Range(Letras[numcol + p] + (linhas + t).ToString(), Letras[numcol + p] + (linhas + t).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin);

                            }
                        }

                        BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 8] + (linhas).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium);
                        BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 8] + (linhas + 7).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium);
                        BordasGeral(oworksheet.get_Range(Letras[numcol + 3] + (linhas + 1).ToString(), Letras[numcol + 8] + (linhas + 7).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium);
                        // linhas de totais
                        int tot = 8;
                        for (int p = numcol; p < (numcol + 2); p++)
                        {
                            BordasGeral(oworksheet.get_Range(Letras[numcol + p] + (linhas + tot).ToString(), Letras[numcol + p] + (linhas + tot).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin);

                        }
                        BordasGeral(oworksheet.get_Range(Letras[numcol] + (linhas + tot).ToString(), Letras[numcol + 2] + (linhas + tot).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium);

                        oworksheet.get_Range(Letras[numcol] + (linhas + tot).ToString(), Letras[numcol] + (linhas + tot).ToString()).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + (linhas + tot).ToString(), Letras[numcol] + (linhas + tot).ToString()).Font.Bold = true;
                        oworksheet.get_Range(Letras[numcol] + (linhas + tot).ToString(), Letras[numcol] + (linhas + tot).ToString()).Value2 = "Totais";
                        oworksheet.get_Range(Letras[numcol] + (linhas + tot).ToString(), Letras[numcol] + (linhas + tot).ToString()).HorizontalAlignment = HorizontalAlignment.Right;

                        oworksheet.get_Range(Letras[numcol + 1] + (linhas + tot).ToString(), Letras[numcol + 1] + (linhas + tot).ToString()).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol + 1] + (linhas + tot).ToString(), Letras[numcol + 1] + (linhas + tot).ToString()).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol + 1] + (linhas + tot).ToString(), Letras[numcol + 1] + (linhas + tot).ToString()).Value2 = odatarow["plantas"];
                        oworksheet.get_Range(Letras[numcol + 1] + (linhas + tot).ToString(), Letras[numcol + 1] + (linhas + tot).ToString()).HorizontalAlignment = HorizontalAlignment.Right;
                        oworksheet.get_Range(Letras[numcol + 1] + (linhas + tot).ToString(), Letras[numcol + 1] + (linhas + tot).ToString()).NumberFormat = "###.##0";

                        oworksheet.get_Range(Letras[numcol + 1] + (linhas + tot).ToString(), Letras[numcol + 2] + (linhas + tot).ToString()).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol + 2] + (linhas + tot).ToString(), Letras[numcol + 2] + (linhas + tot).ToString()).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol + 2] + (linhas + tot).ToString(), Letras[numcol + 2] + (linhas + tot).ToString()).Value2 = odatarow["Area"];
                        oworksheet.get_Range(Letras[numcol + 2] + (linhas + tot).ToString(), Letras[numcol + 2] + (linhas + tot).ToString()).HorizontalAlignment = HorizontalAlignment.Right;
                        oworksheet.get_Range(Letras[numcol + 2] + (linhas + tot).ToString(), Letras[numcol + 2] + (linhas + tot).ToString()).NumberFormat = "####0,000";

                        tot = tot + linhas;

                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Quadras";
                        numcol += 1;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Plantio";
                        numcol += 1;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Area(ha)";
                        numcol += 1;

                        for (int z = Convert.ToInt16(oper) + 1; (z >= 1); z--)
                        {
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = operiodo.AddAnos(-(z - 1)).Inicio.ToString("yyyy");
                            numcol += 1;
                        }
                        for (int z = Convert.ToInt16(oper) + 1; (z >= 1); z--)
                        {
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = operiodo.AddAnos(-(z - 1)).Inicio.ToString("yyyy");
                            numcol += 1;
                        }

                        for (int z = 0; z <= Convert.ToInt16(oper); z++)
                        {
                            gleba_prod[z] = 0.00;
                            gleba_produtiv[z] = 0.00;
                        }
                        for (int j = 0; j < dvquadras.Count; j++)
                        {

                            DataRowView drquadra = dvquadras[j];
                            if (drquadra == null) continue;
                            linhas += 1;
                            linhastr = linhas.ToString();
                            numcol = 0;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = "###.##0";
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = drquadra["Quadra"];
                            numcol += 1;

                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;

                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = "###.##0";
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = drquadra["Plantas"];
                            numcol += 1;

                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;

                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = "###0,00";
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = drquadra["Area"];
                            numcol += 1;
                            for (int z = Convert.ToInt16(oper) + 1; (z >= 1); z--)
                            {
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = "###0,00";
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = drquadra["Quant" + z.ToString()];
                                gleba_prod[z - 1] = gleba_prod[z - 1] + Convert.ToDouble(drquadra["Quant" + z.ToString()]);
                                numcol += 1;
                            }


                            for (int z = Convert.ToInt16(oper) + 1; (z >= 1); z--)
                            {
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = "###0,00";
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = drquadra["produtiv" + z.ToString()];
                                numcol += 1;
                            }


                        }
                        for (int z = 0; z <= Convert.ToInt16(oper); z++)
                        {
                            gleba_produtiv[z] = gleba_prod[z] / Convert.ToDouble(odatarow["Area"]);
                        }


                        // altura das linhas seg.Regivaldo
                        linhas = 17;
                        oworksheet.Rows.get_Range(Letras[0] + linhas.ToString(), Letras[0] + linhas.ToString()).RowHeight = 17.25;
                        linhas = 18;
                        oworksheet.Rows.get_Range(Letras[0] + linhas.ToString(), Letras[0] + linhas.ToString()).RowHeight = 17.25;
                        for (int _linhas = 19; _linhas < 24; _linhas++)
                            oworksheet.Rows.get_Range(Letras[0] + _linhas.ToString(), Letras[0] + _linhas.ToString()).RowHeight = 16.5;


                        linhas = tot + 2;
                        numcol = 0;
                        BordasGeral(oworksheet.get_Range(Letras[numcol] + (linhas).ToString(), Letras[numcol + 7] + (linhas + 16).ToString()), Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium);
                        linhastr = linhas.ToString();
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = true; ;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Comparativo Gleba x Fazenda";

                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 5] + linhas.ToString()).Interior.ColorIndex = 15;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 5] + linhas.ToString()).Interior.Pattern = Microsoft.Office.Interop.Excel.XlPattern.xlPatternSolid;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 5] + linhas.ToString()).Interior.PatternColorIndex = Microsoft.Office.Interop.Excel.XlColorIndex.xlColorIndexAutomatic;
                        linhas += 1;
                        linhastr = linhas.ToString();
                        numcol = 3;
                        for (int z = Convert.ToInt16(oper) + 1; (z >= 1); z--)
                        {
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = operiodo.AddAnos(-(z - 1)).Inicio.ToString("yyyy");
                            numcol += 1;
                        }
                        int linhaX = linhas;

                        double menor, maior;

                        menor = 999999;
                        maior = -1;
                        linhas += 1;
                        linhastr = linhas.ToString();
                        numcol = 0;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Produtividade Fazenda";
                        BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 2] + linhastr), XlBorderWeight.xlThin);
                        numcol = 3;
                        for (int z = Convert.ToInt16(oper) + 1; (z >= 1); z--)
                        {

                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = true;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.ColorIndex = 11;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = "###0,00";
                            if (menor > Convert.ToDouble(drv["produtiv" + z.ToString()]))
                                menor = Convert.ToDouble(drv["produtiv" + z.ToString()]);
                            if (maior < Convert.ToDouble(drv["produtiv" + z.ToString()]))
                                maior = Convert.ToDouble(drv["produtiv" + z.ToString()]);
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = drv["produtiv" + z.ToString()];
                            BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr), XlBorderWeight.xlThin);
                            numcol += 1;
                        }
                        linhas += 1;
                        linhastr = linhas.ToString();

                        numcol = 0;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = false;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "Produtividade Gleba";
                        BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 2] + linhastr), XlBorderWeight.xlThin);
                        numcol = 3;
                        for (int z = Convert.ToInt16(oper) + 1; (z >= 1); z--)
                        {
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Size = 10;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Font.Bold = true;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = "###0,00";
                            if (menor > gleba_produtiv[z - 1])
                                menor = gleba_produtiv[z - 1];
                            if (maior < gleba_produtiv[z - 1])
                                maior = gleba_produtiv[z - 1];
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = gleba_produtiv[z - 1];
                            BordasGeral(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr), XlBorderWeight.xlThin);
                            numcol += 1;
                        }


                        //   Microsoft.Office.Interop.Excel.ChartObjects MyCharts = oworksheet.ChartObjects(1);
                        //  Microsoft.Office.Interop.Excel.ChartObject MyCharts1;
                        // MyCharts1 = MyCharts.Add(150, 30, 400, 250);
                        Microsoft.Office.Interop.Excel._Chart ochart = (Microsoft.Office.Interop.Excel._Chart)oWorkbook.Charts.Add(Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                        ochart.ChartType = Microsoft.Office.Interop.Excel.XlChartType.xlLineMarkers;
                        numcol = 3;
                        linhas -= 1;
                        linhastr = linhas.ToString();
                        linhas += 1;

                        ochart.SetSourceData(oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol + 2] + linhas.ToString()), Microsoft.Office.Interop.Excel.XlRowCol.xlRows);
                        ochart.ChartArea.Font.Size = 8;
                        ochart.Legend.Position = Microsoft.Office.Interop.Excel.XlLegendPosition.xlLegendPositionBottom;
                        ((Series)ochart.SeriesCollection(1)).Name = "Produtividade Fazenda";
                        ((Series)ochart.SeriesCollection(1)).XValues = oworksheet.get_Range(Letras[numcol] + linhaX.ToString(), Letras[numcol + 2] + linhaX.ToString());
                        ((Series)ochart.SeriesCollection(2)).Name = "Produtividade Gleba";
                        ((Series)ochart.SeriesCollection(1)).XValues = oworksheet.get_Range(Letras[numcol] + linhaX.ToString(), Letras[numcol + 2] + linhaX.ToString());
                        ochart.HasTitle = true;
                        ochart.ChartTitle.Text = "Comparativo Gleba X Fazenda";
                        ochart.ChartTitle.Font.Size = 8;
                        ochart.Location(Microsoft.Office.Interop.Excel.XlChartLocation.xlLocationAsObject, oworksheet.Name);

                        ChartObject ochart_obj = (ChartObject)oworksheet.ChartObjects(1);

                        Axes oAxes = (Axes)ochart_obj.Chart.Axes(Type.Missing, XlAxisGroup.xlPrimary);
                        oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).MinimumScale = 20;
                        oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).MaximumScale = 80;
                        oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).MinorUnit = 2;
                        oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).Crosses = XlAxisCrosses.xlAxisCrossesCustom;
                        oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).CrossesAt = 20;

                        if ((menor < 20) && (menor != 0.00))
                        {
                            oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).MinimumScale = 0;
                            oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).MaximumScale = 60;
                        }

                        ochart_obj.Chart.Legend.Left = 40;
                        // ochart_obj.Chart.Legend.Width = 135;

                        ochart_obj.Left = 06;
                        ochart_obj.Top = 316;
                        ochart_obj.Width = (9.5 * 32.386);//285;    // 32,386 por cm
                        ochart_obj.Height = (65.615 * 5.0);     //60.37 por cm
                        // ochart_obj.Chart.PlotArea.Height = 108;

                        ochart_obj.Chart.PlotArea.Width = (5.55 * 37.11);// 165;
                        ochart_obj.Chart.PlotArea.Left = 36;
                        ochart_obj.Chart.PlotArea.Top = 26.66;   // 1cm = 26.66
                        ochart_obj.Height = (65.615 * 2.5);

                        oAxes.Item(XlAxisType.xlValue, XlAxisGroup.xlPrimary).TickLabels.Font.Size = 5.25;
                        oAxes.Item(XlAxisType.xlCategory, XlAxisGroup.xlPrimary).TickLabels.Font.Size = 5.25;

                    }

                    saveFileDialog1.FileName = "ComparaProd_Setor_" + setor + "_Periodo_" + dtData1.Value.Year.ToString() + "_" + dtData1.Value.Month.ToString() +
                        "_" + dtData2.Value.Year.ToString() + "_" + dtData2.Value.Month.ToString();
                    result = saveFileDialog1.ShowDialog();
                    //result = OpenFileDialog1.ShowDialog();

                    //  this.Refresh();
                    if (result == System.Windows.Forms.DialogResult.OK)
                    {

                        string relatorio = saveFileDialog1.FileName;// 
                        oWorkbook.SaveAs(relatorio, Type.Missing, Type.Missing, Type.Missing, false, false, XlSaveAsAccessMode.xlExclusive,
                          Type.Missing, 0, Type.Missing, Type.Missing, Type.Missing);
                        // oWorkbook.AddToFavorites();
                        //Microsoft.Office.Interop.Excel.Sheets;
                        /*oWorkbook.Close();
                        oWorkbook.Open(relatorio);
                         sheets = oWorkbook.Worksheets;
                      //  Message("Aguarde..Configurando Páginas...");
                          ExcelObj.Visible = false;
                        //        this.Refresh();
                        // ExcelObj.Visible = false;
                        // this.Refresh();
                        try
                        {
                            Microsoft.Office.Interop.Excel._Worksheet oworksheet1;
                            // configure a página
                            for (int i = 1; i <= sheets.Count; i++)
                            {
                                oworksheet1 = (Microsoft.Office.Interop.Excel._Worksheet)sheets[i];
                                // oPage =   oworksheet1.PageSetup;
                                oworksheet1.Activate();
                                
                                oworksheet1.PageSetup.Orientation = XlPageOrientation.xlLandscape;
                                oworksheet1.PageSetup.LeftMargin =  oworksheet1.PageSetup.Application.InchesToPoints(0.78740157480315);
                                oworksheet1.PageSetup.RightMargin = oworksheet1.PageSetup.Application.InchesToPoints(0.196850393700787);
                                oworksheet1.PageSetup.TopMargin =  oworksheet1.PageSetup.Application.InchesToPoints(0.393700787401575);
                                oworksheet1.PageSetup.BottomMargin = oworksheet1.PageSetup.Application.InchesToPoints(0.393700787401575);
                                oworksheet1.PageSetup.HeaderMargin =  oworksheet1.PageSetup.Application.InchesToPoints(0.590551181102362);
                                oworksheet1.PageSetup.FooterMargin = oworksheet1.PageSetup.Application.InchesToPoints(0.590551181102362);
                                
                            }
                        }
                              
                        catch (Exception)
                        {
                            MessageBox.Show("Erro na Configuração de Páginas...");
                        }
                        oWorkbook.SaveAs(relatorio, Type.Missing, Type.Missing, Type.Missing, false, false, XlSaveAsAccessMode.xlExclusive,
                        Type.Missing, 0, Type.Missing, Type.Missing, Type.Missing);
                        */

                    }
                    else
                    {

                        oWorkbook.Close();
                    }
                    // 
                    //   oWorkbook.Save();
                }
                catch (Exception)
                {
                    throw;
                    ///   MessageBox.Show("Erro ao tentar abrir tabela Excel ", "",
                    // MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                    // return;
                }
            }
            finally
            {
                if (ExcelObj != null)
                    ExcelObj.Quit();

                Cursor.Current = Cursors.Default;

            }
            //}
        }

        private void menuItem8_Click(object sender, EventArgs e)
        {
            //Sair
            this.Close();
        }

        private void menuItem_Kilo_Click(object sender, EventArgs e)
        {
           if (menuItem_Arroba.Checked)
                menuItem_Arroba.Checked = false;
           (sender as System.Windows.Forms.MenuItem).Checked = true;
           ooldDATAGRID.ModeleTabelas(dataSet2);
            ooldDATAGRID.AddCustomDataTableStyle();
            Datagrid1.Refresh();
        }

        private void menuItem_Arroba_Click(object sender, EventArgs e)
        {
            if (menuItem_Kilo.Checked)
                menuItem_Kilo.Checked = false;
            (sender as System.Windows.Forms.MenuItem).Checked = true;
            ooldDATAGRID.ModeleTabelas(dataSet2);
            ooldDATAGRID.AddCustomDataTableStyle();
            Datagrid1.Refresh();
        }





    }

    
}
/*private void InformDiretorio() // absoleto
{
    TDataControlReduzido odatacontrol;
    OleDbDataReader leitor;



    odatacontrol = new TDataControlReduzido();
    leitor = TDataControlReduzido.Get_Diretorios("");
    while (leitor.Read() == true)
    {
        if (leitor["SISTEMA"].ToString().Trim() == "PATRIMONIO")
            Path_Campo = leitor["CAMINHO"].ToString().Trim();
        if (leitor["SISTEMA"].ToString().Trim() == "TRABALHO")
            Path_Trabalho = leitor["CAMINHO"].ToString().Trim();
    }
    leitor.Close();

}

private void GraveDiretorio()
{
    //TDataControlReduzido odatacontrol;
    //OleDbDataReader leitor;
    TDiretorio[] odiretorio = new TDiretorio[2];


    odiretorio[0] = new TDiretorio();
    odiretorio[0].Sistema = "TRABALHO";
    odiretorio[0].Caminho = Path_Trabalho;
    odiretorio[1] = new TDiretorio();
    odiretorio[1].Sistema = "PATRIMONIO";
    odiretorio[1].Caminho = Path_Campo;
            
    foreach (TDiretorio dir in odiretorio)
        if (dir.Sistema != null) dir.Update();

}
    
*/

