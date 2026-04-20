using PrjSafraCacauNOVO.Core;
using PrjSafraCacauNOVO.Servicos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrjSafraCacauNOVO
{
    public partial class FrmAutenticar : Form
    {
        public bool Autentivado;
        public int privilegios;
        //public string SERVIDOR_IP;
        private Dictionary<string, string> ListaCaminhos = new Dictionary<string, string>();


        public FrmAutenticar()
        {
            InitializeComponent();

            Autentivado = false;
            privilegios = 0;
            btnConfirme.Enabled = false;
            textBox1.Text = "AcessoLivre";
            textBox2.Text = "Mingo1007";
        }

        private async void btnConfirme_Click(object sender, EventArgs e)
        {
            DataSet dsResult;
            DataTable resSenha;
            Usuario.Privilegio = 0;
            Autentivado = false;
            try
            {
                List<string> lstquery = new List<string>();
                lstquery.Add("usuario=" + textBox1.Text);
                lstquery.Add("senha=" + textBox2.Text);

                lstquery.Add("sp_numero=" + "3");  //dbo.sp_Autentica

                dsResult = await ApiServices.Api_QuerySP(lstquery);
            }
            catch (Exception)
            {
                MessageBox.Show("Erro Acesso");
                return;
                
            }
            if ((dsResult != null) && (dsResult.Tables.Count == 1))
            {
                resSenha = dsResult.Tables[0];
                if ((resSenha != null) && (resSenha.Rows.Count == 1))
                {
                    DataRow dr = resSenha.Rows[0];
                    if (Convert.ToInt32(dr["existe"]) == 1)
                    {
                        Autentivado = true;
                        privilegios = Convert.ToInt32(dr["privilegios"]);
                        Usuario.Privilegio = privilegios;
                        this.DialogResult = DialogResult.OK;
                        return;
                    }
                }

                if (Usuario.Privilegio == 0)
                {
                    MessageBox.Show("Usuario ou Senha Incorretos");
                    return;
                }
            }


        }

        private void btnCancele_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void FrmAutenticar_Load(object sender, EventArgs e)
        {
            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                ConexaoAtual.SERVIDOR_IP = ListaCaminhos["SERVIDOR_IP"];

            }
            else
            {
                ListaCaminhos = new Dictionary<string, string>();
                ListaCaminhos.Add("SERVIDOR_IP", ConexaoAtual.SERVIDOR_IP);//13 10

                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }

            Boolean sucesso = false;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                sucesso = TestaConexao.CheckForInternetConnection();
                Cursor.Current = Cursors.Default;
            }
            catch
            {
            }
            if (!sucesso) // chame o configura se servidor e/ou caminho forem invalidos
            {
                MessageBox.Show("Necessário um Servidor Validado");
                btnAltereServidor.PerformClick();
               

            }
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                sucesso = TestaConexao.CheckForInternetConnection();
                Cursor.Current = Cursors.Default;
            }
            catch
            {
            }


            if (sucesso)
            {
                //ConexaoAtual.SERVIDOR_IP = SERVIDOR_IP;
                lbServidor.Text = ConexaoAtual.SERVIDOR_IP;
                btnConfirme.Enabled = true;
            }
            else
            {
                MessageBox.Show("Insucesso ao Acessar Servidor!..Encerrando Aplicativo");

            }

        }

        private void btnAltereServidor_Click(object sender, EventArgs e)
        {
            WinFrmConfigura owinform;
            System.Windows.Forms.DialogResult result;
            owinform = new WinFrmConfigura();

            result = System.Windows.Forms.DialogResult.OK;
            if (owinform.ShowDialog() == result)
            {
                ListaCaminhos = owinform.ListaCaminhos;

            }
            else { }
            owinform.Dispose();

            if (File.Exists(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt"))
            {
                ListaCaminhos = AcessosStream.LeiaLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt");
                ConexaoAtual.SERVIDOR_IP = ListaCaminhos["SERVIDOR_IP"];


            }
            else
            {
                ListaCaminhos = new Dictionary<string, string>();
                ListaCaminhos.Add("SERVIDOR_IP", ConexaoAtual.SERVIDOR_IP);//13 10

                AcessosStream.WriteLista(Environment.SpecialFolder.LocalApplicationData + "ConfigServidor.txt", ListaCaminhos);
            }

            Boolean sucesso = false;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                sucesso = TestaConexao.CheckForInternetConnection();
                Cursor.Current = Cursors.Default;
               //sucesso = TestaConexao.CheckForInternetConnection();
                //System.Net.IPHostEntry entry = System.Net.Dns.GetHostEntry(SERVIDOR_IP);



            }
            catch
            {

            }
            if (!sucesso)
            {
                MessageBox.Show("Servidor ou Diretorio Invalido!! Encerrando Aplicativo");
                Close();
            }
            else
            {
                //ConexaoAtual.SERVIDOR_IP = SERVIDOR_IP;
                lbServidor.Text = ConexaoAtual.SERVIDOR_IP;
                btnConfirme.Enabled = true;
            }
        }
    }
}
