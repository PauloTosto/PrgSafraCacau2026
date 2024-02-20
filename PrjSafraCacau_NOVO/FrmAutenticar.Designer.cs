namespace PrjSafraCacauNOVO
{
    partial class FrmAutenticar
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConfirme = new System.Windows.Forms.Button();
            this.btnCancele = new System.Windows.Forms.Button();
            this.btnAltereServidor = new System.Windows.Forms.Button();
            this.lbServidor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(113, 98);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(157, 27);
            this.textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(115, 132);
            this.textBox2.MaxLength = 9;
            this.textBox2.Name = "textBox2";
            this.textBox2.PasswordChar = '*';
            this.textBox2.Size = new System.Drawing.Size(157, 27);
            this.textBox2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Usuário";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Senha";
            // 
            // btnConfirme
            // 
            this.btnConfirme.Location = new System.Drawing.Point(41, 317);
            this.btnConfirme.Name = "btnConfirme";
            this.btnConfirme.Size = new System.Drawing.Size(94, 29);
            this.btnConfirme.TabIndex = 4;
            this.btnConfirme.Text = "&Confirme";
            this.btnConfirme.UseVisualStyleBackColor = true;
            this.btnConfirme.Click += new System.EventHandler(this.btnConfirme_Click);
            // 
            // btnCancele
            // 
            this.btnCancele.Location = new System.Drawing.Point(410, 317);
            this.btnCancele.Name = "btnCancele";
            this.btnCancele.Size = new System.Drawing.Size(94, 29);
            this.btnCancele.TabIndex = 5;
            this.btnCancele.Text = "&Sair";
            this.btnCancele.UseVisualStyleBackColor = true;
            this.btnCancele.Click += new System.EventHandler(this.btnCancele_Click);
            // 
            // btnAltereServidor
            // 
            this.btnAltereServidor.Location = new System.Drawing.Point(430, 21);
            this.btnAltereServidor.Name = "btnAltereServidor";
            this.btnAltereServidor.Size = new System.Drawing.Size(141, 29);
            this.btnAltereServidor.TabIndex = 6;
            this.btnAltereServidor.Text = "Altere Servidor";
            this.btnAltereServidor.UseVisualStyleBackColor = true;
            this.btnAltereServidor.Click += new System.EventHandler(this.btnAltereServidor_Click);
            // 
            // lbServidor
            // 
            this.lbServidor.AutoSize = true;
            this.lbServidor.Location = new System.Drawing.Point(10, 28);
            this.lbServidor.Name = "lbServidor";
            this.lbServidor.Size = new System.Drawing.Size(0, 20);
            this.lbServidor.TabIndex = 7;
            // 
            // FrmAutenticar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(583, 358);
            this.Controls.Add(this.lbServidor);
            this.Controls.Add(this.btnAltereServidor);
            this.Controls.Add(this.btnCancele);
            this.Controls.Add(this.btnConfirme);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Name = "FrmAutenticar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Autenticação Usuário";
            this.Load += new System.EventHandler(this.FrmAutenticar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConfirme;
        private System.Windows.Forms.Button btnCancele;
        private System.Windows.Forms.Button btnAltereServidor;
        private System.Windows.Forms.Label lbServidor;
    }
}