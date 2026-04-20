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
        //public string servidor = "";
        public Dictionary<string, string> ListaCaminhos;
        private bool sucesso;
        public WinFrmConfigura()
        {
            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                ConexaoAtual.SERVIDOR_IP = ListaCaminhos["SERVIDOR_IP"];

            }


            InitializeComponent();
            textBoxServidor.Text = ConexaoAtual.SERVIDOR_IP;


        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            // bool Sucesso = TestaConexao.CheckForInternetConnection(servidor);
            if (!sucesso)
            {
                Cursor.Current = Cursors.WaitCursor;
                sucesso = TestaConexao.CheckForInternetConnection();
                Cursor.Current = Cursors.Default;
                
            }
            if (sucesso)
            {
                ListaCaminhos["SERVIDOR_IP"] = ConexaoAtual.SERVIDOR_IP;

                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }
        }





        private void TextBoxServidor_Validating(object sender, CancelEventArgs e)
        {
            string servidor = ConexaoAtual.SERVIDOR_IP;
            ConexaoAtual.SERVIDOR_IP = (sender as TextBox).Text;
            if (ConexaoAtual.SERVIDOR_IP == "") {
                ConexaoAtual.SERVIDOR_IP = servidor;
                return; 
            }
            Cursor.Current = Cursors.WaitCursor;
            sucesso = TestaConexao.CheckForInternetConnection();
            Cursor.Current = Cursors.Default;
           
            if (!sucesso)
            {
                servidor = "";
                // e.Cancel = true;
                ConexaoAtual.SERVIDOR_IP = servidor;
                MessageBox.Show("Servidor Invalido");
                
            }
           // else
             //   ConexaoAtual.SERVIDOR_IP = servidor;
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
