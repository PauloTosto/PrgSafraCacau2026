using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
//using ClassConexao;


namespace ClassFiltroEdite
{
    //passos do montegrid
    public class ptDataGridView : DataGridView
    {
        private Boolean pegou_scroll;
        public ScrollBar ptHorizontalScrollBar()
        {
            return this.HorizontalScrollBar;
        }
        public ptDataGridView() : base()
        {

            pegou_scroll = false;
        }
        public Boolean pegou
        {
            get
            {
                return pegou_scroll;
            }
            set
            {
                pegou_scroll = value;
            }

        }
    }



    public class Campo
    {
        public string titulo;
        public string cabecalho;
        public string format;
        public string nulltext;
        public int tamanho;
        public Boolean soma;
        public double total;
        public double totalgeral;
        public Campo(string otitulo, string ocabecalho, int otamanho, string oformat, bool osoma, double ototal, String onulltext)
        {
            titulo = otitulo;
            cabecalho = ocabecalho;
            soma = osoma;
            tamanho = otamanho;
            total = ototal;
            totalgeral = 0.00;
            format = oformat;
            nulltext = onulltext;
        }
        public Campo(string otitulo)
        {
            titulo = otitulo;
            cabecalho = "";
            soma = false;
            tamanho = 0;
            total = 0.00;
            totalgeral = 0.00;
            format = "";
            nulltext = "";
        }
    }


    public class MonteGrid
    {
        public List<Campo> LinhasCampo;
     //   public DataGrid oDataGrid;
        public DataGridView oDataGridView;
       // public System.Windows.Forms.StatusBar sbTotal;
        public System.Windows.Forms.Panel pn_sbTotal;
       // public System.Windows.Forms.StatusBar sbTotalGeral;
       // public System.Windows.Forms.StatusBar sbTotalExtra;
        // acrescido nesta versão o mais moderno strip
        public System.Windows.Forms.StatusStrip ssTotal;
        public System.Windows.Forms.StatusStrip ssTotalGeral;
        public System.Windows.Forms.StatusStrip ssTotalExtra;
        public string TituloExcel = "";
        public bool modeloAlternativo = false;

        public int LinhasMinimas = 3;
        private Char[] Letras = new Char[21] {'A','B','C','D','E','F','G','H','I','J','K',
                                  'L','M','N','O','P','Q','R','S','T','U'};



        public string tituloExcel = "";
        public event EventHandler<TotalizaEventArgs> Totalizando;
        private Boolean adicioneEventHandle;
        private CultureInfo cultura = CultureInfo.CreateSpecificCulture("pt-BR");
        public Dictionary<string, object> dictCampoTotal;
        protected virtual void OnTotaliza(TotalizaEventArgs e)
        {
            EventHandler<TotalizaEventArgs> handler = Totalizando;
            if (handler != null)
            {
                handler(this, e);
            }
        }


        static public string Reformate(string campo)
        {
            string resultado = "";
            for (int i = 0; i < campo.Length; i++)
            {
                //char ochar = Convert.ToChar(campo.Substring(i,1));
                if (campo.Substring(i, 1) == ".")
                {
                    resultado += ",";
                    continue;
                }
                if (campo.Substring(i, 1) == ",")
                {
                    resultado += ".";
                    continue;
                }

                resultado += campo.Substring(i, 1);
            }

            return resultado;

        }



        public MonteGrid()
        {
            LinhasCampo = new List<Campo>();
            adicioneEventHandle = false;
        }
        public void Add(string otitulo)  // para ficar compativel com TArmeEdicao
        {
            LinhasCampo.Add(new Campo(otitulo));
        }
        public void AddValores(string otitulo, string ocabecalho, int otamanho, string oformat, bool osoma, double ototal, string onulltext)
        {
            LinhasCampo.Add(new Campo(otitulo, ocabecalho, otamanho, oformat, osoma, ototal, onulltext));
        }

        public void Clear() //para ficar +- compativel com TarmeEdicao (delphi 7)
        {
            LinhasCampo.Clear();
        }


        public void ConfigureDBGridView_2018()
        {
            string odatamember = "";
            DataSet odataset = null;
            DataView odataview = null;
            if (oDataGridView == null) return;
            if (oDataGridView.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataSet)
                {
                    odataset = (DataSet)((BindingSource)oDataGridView.DataSource).DataSource;
                    odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                    if (odatamember == "")
                        odatamember = oDataGridView.DataMember;

                }
                else
                {
                    if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    {
                        odataview = (DataView)((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = odataview.Table.TableName;
                    }
                    else
                        if (((BindingSource)oDataGridView.DataSource).DataSource is BindingSource)
                    {
                        //  odataset = ((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                    }
                    else
                        if (((BindingSource)oDataGridView.DataSource).DataSource is DataTable)
                    {
                        odatamember = ((DataTable)((BindingSource)oDataGridView.DataSource).DataSource).TableName;
                        odataset = ((DataTable)((BindingSource)oDataGridView.DataSource).DataSource).DataSet;
                    }
                }
            }
            else
            {
                odataset = (DataSet)oDataGridView.DataSource;
                odatamember = oDataGridView.DataMember;
            }
            if (odatamember == "") return;

            oDataGridView.Columns.Clear();

            oDataGridView.AutoGenerateColumns = false;
            //    DataGridViewTextBoxColumn oTextCol;

            //int altura_Grid = 0; 
            // Set the column header style.
            DataGridViewCellStyle columnHeaderStyle = new DataGridViewCellStyle();
            columnHeaderStyle = oDataGridView.ColumnHeadersDefaultCellStyle.Clone();
            columnHeaderStyle.BackColor = Color.Beige;
            columnHeaderStyle.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Italic);
            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            oDataGridView.ColumnHeadersDefaultCellStyle = columnHeaderStyle;


            DataGridViewTextBoxColumn oTextCol;
            for (int i = 0; i < LinhasCampo.Count; i++)
            {
                oTextCol = new DataGridViewTextBoxColumn();
                oTextCol.DataPropertyName = LinhasCampo[i].titulo;
                DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
                cellStyle = oTextCol.DefaultCellStyle.Clone();
                cellStyle.WrapMode = DataGridViewTriState.True;
                cellStyle.NullValue = LinhasCampo[i].nulltext;
                cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                oTextCol.HeaderText = LinhasCampo[i].cabecalho;
                if (LinhasCampo[i].tamanho > 0)
                    oTextCol.Width = LinhasCampo[i].tamanho * Convert.ToInt16(oDataGridView.Font.Size);

                if (LinhasCampo[i].format != "")
                {
                    int tam = LinhasCampo[i].format.Length * Convert.ToInt16(oDataGridView.Font.Size);
                    oTextCol.Width = tam;
                    cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    cellStyle.Format = LinhasCampo[i].format;
                }
                oTextCol.DefaultCellStyle = cellStyle;


                int numcol = oDataGridView.Columns.Add(oTextCol);
                oDataGridView.Columns[numcol].Name = LinhasCampo[i].titulo;



            }
            //if (ocorrenciasdecolunas > 0)
            //  oDataGridView.ColumnHeadersHeight = oDataGridView.ColumnHeadersHeight + tamorigcoluna;
            oDataGridView.CellFormatting += new DataGridViewCellFormattingEventHandler(oDataGridView_CellFormatting);
            


        }



        public void ConfigureDBGridView()
        {
            ConfigureDBGridView_2018();
            return;
            string odatamember = "";
            DataSet odataset = null;
            DataView odataview = null;
            dictCampoTotal = new Dictionary<string, object>();
            if (oDataGridView == null) return;
            if (modeloAlternativo)
            {
                ConfigureDBGridViewAlternativo();
                return;
            }
            if (oDataGridView.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataSet)
                {
                    odataset = (DataSet)((BindingSource)oDataGridView.DataSource).DataSource;
                    odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                }
                else
                {
                    if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    {
                        odataview = (DataView)((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = odataview.Table.TableName;
                    }
                    else
                        if (((BindingSource)oDataGridView.DataSource).DataSource is BindingSource)
                    {
                        //  odataset = ((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                    }
                    else
                        if (((BindingSource)oDataGridView.DataSource).DataSource is DataTable)
                    {
                        odatamember = ((DataTable)((BindingSource)oDataGridView.DataSource).DataSource).TableName;
                        odataset = ((DataTable)((BindingSource)oDataGridView.DataSource).DataSource).DataSet;
                    }
                }
            }
            else
            {
                odataset = (DataSet)oDataGridView.DataSource;
                odatamember = oDataGridView.DataMember;
            }
           // if (odatamember == "") return;

            DataView otable = null;
            try
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataTable)
                    otable = (((BindingSource)oDataGridView.DataSource).DataSource as DataTable).AsDataView();
                else if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    otable = ((BindingSource)oDataGridView.DataSource).DataSource as DataView;

            }
            catch (Exception)
            {

            }


            

            oDataGridView.Columns.Clear();

            // alterando padrões automáticos do DataGridView
            oDataGridView.AutoGenerateColumns = false;
            oDataGridView.RowHeadersWidth = 30;
            oDataGridView.ReadOnly = true;
            oDataGridView.AllowUserToAddRows = false;
            oDataGridView.AllowUserToDeleteRows = false;
            oDataGridView.StandardTab = true;


            oDataGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;

            DataGridViewTextBoxColumn oTextCol;
            DataGridViewCheckBoxColumn oBoolCol;

            // Set the column header style.
            DataGridViewCellStyle columnHeaderStyle = new DataGridViewCellStyle();

            columnHeaderStyle.BackColor = Color.Beige;

            columnHeaderStyle.Font = new Font("Microsoft Sans Serif", 7, FontStyle.Italic);
            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            oDataGridView.ColumnHeadersDefaultCellStyle = columnHeaderStyle;


            foreach (Campo ocampo in LinhasCampo)
            {

                Type tipo = null;
                if (otable != null)
                {
                    if (otable.Table.Columns.Contains(ocampo.titulo))
                    { tipo = otable.Table.Columns[ocampo.titulo].DataType; }
                }
                if (tipo == Type.GetType("System.Boolean"))
                {
                    oBoolCol = new DataGridViewCheckBoxColumn();
                    oBoolCol.DataPropertyName = ocampo.titulo;
                    DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
                    oBoolCol.HeaderText = ocampo.cabecalho;
                    cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    if (ocampo.tamanho > 0)
                        oBoolCol.Width = ocampo.tamanho * Convert.ToInt16(oDataGridView.Font.Size);
                    if (ocampo.format != "")
                    {
                        cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        cellStyle.Format = ocampo.format;
                    }

                    cellStyle.NullValue = ocampo.nulltext;

                    oBoolCol.DefaultCellStyle = cellStyle;
                    int numcol = oDataGridView.Columns.Add(oBoolCol);
                    oDataGridView.Columns[numcol].Name = ocampo.titulo;
                }
                
                else
                {
                    oTextCol = new DataGridViewTextBoxColumn();
                    oTextCol.DataPropertyName = ocampo.titulo;
                    DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();

                    oTextCol.HeaderText = ocampo.cabecalho;
                    cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    if (ocampo.tamanho > 0)
                        oTextCol.Width = ocampo.tamanho * Convert.ToInt16(oDataGridView.Font.Size);
                    if (ocampo.format != "")
                    {
                        cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        cellStyle.Format = ocampo.format;
                    }

                    cellStyle.NullValue = ocampo.nulltext;

                    oTextCol.DefaultCellStyle = cellStyle;
                    int numcol = oDataGridView.Columns.Add(oTextCol);
                    oDataGridView.Columns[numcol].Name = ocampo.titulo;
                }

            }





       //     oDataGridView.Height = oDataGridView.ColumnHeadersHeight + (oDataGridView.RowTemplate.Height * LinhasMinimas) + oDataGridView.HorizontalScrollingOffset;

            oDataGridView.CellFormatting += new DataGridViewCellFormattingEventHandler(oDataGridView_CellFormatting);
            ConfigureTotalizadores();
        }

        private void ConfigureTotalizadores()
        {
         /*   if (sbTotal != null)
            {
                if (sbTotal.Parent is ScrollableControl)
                { // force Autoscrool
                    if (!(((ScrollableControl)sbTotal.Parent).AutoScroll))
                        ((ScrollableControl)sbTotal.Parent).AutoScroll = true;
                }
                sbTotal.Width = 0; //14;
                sbTotal.Panels.Clear();
                sbTotal.ShowPanels = true;
                int fim = oDataGridView.DisplayedColumnCount(true);
                int inicio = 0;
                int cabecaLinhasTam = oDataGridView.RowHeadersWidth;
                try
                {
                    if (oDataGridView.IsAccessible == true)
                    {
                        inicio = oDataGridView.FirstDisplayedCell.ColumnIndex;
                        // cabecaLinhasTam = 0;
                    }
                }
                catch { inicio = 0; }

                if ((sbTotal.Parent is ScrollableControl) && (((ScrollableControl)sbTotal.Parent).AutoScroll))
                {
                    fim = oDataGridView.ColumnCount;
                    for (int i = inicio; i < fim; i++)
                    {
                        sbTotal.Panels.Add("");
                        sbTotal.Panels[i].AutoSize = StatusBarPanelAutoSize.None;
                        //if oDataGridView.DisplayedColumnCount
                        sbTotal.Panels[i].Width = oDataGridView.Columns[i].Width;// oDataGridView.Columns[i].Width;

                        sbTotal.Width = sbTotal.Width + oDataGridView.Columns[i].Width;
                        if (LinhasCampo[i].soma)
                        {
                            sbTotal.Panels[sbTotal.Panels.Count - 1].BorderStyle = StatusBarPanelBorderStyle.Raised;// pbLowered;
                            sbTotal.Panels[sbTotal.Panels.Count - 1].Style = StatusBarPanelStyle.Text;
                            sbTotal.Panels[sbTotal.Panels.Count - 1].Alignment = HorizontalAlignment.Right;
                        }
                    }
                    sbTotal.Top = oDataGridView.Top + oDataGridView.Height + 2;
                    if (oDataGridView.GetColumnDisplayRectangle(0, true).Left == 0)
                    {
                        sbTotal.Left = oDataGridView.Left + cabecaLinhasTam;
                    }
                    else
                        sbTotal.Left = oDataGridView.Left + oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                }
                else
                {
                    for (int i = inicio; i < fim; i++)
                    {
                        sbTotal.Panels.Add("");
                        sbTotal.Panels[i].AutoSize = StatusBarPanelAutoSize.None;
                        //if oDataGridView.DisplayedColumnCount
                        sbTotal.Panels[i].Width = oDataGridView.GetColumnDisplayRectangle(i, true).Width <
                                sbTotal.Panels[i].Width ? sbTotal.Panels[i].Width : oDataGridView.GetColumnDisplayRectangle(i, true).Width;

                        sbTotal.Width = sbTotal.Width + oDataGridView.GetColumnDisplayRectangle(i, true).Width;
                        if (LinhasCampo[i].soma)
                        {
                            sbTotal.Panels[sbTotal.Panels.Count - 1].BorderStyle = StatusBarPanelBorderStyle.Raised;// pbLowered;
                            sbTotal.Panels[sbTotal.Panels.Count - 1].Style = StatusBarPanelStyle.Text;
                            sbTotal.Panels[sbTotal.Panels.Count - 1].Alignment = HorizontalAlignment.Right;
                        }
                    }
                    sbTotal.Top = oDataGridView.Top + oDataGridView.Height + 2;

                    if (oDataGridView.GetColumnDisplayRectangle(0, true).Left == 0)
                    {
                        sbTotal.Left = oDataGridView.Left + cabecaLinhasTam;
                    }
                    else
                        sbTotal.Left = oDataGridView.Left + oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                }
                //   sbTotal.Left = oDataGridView.Left;
            }
            if (sbTotalGeral != null)
            {
                sbTotalGeral.Width = 0; //14;
                sbTotalGeral.Panels.Clear();
                sbTotalGeral.ShowPanels = true;
                for (int i = 0; i < sbTotal.Panels.Count; i++)
                {
                    sbTotalGeral.Panels.Add("");
                    sbTotalGeral.Panels[i].AutoSize = StatusBarPanelAutoSize.None;
                    sbTotalGeral.Panels[i].Width = sbTotal.Panels[i].Width;
                    sbTotalGeral.Width = sbTotal.Width;// +oDataGridView.Columns[i].Width;//DBGrid.Columns[i].Width;
                    if (LinhasCampo[i].soma)
                    {
                        sbTotalGeral.Panels[sbTotalGeral.Panels.Count - 1].BorderStyle = StatusBarPanelBorderStyle.Raised;// pbLowered;
                        sbTotalGeral.Panels[sbTotalGeral.Panels.Count - 1].Style = StatusBarPanelStyle.Text;
                        sbTotalGeral.Panels[sbTotalGeral.Panels.Count - 1].Alignment = HorizontalAlignment.Right;
                    }
                }
                sbTotalGeral.Top = sbTotal.Top + sbTotal.Height + 4; //oDataGridView.Top + oDataGridView.Height + 2;
                sbTotalGeral.Left = sbTotal.Left;
            }
            // posiciona default (top e left)
            if (sbTotalExtra != null)
            {

                if (sbTotalGeral != null)
                {
                    sbTotalExtra.Top = sbTotalGeral.Top + sbTotalGeral.Height + 4;
                    sbTotalExtra.Left = sbTotalGeral.Left;
                }
                else
                    if (sbTotal != null)
                {
                    sbTotalExtra.Top = sbTotal.Top + sbTotal.Height + 4;
                    sbTotalExtra.Left = sbTotal.Left;
                }
                else
                {
                    sbTotalExtra.Top = oDataGridView.Top + oDataGridView.Height + 2;
                    sbTotalExtra.Left = oDataGridView.Left + oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                }
            }
         */
            // NOVO STRIP
            if (ssTotal != null)
            {
                ssTotal.Items.Clear();
                ssTotal.Dock = DockStyle.None;
                ssTotal.SizingGrip = false;
                ssTotal.Width = 0;    //0; //14;
                ssTotal.AutoSize = false;
                int fim = oDataGridView.DisplayedColumnCount(true);
                fim = oDataGridView.ColumnCount;
                int index = 0;
                try
                {
                    if (oDataGridView.IsAccessible == true)
                        index = oDataGridView.FirstDisplayedCell.ColumnIndex;
                }
                catch { index = 0; }
                for (int i = index; i < fim; i++)
                {

                    ssTotal.Items.Add(new System.Windows.Forms.ToolStripStatusLabel());
                    ssTotal.Items[ssTotal.Items.Count - 1].DisplayStyle = ToolStripItemDisplayStyle.Text;
                    ssTotal.Items[ssTotal.Items.Count - 1].Text = "";

                    ssTotal.Items[ssTotal.Items.Count - 1].AutoSize = false;

                    ssTotal.Items[ssTotal.Items.Count - 1].Width = oDataGridView.Columns[i].Width;

                    ssTotal.Width = ssTotal.Width + oDataGridView.Columns[i].Width + 2;
                    if (LinhasCampo[i].soma)
                    {
                        ssTotal.Items[ssTotal.Items.Count - 1].Alignment = ToolStripItemAlignment.Right;
                        ssTotal.Items[ssTotal.Items.Count - 1].TextAlign = ContentAlignment.MiddleRight;
                    }
                }
                ssTotal.Top = 0;//  oDataGridView.Top + oDataGridView.Height + 2;
                ssTotal.Left = ssTotal.Left + oDataGridView.GetColumnDisplayRectangle(0, true).Left + 6;
                ssTotal.Left = ssTotal.Left + (ssTotal.Parent != null ? ssTotal.Parent.Left : 0 ) ;
            }

            if (ssTotalExtra != null)
            {

                if (ssTotalGeral != null)
                {
                    ssTotalExtra.Top = ssTotalGeral.Top + ssTotalGeral.Height + 4;
                    ssTotalExtra.Left = ssTotalGeral.Left;
                }
                else
                    if (ssTotal != null)
                {
                    ssTotalExtra.Top = ssTotal.Top + ssTotal.Height + 4;
                    ssTotalExtra.Left = ssTotal.Left;
                }
                else
                {
                    ssTotalExtra.Top = oDataGridView.Top + oDataGridView.Height + 2;
                    ssTotalExtra.Left = oDataGridView.Left + oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                }
            }
        }


        public void ConfigureDBGridViewAlternativo()
        {
            string odatamember = "";
            if (oDataGridView == null) return;
           
            if (oDataGridView.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is Enumerable)
                {

                    odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                    if (odatamember == "")
                        odatamember = oDataGridView.DataMember;

                }
            }
            oDataGridView.Parent.Visible = true;
            oDataGridView.Columns.Clear();

            oDataGridView.Parent.BackColor = SystemColors.ActiveBorder;

            
            oDataGridView.Enter -= new System.EventHandler(this.Padrao_Enter);
            oDataGridView.Leave -= new System.EventHandler(this.Padrao_Leave);
            oDataGridView.Enter += new System.EventHandler(this.Padrao_Enter);
            oDataGridView.Leave += new System.EventHandler(this.Padrao_Leave);


            oDataGridView.BorderStyle = BorderStyle.None;
            oDataGridView.BackgroundColor = SystemColors.ControlLight;
            oDataGridView.AutoGenerateColumns = false;


            //  Estilo dos Cabeçalhos
            DataGridViewCellStyle columnHeaderStyle = new DataGridViewCellStyle();
            columnHeaderStyle = oDataGridView.ColumnHeadersDefaultCellStyle.Clone();

            columnHeaderStyle.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Italic);
            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.WrapMode = DataGridViewTriState.False;
            oDataGridView.ColumnHeadersDefaultCellStyle = columnHeaderStyle;




            // do indicador de Linhas
            DataGridViewCellStyle rowHeaderStyle = new DataGridViewCellStyle();
            rowHeaderStyle = oDataGridView.RowHeadersDefaultCellStyle.Clone();
            rowHeaderStyle.BackColor = Color.Beige;
            rowHeaderStyle.SelectionForeColor = Color.AliceBlue;
            oDataGridView.RowHeadersDefaultCellStyle = rowHeaderStyle;
            oDataGridView.RowHeadersWidth = 26;


            DataGridViewTextBoxColumn oTextCol;
            int tamDatagridView;
            tamDatagridView = oDataGridView.RowHeadersWidth + oDataGridView.Margin.Horizontal;

            DataView otable = null;
            try
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataTable)
                    otable = (((BindingSource)oDataGridView.DataSource).DataSource as DataTable).AsDataView();
                else if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    otable = ((BindingSource)oDataGridView.DataSource).DataSource as DataView;

            }
            catch (Exception) {
            
            }

            foreach (Campo ocampo in LinhasCampo)
            {
                oTextCol = new DataGridViewTextBoxColumn();
                oTextCol.DataPropertyName = ocampo.titulo;
                // estidlo desta célula
                DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
                cellStyle = oTextCol.DefaultCellStyle.Clone();
                DataGridViewCellStyle headerCellStyle = new DataGridViewCellStyle();
                headerCellStyle = columnHeaderStyle.Clone();


                cellStyle.WrapMode = DataGridViewTriState.False;
                cellStyle.NullValue = ocampo.nulltext;
                cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                Type tipo = null;
                if (otable != null)
                {
                    if (otable.Table.Columns.Contains(ocampo.titulo))
                    { tipo = otable.Table.Columns[ocampo.titulo].DataType; }
                }

                oTextCol.HeaderText = ocampo.cabecalho;
                if (oTextCol.HeaderText.Length > ocampo.tamanho)
                    oTextCol.Width = oTextCol.HeaderText.Length * Convert.ToInt16(oDataGridView.Font.Size);
                else
                    oTextCol.Width = ocampo.tamanho * Convert.ToInt16(oDataGridView.Font.Size);
                if (tipo != null)
                {
                    if ((tipo != Type.GetType("System.String")) && (tipo != Type.GetType("System.Boolean")) && (tipo != Type.GetType("System.DateTime")))
                    {
                        int tam = (ocampo.format.Length > 0 ? ocampo.format.Length : 5) * Convert.ToInt16(oDataGridView.Font.Size);
                        if (tam > oTextCol.Width)
                            oTextCol.Width = tam;
                        cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        cellStyle.Format = ocampo.format;
                        headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if ((tipo == Type.GetType("System.DateTime")) && (ocampo.format != ""))
                    {
                        int tam = ocampo.format.Length * Convert.ToInt16(oDataGridView.Font.Size);
                        if (tam > oTextCol.Width)
                            oTextCol.Width = tam;
                        cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        cellStyle.Format = ocampo.format;
                    }
                }
                else
                {
                    if (ocampo.format != "")
                    {
                        int tam = ocampo.format.Length * Convert.ToInt16(oDataGridView.Font.Size);
                        if (tam > oTextCol.Width)
                            oTextCol.Width = tam;
                        cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        cellStyle.Format = ocampo.format;
                    }
                }
                oTextCol.DefaultCellStyle = cellStyle;
                oTextCol.HeaderCell.Style = headerCellStyle;

                int numcol = oDataGridView.Columns.Add(oTextCol);
                oDataGridView.Columns[numcol].Name = ocampo.titulo;
                oDataGridView.Columns[numcol].SortMode = DataGridViewColumnSortMode.Automatic;
                tamDatagridView = tamDatagridView + oDataGridView.Columns[numcol].Width
                    + oDataGridView.Columns[numcol].DividerWidth;
            }

            if ((oDataGridView.ScrollBars == ScrollBars.Both) ||
              (oDataGridView.ScrollBars == ScrollBars.Vertical))
            {
                // espaço do scroolBar vertical
                tamDatagridView = tamDatagridView + 16;
            }

            oDataGridView.Width = tamDatagridView; //+ oDataGridView.Columns[0].DividerWidth; ;

            oDataGridView.Height = oDataGridView.ColumnHeadersHeight + (oDataGridView.RowTemplate.Height * LinhasMinimas) + oDataGridView.HorizontalScrollingOffset;

            oDataGridView.Parent.Width = oDataGridView.Width + 20;
            oDataGridView.Left = 10;

            Label titulo = null;
            foreach (Control control in oDataGridView.Parent.Controls)
            {
                if (control is Label)
                {
                    titulo = (control as Label);
                    break;
                }
            }
            ConfigureTotalizadores();
        }


        // FOCUS ENTER x FOCUS LEAVE
        private void Padrao_Enter(object sender, EventArgs e)
        {
            (sender as DataGridView).RowsDefaultCellStyle.BackColor = Color.AliceBlue;
            (sender as DataGridView).RowHeadersDefaultCellStyle.BackColor = Color.AliceBlue;

        }

        private void Padrao_Leave(object sender, EventArgs e)
        {
            (sender as DataGridView).RowsDefaultCellStyle.BackColor = Color.White;
            (sender as DataGridView).RowHeadersDefaultCellStyle.BackColor = Color.White;

        }











        public void FuncaoSoma() //bool geral
        {
            List<Campo> somecampos = new List<Campo>();
            foreach (Campo ocampo in LinhasCampo)
            {
                if (!ocampo.soma) continue;

                ocampo.total = 0;
                somecampos.Add(ocampo);
            }
            dictCampoTotal.Clear();
            // caso da tabela vazia
            DataView otable;
            try
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                {
                    otable = ((BindingSource)oDataGridView.DataSource).DataSource as DataView;
                }
                else if (((BindingSource)oDataGridView.DataSource).DataSource is DataTable)
                {
                    otable = (((BindingSource)oDataGridView.DataSource).DataSource as DataTable).AsDataView();
                }
                else return;

                if (otable.Table.Rows.Count == 0) return;


            }
            catch (Exception)
            {

                return;
            }

            //

            foreach (DataRowView orow in otable)
            {
                foreach (Campo ocampo in somecampos)
                {
                    if (!otable.Table.Columns.Contains(ocampo.titulo)) continue;
                    if (orow.Row.IsNull(ocampo.titulo)) continue;
                    { ocampo.total = ocampo.total + Convert.ToDouble(orow[ocampo.titulo]); }

                }
            }
            foreach (Campo ocampo in somecampos)
            {
                if (!otable.Table.Columns.Contains(ocampo.titulo)) continue;
                dictCampoTotal.Add(ocampo.titulo, ocampo.total);

            }




        }
        //padrao para superar display data = 30/12/1899
        void oDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (((DataGridView)sender).Columns[e.ColumnIndex].ValueType == Type.GetType("System.DateTime"))
            {
                try
                {
                    String stringValue;
                    try
                    {
                        if (e.Value == null)
                        {
                            e.Value = "";
                            stringValue = "";
                        }
                        else
                            stringValue = ((DateTime)e.Value).ToString("d", this.cultura);// as string;
                    }
                    catch
                    {
                        e.Value = "";
                        stringValue = "";
                    }
                    if (stringValue == "30/12/1899")
                    {
                        e.Value = "";
                        stringValue = "";
                    }
                    DataGridViewCell cell = ((DataGridView)sender)[e.ColumnIndex, e.RowIndex];
                    cell.ToolTipText = stringValue;
                }
                catch
                {
                    throw;
                }
            }
        }

        /*public void EncontraTotais()
        {
            if (oDataGrid == null) return;
            string odatamember = "";
            DataSet odataset = null;
            DataView odataview = null;
            if (oDataGrid == null) return;
            if (oDataGrid.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGrid.DataSource).DataSource is DataSet)
                {
                    odataset = (DataSet)((BindingSource)oDataGrid.DataSource).DataSource;
                    odatamember = ((BindingSource)oDataGrid.DataSource).DataMember;
                }
                else
                {
                    if (((BindingSource)oDataGrid.DataSource).DataSource is DataView)
                    {
                        odataview = (DataView)((BindingSource)oDataGrid.DataSource).DataSource;
                        odatamember = odataview.Table.TableName;
                    }
                }
            }
            else
            {
                odataset = (DataSet)oDataGrid.DataSource;
                odatamember = oDataGrid.DataMember;
            }


            if (odatamember == "") return;
            for (int i = 0; i < LinhasCampo.Count; i++)
            {
                if (LinhasCampo[i].soma)
                {
                    if (odataset != null)
                    {
                        System.Nullable<decimal> total1 =
                  (from valor1 in odataset.Tables[odatamember].AsEnumerable()
                   select valor1.Field<decimal>(LinhasCampo[i].titulo)).Sum();
                        LinhasCampo[i].total = Convert.ToDouble(total1);
                    }
                    else
                    {
                        System.Nullable<decimal> total1 =
                  (from valor1 in odataview.Table.AsEnumerable()
                   select valor1.Field<decimal>(LinhasCampo[i].titulo)).Sum();
                        LinhasCampo[i].total = Convert.ToDouble(total1);
                    }
                }
            }
        }*/
        public void EncontraTotaisView()
        {
            if (oDataGridView == null) return;
            string odatamember = "";
            DataSet odataset = null;
            DataView odataview = null;
            if (oDataGridView == null) return;
            if (oDataGridView.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataSet)
                {
                    odataset = (DataSet)((BindingSource)oDataGridView.DataSource).DataSource;
                    odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                }
                else
                {
                    if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    {
                        odataview = (DataView)((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = odataview.Table.TableName;
                    }
                }
            }
            else
            {
                if (oDataGridView.DataSource is DataSet)
                {

                    odataset = (DataSet)oDataGridView.DataSource;
                    odatamember = oDataGridView.DataMember;
                }
                else
                    if (oDataGridView.DataSource is DataTable)
                {

                    odataview = (DataView)((DataTable)oDataGridView.DataSource).DefaultView;
                    odatamember = odataview.Table.TableName;
                }

            }


            if (odatamember == "") return;
            for (int i = 0; i < LinhasCampo.Count; i++)
            {
                if (LinhasCampo[i].soma)
                {
                    if (odataset != null)
                    {
                        System.Nullable<decimal> total1 =
                  (from valor1 in odataset.Tables[odatamember].AsEnumerable()
                   select valor1.Field<decimal>(LinhasCampo[i].titulo)).Sum();
                        LinhasCampo[i].total = Convert.ToDouble(total1);

                    }
                    else
                    {
                        System.Nullable<decimal> total1 =
                  (from valor1 in odataview.Table.AsEnumerable()
                   where (valor1.Field<Nullable<Decimal>>(LinhasCampo[i].titulo) != null)
                   select valor1.Field<decimal>(LinhasCampo[i].titulo)).Sum();
                        LinhasCampo[i].total = Convert.ToDouble(total1);
                        /*try
                        {
                            OnTotaliza(new TotalizaEventArgs(odataview.Table));
                        }
                        catch (Exception)
                        {
                            throw;
                        }*/
                    }



                }
            }
            if (odataset != null)
            {
                try
                {
                    OnTotaliza(new TotalizaEventArgs(odataset.Tables[odatamember]));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                try
                {
                    OnTotaliza(new TotalizaEventArgs(odataview.Table));
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }
        public void TamanhoIdealDataGridView()
        {
            this.oDataGridView.Dock = DockStyle.None;
            int tamIdeal = this.oDataGridView.ColumnHeadersHeight + this.oDataGridView.Margin.Top + this.oDataGridView.Margin.Bottom;
            int largIdeal = this.oDataGridView.RowHeadersWidth + this.oDataGridView.Margin.Left + this.oDataGridView.Margin.Right;
            foreach (DataGridViewRow orow in this.oDataGridView.Rows)
            {
                tamIdeal = tamIdeal + orow.Height;
                
            }
            foreach (DataGridViewColumn ocol in this.oDataGridView.Columns)
            {
                largIdeal = largIdeal + ocol.Width;

            }
            //int desde = this.oDataGridView.AutoScrollOffset.X;
            this.oDataGridView.Height = tamIdeal+15;
            if  ((this.oDataGridView.Parent as Control).Height < oDataGridView.Height)
            {
                this.oDataGridView.Height = (this.oDataGridView.Parent as Control).Height - 22;
            }
            this.oDataGridView.Width = largIdeal+15;
        }
        public void ColocaTotais()
        {
           // this.oDataGridView.Refresh();
            TamanhoIdealDataGridView();
           // this.oDataGridView.Refresh();

            if (ssTotal == null) return;
            ssTotal.Items.Clear();
            List<Campo> somecampos = new List<Campo>();
            foreach (Campo ocampo in LinhasCampo)
            {
                if (!ocampo.soma) continue;
                somecampos.Add(ocampo);
            }
            if (somecampos.Count() ==  0)
            {
                ssTotal.Visible = false;
                return;
            }
            ssTotal.Top = this.oDataGridView.Top + this.oDataGridView.Height + 1;
            ssTotal.Visible = true;
            ssTotal.Dock = DockStyle.None;
            ssTotal.SizingGrip = false;
            ssTotal.Width = 0;    //0; //14;
            ssTotal.AutoSize = false;
            // ssTotal.Top = ssTotal.Parent.Top + ;    //  oDataGridView.Top + oDataGridView.Height + 2;
            ssTotal.Left = this.oDataGridView.Left + this.oDataGridView.RowHeadersWidth;
            ssTotal.Height = 33;
            ssTotal.GripStyle = ToolStripGripStyle.Visible;

            // ssTotal.Left = ssTotal.Left + ssTotal.Parent.Left;
            // o CAMPO VAZIO DE AFASTAMENTO
            /* ssTotal.Items.Add(new System.Windows.Forms.ToolStripStatusLabel());
             ssTotal.Items[ssTotal.Items.Count - 1].DisplayStyle = ToolStripItemDisplayStyle.Text;
             ssTotal.Items[ssTotal.Items.Count - 1].AutoSize = false;
             ssTotal.Items[ssTotal.Items.Count - 1].Width = this.oDataGridView.RowHeadersWidth;
             ssTotal.Items[ssTotal.Items.Count - 1].Height = 29;
             ssTotal.Items[ssTotal.Items.Count - 1].Text = "";
            */

            ssTotal.Width = 0;// ssTotal.Left + ssTotal.Width;//  + ssTotal.Items[ssTotal.Items.Count - 1].Width;
           // ssTotal.Items.Add(new System.Windows.Forms.ToolStripSeparator());
           // ssTotal.Width = ssTotal.Width + ssTotal.Items[ssTotal.Items.Count - 1].Width;
            
            foreach (Campo ocampo in LinhasCampo)
            {
                try
                {
                    var column = this.oDataGridView.Columns[ocampo.titulo];

                    ssTotal.Items.Add(new System.Windows.Forms.ToolStripStatusLabel());
                    ssTotal.Items[ssTotal.Items.Count - 1].DisplayStyle = ToolStripItemDisplayStyle.Text;
                    ssTotal.Items[ssTotal.Items.Count - 1].AutoSize = false;
                    ssTotal.Items[ssTotal.Items.Count - 1].Width = column.Width;
                    ssTotal.Items[ssTotal.Items.Count - 1].Height = 29;
                    ssTotal.Items[ssTotal.Items.Count - 1].TextAlign = ContentAlignment.MiddleRight;

                    ToolStripStatusLabel ostrip = (ToolStripStatusLabel)ssTotal.Items[ssTotal.Items.Count - 1];
                    
                    ostrip.BorderSides = ToolStripStatusLabelBorderSides.All;
                    ostrip.BorderStyle = Border3DStyle.RaisedInner;
                    ssTotal.Width = ssTotal.Width + ssTotal.Items[ssTotal.Items.Count - 1].Width;
                    if (ocampo.soma)
                    {
                        ssTotal.Items[ssTotal.Items.Count - 1].Text = ocampo.total.ToString(column.DefaultCellStyle.Format);
                        // ssTotal.Items[i].Text = LinhasCampo[i].total.ToString("#,###,##0.00");
                    }
                    else
                    {
                        ssTotal.Items[ssTotal.Items.Count - 1].Text = "";
                    }
                   /* ssTotal.Items.Add(new System.Windows.Forms.ToolStripSeparator());
                    ssTotal.Items[ssTotal.Items.Count - 1].Width = 1;
                    ssTotal.Width = ssTotal.Width + ssTotal.Items[ssTotal.Items.Count - 1].Width;*/
                }
                catch (Exception)
                {

                    
                }
                
            }
        }
        // coloca totais do statusstrip
        public void ssColocaTotais()
        {
            if (ssTotal == null) return;
            List<Campo> somecampos = new List<Campo>();
            foreach (Campo ocampo in LinhasCampo)
            {
                if (!ocampo.soma) continue;
                somecampos.Add(ocampo);
            }

            if (somecampos.Count == 0) return;
            ssTotal.Items.Clear();
            ssTotal.Dock = DockStyle.None;
            ssTotal.SizingGrip = false;
            ssTotal.Width = 0;    //0; //14;
            ssTotal.AutoSize = false;
            // ssTotal.Top = ssTotal.Parent.Top + ;    //  oDataGridView.Top + oDataGridView.Height + 2;
            ssTotal.Left = ssTotal.Parent.Left + 5;
            // ssTotal.Left = ssTotal.Left + ssTotal.Parent.Left;

            ssTotal.Items.Add(new System.Windows.Forms.ToolStripStatusLabel());
            ssTotal.Items[ssTotal.Items.Count - 1].DisplayStyle = ToolStripItemDisplayStyle.Text;
            ssTotal.Items[ssTotal.Items.Count - 1].Text = "Totais => ";
            ssTotal.Items[ssTotal.Items.Count - 1].AutoSize = false;
            ssTotal.Items[ssTotal.Items.Count - 1].Width = "Totais => ".Length * Convert.ToInt16(ssTotal.Font.Size);
            ssTotal.Items[ssTotal.Items.Count - 1].Alignment = ToolStripItemAlignment.Left;
            ssTotal.Items[ssTotal.Items.Count - 1].TextAlign = ContentAlignment.MiddleLeft;
            ssTotal.Width = ssTotal.Width + ssTotal.Items[ssTotal.Items.Count - 1].Width;

            foreach (Campo ocampo in somecampos)
            {
                // titulo
                ssTotal.Items.Add(new System.Windows.Forms.ToolStripStatusLabel());
                ssTotal.Items[ssTotal.Items.Count - 1].DisplayStyle = ToolStripItemDisplayStyle.Text;
                ssTotal.Items[ssTotal.Items.Count - 1].Text = ocampo.cabecalho + ":";
                ssTotal.Items[ssTotal.Items.Count - 1].AutoSize = false;
                ssTotal.Items[ssTotal.Items.Count - 1].Width = ocampo.cabecalho.Length * Convert.ToInt16(ssTotal.Font.Size);
                ssTotal.Items[ssTotal.Items.Count - 1].Alignment = ToolStripItemAlignment.Right;
                ssTotal.Items[ssTotal.Items.Count - 1].TextAlign = ContentAlignment.MiddleRight;
                ssTotal.Width = ssTotal.Width + ssTotal.Items[ssTotal.Items.Count - 1].Width;
                /// valor
                ssTotal.Items.Add(new System.Windows.Forms.ToolStripStatusLabel());
                ssTotal.Items[ssTotal.Items.Count - 1].DisplayStyle = ToolStripItemDisplayStyle.Text;
                ssTotal.Items[ssTotal.Items.Count - 1].Text = ocampo.total.ToString(ocampo.format).Trim();
                ssTotal.Items[ssTotal.Items.Count - 1].AutoSize = false;
                ssTotal.Items[ssTotal.Items.Count - 1].Width = ocampo.total.ToString(ocampo.format).Trim().Length * Convert.ToInt16(ssTotal.Font.Size);
                ssTotal.Items[ssTotal.Items.Count - 1].Alignment = ToolStripItemAlignment.Left;
                ssTotal.Items[ssTotal.Items.Count - 1].TextAlign = ContentAlignment.MiddleLeft;
                ssTotal.Width = ssTotal.Width + ssTotal.Items[ssTotal.Items.Count - 1].Width;

                ssTotal.Items.Add(new System.Windows.Forms.ToolStripStatusLabel());
                ssTotal.Items[ssTotal.Items.Count - 1].DisplayStyle = ToolStripItemDisplayStyle.Text;
                ssTotal.Items[ssTotal.Items.Count - 1].Text = "";
                ssTotal.Items[ssTotal.Items.Count - 1].AutoSize = false;
                ssTotal.Items[ssTotal.Items.Count - 1].Width = 3 * Convert.ToInt16(ssTotal.Font.Size);
                ssTotal.Items[ssTotal.Items.Count - 1].Alignment = ToolStripItemAlignment.Right;
                ssTotal.Items[ssTotal.Items.Count - 1].TextAlign = ContentAlignment.MiddleCenter;
                ssTotal.Width = ssTotal.Width + ssTotal.Items[ssTotal.Items.Count - 1].Width;
            }
            ssTotal.Refresh();
        }

        /*public void NovoConfigureDBGridView()
        {
            oDataGridView.Columns.Clear();
            oDataGridView.AutoGenerateColumns = false;
            // oTextCol = new DataGridViewTextBoxColumn();
            if (sbTotal != null)
            {
                if (pn_sbTotal == null)
                {
                    if (oDataGridView.Parent.Controls.ContainsKey("pn_sbTotal"))
                        pn_sbTotal = (Panel)oDataGridView.Parent.Controls["pn_sbTotal"];
                    else
                    {
                        pn_sbTotal = new Panel();
                        // oDataGridView.FindForm().Controls.Add(pn_sbTotal);
                        pn_sbTotal.Name = "pn_sbTotal";
                        oDataGridView.Parent.Controls.Add(pn_sbTotal);
                        pn_sbTotal.Controls.Add(sbTotal);
                    }
                    
                }
               // pn_sbTotal.AutoScroll = true;
                pn_sbTotal.Show();
            } 
            for (int i = 0; i < LinhasCampo.Count; i++)
            {

                DataGridViewTextBoxColumn ocoluna = new DataGridViewTextBoxColumn(); //new DataGridViewColumn();
                //  if (oDataGridView.Columns.Contains(LinhasCampo[i].titulo)) // nome do 
                // {
                ocoluna.DataPropertyName = LinhasCampo[i].titulo;
                 DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
                 cellStyle.Font = oDataGridView.Font;
                
                if (LinhasCampo[i].cabecalho.Trim() != "")
                    ocoluna.HeaderText = LinhasCampo[i].cabecalho;
                else
                    ocoluna.HeaderCell.Value = LinhasCampo[i].titulo.Substring(0, 1).ToUpper() + LinhasCampo[i].titulo.Substring(1).ToLower();

                cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                if (LinhasCampo[i].tamanho > 0)
                {
                    Int32 maxlen = LinhasCampo[i].tamanho;
                    if (maxlen > 40)
                        maxlen = Convert.ToInt32(40 * 0.8);
                    else
                        if (maxlen < 5)
                            maxlen = maxlen + 1;
                    ocoluna.Width = Convert.ToInt32(Math.Abs(cellStyle.Font.SizeInPoints * maxlen));
                }
                if (LinhasCampo[i].format != "")
                {
                    cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    ocoluna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    cellStyle.Format = LinhasCampo[i].format;
                }
                else
                    if (LinhasCampo[i].soma)
                    {
                        cellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        ocoluna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    
                    }
                cellStyle.NullValue = LinhasCampo[i].nulltext;
                ocoluna.DefaultCellStyle = cellStyle;
                oDataGridView.Columns.Add(ocoluna);
            }
            oDataGridView.CellFormatting += new DataGridViewCellFormattingEventHandler(oDataGridView_CellFormatting);
            // prepara o sbTotal para o scroll conjunto..
            if (sbTotal != null)
            {
                
                sbTotal.Width = 0; //14;
                sbTotal.Panels.Clear();
                sbTotal.ShowPanels = true;
                //sbTotal.Panels.Add("");// o  primeiro é o mesmo da coluna 0 do datagridview
                //sbTotal.Panels[sbTotal.Panels.Count - 1].AutoSize = StatusBarPanelAutoSize.None;
                //sbTotal.Panels[sbTotal.Panels.Count - 1].Width = oDataGridView.GetColumnDisplayRectangle(0, true).Left;
               // sbTotal.Width = sbTotal.Width + oDataGridView.GetColumnDisplayRectangle(0, true).Left;
               
               // Font ofont = new Font(oDataGrid.Font.FontFamily,oDataGrid.Font.Size)
                
                sbTotal.Font = oDataGrid.Font;

                int fim = oDataGridView.ColumnCount;
                for (int i = oDataGridView.FirstDisplayedCell.ColumnIndex; i < fim; i++)
                {
                    sbTotal.Panels.Add("");
                    sbTotal.Panels[sbTotal.Panels.Count - 1].AutoSize = StatusBarPanelAutoSize.None;
                    sbTotal.Panels[sbTotal.Panels.Count - 1].Width = oDataGridView.Columns[i].Width;// oDataGridView.Columns[i].Width;
                    

                    sbTotal.Width = sbTotal.Width + oDataGridView.Columns[i].Width;
                    if (LinhasCampo[i].soma)
                    {
                        sbTotal.Panels[sbTotal.Panels.Count - 1].BorderStyle = StatusBarPanelBorderStyle.Raised;// pbLowered;
                        sbTotal.Panels[sbTotal.Panels.Count - 1].Style = StatusBarPanelStyle.Text;
                        sbTotal.Panels[sbTotal.Panels.Count - 1].Alignment = HorizontalAlignment.Right;
                    }
                }
                sbTotal.Top = oDataGridView.Top + oDataGridView.Height + 2;
                sbTotal.Left = oDataGridView.Left +oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                //Point opoint = sbTotal.AutoScrollOffset;

                sbTotal.Width = sbTotal.Width + sbTotal.Panels.Count + 1;
                
                pn_sbTotal.Height = sbTotal.Height;
                pn_sbTotal.Width = oDataGridView.Width;// -oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                pn_sbTotal.Top = sbTotal.Top;
                pn_sbTotal.Left = sbTotal.Left;// -omestre.oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                pn_sbTotal.Left = oDataGridView.Left;
                //pn_sbTotal.Left = pn_sbTotal.Left - 2;
               // sbTotal.Left = sbTotal.Left + 2;
                sbTotal.Top = 0;
                sbTotal.Left = oDataGridView.GetColumnDisplayRectangle(0, true).Left;

                pn_sbTotal.HorizontalScroll.SmallChange = (oDataGridView as ptDataGridView).ptHorizontalScrollBar().SmallChange;
                pn_sbTotal.HorizontalScroll.LargeChange = (oDataGridView as ptDataGridView).ptHorizontalScrollBar().LargeChange;
                pn_sbTotal.HorizontalScroll.Maximum = (oDataGridView as ptDataGridView).ptHorizontalScrollBar().Maximum; //dataGridView1.HSHorizontalScrollingOffset;
                pn_sbTotal.HorizontalScroll.Minimum = (oDataGridView as ptDataGridView).ptHorizontalScrollBar().Minimum;
                pn_sbTotal.HorizontalScroll.Maximum = pn_sbTotal.HorizontalScroll.Maximum + sbTotal.Panels.Count;
                //pn_sbTotal.HorizontalScroll.Minimum = 1;
                pn_sbTotal.AutoScroll = false;
                pn_sbTotal.HorizontalScroll.Visible = false;
                pn_sbTotal.VerticalScroll.Visible = false;

              //  pn_sbTotal.Dock = oDataGridView.Dock;
                
                //oDataGridView.Scroll -= new ScrollEventHandler(oDataGridView_Scroll);
                if (!(oDataGridView as ptDataGridView).pegou)
                {
                    (oDataGridView as ptDataGridView).pegou = true;
                    oDataGridView.Scroll += new ScrollEventHandler(oDataGridView_Scroll);
                    adicioneEventHandle = true;
                }
                //opoint = sbTotal.AutoScrollOffset;
                //sbTotal.SizingGrip = true;
                //sbTotal.Dock = DockStyle.;

            }
            if (sbTotalGeral != null)
            {
                sbTotalGeral.Width = 0; //14;
                sbTotalGeral.Panels.Clear();
                sbTotalGeral.ShowPanels = true;
                for (int i = 0; i < sbTotal.Panels.Count; i++)
                {
                    sbTotalGeral.Panels.Add("");
                    sbTotalGeral.Panels[i].AutoSize = StatusBarPanelAutoSize.None;
                    sbTotalGeral.Panels[i].Width = sbTotal.Panels[i].Width;
                    sbTotalGeral.Width = sbTotal.Width;// +oDataGridView.Columns[i].Width;//DBGrid.Columns[i].Width;
                    if (LinhasCampo[i].soma)
                    {
                        sbTotalGeral.Panels[sbTotalGeral.Panels.Count - 1].BorderStyle = StatusBarPanelBorderStyle.Raised;// pbLowered;
                        sbTotalGeral.Panels[sbTotalGeral.Panels.Count - 1].Style = StatusBarPanelStyle.Text;
                        sbTotalGeral.Panels[sbTotalGeral.Panels.Count - 1].Alignment = HorizontalAlignment.Right;
                    }
                }
                sbTotalGeral.Top = sbTotal.Top + sbTotal.Height + 4; //oDataGridView.Top + oDataGridView.Height + 2;
                sbTotalGeral.Left = sbTotal.Left;
            }
            // posiciona default (top e left)
            if (sbTotalExtra != null)
            {

                if (sbTotalGeral != null)
                {
                    sbTotalExtra.Top = sbTotalGeral.Top + sbTotalGeral.Height + 4;
                    sbTotalExtra.Left = sbTotalGeral.Left;
                }
                else
                    if (sbTotal != null)
                    {
                        sbTotalExtra.Top = sbTotal.Top + sbTotal.Height + 4;
                        sbTotalExtra.Left = sbTotal.Left;
                    }
                    else
                    {
                        sbTotalExtra.Top = oDataGridView.Top + oDataGridView.Height + 2;
                        sbTotalExtra.Left = oDataGridView.Left + oDataGridView.GetColumnDisplayRectangle(0, true).Left;
                    }
            }
        }
        */
        void oDataGridView_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
            {
             /*   if (sbTotal != null)
                {
                    int u = e.NewValue;
                    if ((e.NewValue + pn_sbTotal.HorizontalScroll.LargeChange) < pn_sbTotal.HorizontalScroll.Maximum)
                    {
                        if (e.NewValue == 0)
                        {
                            pn_sbTotal.AutoScroll = true;
                        }
                        pn_sbTotal.HorizontalScroll.Value = e.NewValue;
                        if (e.NewValue == 0)
                        {
                            pn_sbTotal.Refresh();
                            pn_sbTotal.AutoScroll = false;
                        }
                    }
                } */
            }
        }
        /* public void NovoColocaTotais()
         {
             for (int i = 0; i < LinhasCampo.Count; i++)
             {
                 if (LinhasCampo[i].soma)
                 {
                     if (sbTotal != null)
                     {
                         if (i < sbTotal.Panels.Count)
                         {
                             if (LinhasCampo[i].format == "")
                                 sbTotal.Panels[i].Text = LinhasCampo[i].total.ToString("#,###,##0.00");
                             else
                                 sbTotal.Panels[i].Text = LinhasCampo[i].total.ToString(LinhasCampo[i].format);
                         }
                     }
                     if ((sbTotalGeral != null) && (i < sbTotalGeral.Panels.Count))
                         sbTotalGeral.Panels[i].Text = LinhasCampo[i].totalgeral.ToString(LinhasCampo[i].format);
                 }
             }

         }*/









        private Microsoft.Office.Interop.Excel.Range Colunas_exc(string colunas, Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {
            string coluna1 = "";
            coluna1 = colunas.Trim();
            return oworksheet.get_Range(coluna1 + "1", coluna1 + "65536");
        }

        private Microsoft.Office.Interop.Excel.Range Colunas_exc(string Coluna1, string Coluna2, int Linha1, int Linha2, Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {
            string coluna1 = "";
            string coluna2 = "";
            coluna1 = Coluna1.Trim();
            coluna2 = Coluna2.Trim();
            return oworksheet.get_Range(coluna1 + Linha1.ToString().Trim(), coluna2 + Linha2.ToString().Trim());
        }


        public void ExportaExcel()
        {

            if (oDataGridView == null) return;
            string odatamember = "";
            DataSet odataset = null;
            DataView odataview = null;
            if (oDataGridView == null) return;
            if (oDataGridView.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataSet)
                {
                    odataset = (DataSet)((BindingSource)oDataGridView.DataSource).DataSource;
                    odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                }
                else
                {
                    if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    {
                        odataview = (DataView)((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = odataview.Table.TableName;
                    }
                    else if (((BindingSource)oDataGridView.DataSource).DataSource is DataTable)
                    {
                        odataview = (((BindingSource)oDataGridView.DataSource).DataSource as DataTable).DefaultView;
                        odatamember = odataview.Table.TableName;
                    }
                }
            }
            else
            {
                odataset = (DataSet)oDataGridView.DataSource;
                odatamember = oDataGridView.DataMember;
            }


            if (odatamember == "") return;
            if (odataview == null) return;

            /*Char[] Letras = new Char[21] {'A','B','C','D','E','F','G','H','I','J','K',
                                  'L','M','N','O','P','Q','R','S','T','U'};*/
            //  Int16[] Colunas = new Int16[21] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 ,21};
            System.Windows.Forms.DialogResult result;// = System.Windows.Forms.DialogResult.OK;
            SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
            SaveFileDialog1.DefaultExt = "xls";
            SaveFileDialog1.AddExtension = true;

            SaveFileDialog1.CheckFileExists = false;
            result = SaveFileDialog1.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                Cursor.Current = Cursors.WaitCursor;
                Microsoft.Office.Interop.Excel.Application ExcelObj = new Microsoft.Office.Interop.Excel.Application();

                try
                {
                    if (ExcelObj == null)
                    {
                        MessageBox.Show("ERROR: EXCEL não pôde ser iniciado!");
                        return;
                    }
                    // ExcelObj.Visible = true;

                    Microsoft.Office.Interop.Excel.Workbook oWorkbook =
                        ExcelObj.Workbooks.Add(Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);

                    Microsoft.Office.Interop.Excel.Range Oget_Range;
                    try
                    {
                        int linhasinicio = 4;
                        Microsoft.Office.Interop.Excel.Sheets sheets = oWorkbook.Worksheets;

                        Microsoft.Office.Interop.Excel._Worksheet oworksheet = (Microsoft.Office.Interop.Excel.Worksheet)sheets.get_Item(1);

                        oworksheet.Activate();
                        oworksheet.Name = "Planilha1";

                        // define linha max
                        int linhasmax = linhasinicio + odataview.Count;
                        if (ssTotal != null) linhasmax += 1;
                        if (ssTotalGeral != null) linhasmax += 1;

                        //titulo
                        int linhas = 1;
                        int numcol = 0;
                        string linhastr = linhas.ToString();

                        if (tituloExcel != "")
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = tituloExcel;


                        numcol = 1;
                        linhas = linhasinicio;
                        linhastr = linhas.ToString();

                        // cabeçalho
                        Type tipo = null;
                        foreach (Campo campo in LinhasCampo)
                        {
                            Oget_Range = Colunas_exc(Letras[numcol].ToString(), Letras[numcol].ToString(),
                                                      (linhas + 1), linhasmax, oworksheet);
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = campo.cabecalho;
                            Oget_Range.ColumnWidth = campo.tamanho;
                            if (odataview.Table.Columns.Contains(campo.titulo)) { tipo = odataview.Table.Columns[campo.titulo].DataType; }
                            if (tipo != null)
                            {
                                if ((tipo != Type.GetType("System.String")) && (tipo != Type.GetType("System.Boolean")) && (tipo != Type.GetType("System.DateTime")))
                                {
                                    int tam = campo.format.Length > 0 ? campo.format.Length : 5;
                                    if (tam > Convert.ToInt32(Oget_Range.ColumnWidth))
                                        Oget_Range.ColumnWidth = tam;
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                }
                                if ((tipo == Type.GetType("System.DateTime")) && (campo.format != ""))
                                {
                                    int tam = campo.format.Length > 0 ? campo.format.Length : 5;
                                    if (tam > Convert.ToInt32(Oget_Range.ColumnWidth))
                                        Oget_Range.ColumnWidth = tam;
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                }
                            }
                            else
                            {
                                if (campo.format != "")
                                {
                                    int tam = campo.format.Length > 0 ? campo.format.Length : 5;
                                    if (tam > (int) Oget_Range.ColumnWidth)
                                        Oget_Range.ColumnWidth = tam;
                                }
                            }
                            numcol += 1;
                        }


                        linhas += 1;
                        foreach (DataRowView orow in odataview)
                        {
                            numcol = 1;
                            linhastr = linhas.ToString();
                            foreach (Campo campo in LinhasCampo)
                            {
                                object dado = "";
                                try
                                {
                                    tipo = orow[campo.titulo].GetType();
                                    if (tipo == Type.GetType("System.DateTime"))
                                    {
                                        if (campo.format != "")
                                        {
                                            dado = orow[campo.titulo];
                                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                        }
                                        else { dado = Convert.ToDateTime(orow[campo.titulo]).ToString("d"); }

                                    }
                                    else if ((tipo != Type.GetType("System.String")) && (tipo != Type.GetType("System.Boolean"))) // numerico
                                    {
                                        if (campo.format != "")
                                        {
                                            if (tipo == Type.GetType("System.Decimal") || tipo == Type.GetType("System.Double") || tipo == Type.GetType("System.Single"))
                                            { dado = orow[campo.titulo]; }
                                            else
                                            { dado = orow[campo.titulo]; }
                                        }
                                        else { dado = orow[campo.titulo]; }
                                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                    }
                                    else
                                        dado = orow[campo.titulo].ToString();
                                }
                                catch
                                { }

                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = dado;
                                numcol += 1;
                            }
                            linhas += 1;
                        }
                        if (ssTotal != null)
                        {
                            numcol = 1;
                            linhastr = linhas.ToString();
                            foreach (Campo campo in LinhasCampo)
                            {
                                if (numcol == 1) oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "TOTAIS";
                                if (!campo.soma) { numcol += 1; continue; }
                                object dado = campo.total;
                                if (campo.format != "")
                                {
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                }

                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = dado;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                numcol += 1;
                            }
                            linhas += 1;
                        }
                        if (ssTotalGeral != null)
                        {
                            numcol = 1;
                            linhastr = linhas.ToString();
                            foreach (Campo campo in LinhasCampo)
                            {
                                if (numcol == 1) oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "TOT.GERAL";
                                if (!campo.soma) { numcol += 1; continue; }
                                object dado = campo.totalgeral;
                                if (campo.format != "")
                                {
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                }

                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = dado;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                                numcol += 1;

                            }
                            linhas += 1;
                        }


                        /*if (sbTotalExtra != null)
                        {
                            numcol = 1;
                            linhastr = linhas.ToString();
                            foreach (StatusBarPanel panel in sbTotalExtra.Items)
                            {
                                object campo = "";
                                try
                                {
                                    campo = (object)panel.Text;
                                }
                                catch
                                { }
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = campo;
                                numcol += 1;
                            }

                        }*/

                        linhas = linhasinicio;
                        numcol = 1;
                        Oget_Range = Colunas_exc(Letras[numcol].ToString(), Letras[numcol + (LinhasCampo.Count - 1)].ToString(),
                             linhas, linhasmax, oworksheet);
                        Oget_Range.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                        oWorkbook.SaveAs(SaveFileDialog1.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                      "", "", false, false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlShared,
                       Microsoft.Office.Interop.Excel.XlSaveConflictResolution.xlUserResolution, true, "", "", false);

                    }
                    catch (Exception E)
                    {
                        MessageBox.Show("Erro ao tentar abrir tabela Excel ", "",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                        return;
                    }
                }
                finally
                {
                    //oWor;
                    if (ExcelObj != null)
                    {
                        ExcelObj.Quit();
                        MessageBox.Show("Excel " + SaveFileDialog1.FileName + " Gravado Ok");
                    }

                    Cursor.Current = Cursors.Default;
                }
            }
        }


        public void ExportaExcelMulti(Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {

            if (oDataGridView == null) return;

            string[] Letras = new string[52] {"A","B","C","D","E","F","G","H","I","J","K","L","M"
                                         ,"N","O","P","Q","R","S","T","U", "V","W","X","Y","Z"
                                        ,"AA","AB","AC","AD","AE","AF","AG","AH","AI","AJ","AK",
                                         "AL","AM","AN","AO","AP","AQ","AR","AS","AT","AU", "AV","AW","AX","AY","AZ"};




            //Microsoft.Office.Interop.Excel.Range Oget_Range;
            try
            {
                int linhasinicio = 4;

                oworksheet.Activate();




                int ColumnsCount;
                if (oDataGridView == null || (ColumnsCount = oDataGridView.Columns.Count) == 0)
                    throw new Exception("ExportToExcel: Null or empty input table!\n");




                // define linha max
                int linhasmax = linhasinicio + oDataGridView.Rows.Count;
                if (ssTotal != null) linhasmax += 1;
                if (ssTotalGeral != null) linhasmax += 1;

                //titulo
                int linhas = 1;
                int numcol = 0;
                string linhastr = linhas.ToString();

                if (TituloExcel != "")
                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = TituloExcel;


                numcol = 1;
                linhas = linhasinicio;
                linhastr = linhas.ToString();

                // cabeçalho
                int i = 0;
                foreach (DataGridViewColumn ocol in oDataGridView.Columns)
                {
                    string nomecol = Letras[ocol.Index] + ":" + Letras[ocol.Index];
                    oworksheet.Range[nomecol].ColumnWidth = ocol.Width/6;
                    
                    if ((ocol.ValueType == Type.GetType("System.Decimal")) || (ocol.ValueType == Type.GetType("System.Single"))
                        || (ocol.ValueType == Type.GetType("System.Int32")) || (ocol.ValueType == Type.GetType("System.Int16")))
                    {
                        oworksheet.Range[nomecol].NumberFormat = ocol.DefaultCellStyle.Format; // reformate
                        oworksheet.Range[nomecol].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                    }
                    oworksheet.Range[nomecol].VerticalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    i++;
                    // Worksheet.Columns[nomecol].
                }


                // outro Formato de cabecalo
                object[] Header = new object[ColumnsCount];

                // column headings               
                for (i = 0; i < ColumnsCount; i++)
                    Header[i] = oDataGridView.Columns[i].HeaderText;

                Microsoft.Office.Interop.Excel.Range HeaderRange =
                    oworksheet.get_Range((Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[1, 1]),
                                   (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[1, ColumnsCount]));
                HeaderRange.Value = Header;
                HeaderRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                HeaderRange.Font.Bold = true;

                int primeiralinha = 2;

                // linhas = 2;
                // DataCells
                int RowsCount = oDataGridView.Rows.Count;
                object[,] Cells = new object[RowsCount, ColumnsCount];

                for (int j = 0; j < RowsCount; j++)
                    for (i = 0; i < ColumnsCount; i++)
                        Cells[j, i] = oDataGridView.Rows[j].Cells[i].Value;
                try
                {
                    oworksheet.get_Range(
                        (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[primeiralinha, 1]),
                        (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[RowsCount + 1, ColumnsCount])).Value = Cells;
                }
                catch
                {

                }

                // repetir as configurações de fonte do DataGridView
                //System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red)
                /*  object[,] CellsFont = new object[RowsCount, ColumnsCount];

                  for (int j = 0; j < RowsCount; j++)
                      for (i = 0; i < ColumnsCount; i++)
                          CellsFont[j, i] = oDataGridView.Rows[j].Cells[i].;
                  try
                  {
                      oworksheet.get_Range(
                          (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[primeiralinha, 1]),
                          (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[RowsCount + 1, ColumnsCount])).Font.Color = CellsFont;
                  }
                  catch
                  {

                  }
                  */
                linhas = RowsCount + primeiralinha;

                if (ssTotal != null)
                {

                    object[] SbTotal = new object[ColumnsCount];
                    for (i = 0; i < LinhasCampo.Count; i++)
                    {
                        if (LinhasCampo[i].soma)
                        {
                            try
                            {
                                SbTotal[i] = Convert.ToDecimal(ssTotal.Items[i].Text);
                            }
                            catch
                            { SbTotal[i] = 0; }
                        }
                        else
                        {
                            if (i == 0) { SbTotal[i+1] = "TOTAIS"; }
                            else { SbTotal[i] = ""; }
                        }

                    }
                    Microsoft.Office.Interop.Excel.Range SbTotalRange =
                        oworksheet.get_Range((Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[linhas, 1]),
                                       (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[linhas, ColumnsCount]));
                    SbTotalRange.Value = SbTotal;
                    SbTotalRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                    SbTotalRange.Font.Bold = true;
                }

                if (ssTotalGeral != null)
                {

                    linhas++;
                    object[] SbTotal = new object[ColumnsCount];
                    for (i = 0; i < LinhasCampo.Count; i++)
                    {
                        if (LinhasCampo[i].soma)
                        {
                            try
                            {
                                SbTotal[i] = Convert.ToDecimal(ssTotalGeral.Items[i].Text);
                            }
                            catch
                            { 
                                SbTotal[i] = 0; 
                            }
                        }
                    }
                    Microsoft.Office.Interop.Excel.Range SbTotalRange =
                        oworksheet.get_Range((Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[linhas, 1]),
                                       (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[linhas, ColumnsCount]));
                    SbTotalRange.Value = SbTotal;
                    SbTotalRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                    SbTotalRange.Font.Bold = true;
                }
                if (ssTotalExtra != null)
                {
                    linhas++;
                    object[] SbTotal = new object[ColumnsCount+1];
                    for (i = 0; i < LinhasCampo.Count; i++)
                    {
                        if (LinhasCampo[i].soma)
                        {
                            try
                            {
                                SbTotal[i+1] = Convert.ToDecimal(ssTotalExtra.Items[i].Text);
                            }
                            catch
                            { SbTotal[i+1] = 0; }
                        }
                    }
                    Microsoft.Office.Interop.Excel.Range SbTotalRange =
                        oworksheet.get_Range((Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[linhas, 1]),
                                       (Microsoft.Office.Interop.Excel.Range)(oworksheet.Cells[linhas, ColumnsCount]));
                    SbTotalRange.Value = SbTotal;
                    SbTotalRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                    SbTotalRange.Font.Bold = true;

                }

                // bordas
                // linhas = linhasinicio;
                // numcol = 1;
                // Oget_Range = Colunas_exc(Letras[numcol].ToString(), Letras[numcol + (LinhasCampo.Count - 1)].ToString(),
                //  linhas, linhasmax, oworksheet);
                // Oget_Range.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

                /*  oWorkbook.SaveAs(SaveFileDialog1.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                "", "", false, false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlShared,
                 Microsoft.Office.Interop.Excel.XlSaveConflictResolution.xlUserResolution, true, "", "", false);*/

            }
            catch (Exception)
            {
                MessageBox.Show("Erro ao tentar abrir tabela Excel ", "",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return;
            }


        }



        public void MestreDetalhe(MonteGrid oDetalhe)
        {
            int numcol_inicial = 0;
            if (oDataGridView == null) return;
            string odatamember = "";
            DataSet odataset = null;
            DataView odataview = null;
            if (oDataGridView == null) return;
            BindingSource MestreBSource = (oDataGridView.DataSource as BindingSource);

            if (oDataGridView.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataSet)
                {
                    odataset = (DataSet)((BindingSource)oDataGridView.DataSource).DataSource;
                    odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                }
                else
                {
                    if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    {
                        odataview = (DataView)((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = odataview.Table.TableName;
                    }
                    else if (((BindingSource)oDataGridView.DataSource).DataSource is DataTable)
                    {
                        odataview = (((BindingSource)oDataGridView.DataSource).DataSource as DataTable).DefaultView;
                        odatamember = odataview.Table.TableName;
                    }
                }
            }
            else
            {
                MessageBox.Show("DataSource tem que ser BindingSource");
                return;
            }


            if (odatamember == "") return;
            if (odataview == null) return;

            System.Windows.Forms.DialogResult result;// = System.Windows.Forms.DialogResult.OK;
            SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
            SaveFileDialog1.DefaultExt = "xls";
            SaveFileDialog1.AddExtension = true;

            SaveFileDialog1.CheckFileExists = false;
            result = SaveFileDialog1.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                Cursor.Current = Cursors.WaitCursor;
                Microsoft.Office.Interop.Excel.Application ExcelObj = new Microsoft.Office.Interop.Excel.Application();

                try
                {
                    if (ExcelObj == null)
                    {
                        MessageBox.Show("ERROR: EXCEL não pôde ser iniciado!");
                        return;
                    }
                    // ExcelObj.Visible = true;

                    Microsoft.Office.Interop.Excel.Workbook oWorkbook =
                        ExcelObj.Workbooks.Add(Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);

                    //  Microsoft.Office.Interop.Excel.Range Oget_Range;
                    try
                    {
                        int linhasinicio = 2;
                        Microsoft.Office.Interop.Excel.Sheets sheets = oWorkbook.Worksheets;

                        Microsoft.Office.Interop.Excel._Worksheet oworksheet = (Microsoft.Office.Interop.Excel.Worksheet)sheets.get_Item(1);

                        oworksheet.Activate();
                        oworksheet.Name = "Planilha1";

                        // define linha max
                        int linhasmax = linhasinicio + odataview.Count;
                        if (ssTotal != null) linhasmax += 1;
                        if (ssTotalGeral != null) linhasmax += 1;

                        //titulo
                        int linhas = 1;
                        int numcol = numcol_inicial;
                        string linhastr = linhas.ToString();

                        if (tituloExcel != "")
                            oworksheet.get_Range(Letras[numcol + 1] + linhastr, Letras[numcol + 1] + linhastr).Value2 = tituloExcel;



                        linhas = linhasinicio;
                        linhastr = linhas.ToString();

                        Microsoft.Office.Interop.Excel.Range Oget_Range;
                        Type tipo = null;
                        // cabeçalho Mestre
                        numcol = numcol_inicial;
                        int numcol_inicio = numcol;
                        numcol = Cabecalho(oworksheet, this, linhas, numcol);
                        Cabecalho(oworksheet, oDetalhe, linhas, numcol);
                        linhas += 1;
                        MestreBSource.MoveFirst();
                        foreach (DataRowView orow in (MestreBSource.DataSource as DataTable).DefaultView)
                        {
                            MestreBSource.ResetCurrentItem();
                            numcol = numcol_inicial;
                            linhastr = linhas.ToString();
                            foreach (Campo campo in LinhasCampo)
                            {
                                object dado = "";
                                try
                                {
                                    tipo = orow[campo.titulo].GetType();
                                    if (tipo == Type.GetType("System.DateTime"))
                                    {
                                        if (campo.format != "")
                                        {
                                            dado = orow[campo.titulo];
                                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                        }
                                        else { dado = Convert.ToDateTime(orow[campo.titulo]).ToString("d"); }

                                    }
                                    else if ((tipo != Type.GetType("System.String")) && (tipo != Type.GetType("System.Boolean"))) // numerico
                                    {
                                        if (campo.format != "")
                                        {
                                            if (tipo == Type.GetType("System.Decimal") || tipo == Type.GetType("System.Double") || tipo == Type.GetType("System.Single"))
                                            { dado = orow[campo.titulo]; }
                                            else
                                            { dado = orow[campo.titulo]; }
                                        }
                                        else { dado = orow[campo.titulo]; }
                                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                    }
                                    else
                                        dado = orow[campo.titulo].ToString();
                                }
                                catch
                                { }

                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = dado;
                                numcol += 1;
                            }
                            // Detalhe entra AQUI

                            //linhas += 1;
                            if (numcol_inicio != numcol)
                            {
                                Oget_Range = Colunas_exc(Letras[numcol_inicio].ToString(), Letras[numcol - 1].ToString(),
                                 linhas, linhas, oworksheet);
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlDouble;
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlDouble;
                            }
                            linhas = LinhasDetalhe(oworksheet, oDetalhe, linhas, numcol);
                            MestreBSource.MoveNext();
                        }
                        if (ssTotal != null)
                        {
                            numcol = numcol_inicial;
                            linhastr = linhas.ToString();
                            foreach (Campo campo in LinhasCampo)
                            {
                                if (numcol == numcol_inicial) oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "TOTAIS";
                                if (!campo.soma) { numcol += 1; continue; }
                                object dado = campo.total;
                                if (campo.format != "")
                                {
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                }

                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = dado;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                numcol += 1;
                            }
                            if (numcol_inicio != numcol)
                            {
                                Oget_Range = Colunas_exc(Letras[numcol_inicio].ToString(), Letras[numcol - 1].ToString(),
                                   linhas, linhas, oworksheet);
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlDouble;
                                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlDouble;
                            }
                            linhas += 1;
                        }
                        if (ssTotalGeral != null)
                        {
                            numcol = numcol_inicial;
                            linhastr = linhas.ToString();
                            foreach (Campo campo in LinhasCampo)
                            {
                                if (numcol == numcol_inicial) oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "TOT.GERAL";
                                if (!campo.soma) { numcol += 1; continue; }
                                object dado = campo.totalgeral;
                                if (campo.format != "")
                                {
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                                }

                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = dado;
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = HorizontalAlignment.Right;
                                numcol += 1;

                            }
                            linhas += 1;
                        }

                        oWorkbook.SaveAs(SaveFileDialog1.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                      "", "", false, false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlShared,
                       Microsoft.Office.Interop.Excel.XlSaveConflictResolution.xlUserResolution, true, "", "", false);

                    }
                    catch (Exception E)
                    {
                        MessageBox.Show("Erro ao tentar abrir tabela Excel ", "",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                        return;
                    }
                }
                finally
                {
                    if (ExcelObj != null)
                    {
                        ExcelObj.Quit();
                        MessageBox.Show("Excel " + SaveFileDialog1.FileName + " Gravado Ok");
                    }
                    Cursor.Current = Cursors.Default;
                }
            }
        }
        private int LinhasDetalhe(Microsoft.Office.Interop.Excel._Worksheet oworksheet, MonteGrid oDetalhe, int linhas, int numcol)
        {
            int linhas_inicio = linhas;
            int numcol_inicio = numcol;
            BindingSource DetalheBSource = (oDetalhe.oDataGridView.DataSource as BindingSource);
            DataView odataview = (DetalheBSource.DataSource as DataTable).DefaultView;
            string linhastr = linhas.ToString();
            linhastr = linhas.ToString();
            Type tipo = null;
            foreach (DataRowView orow in odataview)
            {
                numcol = numcol_inicio;
                linhastr = linhas.ToString();
                foreach (Campo campo in oDetalhe.LinhasCampo)
                {
                    object dado = "";
                    try
                    {
                        tipo = orow[campo.titulo].GetType();
                        if (tipo == Type.GetType("System.DateTime"))
                        {
                            if (campo.format != "")
                            {
                                dado = orow[campo.titulo];
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                            }
                            else { dado = Convert.ToDateTime(orow[campo.titulo]).ToString("d"); }

                        }
                        else if ((tipo != Type.GetType("System.String")) && (tipo != Type.GetType("System.Boolean"))) // numerico
                        {
                            if (campo.format != "")
                            {
                                if (tipo == Type.GetType("System.Decimal") || tipo == Type.GetType("System.Double") || tipo == Type.GetType("System.Single"))
                                { dado = orow[campo.titulo]; }
                                else
                                { dado = orow[campo.titulo]; }
                            }
                            else { dado = orow[campo.titulo]; }
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).NumberFormat = campo.format;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                        }
                        else
                            dado = orow[campo.titulo].ToString();
                    }
                    catch
                    { }

                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = dado;
                    numcol += 1;
                }
                linhas += 1;
            }
            if (linhas_inicio == linhas) { linhas += 1; }

            if (numcol_inicio != numcol)
            {
                Microsoft.Office.Interop.Excel.Range Oget_Range;
                Oget_Range = Colunas_exc(Letras[numcol_inicio].ToString(), Letras[numcol - 1].ToString(),
                     linhas_inicio, linhas - 1, oworksheet);
                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlDouble;
                Oget_Range.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlDouble;

            }            //  Oget_Range.Borders.Color = Color.Black;

            // linhas += 1;

            return linhas;
        }

        private int Cabecalho(Microsoft.Office.Interop.Excel._Worksheet oworksheet, MonteGrid monteGrid, int linhas, int numcol)
        {
            int linhas_inicio = linhas;
            int numcol_inicio = numcol;
            DataView odataview = ((monteGrid.oDataGridView.DataSource as BindingSource).DataSource as DataTable).DefaultView;
            int linhasmax = linhas + odataview.Count;
            Microsoft.Office.Interop.Excel.Range Oget_Range;
            //titulo


            string linhastr = linhas.ToString();

            Type tipo = null;
            // cabeçalho Mestre
            // numcol = 1;
            foreach (Campo campo in monteGrid.LinhasCampo)
            {
                Oget_Range = Colunas_exc(Letras[numcol].ToString(), Letras[numcol].ToString(),
                                          (linhas + 1), linhasmax, oworksheet);
                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = campo.cabecalho;
                Oget_Range.ColumnWidth = campo.tamanho;
                if (odataview.Table.Columns.Contains(campo.titulo)) { tipo = odataview.Table.Columns[campo.titulo].DataType; }
                if (tipo != null)
                {
                    if ((tipo != Type.GetType("System.String")) && (tipo != Type.GetType("System.Boolean")) && (tipo != Type.GetType("System.DateTime")))
                    {
                        int tam = campo.format.Length > 0 ? campo.format.Length : 5;
                        if (tam > Convert.ToInt32(Oget_Range.ColumnWidth))
                            Oget_Range.ColumnWidth = tam;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                    }
                    if ((tipo == Type.GetType("System.DateTime")) && (campo.format != ""))
                    {
                        int tam = campo.format.Length > 0 ? campo.format.Length : 5;
                        if (tam > (int) Oget_Range.ColumnWidth)
                            Oget_Range.ColumnWidth = tam;
                        oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    }
                }
                else
                {
                    if (campo.format != "")
                    {
                        int tam = campo.format.Length > 0 ? campo.format.Length : 5;
                        if (tam > (int) Oget_Range.ColumnWidth)
                            Oget_Range.ColumnWidth = tam;
                    }
                }
                numcol += 1;
            }
            if (numcol_inicio != numcol)
            {
                Oget_Range = Colunas_exc(Letras[numcol_inicio].ToString(), Letras[numcol - 1].ToString(),
                     linhas_inicio, linhas_inicio, oworksheet);
                Oget_Range.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            }
            return numcol;
        }
    }

        /*private Microsoft.Office.Interop.Excel.Range Colunas_exc(string colunas, Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {
            string coluna1 = "";
            coluna1 = colunas.Trim();
            return oworksheet.get_Range(coluna1 + "1", coluna1 + "65536");
        }

        private Microsoft.Office.Interop.Excel.Range Colunas_exc(string Coluna1, string Coluna2, int Linha1, int Linha2, Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {
            string coluna1 = "";
            string coluna2 = "";
            coluna1 = Coluna1.Trim();
            coluna2 = Coluna2.Trim();
            return oworksheet.get_Range(coluna1 + Linha1.ToString().Trim(), coluna2 + Linha2.ToString().Trim());
        }

        
        public void ExportaExcel()
        {
            
            if (oDataGridView == null) return;
            string odatamember = "";
            DataSet odataset = null;
            DataView odataview = null;
            if (oDataGridView == null) return;
            if (oDataGridView.DataSource is BindingSource)
            {
                if (((BindingSource)oDataGridView.DataSource).DataSource is DataSet)
                {
                    odataset = (DataSet)((BindingSource)oDataGridView.DataSource).DataSource;
                    odatamember = ((BindingSource)oDataGridView.DataSource).DataMember;
                }
                else
                {
                    if (((BindingSource)oDataGridView.DataSource).DataSource is DataView)
                    {
                        odataview = (DataView)((BindingSource)oDataGridView.DataSource).DataSource;
                        odatamember = odataview.Table.TableName;
                    }
                }
            }
            else
            {
                odataset = (DataSet)oDataGridView.DataSource;
                odatamember = oDataGridView.DataMember;
            }


            if (odatamember == "") return;
            if (odataview == null) return;

            Char[] Letras = new Char[21] {'A','B','C','D','E','F','G','H','I','J','K',
                                  'L','M','N','O','P','Q','R','S','T','U'};
          //  Int16[] Colunas = new Int16[21] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 ,21};
            System.Windows.Forms.DialogResult result;// = System.Windows.Forms.DialogResult.OK;
              SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
              SaveFileDialog1.DefaultExt = "xls";
              SaveFileDialog1.AddExtension = true;

              SaveFileDialog1.CheckFileExists = false;
            result = SaveFileDialog1.ShowDialog();

           if (result == System.Windows.Forms.DialogResult.OK)
           {
               Cursor.Current = Cursors.WaitCursor;
                Microsoft.Office.Interop.Excel.ApplicationClass ExcelObj = new Microsoft.Office.Interop.Excel.ApplicationClass();

                try
                {
                    if (ExcelObj == null)
                    {
                        MessageBox.Show("ERROR: EXCEL não pôde ser iniciado!");
                        return;
                    }
                    ExcelObj.Visible = true;
                   
                    Microsoft.Office.Interop.Excel.Workbook oWorkbook =
                        ExcelObj.Workbooks.Add(Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);
                   
                    Microsoft.Office.Interop.Excel.Range Oget_Range;
                    try
                    {
                        int linhasinicio = 4;
                        Microsoft.Office.Interop.Excel.Sheets sheets = oWorkbook.Worksheets;

                        Microsoft.Office.Interop.Excel._Worksheet oworksheet = (Microsoft.Office.Interop.Excel.Worksheet)sheets.get_Item(1);

                        oworksheet.Activate();
                        oworksheet.Name = "Planilha1";



                       
                        
                        

                        // define linha max
                        int linhasmax = linhasinicio + odataview.Count;
                        if (sbTotal != null) linhasmax += 1;
                        if (sbTotalGeral != null) linhasmax += 1;

                       //titulo
                        int linhas = 1;
                        int numcol = 0;
                        string linhastr = linhas.ToString();
                        
                        if (TituloExcel != "")
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = TituloExcel;

                        
                        numcol = 1;
                        linhas = linhasinicio;
                        linhastr = linhas.ToString();

                        // cabeçalho
                        for (int i = 0; i < LinhasCampo.Count; i++)
                        {
                          Oget_Range = Colunas_exc(Letras[numcol].ToString(), Letras[numcol].ToString(), 
                               (linhas + 1),linhasmax, oworksheet);
                            Oget_Range.ColumnWidth = (oDataGridView.Columns[i].Width / oDataGridView.Font.Size);
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).ColumnWidth = LinhasCampo[i].tamanho;//(oDataGridView.Columns[i].Width / oDataGridView.Font.Size);// oDataGridView.Columns[i].Width;
                            oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = LinhasCampo[i].cabecalho;
                            if (LinhasCampo[i].format != "")
                                Oget_Range.NumberFormat = Reformate(LinhasCampo[i].format);
                            numcol += 1;
                        }

                        linhas += 1;
                        for (int i = 0; i < odataview.Count; i++)
                       {
                            DataRowView orow =  odataview[i];
                            
                            numcol = 1;
                            linhastr = linhas.ToString();
                            for (int j = 0; j <  LinhasCampo.Count; j++)
                            {
                                string campo = "";
                                try
                                {
                                    if (orow[LinhasCampo[j].titulo].GetType() == Type.GetType("System.DateTime"))
                                        campo = ((DateTime)orow[LinhasCampo[j].titulo]).ToString("d");
                                    else
                                        campo = Convert.ToString(orow[LinhasCampo[j].titulo]);
                                }
                                catch
                                { }
                                
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = campo;   //gleba;//odatarow["SETOR"].ToString;
                                numcol += 1;
                            }
                            linhas += 1;
                        }
                        if ((sbTotal != null) || (ssTotal != null))
                        {
                            numcol = 1;
                            linhastr = linhas.ToString();
                            for (int i = 0; i < LinhasCampo.Count; i++)
                            {
                               if (LinhasCampo[i].soma)
                               {  
                                    object campo = "";
                                    try
                                    {
                                        campo = (object)sbTotal.Panels[i].Text;
                                    }
                                    catch
                                    { }
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = campo;   
                                }
                               else
                               if (i == 0)  oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "TOTAIS";
                               
                               numcol += 1;
                                
                            }
                            linhas += 1;                
                        }
                        if ((sbTotalGeral != null) || (ssTotalGeral != null))
                        {
                            numcol = 1;
                            linhastr = linhas.ToString();
                            for (int i = 0; i < LinhasCampo.Count; i++)
                            {
                                if (LinhasCampo[i].soma)
                                {
                                  
                                    object campo = "";
                                    try
                                    {
                                        campo = (object)sbTotalGeral.Panels[i].Text;// LinhasCampo[i].total;//ou sbTotal.Panels[i].Text
                                    }
                                    catch
                                    { }
                                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = campo;   //gleba;//odatarow["SETOR"].ToString;
                                }
                                else
                                    if (i == 0) oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = "TOTAIS GERAIS";

                                numcol += 1;

                            }
                            linhas += 1;
                        }
                        if ((sbTotalExtra != null) || (ssTotalExtra != null))
                        {
                            numcol = 1;
                            linhastr = linhas.ToString();
                            foreach (StatusBarPanel panel in sbTotalExtra.Panels)
                            {
                                object campo = "";
                                try
                                {
                                    campo = (object)panel.Text; 
                                }
                                catch
                                { }
                                oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = campo;
                                numcol += 1;
                            }
                            
                        }

                        linhas = linhasinicio;
                        numcol = 1;
                        Oget_Range = Colunas_exc(Letras[numcol].ToString(), Letras[numcol + (LinhasCampo.Count-1)].ToString(),
                             linhas , linhasmax, oworksheet);
                        Oget_Range.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                       oWorkbook.SaveAs(SaveFileDialog1.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal, 
                     "", "", false,false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlShared,
                      Microsoft.Office.Interop.Excel.XlSaveConflictResolution.xlUserResolution,true,"","",false);

                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Erro ao tentar abrir tabela Excel ", "",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                        return;
                    }
                }
                finally
                {
                   //oWor;
                    if (ExcelObj != null)
                        ExcelObj.Quit();

                    Cursor.Current = Cursors.Default;

                }

            }
        }

    }

        */
    
    //Construir a classe de evento a ser disparado
    public class TotalizaEventArgs : EventArgs
    {
        public TotalizaEventArgs(System.Data.DataTable tablepesq)
        {
            tabpesq = tablepesq;
        }
        private System.Data.DataTable tabpesq;
       // private DataRowState tipomuda;

       // public DataRowState TipoMuda
        //{
          //  get { return tipomuda; }
          //  set { tipomuda = value; }

        //}
        public System.Data.DataTable Tabpesq
        {
            get { return tabpesq; }
            set { tabpesq = value; }
        }
    }

}