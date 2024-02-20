namespace PrjSafraCacau1
{
    partial class TWinFormSafra
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.MenuItem5 = new System.Windows.Forms.MenuItem();
            this.MenuItem6 = new System.Windows.Forms.MenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Button2 = new System.Windows.Forms.Button();
            this.NumericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.dtData2 = new System.Windows.Forms.DateTimePicker();
            this.dtData1 = new System.Windows.Forms.DateTimePicker();
            this.Button1 = new System.Windows.Forms.Button();
            this.MenuItem1 = new System.Windows.Forms.MenuItem();
            this.MenuItem2 = new System.Windows.Forms.MenuItem();
            this.menuItem7 = new System.Windows.Forms.MenuItem();
            this.menuItem8 = new System.Windows.Forms.MenuItem();
            this.MenuItem3 = new System.Windows.Forms.MenuItem();
            this.MenuItem4 = new System.Windows.Forms.MenuItem();
            this.menuItem9 = new System.Windows.Forms.MenuItem();
            this.menuItem_Kilo = new System.Windows.Forms.MenuItem();
            this.menuItem_Arroba = new System.Windows.Forms.MenuItem();
            this.MainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.TabControl1 = new System.Windows.Forms.TabControl();
            this.TPSetores = new System.Windows.Forms.TabPage();
            this.DGTotal = new System.Windows.Forms.DataGrid();
            this.Datagrid1 = new System.Windows.Forms.DataGrid();
            this.TPGlebas = new System.Windows.Forms.TabPage();
            this.DGGlebas = new System.Windows.Forms.DataGrid();
            this.TPQuadras = new System.Windows.Forms.TabPage();
            this.DGQuadras = new System.Windows.Forms.DataGrid();
            this.TPSetorQuadra = new System.Windows.Forms.TabPage();
            this.DGQuadrasSetor = new System.Windows.Forms.DataGrid();
            this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.DataColumn1 = new System.Data.DataColumn();
            this.DataSet1 = new System.Data.DataSet();
            this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.dataSet2 = new System.Data.DataSet();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDown1)).BeginInit();
            this.TabControl1.SuspendLayout();
            this.TPSetores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Datagrid1)).BeginInit();
            this.TPGlebas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGGlebas)).BeginInit();
            this.TPQuadras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGQuadras)).BeginInit();
            this.TPSetorQuadra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGQuadrasSetor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // MenuItem5
            // 
            this.MenuItem5.Index = 1;
            this.MenuItem5.Text = "Produtividade por 1.000 plantas";
            this.MenuItem5.Click += new System.EventHandler(this.MenuItem4_Click);
            // 
            // MenuItem6
            // 
            this.MenuItem6.Index = -1;
            this.MenuItem6.Text = "";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Button2);
            this.panel1.Controls.Add(this.NumericUpDown1);
            this.panel1.Controls.Add(this.dtData2);
            this.panel1.Controls.Add(this.dtData1);
            this.panel1.Controls.Add(this.Button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(993, 53);
            this.panel1.TabIndex = 7;
            // 
            // Button2
            // 
            this.Button2.Location = new System.Drawing.Point(689, 6);
            this.Button2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Button2.Name = "Button2";
            this.Button2.Size = new System.Drawing.Size(82, 23);
            this.Button2.TabIndex = 12;
            this.Button2.Text = "Imprimir";
            this.Button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // NumericUpDown1
            // 
            this.NumericUpDown1.Location = new System.Drawing.Point(254, 6);
            this.NumericUpDown1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.NumericUpDown1.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.NumericUpDown1.Name = "NumericUpDown1";
            this.NumericUpDown1.Size = new System.Drawing.Size(38, 20);
            this.NumericUpDown1.TabIndex = 11;
            this.NumericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dtData2
            // 
            this.dtData2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtData2.Location = new System.Drawing.Point(130, 6);
            this.dtData2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtData2.Name = "dtData2";
            this.dtData2.Size = new System.Drawing.Size(104, 20);
            this.dtData2.TabIndex = 10;
            this.dtData2.ValueChanged += new System.EventHandler(this.dtData2_ValueChanged);
            // 
            // dtData1
            // 
            this.dtData1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtData1.Location = new System.Drawing.Point(18, 6);
            this.dtData1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtData1.Name = "dtData1";
            this.dtData1.Size = new System.Drawing.Size(100, 20);
            this.dtData1.TabIndex = 9;
            this.dtData1.ValueChanged += new System.EventHandler(this.dtData1_ValueChanged);
            // 
            // Button1
            // 
            this.Button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Button1.Location = new System.Drawing.Point(801, 6);
            this.Button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(68, 23);
            this.Button1.TabIndex = 8;
            this.Button1.Text = "oK ";
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // MenuItem1
            // 
            this.MenuItem1.DefaultItem = true;
            this.MenuItem1.Index = 0;
            this.MenuItem1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.MenuItem2,
            this.menuItem7,
            this.menuItem8});
            this.MenuItem1.Text = "Arquivos";
            // 
            // MenuItem2
            // 
            this.MenuItem2.Index = 0;
            this.MenuItem2.Text = "Diretorios";
            this.MenuItem2.Click += new System.EventHandler(this.MenuItem2_Click);
            // 
            // menuItem7
            // 
            this.menuItem7.Index = 1;
            this.menuItem7.Text = "&Relatorio";
            this.menuItem7.Click += new System.EventHandler(this.btnExporta_Click);
            // 
            // menuItem8
            // 
            this.menuItem8.Index = 2;
            this.menuItem8.Text = "&Sair";
            this.menuItem8.Click += new System.EventHandler(this.menuItem8_Click);
            // 
            // MenuItem3
            // 
            this.MenuItem3.Index = 1;
            this.MenuItem3.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.MenuItem4,
            this.MenuItem5,
            this.menuItem9});
            this.MenuItem3.Text = "Exibir";
            // 
            // MenuItem4
            // 
            this.MenuItem4.Index = 0;
            this.MenuItem4.Text = "Produção em Curso";
            this.MenuItem4.Click += new System.EventHandler(this.MenuItem4_Click);
            // 
            // menuItem9
            // 
            this.menuItem9.Index = 2;
            this.menuItem9.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem_Kilo,
            this.menuItem_Arroba});
            this.menuItem9.Text = "Padrão Unidade";
            // 
            // menuItem_Kilo
            // 
            this.menuItem_Kilo.Index = 0;
            this.menuItem_Kilo.Text = "Kilograma";
            this.menuItem_Kilo.Click += new System.EventHandler(this.menuItem_Kilo_Click);
            // 
            // menuItem_Arroba
            // 
            this.menuItem_Arroba.Checked = true;
            this.menuItem_Arroba.Index = 1;
            this.menuItem_Arroba.Text = "Arrobas";
            this.menuItem_Arroba.Click += new System.EventHandler(this.menuItem_Arroba_Click);
            // 
            // MainMenu1
            // 
            this.MainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.MenuItem1,
            this.MenuItem3});
            this.MainMenu1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            // 
            // TabControl1
            // 
            this.TabControl1.Controls.Add(this.TPSetores);
            this.TabControl1.Controls.Add(this.TPGlebas);
            this.TabControl1.Controls.Add(this.TPQuadras);
            this.TabControl1.Controls.Add(this.TPSetorQuadra);
            this.TabControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.TabControl1.Location = new System.Drawing.Point(0, 59);
            this.TabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.TabControl1.Name = "TabControl1";
            this.TabControl1.SelectedIndex = 0;
            this.TabControl1.Size = new System.Drawing.Size(993, 467);
            this.TabControl1.TabIndex = 6;
            this.TabControl1.SelectedIndexChanged += new System.EventHandler(this.TabControl1_SelectedIndexChanged);
            // 
            // TPSetores
            // 
            this.TPSetores.AutoScroll = true;
            this.TPSetores.Controls.Add(this.DGTotal);
            this.TPSetores.Controls.Add(this.Datagrid1);
            this.TPSetores.Location = new System.Drawing.Point(4, 22);
            this.TPSetores.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.TPSetores.Name = "TPSetores";
            this.TPSetores.Size = new System.Drawing.Size(985, 441);
            this.TPSetores.TabIndex = 0;
            this.TPSetores.Text = "SETORES / DETALHES";
            // 
            // DGTotal
            // 
            this.DGTotal.CaptionBackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.DGTotal.CaptionForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.DGTotal.CaptionText = "TOTAIS";
            this.DGTotal.DataMember = "";
            this.DGTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.DGTotal.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.DGTotal.Location = new System.Drawing.Point(0, 337);
            this.DGTotal.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DGTotal.Name = "DGTotal";
            this.DGTotal.ReadOnly = true;
            this.DGTotal.Size = new System.Drawing.Size(985, 104);
            this.DGTotal.TabIndex = 5;
            // 
            // Datagrid1
            // 
            this.Datagrid1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Datagrid1.CaptionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.Datagrid1.CaptionText = "SETORES";
            this.Datagrid1.DataMember = "";
            this.Datagrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Datagrid1.FlatMode = true;
            this.Datagrid1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Datagrid1.HeaderFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Datagrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.Datagrid1.LinkColor = System.Drawing.SystemColors.HighlightText;
            this.Datagrid1.Location = new System.Drawing.Point(0, 0);
            this.Datagrid1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Datagrid1.Name = "Datagrid1";
            this.Datagrid1.ReadOnly = true;
            this.Datagrid1.RowHeaderWidth = 45;
            this.Datagrid1.Size = new System.Drawing.Size(985, 441);
            this.Datagrid1.TabIndex = 4;
            // 
            // TPGlebas
            // 
            this.TPGlebas.Controls.Add(this.DGGlebas);
            this.TPGlebas.Location = new System.Drawing.Point(4, 22);
            this.TPGlebas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.TPGlebas.Name = "TPGlebas";
            this.TPGlebas.Size = new System.Drawing.Size(985, 441);
            this.TPGlebas.TabIndex = 1;
            this.TPGlebas.Text = "GLEBAS";
            // 
            // DGGlebas
            // 
            this.DGGlebas.CaptionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.DGGlebas.CaptionText = "GLEBAS";
            this.DGGlebas.DataMember = "";
            this.DGGlebas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGGlebas.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.DGGlebas.Location = new System.Drawing.Point(0, 0);
            this.DGGlebas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DGGlebas.Name = "DGGlebas";
            this.DGGlebas.ReadOnly = true;
            this.DGGlebas.Size = new System.Drawing.Size(985, 441);
            this.DGGlebas.TabIndex = 0;
            // 
            // TPQuadras
            // 
            this.TPQuadras.Controls.Add(this.DGQuadras);
            this.TPQuadras.Location = new System.Drawing.Point(4, 22);
            this.TPQuadras.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.TPQuadras.Name = "TPQuadras";
            this.TPQuadras.Size = new System.Drawing.Size(985, 441);
            this.TPQuadras.TabIndex = 2;
            this.TPQuadras.Text = "QUADRAS";
            // 
            // DGQuadras
            // 
            this.DGQuadras.CaptionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.DGQuadras.CaptionText = "QUADRAS";
            this.DGQuadras.DataMember = "";
            this.DGQuadras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGQuadras.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.DGQuadras.Location = new System.Drawing.Point(0, 0);
            this.DGQuadras.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DGQuadras.Name = "DGQuadras";
            this.DGQuadras.ReadOnly = true;
            this.DGQuadras.Size = new System.Drawing.Size(985, 441);
            this.DGQuadras.TabIndex = 0;
            // 
            // TPSetorQuadra
            // 
            this.TPSetorQuadra.Controls.Add(this.DGQuadrasSetor);
            this.TPSetorQuadra.Location = new System.Drawing.Point(4, 22);
            this.TPSetorQuadra.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.TPSetorQuadra.Name = "TPSetorQuadra";
            this.TPSetorQuadra.Size = new System.Drawing.Size(985, 441);
            this.TPSetorQuadra.TabIndex = 3;
            this.TPSetorQuadra.Text = "Setor/Quadra";
            // 
            // DGQuadrasSetor
            // 
            this.DGQuadrasSetor.CaptionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.DGQuadrasSetor.CaptionText = "QUADRAS";
            this.DGQuadrasSetor.DataMember = "";
            this.DGQuadrasSetor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGQuadrasSetor.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.DGQuadrasSetor.Location = new System.Drawing.Point(0, 0);
            this.DGQuadrasSetor.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DGQuadrasSetor.Name = "DGQuadrasSetor";
            this.DGQuadrasSetor.ReadOnly = true;
            this.DGQuadrasSetor.Size = new System.Drawing.Size(985, 441);
            this.DGQuadrasSetor.TabIndex = 1;
            // 
            // DataColumn1
            // 
            this.DataColumn1.ColumnName = "Column1";
            // 
            // DataSet1
            // 
            this.DataSet1.DataSetName = "NewDataSet";
            this.DataSet1.Locale = new System.Globalization.CultureInfo("pt-BR");
            // 
            // OpenFileDialog1
            // 
            this.OpenFileDialog1.FileName = "openFileDialog1";
            // 
            // dataSet2
            // 
            this.dataSet2.DataSetName = "NewDataSet";
            this.dataSet2.Locale = new System.Globalization.CultureInfo("pt-BR");
            // 
            // TWinFormSafra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 526);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.TabControl1);
            this.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Menu = this.MainMenu1;
            this.Name = "TWinFormSafra";
            this.Text = "Estatística Safra";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDown1)).EndInit();
            this.TabControl1.ResumeLayout(false);
            this.TPSetores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Datagrid1)).EndInit();
            this.TPGlebas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGGlebas)).EndInit();
            this.TPQuadras.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGQuadras)).EndInit();
            this.TPSetorQuadra.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGQuadrasSetor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.MenuItem MenuItem1, MenuItem2, MenuItem3, MenuItem4, MenuItem5, MenuItem6;
        private System.Windows.Forms.MainMenu MainMenu1;
        private System.Windows.Forms.DataGrid Datagrid1, DGTotal, DGGlebas, DGQuadras, DGQuadrasSetor;
      
        private System.Windows.Forms.TabControl TabControl1;
        private System.Windows.Forms.TabPage TPSetores, TPGlebas, TPQuadras, TPSetorQuadra;
        System.Windows.Forms.FolderBrowserDialog FolderBrowserDialog1;
        System.Data.DataColumn DataColumn1;
        System.Data.DataSet DataSet1;
        System.Windows.Forms.Button Button2;
        System.Windows.Forms.NumericUpDown NumericUpDown1;
        System.Windows.Forms.DateTimePicker dtData1,dtData2;
        System.Windows.Forms.Button Button1;
        //private SafraEstatisticaLib.FrequenciaPeriodo safrasEstatistica1;
        private System.Windows.Forms.MenuItem menuItem7;
        private System.Windows.Forms.OpenFileDialog OpenFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.MenuItem menuItem8;
        private System.Windows.Forms.MenuItem menuItem9;
        private System.Windows.Forms.MenuItem menuItem_Kilo;
        private System.Windows.Forms.MenuItem menuItem_Arroba;
        private System.Data.DataSet dataSet2;


        
       
       
       
     
        
        
        
        
     
   

        








    }
}

