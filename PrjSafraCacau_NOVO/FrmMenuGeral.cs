using PrjSafraCacauNOVO;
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
using System.Windows.Controls;
using System.Windows.Forms;

namespace SafraCacauMLSA
{
    public partial class FrmMenuGeral : Form
    {
        //public string SERVIDOR_IP = "Servidor";

        bool autenticado = false;
        // string servidor;
        public Dictionary<string, string> ListaCaminhos = new Dictionary<string, string>();

        public FrmMenuGeral()
        {
            //ConexaoAtual.SERVIDOR_IP = "Servidor";
            InitializeComponent();
            produçãoCacauToolStripMenuItem.Enabled = false;
            autenticado = false;
            // novoDATAGRIDVIEW.PesquisaTipoPronta = false;

            //   NaoPegaPlantas = true;


            FrmAutenticar frmAuth = new FrmAutenticar();
            if (frmAuth.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            else
            {
                // ConexaoAtual.SERVIDOR_IP = frmAuth.SERVIDOR_IP;
                autenticado = true;
            }
            if (autenticado) { produçãoCacauToolStripMenuItem.Enabled = true; }
            else { produçãoCacauToolStripMenuItem.Enabled = false; }
        }

        // Handler do menu "Autenticação". Estava sem acao (nenhum Click fiado no Designer) -> o botao parecia
        // "desligado". Reabre o FrmAutenticar (re-login) e (des)habilita "Producao Cacau" conforme o resultado.
        private void autenticaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAutenticar frmAuth = new FrmAutenticar();
            if (frmAuth.ShowDialog() == DialogResult.OK)
            {
                autenticado = true;
                produçãoCacauToolStripMenuItem.Enabled = true;
            }
            else
            {
                autenticado = false;
                produçãoCacauToolStripMenuItem.Enabled = false;
            }
        }

        private void produçãoCacauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TWinFormSafra owinform;

            owinform = new TWinFormSafra();
            owinform.WindowState = FormWindowState.Maximized;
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
                //sucesso = TestaConexao. CheckForInternetConnection();
                Cursor.Current = Cursors.WaitCursor;
                sucesso = TestaConexao.CheckForInternetConnection();
                Cursor.Current = Cursors.Default;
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

        private async void previsãoSafraDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPrevisao owinform;
            DataTable dataTable = new DataTable();
            dataTable = await PegDataColeta();
            if (dataTable.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados de coleta para previsão de safra");
                return;
            }
                       owinform = new FrmPrevisao();
            owinform.dtDtaColeta_Coleta = dataTable;
            owinform.WindowState = FormWindowState.Normal;
            owinform.FormBorderStyle = FormBorderStyle.Sizable;

            owinform.Show();
        }
        private async Task<DataTable> PegDataColeta()
        {
           /* string query = "SELECT MAX(COLETA) maxColeta, MAX(DTACOLETA) dtaColeta" +
                "   FROM " +
            " (SELECT COLETA, DTACOLETA, SUM(F210 + F189_210 + F168_189 + F147_168 +" +
             " F126_147 + F105_126 + F84_105 + F63_84 + F42_63 + F21_42 + F0_21) frutos" +
             ", SUM(Podre + Rato + Vas + PERDA + PECO) perdas" +
             ", SUM(ESTRAGO + N_Col) outros FROM COLETAFRUTOS1 " +

            " GROUP BY COLETA, DTACOLETA) as agrupado " +
            " WHERE(frutos<> 0) OR(perdas<> 0) OR(outros<> 0)";
            */
           string query = "SELECT  DISTINCT DTACOLETA, COLETA FROM "+
            " (SELECT COLETA, DTACOLETA, SUM(F210 + F189_210 + F168_189 + F147_168 + " +
             " F126_147 + F105_126 + F84_105 + F63_84 + F42_63 + F21_42 + F0_21) frutos " +
             ", SUM(Podre + Rato + Vas + PERDA + PECO) perdas " +
             ", SUM(ESTRAGO + N_Col) outros FROM COLETAFRUTOS1 GROUP BY COLETA, DTACOLETA) as agrupado " +
            " WHERE(frutos<> 0) OR(perdas<> 0) OR(outros<> 0)  ORDER BY  COLETA DESC ";



            DataSet dataSet = await ApiServices.Api_QueryMulti(new List<string> { query });
            DataTable result = new DataTable();
            if ((dataSet != null ) && (dataSet.Tables.Count > 0))
            {
                result = dataSet.Tables[0];
            }
            return result;
        }
        /*private async Task<DataTable> PegDataColetaPeriodoAnterior(int coleta)
        {
            string query = "SELECT DISTINCT DTACOLETA dtaColeta" +
                "  FROM COLETAFRUTOS1 WHERE COLETA = " +(coleta - 17).ToString();

            DataSet dataSet = await ApiServices.Api_QueryMulti(new List<string> { query });
            DataTable result = new DataTable();
            if ((dataSet != null) && (dataSet.Tables.Count > 0))
            {
                result = dataSet.Tables[0];
            }
            return result;
        }
        */
    }
}
