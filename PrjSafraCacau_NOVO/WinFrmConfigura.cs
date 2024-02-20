using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;

using PrjSafraCacauNOVO.Core;
//using System.Windows.Controls;

namespace PrjSafraCacauNOVO
{
    public partial class WinFrmConfigura : Form
    {
        public string servidor = "";
        public Dictionary<string, string> ListaCaminhos;
        private bool sucesso;
        public WinFrmConfigura()
        {
            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                servidor = ListaCaminhos["SERVIDOR_IP"];

            }


            InitializeComponent();
            textBoxServidor.Text = servidor;


        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
           // bool Sucesso = TestaConexao.CheckForInternetConnection(servidor);
            if (!sucesso)
                sucesso = TestaConexao.CheckForInternetConnection(servidor);

            if (sucesso)
            {
                ListaCaminhos["SERVIDOR_IP"] = servidor;

                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }
        }





        private void TextBoxServidor_Validating(object sender, CancelEventArgs e)
        {
            servidor = (sender as TextBox).Text;
            if (servidor == "") { return; }
            sucesso = TestaConexao.CheckForInternetConnection(servidor);
            if (!sucesso)
            {
                servidor = "";
               // e.Cancel = true;
                MessageBox.Show("Servidor Invalido");
                
            }
            else
                ConexaoAtual.SERVIDOR_IP = servidor;
        }

        private void btnCancela_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void textBoxServidor_Validated(object sender, EventArgs e)
        {
            if (sucesso == false) { (sender as TextBox).Text = ""; (sender as TextBox).Focus(); }
        }

        
    }
}
