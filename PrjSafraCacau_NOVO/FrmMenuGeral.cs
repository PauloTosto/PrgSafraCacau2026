using PrjSafraCacauNOVO;
using PrjSafraCacauNOVO.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace SafraCacauMLSA
{
    public partial class FrmMenuGeral : Form
    {
        public string SERVIDOR_IP = "Servidor";
        bool autenticado = false;
       // string servidor;
        public Dictionary<string, string> ListaCaminhos = new Dictionary<string, string>();

        public FrmMenuGeral()
        {
            InitializeComponent();
            
            autenticado = false;
            // novoDATAGRIDVIEW.PesquisaTipoPronta = false;

            //   NaoPegaPlantas = true;
            InitializeComponent();

            FrmAutenticar frmAuth = new FrmAutenticar();
            if (frmAuth.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            else
            {
                SERVIDOR_IP = frmAuth.SERVIDOR_IP;
                autenticado = true;
            }
        }

        private void produçãoCacauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TWinFormSafra owinform;

            owinform = new TWinFormSafra(SERVIDOR_IP,autenticado);
            owinform.Show();


        }

        private void diretóriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WinFrmConfigura owinform;
            System.Windows.Forms.DialogResult result;
            owinform = new WinFrmConfigura();

            result = System.Windows.Forms.DialogResult.OK;
            if (owinform.ShowDialog() == result)
            {
                ListaCaminhos = owinform.ListaCaminhos;

            }
            /*else if (owinform.ShowDialog() == System.Windows.Forms.DialogResult.Cancel)
            {
                return;
            }*/
            owinform.Dispose();

            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                SERVIDOR_IP = ListaCaminhos["SERVIDOR_IP"];
            }
            else
            {
                ListaCaminhos = new Dictionary<string, string>();
                ListaCaminhos.Add("SERVIDOR_IP", SERVIDOR_IP);//13 10
                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }

            Boolean sucesso = false;
            try
            {
                sucesso = TestaConexao.CheckForInternetConnection(SERVIDOR_IP);
            }
            catch
            {
            }
            if (!sucesso)
            {
                MessageBox.Show("Servidor Invalido!! Encerrando Aplicativo");
                sairToolStripMenuItem.PerformClick();
            }

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
