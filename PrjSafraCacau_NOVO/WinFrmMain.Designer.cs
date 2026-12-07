namespace PrjSafraCacauNOVO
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
            MenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            MenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            panel1 = new System.Windows.Forms.Panel();
            btnMensal = new System.Windows.Forms.Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            rbNSelect = new System.Windows.Forms.RadioButton();
            rbSaf = new System.Windows.Forms.RadioButton();
            rbSelect = new System.Windows.Forms.RadioButton();
            rbTodas = new System.Windows.Forms.RadioButton();
            gbModoData = new System.Windows.Forms.GroupBox();
            rbDataApronte = new System.Windows.Forms.RadioButton();
            rbDataCampo = new System.Windows.Forms.RadioButton();
            btnExcel = new System.Windows.Forms.Button();
            btnProdTipo = new System.Windows.Forms.Button();
            Button2 = new System.Windows.Forms.Button();
            NumericUpDown1 = new System.Windows.Forms.NumericUpDown();
            dtData2 = new System.Windows.Forms.DateTimePicker();
            dtData1 = new System.Windows.Forms.DateTimePicker();
            Button1 = new System.Windows.Forms.Button();
            MenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            MenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            menuAutentica = new System.Windows.Forms.ToolStripMenuItem();
            menuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            MenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            MenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            menuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            menuItem_Kilo = new System.Windows.Forms.ToolStripMenuItem();
            menuItem_Arroba = new System.Windows.Forms.ToolStripMenuItem();
            menuItem_Percentual = new System.Windows.Forms.ToolStripMenuItem();
            MainMenu1 = new System.Windows.Forms.MenuStrip();
            relatóriosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            disponibilidadeEstoqueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            economicoExcelModeloTimacToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            DataSet1 = new System.Data.DataSet();
            OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            dataSet2 = new System.Data.DataSet();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printDialog1 = new System.Windows.Forms.PrintDialog();
            TPSetorQuadra = new System.Windows.Forms.TabPage();
            DGViewQuadrasSetor = new System.Windows.Forms.DataGridView();
            TPQuadras = new System.Windows.Forms.TabPage();
            DGViewQuadras = new System.Windows.Forms.DataGridView();
            TPGlebas = new System.Windows.Forms.TabPage();
            DGViewGlebas = new System.Windows.Forms.DataGridView();
            TPSetores = new System.Windows.Forms.TabPage();
            pnGraficos = new System.Windows.Forms.Panel();
            groupBox2 = new System.Windows.Forms.GroupBox();
            rbProdutividade = new System.Windows.Forms.RadioButton();
            rbProducao = new System.Windows.Forms.RadioButton();
            btnSalveGrafico = new System.Windows.Forms.Button();
            tabControl2 = new System.Windows.Forms.TabControl();
            sbTotal = new System.Windows.Forms.StatusStrip();
            TabControl1 = new System.Windows.Forms.TabControl();
            ptDataGridView1 = new System.Windows.Forms.DataGridView();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            gbModoData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumericUpDown1).BeginInit();
            MainMenu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataSet1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataSet2).BeginInit();
            TPSetorQuadra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGViewQuadrasSetor).BeginInit();
            TPQuadras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGViewQuadras).BeginInit();
            TPGlebas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGViewGlebas).BeginInit();
            TPSetores.SuspendLayout();
            pnGraficos.SuspendLayout();
            groupBox2.SuspendLayout();
            TabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ptDataGridView1).BeginInit();
            SuspendLayout();
            // 
            // MenuItem5
            // 
            MenuItem5.Name = "MenuItem5";
            MenuItem5.Size = new System.Drawing.Size(303, 26);
            MenuItem5.Text = "Produtividade por 1.000 plantas";
            MenuItem5.Visible = false;
            MenuItem5.Click += MenuItem4_Click;
            // 
            // MenuItem6
            // 
            MenuItem6.Name = "MenuItem6";
            MenuItem6.Size = new System.Drawing.Size(32, 19);
            // 
            // panel1
            // 
            panel1.Controls.Add(btnMensal);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(gbModoData);
            panel1.Controls.Add(btnExcel);
            panel1.Controls.Add(btnProdTipo);
            panel1.Controls.Add(Button2);
            panel1.Controls.Add(NumericUpDown1);
            panel1.Controls.Add(dtData2);
            panel1.Controls.Add(dtData1);
            panel1.Controls.Add(Button1);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 28);
            panel1.Margin = new System.Windows.Forms.Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1504, 81);
            panel1.TabIndex = 7;
            // 
            // btnMensal
            // 
            btnMensal.Enabled = false;
            btnMensal.Location = new System.Drawing.Point(827, 22);
            btnMensal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            btnMensal.Name = "btnMensal";
            btnMensal.Size = new System.Drawing.Size(75, 35);
            btnMensal.TabIndex = 20;
            btnMensal.Text = "Mensal";
            btnMensal.UseVisualStyleBackColor = true;
            btnMensal.Click += btnMensal_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbNSelect);
            groupBox1.Controls.Add(rbSaf);
            groupBox1.Controls.Add(rbSelect);
            groupBox1.Controls.Add(rbTodas);
            groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F);
            groupBox1.Location = new System.Drawing.Point(397, 6);
            groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            groupBox1.Size = new System.Drawing.Size(325, 66);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "Agrupe Quadras";
            // 
            // rbNSelect
            // 
            rbNSelect.AutoSize = true;
            rbNSelect.Location = new System.Drawing.Point(232, 22);
            rbNSelect.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            rbNSelect.Name = "rbNSelect";
            rbNSelect.Size = new System.Drawing.Size(64, 17);
            rbNSelect.TabIndex = 19;
            rbNSelect.Text = "NSelect";
            rbNSelect.UseVisualStyleBackColor = true;
            rbNSelect.CheckedChanged += rbNSelect_CheckedChanged;
            // 
            // rbSaf
            // 
            rbSaf.AutoSize = true;
            rbSaf.Location = new System.Drawing.Point(156, 22);
            rbSaf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            rbSaf.Name = "rbSaf";
            rbSaf.Size = new System.Drawing.Size(48, 17);
            rbSaf.TabIndex = 18;
            rbSaf.Text = "SAF";
            rbSaf.UseVisualStyleBackColor = true;
            rbSaf.CheckedChanged += rbSaf_CheckedChanged;
            // 
            // rbSelect
            // 
            rbSelect.AutoSize = true;
            rbSelect.Location = new System.Drawing.Point(77, 22);
            rbSelect.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            rbSelect.Name = "rbSelect";
            rbSelect.Size = new System.Drawing.Size(57, 17);
            rbSelect.TabIndex = 17;
            rbSelect.Text = "Select";
            rbSelect.UseVisualStyleBackColor = true;
            rbSelect.CheckedChanged += rbSelect_CheckedChanged;
            // 
            // rbTodas
            // 
            rbTodas.AutoSize = true;
            rbTodas.Checked = true;
            rbTodas.Location = new System.Drawing.Point(5, 22);
            rbTodas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            rbTodas.Name = "rbTodas";
            rbTodas.Size = new System.Drawing.Size(56, 17);
            rbTodas.TabIndex = 16;
            rbTodas.TabStop = true;
            rbTodas.Text = "Todas";
            rbTodas.UseVisualStyleBackColor = true;
            rbTodas.CheckedChanged += rbTodas_CheckedChanged;
            //
            // gbModoData
            //
            gbModoData.Controls.Add(rbDataCampo);
            gbModoData.Controls.Add(rbDataApronte);
            gbModoData.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F);
            gbModoData.Location = new System.Drawing.Point(24, 40);
            gbModoData.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            gbModoData.Name = "gbModoData";
            gbModoData.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            gbModoData.Size = new System.Drawing.Size(366, 38);
            gbModoData.TabIndex = 21;
            gbModoData.TabStop = false;
            gbModoData.Text = "Período pela data de";
            //
            // rbDataApronte
            //
            rbDataApronte.AutoSize = true;
            rbDataApronte.Checked = true;
            rbDataApronte.Location = new System.Drawing.Point(8, 15);
            rbDataApronte.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            rbDataApronte.Name = "rbDataApronte";
            rbDataApronte.Size = new System.Drawing.Size(118, 17);
            rbDataApronte.TabIndex = 0;
            rbDataApronte.TabStop = true;
            rbDataApronte.Text = "Lote pronto (apronte)";
            rbDataApronte.UseVisualStyleBackColor = true;
            //
            // rbDataCampo
            //
            rbDataCampo.AutoSize = true;
            rbDataCampo.Location = new System.Drawing.Point(170, 15);
            rbDataCampo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            rbDataCampo.Name = "rbDataCampo";
            rbDataCampo.Size = new System.Drawing.Size(120, 17);
            rbDataCampo.TabIndex = 1;
            rbDataCampo.Text = "Campo (colheita)";
            rbDataCampo.UseVisualStyleBackColor = true;
            //
            // btnExcel
            // 
            btnExcel.Location = new System.Drawing.Point(1121, 22);
            btnExcel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new System.Drawing.Size(81, 35);
            btnExcel.TabIndex = 14;
            btnExcel.Text = "&Excel";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnProdTipo
            // 
            btnProdTipo.Enabled = false;
            btnProdTipo.Location = new System.Drawing.Point(915, 22);
            btnProdTipo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            btnProdTipo.Name = "btnProdTipo";
            btnProdTipo.Size = new System.Drawing.Size(109, 38);
            btnProdTipo.TabIndex = 13;
            btnProdTipo.Text = "Produção Tipo";
            btnProdTipo.UseVisualStyleBackColor = true;
            btnProdTipo.Click += button3_Click;
            // 
            // Button2
            // 
            Button2.Location = new System.Drawing.Point(1032, 22);
            Button2.Margin = new System.Windows.Forms.Padding(5);
            Button2.Name = "Button2";
            Button2.Size = new System.Drawing.Size(81, 35);
            Button2.TabIndex = 12;
            Button2.Text = "Imprimir";
            Button2.Click += Button2_Click;
            // 
            // NumericUpDown1
            // 
            NumericUpDown1.Location = new System.Drawing.Point(339, 9);
            NumericUpDown1.Margin = new System.Windows.Forms.Padding(5);
            NumericUpDown1.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            NumericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumericUpDown1.Name = "NumericUpDown1";
            NumericUpDown1.Size = new System.Drawing.Size(51, 27);
            NumericUpDown1.TabIndex = 11;
            NumericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtData2
            // 
            dtData2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtData2.Location = new System.Drawing.Point(173, 9);
            dtData2.Margin = new System.Windows.Forms.Padding(5);
            dtData2.Name = "dtData2";
            dtData2.Size = new System.Drawing.Size(137, 27);
            dtData2.TabIndex = 10;
            dtData2.ValueChanged += dtData2_ValueChanged;
            // 
            // dtData1
            // 
            dtData1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtData1.Location = new System.Drawing.Point(24, 9);
            dtData1.Margin = new System.Windows.Forms.Padding(5);
            dtData1.Name = "dtData1";
            dtData1.Size = new System.Drawing.Size(132, 27);
            dtData1.TabIndex = 9;
            dtData1.ValueChanged += dtData1_ValueChanged;
            // 
            // Button1
            // 
            Button1.Location = new System.Drawing.Point(731, 22);
            Button1.Margin = new System.Windows.Forms.Padding(5);
            Button1.Name = "Button1";
            Button1.Size = new System.Drawing.Size(83, 35);
            Button1.TabIndex = 8;
            Button1.Text = "Consulta";
            Button1.Click += Button1_Click;
            // 
            // MenuItem1
            // 
            MenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MenuItem2, menuAutentica, menuItem8 });
            MenuItem1.Name = "MenuItem1";
            MenuItem1.Size = new System.Drawing.Size(81, 24);
            MenuItem1.Text = "Arquivos";
            // 
            // MenuItem2
            // 
            MenuItem2.Name = "MenuItem2";
            MenuItem2.Size = new System.Drawing.Size(179, 26);
            MenuItem2.Text = "Diretorios";
            MenuItem2.Click += MenuItem2_Click;
            // 
            // menuAutentica
            // 
            menuAutentica.Name = "menuAutentica";
            menuAutentica.Size = new System.Drawing.Size(179, 26);
            menuAutentica.Text = "Autenticação";
            menuAutentica.Click += menuAutentica_Click;
            // 
            // menuItem8
            // 
            menuItem8.Name = "menuItem8";
            menuItem8.Size = new System.Drawing.Size(179, 26);
            menuItem8.Text = "&Sair";
            menuItem8.Click += menuItem8_Click;
            // 
            // MenuItem3
            // 
            MenuItem3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MenuItem4, MenuItem5, menuItem9, menuItem_Percentual });
            MenuItem3.Name = "MenuItem3";
            MenuItem3.Size = new System.Drawing.Size(60, 24);
            MenuItem3.Text = "Exibir";
            // 
            // MenuItem4
            // 
            MenuItem4.Name = "MenuItem4";
            MenuItem4.Size = new System.Drawing.Size(303, 26);
            MenuItem4.Text = "Produção em Curso";
            MenuItem4.Click += MenuItem4_Click;
            // 
            // menuItem9
            // 
            menuItem9.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuItem_Kilo, menuItem_Arroba });
            menuItem9.Name = "menuItem9";
            menuItem9.Size = new System.Drawing.Size(303, 26);
            menuItem9.Text = "Padrão Unidade";
            // 
            // menuItem_Kilo
            // 
            menuItem_Kilo.Name = "menuItem_Kilo";
            menuItem_Kilo.Size = new System.Drawing.Size(161, 26);
            menuItem_Kilo.Text = "Kilograma";
            menuItem_Kilo.Click += menuItem_Kilo_Click;
            // 
            // menuItem_Arroba
            // 
            menuItem_Arroba.Checked = true;
            menuItem_Arroba.CheckState = System.Windows.Forms.CheckState.Checked;
            menuItem_Arroba.Name = "menuItem_Arroba";
            menuItem_Arroba.Size = new System.Drawing.Size(161, 26);
            menuItem_Arroba.Text = "Arrobas";
            menuItem_Arroba.Click += menuItem_Arroba_Click;
            // 
            // menuItem_Percentual
            // 
            menuItem_Percentual.Name = "menuItem_Percentual";
            menuItem_Percentual.Size = new System.Drawing.Size(303, 26);
            menuItem_Percentual.Text = "Tipo Cacau Percentual";
            menuItem_Percentual.Visible = false;
            menuItem_Percentual.Click += menu_ProdutoTp_Percenual_Click;
            // 
            // MainMenu1
            // 
            MainMenu1.ImageScalingSize = new System.Drawing.Size(20, 20);
            MainMenu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { MenuItem1, MenuItem3, relatóriosToolStripMenuItem });
            MainMenu1.Location = new System.Drawing.Point(0, 0);
            MainMenu1.Name = "MainMenu1";
            MainMenu1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            MainMenu1.Size = new System.Drawing.Size(1504, 28);
            MainMenu1.TabIndex = 0;
            // 
            // relatóriosToolStripMenuItem
            // 
            relatóriosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { disponibilidadeEstoqueToolStripMenuItem, economicoExcelModeloTimacToolStripMenuItem });
            relatóriosToolStripMenuItem.Name = "relatóriosToolStripMenuItem";
            relatóriosToolStripMenuItem.Size = new System.Drawing.Size(90, 24);
            relatóriosToolStripMenuItem.Text = "&Relatórios";
            // 
            // disponibilidadeEstoqueToolStripMenuItem
            // 
            disponibilidadeEstoqueToolStripMenuItem.Name = "disponibilidadeEstoqueToolStripMenuItem";
            disponibilidadeEstoqueToolStripMenuItem.Size = new System.Drawing.Size(310, 26);
            disponibilidadeEstoqueToolStripMenuItem.Text = "&Disponibilidade Estoque";
            disponibilidadeEstoqueToolStripMenuItem.Click += disponibilidadeEstoqueToolStripMenuItem_Click;
            // 
            // economicoExcelModeloTimacToolStripMenuItem
            // 
            economicoExcelModeloTimacToolStripMenuItem.Name = "economicoExcelModeloTimacToolStripMenuItem";
            economicoExcelModeloTimacToolStripMenuItem.Size = new System.Drawing.Size(310, 26);
            economicoExcelModeloTimacToolStripMenuItem.Text = "Economico(Excel) Modelo Timac";
            economicoExcelModeloTimacToolStripMenuItem.Click += economicoExcelModeloTimacToolStripMenuItem_Click;
            // 
            // DataSet1
            // 
            DataSet1.DataSetName = "NewDataSet";
            DataSet1.Locale = new System.Globalization.CultureInfo("pt-BR");
            // 
            // OpenFileDialog1
            // 
            OpenFileDialog1.FileName = "openFileDialog1";
            // 
            // dataSet2
            // 
            dataSet2.DataSetName = "NewDataSet";
            dataSet2.Locale = new System.Globalization.CultureInfo("pt-BR");
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printDialog1
            // 
            printDialog1.UseEXDialog = true;
            // 
            // TPSetorQuadra
            // 
            TPSetorQuadra.Controls.Add(DGViewQuadrasSetor);
            TPSetorQuadra.Location = new System.Drawing.Point(4, 29);
            TPSetorQuadra.Margin = new System.Windows.Forms.Padding(5);
            TPSetorQuadra.Name = "TPSetorQuadra";
            TPSetorQuadra.Size = new System.Drawing.Size(1496, 832);
            TPSetorQuadra.TabIndex = 3;
            TPSetorQuadra.Text = "Setor/Quadra";
            // 
            // DGViewQuadrasSetor
            // 
            DGViewQuadrasSetor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGViewQuadrasSetor.Dock = System.Windows.Forms.DockStyle.Top;
            DGViewQuadrasSetor.Location = new System.Drawing.Point(0, 0);
            DGViewQuadrasSetor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            DGViewQuadrasSetor.Name = "DGViewQuadrasSetor";
            DGViewQuadrasSetor.RowHeadersWidth = 51;
            DGViewQuadrasSetor.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            DGViewQuadrasSetor.Size = new System.Drawing.Size(1496, 874);
            DGViewQuadrasSetor.TabIndex = 1;
            // 
            // TPQuadras
            // 
            TPQuadras.Controls.Add(DGViewQuadras);
            TPQuadras.Location = new System.Drawing.Point(4, 29);
            TPQuadras.Margin = new System.Windows.Forms.Padding(5);
            TPQuadras.Name = "TPQuadras";
            TPQuadras.Size = new System.Drawing.Size(1496, 832);
            TPQuadras.TabIndex = 2;
            TPQuadras.Text = "QUADRAS";
            // 
            // DGViewQuadras
            // 
            DGViewQuadras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGViewQuadras.Dock = System.Windows.Forms.DockStyle.Top;
            DGViewQuadras.Location = new System.Drawing.Point(0, 0);
            DGViewQuadras.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            DGViewQuadras.Name = "DGViewQuadras";
            DGViewQuadras.RowHeadersWidth = 51;
            DGViewQuadras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            DGViewQuadras.Size = new System.Drawing.Size(1496, 884);
            DGViewQuadras.TabIndex = 0;
            // 
            // TPGlebas
            // 
            TPGlebas.Controls.Add(DGViewGlebas);
            TPGlebas.Location = new System.Drawing.Point(4, 29);
            TPGlebas.Margin = new System.Windows.Forms.Padding(5);
            TPGlebas.Name = "TPGlebas";
            TPGlebas.Size = new System.Drawing.Size(1496, 832);
            TPGlebas.TabIndex = 1;
            TPGlebas.Text = "GLEBAS";
            // 
            // DGViewGlebas
            // 
            DGViewGlebas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGViewGlebas.Dock = System.Windows.Forms.DockStyle.Top;
            DGViewGlebas.Location = new System.Drawing.Point(0, 0);
            DGViewGlebas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            DGViewGlebas.Name = "DGViewGlebas";
            DGViewGlebas.RowHeadersWidth = 51;
            DGViewGlebas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            DGViewGlebas.Size = new System.Drawing.Size(1496, 918);
            DGViewGlebas.TabIndex = 0;
            // 
            // TPSetores
            // 
            TPSetores.AutoScroll = true;
            TPSetores.Controls.Add(ptDataGridView1);
            TPSetores.Controls.Add(pnGraficos);
            TPSetores.Controls.Add(sbTotal);
            TPSetores.Location = new System.Drawing.Point(4, 29);
            TPSetores.Margin = new System.Windows.Forms.Padding(5);
            TPSetores.Name = "TPSetores";
            TPSetores.Size = new System.Drawing.Size(1496, 832);
            TPSetores.TabIndex = 0;
            TPSetores.Text = "SETORES / DETALHES";
            // 
            // pnGraficos
            // 
            pnGraficos.Controls.Add(groupBox2);
            pnGraficos.Controls.Add(btnSalveGrafico);
            pnGraficos.Controls.Add(tabControl2);
            pnGraficos.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnGraficos.Location = new System.Drawing.Point(0, 344);
            pnGraficos.Name = "pnGraficos";
            pnGraficos.Size = new System.Drawing.Size(1496, 488);
            pnGraficos.TabIndex = 4;
            pnGraficos.Paint += pnGraficos_Paint;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbProdutividade);
            groupBox2.Controls.Add(rbProducao);
            groupBox2.Location = new System.Drawing.Point(22, 95);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(146, 98);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            // 
            // rbProdutividade
            // 
            rbProdutividade.AutoSize = true;
            rbProdutividade.Location = new System.Drawing.Point(13, 62);
            rbProdutividade.Name = "rbProdutividade";
            rbProdutividade.Size = new System.Drawing.Size(123, 24);
            rbProdutividade.TabIndex = 1;
            rbProdutividade.Text = "Produtividade";
            rbProdutividade.UseVisualStyleBackColor = true;
            rbProdutividade.CheckedChanged += rbProdutividade_CheckedChanged;
            // 
            // rbProducao
            // 
            rbProducao.AutoSize = true;
            rbProducao.Checked = true;
            rbProducao.Location = new System.Drawing.Point(13, 29);
            rbProducao.Name = "rbProducao";
            rbProducao.Size = new System.Drawing.Size(93, 24);
            rbProducao.TabIndex = 0;
            rbProducao.TabStop = true;
            rbProducao.Text = "Produção";
            rbProducao.UseVisualStyleBackColor = true;
            rbProducao.CheckedChanged += rbProducao_CheckedChanged;
            // 
            // btnSalveGrafico
            // 
            btnSalveGrafico.Location = new System.Drawing.Point(20, 55);
            btnSalveGrafico.Name = "btnSalveGrafico";
            btnSalveGrafico.Size = new System.Drawing.Size(119, 29);
            btnSalveGrafico.TabIndex = 1;
            btnSalveGrafico.Text = "Salve &Graficos";
            btnSalveGrafico.UseVisualStyleBackColor = true;
            btnSalveGrafico.Click += button3_Click_1;
            // 
            // tabControl2
            // 
            tabControl2.Location = new System.Drawing.Point(178, 3);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new System.Drawing.Size(1061, 452);
            tabControl2.TabIndex = 0;
            // 
            // sbTotal
            // 
            sbTotal.Dock = System.Windows.Forms.DockStyle.None;
            sbTotal.ImageScalingSize = new System.Drawing.Size(20, 20);
            sbTotal.Location = new System.Drawing.Point(9, 283);
            sbTotal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            sbTotal.Name = "sbTotal";
            sbTotal.Size = new System.Drawing.Size(202, 22);
            sbTotal.SizingGrip = false;
            sbTotal.TabIndex = 3;
            // 
            // TabControl1
            // 
            TabControl1.Controls.Add(TPSetores);
            TabControl1.Controls.Add(TPGlebas);
            TabControl1.Controls.Add(TPQuadras);
            TabControl1.Controls.Add(TPSetorQuadra);
            TabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            TabControl1.Location = new System.Drawing.Point(0, 109);
            TabControl1.Margin = new System.Windows.Forms.Padding(5);
            TabControl1.Name = "TabControl1";
            TabControl1.SelectedIndex = 0;
            TabControl1.Size = new System.Drawing.Size(1504, 865);
            TabControl1.TabIndex = 8;
            TabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
            TabControl1.Selecting += TabControl1_Selecting;
            // 
            // ptDataGridView1
            // 
            ptDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ptDataGridView1.Dock = System.Windows.Forms.DockStyle.Top;
            ptDataGridView1.Location = new System.Drawing.Point(0, 0);
            ptDataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            ptDataGridView1.Name = "ptDataGridView1";
            ptDataGridView1.RowHeadersWidth = 51;
            ptDataGridView1.Size = new System.Drawing.Size(1496, 257);
            ptDataGridView1.TabIndex = 5;
            // 
            // TWinFormSafra
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new System.Drawing.Size(1504, 974);
            Controls.Add(TabControl1);
            Controls.Add(panel1);
            Controls.Add(MainMenu1);
            ImeMode = System.Windows.Forms.ImeMode.Off;
            MainMenuStrip = MainMenu1;
            Margin = new System.Windows.Forms.Padding(5);
            Name = "TWinFormSafra";
            Text = "M.Libanio Agrícola S.A. - Acompanhamento da Produção de Cacau ";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbModoData.ResumeLayout(false);
            gbModoData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumericUpDown1).EndInit();
            MainMenu1.ResumeLayout(false);
            MainMenu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataSet1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataSet2).EndInit();
            TPSetorQuadra.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGViewQuadrasSetor).EndInit();
            TPQuadras.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGViewQuadras).EndInit();
            TPGlebas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGViewGlebas).EndInit();
            TPSetores.ResumeLayout(false);
            TPSetores.PerformLayout();
            pnGraficos.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            TabControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ptDataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem MenuItem1, MenuItem2, MenuItem3, MenuItem4, MenuItem5, MenuItem6;
        private System.Windows.Forms.MenuStrip MainMenu1;
        System.Windows.Forms.FolderBrowserDialog FolderBrowserDialog1;
        //System.Data.DataColumn DataColumn1;
        System.Data.DataSet DataSet1;
        System.Windows.Forms.Button Button2;
        System.Windows.Forms.NumericUpDown NumericUpDown1;
        System.Windows.Forms.DateTimePicker dtData1,dtData2;
        System.Windows.Forms.Button Button1;
        private System.Windows.Forms.OpenFileDialog OpenFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem menuItem8;
        private System.Windows.Forms.ToolStripMenuItem menuItem9;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Kilo;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Arroba;
        private System.Data.DataSet dataSet2;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Percentual;
        private System.Windows.Forms.Button btnProdTipo;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbNSelect;
        private System.Windows.Forms.RadioButton rbSaf;
        private System.Windows.Forms.RadioButton rbSelect;
        private System.Windows.Forms.RadioButton rbTodas;
        private System.Windows.Forms.GroupBox gbModoData;
        private System.Windows.Forms.RadioButton rbDataApronte;
        private System.Windows.Forms.RadioButton rbDataCampo;
        private System.Windows.Forms.TabPage TPSetorQuadra;
        private System.Windows.Forms.DataGridView DGViewQuadrasSetor;
        private System.Windows.Forms.TabPage TPQuadras;
        private System.Windows.Forms.DataGridView DGViewQuadras;
        private System.Windows.Forms.TabPage TPGlebas;
        private System.Windows.Forms.DataGridView DGViewGlebas;
        private System.Windows.Forms.TabPage TPSetores;
        private System.Windows.Forms.TabControl TabControl1;
        private System.Windows.Forms.Button btnMensal;
        private System.Windows.Forms.StatusStrip sbTotal;
        private System.Windows.Forms.ToolStripMenuItem relatóriosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem economicoExcelModeloTimacToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disponibilidadeEstoqueToolStripMenuItem;
        private System.Windows.Forms.Panel pnGraficos;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.Button btnSalveGrafico;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbProdutividade;
        private System.Windows.Forms.RadioButton rbProducao;
        private System.Windows.Forms.ToolStripMenuItem menuAutentica;
        private System.Windows.Forms.DataGridView ptDataGridView1;
    }
}

