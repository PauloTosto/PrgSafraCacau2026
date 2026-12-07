namespace SafraCacauMLSA
{
    partial class FrmMenuGeral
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
            MenuGeral = new System.Windows.Forms.MenuStrip();
            arquivosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            diretóriosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            autenticaçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            produçãoCacauToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            panel1 = new System.Windows.Forms.Panel();
            previsãoSafraDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuGeral.SuspendLayout();
            SuspendLayout();
            // 
            // MenuGeral
            // 
            MenuGeral.ImageScalingSize = new System.Drawing.Size(20, 20);
            MenuGeral.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { arquivosToolStripMenuItem, produçãoCacauToolStripMenuItem, previsãoSafraDadosToolStripMenuItem });
            MenuGeral.Location = new System.Drawing.Point(0, 0);
            MenuGeral.Name = "MenuGeral";
            MenuGeral.Size = new System.Drawing.Size(1137, 28);
            MenuGeral.TabIndex = 0;
            MenuGeral.Text = "menuStrip1";
            // 
            // arquivosToolStripMenuItem
            // 
            arquivosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { diretóriosToolStripMenuItem, autenticaçãoToolStripMenuItem, sairToolStripMenuItem });
            arquivosToolStripMenuItem.Name = "arquivosToolStripMenuItem";
            arquivosToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            arquivosToolStripMenuItem.Text = "&Arquivos";
            // 
            // diretóriosToolStripMenuItem
            // 
            diretóriosToolStripMenuItem.Name = "diretóriosToolStripMenuItem";
            diretóriosToolStripMenuItem.Size = new System.Drawing.Size(179, 26);
            diretóriosToolStripMenuItem.Text = "&Diretórios";
            diretóriosToolStripMenuItem.Click += diretóriosToolStripMenuItem_Click;
            // 
            // autenticaçãoToolStripMenuItem
            // 
            autenticaçãoToolStripMenuItem.Name = "autenticaçãoToolStripMenuItem";
            autenticaçãoToolStripMenuItem.Size = new System.Drawing.Size(179, 26);
            autenticaçãoToolStripMenuItem.Text = "&Autenticação";
            autenticaçãoToolStripMenuItem.Click += autenticaçãoToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new System.Drawing.Size(179, 26);
            sairToolStripMenuItem.Text = "&Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // produçãoCacauToolStripMenuItem
            // 
            produçãoCacauToolStripMenuItem.Name = "produçãoCacauToolStripMenuItem";
            produçãoCacauToolStripMenuItem.Size = new System.Drawing.Size(130, 24);
            produçãoCacauToolStripMenuItem.Text = "Produção Cacau";
            produçãoCacauToolStripMenuItem.Click += produçãoCacauToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1137, 431);
            panel1.TabIndex = 1;
            // 
            // previsãoSafraDadosToolStripMenuItem
            // 
            previsãoSafraDadosToolStripMenuItem.Name = "previsãoSafraDadosToolStripMenuItem";
            previsãoSafraDadosToolStripMenuItem.Size = new System.Drawing.Size(163, 24);
            previsãoSafraDadosToolStripMenuItem.Text = "Previsão Safra Dados";
            previsãoSafraDadosToolStripMenuItem.Click += previsãoSafraDadosToolStripMenuItem_Click;
            // 
            // FrmMenuGeral
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1137, 459);
            Controls.Add(panel1);
            Controls.Add(MenuGeral);
            MainMenuStrip = MenuGeral;
            Name = "FrmMenuGeral";
            Text = "FrmMenuGeral";
            MenuGeral.ResumeLayout(false);
            MenuGeral.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip MenuGeral;
        private System.Windows.Forms.ToolStripMenuItem arquivosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produçãoCacauToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem diretóriosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autenticaçãoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem previsãoSafraDadosToolStripMenuItem;
    }
}