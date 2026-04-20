namespace SafraCacauMLSA
{
    partial class FrmPrevisao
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            panel1 = new System.Windows.Forms.Panel();
            mtxDias = new System.Windows.Forms.MaskedTextBox();
            lbDiasProduto = new System.Windows.Forms.Label();
            cbPorPlanta = new System.Windows.Forms.CheckBox();
            lbPlantas = new System.Windows.Forms.Label();
            txmaskGrupo = new System.Windows.Forms.MaskedTextBox();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            txQuadra = new System.Windows.Forms.TextBox();
            txSetor = new System.Windows.Forms.TextBox();
            dtDate2 = new System.Windows.Forms.DateTimePicker();
            dtDate1 = new System.Windows.Forms.DateTimePicker();
            button1 = new System.Windows.Forms.Button();
            tabControl1 = new System.Windows.Forms.TabControl();
            tabDados = new System.Windows.Forms.TabPage();
            pnOutros = new System.Windows.Forms.Panel();
            dgvOutros = new System.Windows.Forms.DataGridView();
            pnVassouras = new System.Windows.Forms.Panel();
            dgvVassouras = new System.Windows.Forms.DataGridView();
            pnPecos = new System.Windows.Forms.Panel();
            dgvPecos = new System.Windows.Forms.DataGridView();
            pnFrutos = new System.Windows.Forms.Panel();
            dgvFrutos = new System.Windows.Forms.DataGridView();
            tabPage2 = new System.Windows.Forms.TabPage();
            tabControl2 = new System.Windows.Forms.TabControl();
            tabPage1 = new System.Windows.Forms.TabPage();
            tabPage3 = new System.Windows.Forms.TabPage();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabDados.SuspendLayout();
            pnOutros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOutros).BeginInit();
            pnVassouras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVassouras).BeginInit();
            pnPecos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPecos).BeginInit();
            pnFrutos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFrutos).BeginInit();
            tabPage2.SuspendLayout();
            tabControl2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(mtxDias);
            panel1.Controls.Add(lbDiasProduto);
            panel1.Controls.Add(cbPorPlanta);
            panel1.Controls.Add(lbPlantas);
            panel1.Controls.Add(txmaskGrupo);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txQuadra);
            panel1.Controls.Add(txSetor);
            panel1.Controls.Add(dtDate2);
            panel1.Controls.Add(dtDate1);
            panel1.Controls.Add(button1);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1477, 53);
            panel1.TabIndex = 0;
            // 
            // mtxDias
            // 
            mtxDias.Location = new System.Drawing.Point(1260, 14);
            mtxDias.Mask = "000";
            mtxDias.Name = "mtxDias";
            mtxDias.Size = new System.Drawing.Size(37, 27);
            mtxDias.TabIndex = 12;
            // 
            // lbDiasProduto
            // 
            lbDiasProduto.AutoSize = true;
            lbDiasProduto.Location = new System.Drawing.Point(1069, 17);
            lbDiasProduto.Name = "lbDiasProduto";
            lbDiasProduto.Size = new System.Drawing.Size(185, 20);
            lbDiasProduto.TabIndex = 11;
            lbDiasProduto.Text = "Produção(dias) Pós Coleta:";
            // 
            // cbPorPlanta
            // 
            cbPorPlanta.AutoSize = true;
            cbPorPlanta.Location = new System.Drawing.Point(1354, 14);
            cbPorPlanta.Name = "cbPorPlanta";
            cbPorPlanta.Size = new System.Drawing.Size(97, 24);
            cbPorPlanta.TabIndex = 10;
            cbPorPlanta.Text = "Por Planta";
            cbPorPlanta.UseVisualStyleBackColor = true;
            cbPorPlanta.CheckedChanged += cbPorPlanta_CheckedChanged;
            // 
            // lbPlantas
            // 
            lbPlantas.AutoSize = true;
            lbPlantas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lbPlantas.Location = new System.Drawing.Point(815, 17);
            lbPlantas.Name = "lbPlantas";
            lbPlantas.Size = new System.Drawing.Size(166, 20);
            lbPlantas.TabIndex = 9;
            lbPlantas.Text = "Plantas Acompanhadas:";
            // 
            // txmaskGrupo
            // 
            txmaskGrupo.Location = new System.Drawing.Point(649, 15);
            txmaskGrupo.Mask = "00";
            txmaskGrupo.Name = "txmaskGrupo";
            txmaskGrupo.Size = new System.Drawing.Size(21, 27);
            txmaskGrupo.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(590, 17);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(53, 20);
            label3.TabIndex = 7;
            label3.Text = "Grupo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(433, 19);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(61, 20);
            label2.TabIndex = 6;
            label2.Text = "Quadra:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(275, 19);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(47, 20);
            label1.TabIndex = 5;
            label1.Text = "Setor:";
            // 
            // txQuadra
            // 
            txQuadra.Location = new System.Drawing.Point(500, 14);
            txQuadra.Name = "txQuadra";
            txQuadra.Size = new System.Drawing.Size(76, 27);
            txQuadra.TabIndex = 4;
            // 
            // txSetor
            // 
            txSetor.Location = new System.Drawing.Point(336, 16);
            txSetor.Name = "txSetor";
            txSetor.Size = new System.Drawing.Size(83, 27);
            txSetor.TabIndex = 3;
            // 
            // dtDate2
            // 
            dtDate2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtDate2.Location = new System.Drawing.Point(133, 14);
            dtDate2.Name = "dtDate2";
            dtDate2.Size = new System.Drawing.Size(109, 27);
            dtDate2.TabIndex = 2;
            // 
            // dtDate1
            // 
            dtDate1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtDate1.Location = new System.Drawing.Point(14, 14);
            dtDate1.Name = "dtDate1";
            dtDate1.Size = new System.Drawing.Size(109, 27);
            dtDate1.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(697, 14);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "&Consulta";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabDados);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Location = new System.Drawing.Point(0, 53);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(1477, 908);
            tabControl1.TabIndex = 6;
            // 
            // tabDados
            // 
            tabDados.AutoScroll = true;
            tabDados.Controls.Add(pnOutros);
            tabDados.Controls.Add(pnVassouras);
            tabDados.Controls.Add(pnPecos);
            tabDados.Controls.Add(pnFrutos);
            tabDados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            tabDados.Location = new System.Drawing.Point(4, 29);
            tabDados.Name = "tabDados";
            tabDados.Padding = new System.Windows.Forms.Padding(3);
            tabDados.Size = new System.Drawing.Size(1469, 875);
            tabDados.TabIndex = 0;
            tabDados.Text = "Dados";
            tabDados.UseVisualStyleBackColor = true;
            // 
            // pnOutros
            // 
            pnOutros.AutoScroll = true;
            pnOutros.Controls.Add(dgvOutros);
            pnOutros.Dock = System.Windows.Forms.DockStyle.Top;
            pnOutros.Font = new System.Drawing.Font("Segoe UI", 9F);
            pnOutros.Location = new System.Drawing.Point(3, 601);
            pnOutros.Name = "pnOutros";
            pnOutros.Size = new System.Drawing.Size(1463, 229);
            pnOutros.TabIndex = 6;
            // 
            // dgvOutros
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvOutros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvOutros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvOutros.DefaultCellStyle = dataGridViewCellStyle8;
            dgvOutros.Location = new System.Drawing.Point(4, 3);
            dgvOutros.Name = "dgvOutros";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvOutros.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvOutros.RowHeadersWidth = 51;
            dgvOutros.RowTemplate.Height = 29;
            dgvOutros.Size = new System.Drawing.Size(1425, 221);
            dgvOutros.TabIndex = 0;
            // 
            // pnVassouras
            // 
            pnVassouras.AutoScroll = true;
            pnVassouras.Controls.Add(dgvVassouras);
            pnVassouras.Dock = System.Windows.Forms.DockStyle.Top;
            pnVassouras.Font = new System.Drawing.Font("Segoe UI", 9F);
            pnVassouras.Location = new System.Drawing.Point(3, 414);
            pnVassouras.Name = "pnVassouras";
            pnVassouras.Size = new System.Drawing.Size(1463, 187);
            pnVassouras.TabIndex = 4;
            // 
            // dgvVassouras
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvVassouras.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dgvVassouras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvVassouras.DefaultCellStyle = dataGridViewCellStyle11;
            dgvVassouras.Location = new System.Drawing.Point(4, 6);
            dgvVassouras.Name = "dgvVassouras";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvVassouras.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            dgvVassouras.RowHeadersWidth = 51;
            dgvVassouras.RowTemplate.Height = 29;
            dgvVassouras.Size = new System.Drawing.Size(1421, 180);
            dgvVassouras.TabIndex = 0;
            // 
            // pnPecos
            // 
            pnPecos.AutoScroll = true;
            pnPecos.Controls.Add(dgvPecos);
            pnPecos.Dock = System.Windows.Forms.DockStyle.Top;
            pnPecos.Location = new System.Drawing.Point(3, 282);
            pnPecos.Name = "pnPecos";
            pnPecos.Size = new System.Drawing.Size(1463, 132);
            pnPecos.TabIndex = 3;
            // 
            // dgvPecos
            // 
            dgvPecos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPecos.Location = new System.Drawing.Point(3, 0);
            dgvPecos.Name = "dgvPecos";
            dgvPecos.RowHeadersWidth = 51;
            dgvPecos.RowTemplate.Height = 29;
            dgvPecos.Size = new System.Drawing.Size(1434, 132);
            dgvPecos.TabIndex = 0;
            // 
            // pnFrutos
            // 
            pnFrutos.AutoScroll = true;
            pnFrutos.Controls.Add(dgvFrutos);
            pnFrutos.Dock = System.Windows.Forms.DockStyle.Top;
            pnFrutos.Location = new System.Drawing.Point(3, 3);
            pnFrutos.Name = "pnFrutos";
            pnFrutos.Size = new System.Drawing.Size(1463, 279);
            pnFrutos.TabIndex = 2;
            // 
            // dgvFrutos
            // 
            dgvFrutos.AllowUserToAddRows = false;
            dgvFrutos.AllowUserToDeleteRows = false;
            dgvFrutos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFrutos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            dgvFrutos.Location = new System.Drawing.Point(3, 0);
            dgvFrutos.Name = "dgvFrutos";
            dgvFrutos.ReadOnly = true;
            dgvFrutos.RowHeadersWidth = 51;
            dgvFrutos.RowTemplate.Height = 29;
            dgvFrutos.Size = new System.Drawing.Size(1440, 238);
            dgvFrutos.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tabControl2);
            tabPage2.Location = new System.Drawing.Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new System.Windows.Forms.Padding(3);
            tabPage2.Size = new System.Drawing.Size(1469, 875);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Outros";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabControl2
            // 
            tabControl2.Controls.Add(tabPage1);
            tabControl2.Controls.Add(tabPage3);
            tabControl2.Location = new System.Drawing.Point(41, 69);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new System.Drawing.Size(1351, 809);
            tabControl2.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Location = new System.Drawing.Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new System.Windows.Forms.Padding(3);
            tabPage1.Size = new System.Drawing.Size(1343, 776);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new System.Drawing.Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new System.Windows.Forms.Padding(3);
            tabPage3.Size = new System.Drawing.Size(1343, 776);
            tabPage3.TabIndex = 1;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // FrmPrevisao
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1477, 961);
            Controls.Add(tabControl1);
            Controls.Add(panel1);
            Name = "FrmPrevisao";
            Text = "FrmPrevisao";
            Load += FrmPrevisao_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabDados.ResumeLayout(false);
            pnOutros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOutros).EndInit();
            pnVassouras.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVassouras).EndInit();
            pnPecos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPecos).EndInit();
            pnFrutos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFrutos).EndInit();
            tabPage2.ResumeLayout(false);
            tabControl2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dtDate2;
        private System.Windows.Forms.DateTimePicker dtDate1;
        private System.Windows.Forms.TextBox txQuadra;
        private System.Windows.Forms.TextBox txSetor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox txmaskGrupo;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabDados;
        private System.Windows.Forms.Panel pnFrutos;
        private System.Windows.Forms.DataGridView dgvFrutos;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel pnOutros;
        private System.Windows.Forms.DataGridView dgvOutros;
        private System.Windows.Forms.Panel pnVassouras;
        private System.Windows.Forms.DataGridView dgvVassouras;
        private System.Windows.Forms.Panel pnPecos;
        private System.Windows.Forms.DataGridView dgvPecos;
        private System.Windows.Forms.Label lbPlantas;
        private System.Windows.Forms.CheckBox cbPorPlanta;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label lbDiasProduto;
        private System.Windows.Forms.MaskedTextBox mtxDias;
        //private System.Windows.Forms.DataGridView dgvOutros;
    }
}