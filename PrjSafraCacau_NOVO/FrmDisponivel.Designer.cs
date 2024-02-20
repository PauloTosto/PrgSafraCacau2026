namespace PrjSafraCacauNOVO
{
    partial class FrmDisponivel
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtData2 = new System.Windows.Forms.DateTimePicker();
            this.dtData1 = new System.Windows.Forms.DateTimePicker();
            this.BtnConsulta = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgDisponivel = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDisponivel)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dtData2);
            this.panel1.Controls.Add(this.dtData1);
            this.panel1.Controls.Add(this.BtnConsulta);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(999, 73);
            this.panel1.TabIndex = 29;
            // 
            // dtData2
            // 
            this.dtData2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtData2.Location = new System.Drawing.Point(164, 17);
            this.dtData2.Margin = new System.Windows.Forms.Padding(5);
            this.dtData2.Name = "dtData2";
            this.dtData2.Size = new System.Drawing.Size(137, 27);
            this.dtData2.TabIndex = 31;
            // 
            // dtData1
            // 
            this.dtData1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtData1.Location = new System.Drawing.Point(15, 17);
            this.dtData1.Margin = new System.Windows.Forms.Padding(5);
            this.dtData1.Name = "dtData1";
            this.dtData1.Size = new System.Drawing.Size(132, 27);
            this.dtData1.TabIndex = 30;
            // 
            // BtnConsulta
            // 
            this.BtnConsulta.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnConsulta.Location = new System.Drawing.Point(468, 17);
            this.BtnConsulta.Margin = new System.Windows.Forms.Padding(5);
            this.BtnConsulta.Name = "BtnConsulta";
            this.BtnConsulta.Size = new System.Drawing.Size(120, 35);
            this.BtnConsulta.TabIndex = 29;
            this.BtnConsulta.Text = "Consulta";
            this.BtnConsulta.Click += new System.EventHandler(this.BtnConsulta_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgDisponivel);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 73);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(999, 309);
            this.panel2.TabIndex = 30;
            // 
            // dgDisponivel
            // 
            this.dgDisponivel.AllowUserToAddRows = false;
            this.dgDisponivel.AllowUserToDeleteRows = false;
            this.dgDisponivel.AllowUserToOrderColumns = true;
            this.dgDisponivel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDisponivel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgDisponivel.Location = new System.Drawing.Point(0, 0);
            this.dgDisponivel.Name = "dgDisponivel";
            this.dgDisponivel.ReadOnly = true;
            this.dgDisponivel.RowHeadersWidth = 51;
            this.dgDisponivel.RowTemplate.Height = 29;
            this.dgDisponivel.Size = new System.Drawing.Size(999, 309);
            this.dgDisponivel.TabIndex = 0;
            // 
            // FrmDisponivel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(999, 382);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FrmDisponivel";
            this.Text = "Cacau por Tipo Disponivel";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDisponivel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker dtData2;
        private System.Windows.Forms.DateTimePicker dtData1;
        private System.Windows.Forms.Button BtnConsulta;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgDisponivel;
    }
}