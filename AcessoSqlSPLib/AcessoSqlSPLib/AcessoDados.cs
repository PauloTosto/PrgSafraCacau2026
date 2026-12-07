using System;
using System.Data;


using System.Globalization;
using System.Threading;

using Microsoft.Data.SqlClient;

using System.Collections.Generic;
using System.Linq;
using AcessoSqlSPLib.Core;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AcessoSqlSPLib.Models;

namespace AcessoSqlLib
{
    public class AcessoDados
    {
        static public TConnectionPooling ConnectionPooling = new TConnectionPooling();
      
        // camada conectada 
        // string fConnectionString;// = @"Provider=VFPOLEDB.1;Data Source=C:\novo\trabalho;";
        public string fFiltroSetor, fFiltroQuadra, fproduto;
        public FrequenciaPeriodoInfo Periodos;
        // public string fPathCampo;
        public bool AcessoJson = true;
        public string server = "localhost";
        public Int16 servidorSql = 0; // local , 1-servidor 
                                      //private DataSet FDataSet;
                                      // Tabelas de Cadastro Basicos -- Serão carregadas no PreparaTabelas

        public DataTable TipoProd;
        public DataTable SetorCodDescricao;

        // Data que define o periodo na SP 334 (SAFRACACAU_V3, parametro @MODODATA):
        // 0 = data do lote pronto / apronte (cacau seco) - padrao, mesma chamada de sempre;
        // 1 = data de campo (colheita do lote, LOTE.TRANSP - mesma regra do ProducaoApp).
        public int ModoData = 0;
        // false = pediu data de campo mas o servidor (SP/API antigas) nao confirmou: os numeros vieram por apronte.
        // Preenchido por PreparaTabelas a partir do eco MODODATA que a SP devolve na tabela de setores.
        public bool ModoDataConfirmado = true;

        public AcessoDados(FrequenciaPeriodoInfo oPeriodos, string oservidor,
            string oFiltroSetor, string oFiltroQuadra, string oproduto)
        {
            Periodos = oPeriodos;
            fFiltroQuadra = oFiltroQuadra;
            fFiltroSetor = oFiltroSetor;
            fproduto = oproduto;
            if (oproduto == "")
                fproduto = "  1";
            if (oservidor.ToUpper() != "LOCALHOST")
            { servidorSql = 1; }

            server = oservidor;
            TipoProd = new DataTable();
        }


     

        public DataTable PegTipoProd()
        {

            
            return TipoProd;
        }







        public string DescricaoSetor(string ocod)
        {
            
            string result = "";
            var rows = SetorCodDescricao.Select("COD = '" + ocod + "'");
            if (rows.Length == 1)
                result = rows[0].Field<string>("descricao");
            return result;
        }

       
        public async Task<ComparaSafra> ApiComparaSafraAsync()
        {
            ComparaSafra compara = new ComparaSafra();
            DateTime dataDe, dataAte; Int32 nperiodo; string prod;
            dataDe = Periodos[0].Inicio;
            dataAte = Periodos[0].Fim;
            prod = fproduto;
            nperiodo = Periodos.FrequenciaCount;
            ModelComparaSafra result = new ModelComparaSafra();
            string query = "DataDe=" +
                dataDe.Year.ToString() + "-" +
                dataDe.Month.ToString().PadLeft(2, '0') + "-"
               + dataDe.Day.ToString().PadLeft(2, '0') + ";" +
               "DataAte=" +
                dataAte.Year.ToString() + "-" +
                dataAte.Month.ToString().PadLeft(2, '0') + "-"
               + dataAte.Day.ToString().PadLeft(2, '0') + ";" +
               "nPeriodo=" + nperiodo.ToString() +
               ";PROD=" + prod +
               ";SP_NUMERO=334;";  // [dbo].[SAFRACACAU_V3]
            // So manda o modo quando e data de campo: em apronte a chamada continua identica a de antes
            // (funciona com SP/API antigas). Em campo, a confirmacao vem no eco MODODATA (ver PreparaTabelas).
            ModoDataConfirmado = (ModoData != 1);
            if (ModoData == 1)
                query = query + "MODODATA=1;";


            string host = "";
            string url = "";
            if (!(server.Contains(".")))
            {
                System.Net.IPHostEntry entry = System.Net.Dns.GetHostEntry(server.ToUpper());
                
                if (entry.AddressList.Count() > 0)
                {
                    host = entry.AddressList[entry.AddressList.Count() - 1].ToString();
                }
                if (host == "")
                {
                    // MessageBox.Show("Host não Localizado");
                    return compara;
                }
            }
            else { host = server; }

            // url = "http://" + host + ":5000/api/ComparaSafra/1?param=" + query;
           // host = "35.25.207.44";
            url = "http://" + host + ":5000/api/ComparaSafra/1?param=" + query;

            // }

            //chamando a api pela url

            using (var client = new HttpClient())
            {
                //  client.DefaultRequestHeaders.Accept.Clear();
                //  client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                
                client.Timeout = TimeSpan.FromMinutes(2);
                using (var response = await client.GetAsync(url))
                {

                    if (response.IsSuccessStatusCode)
                    {
                        var fileJsonString = await response.Content.ReadAsStringAsync();
                        compara = JsonConvert.DeserializeObject<ComparaSafra>(fileJsonString);
                        // int tipo = -1;
                        
                    }
                }
            }
            return compara;
        }







    }








    public class TConnectionPooling
    {


        public TConnectionPooling()
        {
        }

        private
        SqlConnection FSqlConnection;
        // SqlConnection FSqlConnMLIBANIODADOS;

        void ActiveConnectionSqlLocal()
        {
            string consql;
            consql = "Server = NT-PTOSTO\\SQLSERVER2016; Database = MLIBANIODADOS; User ID = apimlsa; password = MLibanio123$; MultipleActiveResultSets = true"; // Properties.Settings.Default.ConexaoLocal;
            FSqlConnection = new SqlConnection(consql);

        }

        void ActiveConnectionSqlServidor()
        {
            string consql;
            consql = "Server=SERVIDOR;Database=MLIBANIODADOS;User ID=apimlsa;password=MLibanio123$;MultipleActiveResultSets=true"; // Properties.Settings.Default.ConexaoServidor;
            FSqlConnection = new SqlConnection(consql);

        }

     





        SqlConnection NewActiveConnectionSqlLocal()
        {
            string consql;
            consql = "Server = NT-PTOSTO\\SQLSERVER2016; Database = MLIBANIODADOS; User ID = apimlsa; password = MLibanio123$; MultipleActiveResultSets = true";
               // Properties.Settings.Default.ConexaoLocal;
            return new SqlConnection(consql);

        }
        SqlConnection NewActiveConnectionSqlServidor()
        {
            string consql;
            consql = "Server=SERVIDOR;Database=MLIBANIODADOS;User ID=apimlsa;password=MLibanio123$;MultipleActiveResultSets=true";
                //Properties.Settings.Default.ConexaoServidor;
            return new SqlConnection(consql);

        }


        SqlConnection NewActiveConnectionSqlLocalPlantas()
        {
            string consql;
            consql = "Server = NT-PTOSTO\\SQLSERVER2016; Database = PLANTAS_NOVO; User ID = apimlsa; password = MLibanio123$; MultipleActiveResultSets = true";

           // Properties.Settings.Default.ConexaoLocalPlantas;
            return new SqlConnection(consql);

        }
        SqlConnection NewActiveConnectionSqlServidorPlantas()
        {
            string consql;
            consql = "Server=SERVIDOR;Database=PLANTAS_NOVO;User ID=apimlsa;password=MLibanio123$;MultipleActiveResultSets=true";
            //Properties.Settings.Default.ConexaoServidorPlantas;
            return new SqlConnection(consql);

        }





       public SqlConnection GetConnectionSql(Int16 servidor)
        {
                if (servidor == 0)
                {
                   return  NewActiveConnectionSqlLocal();
                }
                else
                   return NewActiveConnectionSqlServidor();
           
        }

        public SqlConnection GetConnectionPlantas(Int16 servidor)
        {
            if (servidor == 0)
            {
                return NewActiveConnectionSqlLocalPlantas();
            }
            else
                return NewActiveConnectionSqlServidorPlantas();

        }




      









    }


}
