using PrjSafraCacauNOVO.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using AcessoSqlLib;
using PrjSafraCacauNOVO.ExcelApp;
using PrjSafraCacauNOVO.Models;

namespace PrjSafraCacauNOVO.Servicos
{
    public  static class ServicosApiRelatorios
    {
        public static async Task<ApiTimacDados> ApiPesquisa_SP_InicialAsync(FrequenciaPeriodoInfo Periodos)
        {
            ApiTimacDados apiTimac = new ApiTimacDados();

            //HttpClient client = null; // new HttpClient();
            DateTime dataDe, dataAte;
            dataDe = Periodos[0].Inicio;
            dataAte = Periodos[0].Fim;

            DataSet result = new DataSet();
            string query = "Inicio=" +
                dataDe.Year.ToString() + "-" +
                dataDe.Month.ToString().PadLeft(2, '0') + "-"
               + dataDe.Day.ToString().PadLeft(2, '0') + ";" +
               "Fim=" +
                dataAte.Year.ToString() + "-" +
                dataAte.Month.ToString().PadLeft(2, '0') + "-"
               + dataAte.Day.ToString().PadLeft(2, '0') +
               ";Autoriza=" + Usuario.Privilegio.ToString() +
               ";SP_NUMERO=901;";  //[dbo].[Relatorio_Timac_MULTI]
            // 
            string url = "";
            string host = TestaConexao.ReturnHost(ConexaoAtual.SERVIDOR_IP.ToUpper());
            if (host == "")
            {
                MessageBox.Show("Host não Localizado");
                return apiTimac;
            }

            url = "http://" + host + ":5000/api/Timac/1?param=" + query;


            //chamando a api pela url
            //Cursor.Current = Cursors.WaitCursor;
            try
            {

            
            
            using (var client = new HttpClient())
            {
                //  client.DefaultRequestHeaders.Accept.Clear();
                //  client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // client.Timeout = TimeSpan.FromMinutes(1);

                client.Timeout = TimeSpan.FromMinutes(5);
                //MessageBox.Show("Esta Pesquisa pode demorar alguns minutos");
                
                //ModeloTimac modeloTimac = null;
                using (var response = await client.GetAsync(url))
                {

                    if (response.IsSuccessStatusCode)
                    {
                        var fileJsonString = await response.Content.ReadAsStringAsync();
                        //dataGridView1.DataSource = JsonConvert.DeserializeObject<ApiTimacDados>(fileJsonString).apiResultados;
                        apiTimac = JsonConvert.DeserializeObject<ApiTimacDados>(fileJsonString);
                        // MessageBox.Show("Processando Relatorio Timac. Aguarde");

                       
                        // dataGridView1.DataSource = JsonConvert.DeserializeObject<ServerFileInformation[]>(fileJsonString).ToList();
                    }
                    else
                    {
                        MessageBox.Show("Servidor não acessivel:" + url);
                    }


                }
            }
            }
            catch (Exception)
            {

                throw;
            }
            //Cursor.Current = Cursors.Default;

            return apiTimac;
        }
        
       /* public async void ApiPesquisa_SP_CacauDisponivel(FrequenciaPeriodoInfo Periodos)
        {

            //HttpClient client = null; // new HttpClient();
            DateTime dataDe, dataAte;
            dataDe = Periodos[0].Inicio;
            dataAte = Periodos[0].Fim;

            DataSet result = new DataSet();
            string query = "Inicio=" +
                dataDe.Year.ToString() + "-" +
                dataDe.Month.ToString().PadLeft(2, '0') + "-"
               + dataDe.Day.ToString().PadLeft(2, '0') + ";" +
               "Fim=" +
                dataAte.Year.ToString() + "-" +
                dataAte.Month.ToString().PadLeft(2, '0') + "-"
               + dataAte.Day.ToString().PadLeft(2, '0') +
               ";Autoriza=" + Usuario.Privilegio.ToString() +
               ";SP_NUMERO=901;";
            // 
            string url = "";
            string host = TestaConexao.ReturnHost(ConexaoAtual.SERVIDOR_IP.ToUpper());
            if (host == "")
            {
                MessageBox.Show("Host não Localizado");
                return;
            }

            url = "http://" + host + ":5000/api/Timac/1?param=" + query;


            //chamando a api pela url
            //Cursor.Current = Cursors.WaitCursor;
            using (var client = new HttpClient())
            {

                client.Timeout = TimeSpan.FromSeconds(20);

                economicoExcelModeloTimacToolStripMenuItem.Enabled = false;
                ModeloTimac modeloTimac = null;
                using (var response = await client.GetAsync(url))
                {

                    if (response.IsSuccessStatusCode)
                    {
                        var fileJsonString = await response.Content.ReadAsStringAsync();
                        //dataGridView1.DataSource = JsonConvert.DeserializeObject<ApiTimacDados>(fileJsonString).apiResultados;
                        this.apiTimac = JsonConvert.DeserializeObject<ApiTimacDados>(fileJsonString);
                        // MessageBox.Show("Processando Relatorio Timac. Aguarde");

                        modeloTimac = new ModeloTimac(dataDe, dataAte);
                        modeloTimac.apiTimacDados = apiTimac;
                        modeloTimac.ExcelMestre();
                        economicoExcelModeloTimacToolStripMenuItem.Enabled = true;

                        // dataGridView1.DataSource = JsonConvert.DeserializeObject<ServerFileInformation[]>(fileJsonString).ToList();
                    }
                    else
                    {
                        MessageBox.Show("Servidor não acessivel:" + url);
                        economicoExcelModeloTimacToolStripMenuItem.Enabled = true;
                    }


                }
            }
            //Cursor.Current = Cursors.Default;

            // return retorno;
        }
        */
    }

}
