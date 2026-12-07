namespace PrjSafraCacauNOVO
{
    partial class FormTesteGraficosV2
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
            this.cartesianChartV2 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTesteBasico = new System.Windows.Forms.Button();
            this.btnTesteLinhas = new System.Windows.Forms.Button();
            this.btnTesteColunas = new System.Windows.Forms.Button();
            this.btnTesteMisto = new System.Windows.Forms.Button();
            this.btnTesteComCores = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cartesianChartV2
            // 
            this.cartesianChartV2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cartesianChartV2.Location = new System.Drawing.Point(12, 80);
            this.cartesianChartV2.Name = "cartesianChartV2";
            this.cartesianChartV2.Size = new System.Drawing.Size(976, 558);
            this.cartesianChartV2.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.lblTitulo);
            this.panel1.Controls.Add(this.btnTesteComCores);
            this.panel1.Controls.Add(this.btnTesteMisto);
            this.panel1.Controls.Add(this.btnTesteColunas);
            this.panel1.Controls.Add(this.btnTesteLinhas);
            this.panel1.Controls.Add(this.btnTesteBasico);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1000, 70);
            this.panel1.TabIndex = 1;
            // 
            // btnTesteBasico
            // 
            this.btnTesteBasico.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnTesteBasico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTesteBasico.ForeColor = System.Drawing.Color.White;
            this.btnTesteBasico.Location = new System.Drawing.Point(12, 35);
            this.btnTesteBasico.Name = "btnTesteBasico";
            this.btnTesteBasico.Size = new System.Drawing.Size(120, 30);
            this.btnTesteBasico.TabIndex = 0;
            this.btnTesteBasico.Text = "Teste Básico";
            this.btnTesteBasico.UseVisualStyleBackColor = false;
            this.btnTesteBasico.Click += new System.EventHandler(this.btnTesteBasico_Click);
            // 
            // btnTesteLinhas
            // 
            this.btnTesteLinhas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnTesteLinhas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTesteLinhas.ForeColor = System.Drawing.Color.White;
            this.btnTesteLinhas.Location = new System.Drawing.Point(138, 35);
            this.btnTesteLinhas.Name = "btnTesteLinhas";
            this.btnTesteLinhas.Size = new System.Drawing.Size(120, 30);
            this.btnTesteLinhas.TabIndex = 1;
            this.btnTesteLinhas.Text = "Teste Linhas";
            this.btnTesteLinhas.UseVisualStyleBackColor = false;
            this.btnTesteLinhas.Click += new System.EventHandler(this.btnTesteLinhas_Click);
            // 
            // btnTesteColunas
            // 
            this.btnTesteColunas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnTesteColunas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTesteColunas.ForeColor = System.Drawing.Color.White;
            this.btnTesteColunas.Location = new System.Drawing.Point(264, 35);
            this.btnTesteColunas.Name = "btnTesteColunas";
            this.btnTesteColunas.Size = new System.Drawing.Size(120, 30);
            this.btnTesteColunas.TabIndex = 2;
            this.btnTesteColunas.Text = "Teste Colunas";
            this.btnTesteColunas.UseVisualStyleBackColor = false;
            this.btnTesteColunas.Click += new System.EventHandler(this.btnTesteColunas_Click);
            // 
            // btnTesteMisto
            // 
            this.btnTesteMisto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnTesteMisto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTesteMisto.ForeColor = System.Drawing.Color.White;
            this.btnTesteMisto.Location = new System.Drawing.Point(390, 35);
            this.btnTesteMisto.Name = "btnTesteMisto";
            this.btnTesteMisto.Size = new System.Drawing.Size(120, 30);
            this.btnTesteMisto.TabIndex = 3;
            this.btnTesteMisto.Text = "Teste Misto";
            this.btnTesteMisto.UseVisualStyleBackColor = false;
            this.btnTesteMisto.Click += new System.EventHandler(this.btnTesteMisto_Click);
            // 
            // btnTesteComCores
            // 
            this.btnTesteComCores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnTesteComCores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTesteComCores.ForeColor = System.Drawing.Color.White;
            this.btnTesteComCores.Location = new System.Drawing.Point(516, 35);
            this.btnTesteComCores.Name = "btnTesteComCores";
            this.btnTesteComCores.Size = new System.Drawing.Size(120, 30);
            this.btnTesteComCores.TabIndex = 4;
            this.btnTesteComCores.Text = "Teste Com Cores";
            this.btnTesteComCores.UseVisualStyleBackColor = false;
            this.btnTesteComCores.Click += new System.EventHandler(this.btnTesteComCores_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitulo.Location = new System.Drawing.Point(12, 5);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(462, 25);
            this.lblTitulo.TabIndex = 5;
            this.lblTitulo.Text = "🧪 Form de Teste - LiveChartsCore 2.0 (ClassGraficosV2)";
            // 
            // FormTesteGraficosV2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cartesianChartV2);
            this.Name = "FormTesteGraficosV2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🧪 Teste LiveChartsCore 2.0 - ClassGraficosV2";
            this.Load += new System.EventHandler(this.FormTesteGraficosV2_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChartV2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTesteBasico;
        private System.Windows.Forms.Button btnTesteLinhas;
        private System.Windows.Forms.Button btnTesteColunas;
        private System.Windows.Forms.Button btnTesteMisto;
        private System.Windows.Forms.Button btnTesteComCores;
        private System.Windows.Forms.Label lblTitulo;
    }
}
