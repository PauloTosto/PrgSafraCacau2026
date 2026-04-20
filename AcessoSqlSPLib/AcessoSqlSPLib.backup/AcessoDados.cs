using System;
using System.Data;


using System.Globalization;
using System.Threading;

using System.Data.SqlClient;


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


        /*public DataTable PegPlantas()  // oldfashion
        {
            string strSql;

            strSql = "select qua,cultura,variedade,data_plant,tipomov,sum(quant) as totplantio from plantio " +
               "group by qua,cultura,variedade,data_plant,tipomov";

            if (fFiltroSetor != "")
            {
                strSql =
                "select qua,cultura,variedade,data_plant,tipomov,sum(quant) as totplantio from plantio " +
                 "where (setor = '" + fFiltroSetor + "') " +
                "group by qua,cultura,variedade,data_plant,tipomov";

            }
            else
                if (fFiltroQuadra != "")
            {
                strSql =
                "select qua,cultura,variedade,data_plant,tipomov,sum(quant) as totplantio from plantio " +
                 "where (qua = '" + fFiltroQuadra + "') " +
                "group by qua,cultura,variedade,data_plant,tipomov";

            }


            DataTable minhaTabela = new DataTable();
            SqlCommand OleDbCommand1 = new SqlCommand(strSql, ConnectionPooling.GetConnectionSql(servidorSql));

            try
            {
                OleDbCommand1.Connection.Open();
                SqlDataReader Leitor = OleDbCommand1.ExecuteReader();
                minhaTabela.Load(Leitor);
                Leitor.Close();
            }
            catch (Exception Ex)
            {
                throw Ex;
            }


            OleDbCommand1.Connection.Close();
            return minhaTabela;

        }
        */

        /*public DataTable CadastroCultura()  // oldfashion
        {

            string strSql;
            strSql = "select distinct cultura.cod cultura_id,varied.cod variedade_id," +
            "cultura.descri cult_desc,varied.descri var_desc,cultura.inicio_pro " +
          "inicio_pro,varied.clonal clonal from Cultura left join "
              + " Varied on (cultura.cod = varied.cultura)";
            DataTable minhaTabela = new DataTable();

            SqlCommand OleDbCommand1 = new SqlCommand();

            OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);

            OleDbCommand1.CommandText = strSql;

            OleDbCommand1.Connection.Open();


            try
            {
                SqlDataReader Leitor = OleDbCommand1.ExecuteReader();
                minhaTabela.Load(Leitor);
                //Leitor.Close();
            }
            catch (Exception Ex)
            {
                throw Ex;
            }


            OleDbCommand1.Connection.Close();
            //}
            DataTable myDataTable = new DataTable("CadCultura");
            DataColumn myDataColumn;

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "Cultura";
            myDataColumn.MaxLength = 3;
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = false;

            myDataTable.Columns.Add(myDataColumn);

            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "variedade";
            myDataColumn.MaxLength = 3;
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);

            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 20;
            myDataColumn.ColumnName = "cult_desc";
            myDataColumn.DefaultValue = "";
            myDataColumn.ReadOnly = false;
            // myDataColumn.Unique = true;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 25;
            myDataColumn.ColumnName = "var_desc";
            myDataColumn.DefaultValue = "";
            myDataColumn.ReadOnly = false;
            // myDataColumn.Unique = true;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "inicio_pro";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            DataColumn[] PKCultura = { myDataTable.Columns["Cultura"], myDataTable.Columns["Variedade"] };
            myDataTable.PrimaryKey = PKCultura;


            DataRow set_datarow;
            foreach (DataRow DTRProducao in minhaTabela.AsEnumerable())
            {
                set_datarow = myDataTable.NewRow();
                set_datarow["Cultura"] = DTRProducao["Cultura_ID"];
                if (Convert.IsDBNull(DTRProducao["Variedade_ID"]))
                {
                    set_datarow["Variedade"] = "   ";// string.Empty;
                }
                else
                    set_datarow["Variedade"] = DTRProducao["Variedade_ID"];
                set_datarow["CUlt_desc"] = DTRProducao["Cult_Desc"];
                set_datarow["Var_desc"] = DTRProducao["Var_Desc"];
                set_datarow["Inicio_pro"] = DTRProducao["Inicio_pro"];

                myDataTable.Rows.Add(set_datarow);

            }
            return myDataTable;
        }
        */


        public DataTable PegTipoProd()
        {

            /* string strSql = "Select DISTINCT COD,PROD,DESCRICAO,CATEGORIA,GRUPO from TIPOPROD ORDER BY DESCRICAO";
             DataTable minhaTabela = new DataTable();

             SqlCommand OleDbCommand1 = new SqlCommand();
             OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);

             OleDbCommand1.CommandText = strSql;

             OleDbCommand1.Connection.Open();

             try
             {
                 SqlDataReader Leitor = OleDbCommand1.ExecuteReader();
                 minhaTabela.Load(Leitor);
             }
             catch (Exception Ex)
             {
                 throw Ex;
             }


             OleDbCommand1.Connection.Close();

             return minhaTabela;*/
            return TipoProd;
        }







        public string DescricaoSetor(string ocod)
        {
            /*   string strSql = "SELECT DESCRI as DESCRICAO  " +
                               " FROM  SETORES WHERE  (cod = '" + ocod + "') ";

               SqlCommand OleDbCommand1 = new SqlCommand();
               OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);

               OleDbCommand1.CommandText = strSql;

               OleDbCommand1.Connection.Open();


               SqlDataReader leitor;
               try
               {
                   leitor = OleDbCommand1.ExecuteReader();
                   if (leitor.Read())
                   {
                       return leitor[0].ToString();
                   }
                   else return "";

               }
               catch (Exception Ex)
               {
                   throw Ex;
               }
               */
            string result = "";
            var rows = SetorCodDescricao.Select("COD = '" + ocod + "'");
            if (rows.Length == 1)
                result = rows[0].Field<string>("descricao");
            return result;
        }

       /* public DataTable PegDadosPlantas(Boolean Simples)
        {

            //string ConnectionStringSql = Properties.Settings.Default.ConexaoServidor;
            // string ConnectionStringSql = Properties.Settings.Default.Conexao_MySQL;


            //@"Data Source=NOTEPT\sqlexpress;Initial Catalog=slqplantas;Integrated Security=True;Pooling=False";
            string strSql = string.Empty;

            if (Simples == false)
            {
                strSql =
                " SELECT  cav.SETOR, cav.QUADRA, cav.VARIEDADE, tabcl.NOME, COUNT(cav.DPLANTIO) AS PLANTAS, COUNT(cl.DENXERTO) AS ENXERTOS," +
                        " COUNT(cav.DDESMAME) AS DESMAMAES, AVG(DATEDIFF(CURDATE(), cav.DPLANTIO)/365) AS MEDIAPL," +
                        " AVG(DATEDIFF(CURDATE(), cl.DENXERTO)/365) AS MEDIAENX," +
                        " AVG(DATEDIFF(CURDATE(), cav.DDESMAME)/365) AS MEDIADES , @FAIXA as Faixa " +
                " FROM    PLCAVALO AS cav LEFT OUTER JOIN " +
                        " PLCLONE AS cl ON cav.QUADRA = cl.QUADRA AND cav.NUMPLANTA = cl.NUMPLANTA AND cav.IDFILA = cl.IDFILA AND " +
                        " cav.SETOR = cl.SETOR LEFT OUTER JOIN " +
                        " TABCLONE AS tabcl ON cl.CLONE = tabcl.CODIGO " +
                " WHERE   ( DATEDIFF(CURDATE(),cav.DPLANTIO)/365  BETWEEN @INICIO AND @FIM) " +
                " GROUP BY cav.SETOR, cav.QUADRA, cav.VARIEDADE, tabcl.NOME" +
                " ORDER BY cav.SETOR, cav.QUADRA";
            }
            else
            {
                strSql =
                    "SELECT      SETOR, QUADRA, VARIEDADE, COUNT(DPLANTIO) AS PLANTAS ,DATEDIFF(CURDATE(),DPLANTIO)/365 as ANOS " +  //, @FAIXA as Faixa " +
                    "FROM        PLCAVALO AS cav " +
                    //"WHERE        (DATEDIFF(CURDATE(),DPLANTIO)/365 BETWEEN @INICIO AND @FIM) " +
                    "GROUP BY SETOR, QUADRA, VARIEDADE " +
                    "ORDER BY SETOR, QUADRA ";

            }

            //MySqlCommand SqlCommand1 = new MySqlCommand();
            //SqlCommand1.Connection = new MySqlConnection(ConnectionStringSql);
            DataTable minhaTabela = new DataTable();

            // plantas jovens
            try
            {

            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            //SqlCommand1.Connection.Close();
            return minhaTabela;

        }
        */
        
        /*public DataSet Pesquisa_SP_Inicial()
        {
            DateTime dataDe, dataAte; Int32 nperiodo; string prod;
            dataDe = Periodos[0].Inicio;
            dataAte = Periodos[0].Fim;
            prod = fproduto;
            nperiodo = Periodos.FrequenciaCount;
            DataSet result = new DataSet();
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
               ";SP_NUMERO=333;";  //[dbo].[SAFRA]
            Dictionary<string, string> nomes_SP = ClassApi.Nomes_SP();
            Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = ClassApi.ListaStoreProcedure();
            Dictionary<string, object> Values = ClassApi.decodifiqueParam(query);
            // o id da store procedure deve estar contido na query
            if (!Values.ContainsKey("SP_NUMERO")) return result;
            string SP_id = Values["SP_NUMERO"].ToString();

            if (!storeProcedures.ContainsKey(SP_id)) return result;
            var parametros_SP = storeProcedures[SP_id];

            if (!nomes_SP.ContainsKey(SP_id)) return result;
            string nome_SP = nomes_SP[SP_id];

            Int16 pesquisaCount = 0;

            using (var sqlCon = AcessoDados.ConnectionPooling.GetConnectionSql(servidorSql))
            {
                SqlCommand command = new SqlCommand(nome_SP, sqlCon);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                foreach (var parametro in parametros_SP)
                {  // verifica se existe um valor para cada parametro
                    if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                    command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];
                }

                try
                {
                    sqlCon.Open();
                    using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        result.Tables.Add(new DataTable());
                        result.Tables.Add(new DataTable());
                        result.Tables.Add(new DataTable());
                        result.Tables.Add(new DataTable());
                        result.Tables.Add(new DataTable());
                        while ((dr.HasRows))
                        {

                            DataTable dataschema = dr.GetSchemaTable();
                            foreach (DataRow row in dataschema.Rows)
                            {
                                DataColumn mydatacolumn = new DataColumn();
                                mydatacolumn.ColumnName = row["ColumnName"].ToString().ToUpper();
                                mydatacolumn.ReadOnly = false;

                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.STRING")
                                {
                                    mydatacolumn.DataType = System.Type.GetType("System.String");
                                    mydatacolumn.MaxLength = Convert.ToInt16(row["ColumnSize"]);

                                }
                                else
                                {
                                    mydatacolumn.DataType = System.Type.GetType(row["DataType"].ToString());
                                }
                                result.Tables[pesquisaCount].Columns.Add(mydatacolumn);
                            }
                            // para criar a chave primary (caso particular)
                            // PrimaryKey(pesquisaCount);

                            while (dr.Read())
                            {
                                DataRow orowInc = result.Tables[pesquisaCount].NewRow();
                                foreach (DataRow row in dataschema.Rows)
                                {
                                    orowInc[row["ColumnName"].ToString()] = dr[row["ColumnName"].ToString()];
                                }
                                result.Tables[pesquisaCount].Rows.Add(orowInc);
                            }
                            pesquisaCount++;
                            dr.NextResult();

                        }
                    }
                }
                catch (Exception Ex)
                {
                    throw;
                    // System.Windows.Forms.MessageBox("Tempo de Espera Excedido");

                }
            }

            return result;
        }
        */
        // Alternativa pegada direta no Banco de Dados
        /*public ComparaSafra Pesquisa_SP_Inicial_ComparaSafra()
        {
            DateTime dataDe, dataAte; Int32 nperiodo; string prod;
            dataDe = Periodos[0].Inicio;
            dataAte = Periodos[0].Fim;
            prod = fproduto;
            nperiodo = Periodos.FrequenciaCount;
            ComparaSafra result = new ComparaSafra();
            DataSet datasetTabelas = result.Tabelas;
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
            Dictionary<string, string> nomes_SP = ClassApi.Nomes_SP();
            Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = ClassApi.ListaStoreProcedure();
            Dictionary<string, object> Values = ClassApi.decodifiqueParam(query);
            // o id da store procedure deve estar contido na query
            if (!Values.ContainsKey("SP_NUMERO")) return result;
            string SP_id = Values["SP_NUMERO"].ToString();

            if (!storeProcedures.ContainsKey(SP_id)) return result;
            var parametros_SP = storeProcedures[SP_id];

            if (!nomes_SP.ContainsKey(SP_id)) return result;
            string nome_SP = nomes_SP[SP_id];

            Int16 pesquisaCount = 0;

            using (var sqlCon = AcessoDados.ConnectionPooling.GetConnectionSql(servidorSql))
            {
                SqlCommand command = new SqlCommand(nome_SP, sqlCon);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                foreach (var parametro in parametros_SP)
                {  // verifica se existe um valor para cada parametro
                    if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                    command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];
                }

                try
                {
                    sqlCon.Open();
                    using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {

                        datasetTabelas.Tables.Add(new DataTable());
                        datasetTabelas.Tables.Add(new DataTable());
                        datasetTabelas.Tables.Add(new DataTable());
                        datasetTabelas.Tables.Add(new DataTable());
                        datasetTabelas.Tables.Add(new DataTable());
                        datasetTabelas.Tables.Add(new DataTable());
                        while ((dr.HasRows))
                        {
                            DataTable dataschema = dr.GetSchemaTable();
                            foreach (DataRow row in dataschema.Rows)
                            {
                                DataColumn mydatacolumn = new DataColumn();
                                mydatacolumn.ColumnName = row["ColumnName"].ToString().ToUpper();
                                mydatacolumn.ReadOnly = false;

                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.STRING")
                                {
                                    mydatacolumn.DataType = System.Type.GetType("System.String");
                                    mydatacolumn.MaxLength = Convert.ToInt16(row["ColumnSize"]);

                                }
                                else
                                {
                                    mydatacolumn.DataType = System.Type.GetType(row["DataType"].ToString());
                                }
                                datasetTabelas.Tables[pesquisaCount].Columns.Add(mydatacolumn);
                            }
                            while (dr.Read())
                            {
                                DataRow orowInc = datasetTabelas.Tables[pesquisaCount].NewRow();
                                foreach (DataRow row in dataschema.Rows)
                                {
                                    orowInc[row["ColumnName"].ToString()] = dr[row["ColumnName"].ToString()];
                                }
                                datasetTabelas.Tables[pesquisaCount].Rows.Add(orowInc);


                                if (pesquisaCount == 0)
                                {
                                    DadosQuadras obj = new DadosQuadras(dr);
                                    result.dadosQuadras.Add(obj);
                                } 
                                else if (pesquisaCount == 1)
                                {
                                    ProducaoEmCurso obj = new ProducaoEmCurso(dr);
                                    result.producaoEmCursos.Add(obj);
                                }
                                else if (pesquisaCount == 2)
                                {
                                    SetorArea obj = new SetorArea(dr);
                                    result.setorAreas.Add(obj);
                                }
                                else if (pesquisaCount == 3)
                                {
                                    TipoCultura obj = new TipoCultura(dr);
                                    result.tipoCulturas.Add(obj);
                                }
                                else if (pesquisaCount == 4)
                                {
                                    Plantio obj = new Plantio(dr);
                                    result.plantios.Add(obj);
                                }
                                else if (pesquisaCount == 5)
                                {
                                    NovoPlantio obj = new NovoPlantio(dr);
                                    result.plantiosNovo.Add(obj);
                                }
                            }
                            pesquisaCount++;
                            dr.NextResult();

                        }
                    }
                }
                catch (Exception Ex)
                {
                    throw;
                    // System.Windows.Forms.MessageBox("Tempo de Espera Excedido");

                }
            }

            return result;
        }
        */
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
