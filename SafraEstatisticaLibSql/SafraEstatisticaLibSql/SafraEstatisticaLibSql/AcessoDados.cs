using System;
using System.Data;

// using System.Data.OleDb;
using System.Globalization;
using System.Threading;
// using JSonDataSnap;
//using MySql.Data;

using System.Data.SqlClient;
// using System.DirectoryServices;


namespace SafraEstatisticaSql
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
        }

      



        public DataTable PegPlantas()  // oldfashion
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

            /* if (AcessoJson)
             {
                 try
                 { return MetodoExposto.DevolveDataTable("", server, fPathCampo, strSql); }
                 catch (Exception Ex)
                 {
                     throw Ex;
                 }
             }
             else
             {*/
            /* conexao = ConnectionPooling.GetConnectionSql();
             conexao.Open();
             comando = new SqlCommand(str, conexao);
             leitor = comando.ExecuteReader();
             result = leitor.Read();
             conexao.Close();
             */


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


        public DataTable CadastroCultura()  // oldfashion
        {

            string strSql;
            strSql = "select distinct cultura.cod cultura_id,varied.cod variedade_id," +
            "cultura.descri cult_desc,varied.descri var_desc,cultura.inicio_pro " +
          "inicio_pro,varied.clonal clonal from Cultura left join "
              + " Varied on (cultura.cod = varied.cultura)";
            DataTable minhaTabela = new DataTable();
            /*if (AcessoJson)
            {
                try
                { minhaTabela = MetodoExposto.DevolveDataTable("", server, fPathCampo, strSql); }
                catch (Exception Ex)
                {
                    throw Ex;
                }

            }
            else
            {*/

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






        public DataTable PegTabelaProducao()
        {
            //  string strselect;


            //  Selecao e classificacao das quadras
            string strSql, strinicio, strfim, montestr;
            strSql = "Select produto.Setor,produto.safra,produto.lote ,produto.gleba, produto.Qua,  DATAP,produto.tipoprod, ";
            montestr = "";
            //IIF((produto.DATAP = ctod('') ), produto.DATAE, produto.DATAP) as

            // mudar o formato da data..
            CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "-";

            montestr = " quant_fr, quant_ri, quant_pa, nquant, aprove, desaprove, bom, peq, po, mofo, YEAR(DATAP) - YEAR(DATAP) as periodoN ";
            // retornado formato datar
            strinicio = Periodos[Periodos.FrequenciaCount - 1].Inicio.ToShortDateString();
            strfim = Periodos[0].Fim.ToShortDateString();

            strSql = strSql + montestr + "  FROM Produto Where " +
            "   (Produto.PROD = '" + fproduto + "') and (dbo.alltrim(produto.setor) <> '')    and ";

            montestr = " ( ";
            for (int i = 0; i < Periodos.FrequenciaCount; i++)
            {

                strinicio = Periodos[i].Inicio.ToShortDateString();
                strfim = Periodos[i].Fim.ToShortDateString();
                // montestr = montestr + " ( (IIF((DATAP = ctod('') ), DATAE, DATAP) >= CTOD('"+ strinicio + "') ) AND " +
                //       " (IIF((DATAP IS NULL), DATAE, DATAP) <= CTOD('"+ strfim + "')  ) ) ";		        
                montestr = montestr + " ( DATAP BETWEEN dbo.CTOD('" + strinicio + "') and dbo.CTOD('" + strfim + "') ) ";
                if (i < (Periodos.FrequenciaCount - 1))
                    montestr = montestr + " OR ";
            }
            montestr = montestr + " ) ";

            strSql = strSql + montestr;

            Thread.CurrentThread.CurrentCulture = currentCulture;


            if (fFiltroSetor != "")
            {
                strSql = strSql +
                " and ( Produto.setor = '" + fFiltroSetor + "' ) ";


            }
            else
                if (fFiltroQuadra != "")
            {
                strSql = strSql + " and ( Produto.Qua = '" + fFiltroQuadra + "' )";

            }

            //group by produto.setor,produto.safra,produto.lote,produto.gleba,produto.qua,produto.DATAP
            strSql = strSql + "  order by produto.setor,produto.qua"; //,  


            DataTable minhaTabela = new DataTable();
            minhaTabela.TableName = "PRODUTO";



            SqlCommand OleDbCommand1 = new SqlCommand();
            OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);

            OleDbCommand1.CommandText = strSql;

            OleDbCommand1.Connection.Open();

          /*  OleDbCommand1.Parameters.Clear();
            if (OleDbCommand1.CommandText != string.Empty)
            { OleDbCommand1.CommandText += ";"; }
            */


            try
            {
                SqlDataReader Leitor = OleDbCommand1.ExecuteReader();
                DataTable dataschema = Leitor.GetSchemaTable();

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
                    minhaTabela.Columns.Add(mydatacolumn);
                }
                while (Leitor.Read())
                {
                    DataRow orowInc = minhaTabela.NewRow();
                    foreach (DataRow row in dataschema.Rows)
                    {
                        orowInc[row["ColumnName"].ToString()] = Leitor[row["ColumnName"].ToString()];
                    }
                    minhaTabela.Rows.Add(orowInc);
                }




                // minhaTabela.Load(Leitor);
                Leitor.Close();
            }
            catch (Exception Ex)
            {
                throw Ex;
            }


           OleDbCommand1.Connection.Close();

            

            // alterar para colocar o "periodo 

            foreach (DataRow orow in minhaTabela.Rows)
            {

                Int16 periodoN = -1;
                for (Int16 i = 0; i < Periodos.FrequenciaCount; i++)
                {
                    if ((Periodos[i].Inicio <= Convert.ToDateTime(orow["DATAP"])) &&
                            (Periodos[i].Fim >= Convert.ToDateTime(orow["DATAP"])))
                    {
                        periodoN = i;
                        break;
                    }
                }
                if (periodoN >= 0)
                {
                    orow.BeginEdit();
                    orow["PeriodoN"] = periodoN + 1;
                    orow.EndEdit();
                }
            }
            minhaTabela.AcceptChanges();

            return minhaTabela;
            // }
        }


        public DataTable PegTabelaSegue()
        {
            /*  string strselect;
             
              */
            //  Selecao e classificacao das quadras
            string strSql, strinicio, strfim;
            strSql = "SELECT safra, lote, prod, setor, data, quant, scs, tipoprod   ";

            // mudar o formato da data..
            CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "-";

            // retornado formato datar
            strinicio = Periodos[Periodos.FrequenciaCount - 1].Inicio.ToShortDateString();
            strfim = Periodos[0].Fim.ToShortDateString();

            strSql = strSql + " FROM SEGUE Where " +

            " (dbo.ALLTRIM(SEGUE.SETOR) <> '') AND  (SEGUE.PROD = '" + fproduto + "') and ( DATA BETWEEN  dbo.CTOD('" + strinicio +
                 "') and dbo.CTOD('" + strfim + "') ) ";

            Thread.CurrentThread.CurrentCulture = currentCulture;


            if (fFiltroSetor != "")
            {
                strSql = strSql +
                " and ( SEGUE.setor = '" + fFiltroSetor + "' ) ";

            }


            strSql = strSql + "  order by Segue.setor,SEGUE.SAFRA,SEGUE.LOTE "; //,  


            DataTable minhaTabela = new DataTable();
            /*if (AcessoJson)
            {
                try
                {
                    minhaTabela = MetodoExposto.DevolveDataTable("", server, fPathCampo, strSql);
                    minhaTabela.TableName = "SEGUE";
                    return minhaTabela;
                }
                catch (Exception Ex)
                {
                    throw Ex;
                }
            }
            else
            {*/

            SqlCommand OleDbCommand1 = new SqlCommand();
            OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);
            OleDbCommand1.CommandText = strSql;

            OleDbCommand1.Connection.Open();

            OleDbCommand1.Parameters.Clear();
            if (OleDbCommand1.CommandText != string.Empty)
            { OleDbCommand1.CommandText += ";"; }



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
            return minhaTabela;
            //}
        }



        public Single Conversao_CatProd(string ocod)
        {
            string strSql = "SELECT conversao, cod, DESCRI, natura, unid_bene " +
                            " FROM  catprod WHERE        (cod = '" + ocod + "') ";


            /*   if (AcessoJson)
               {
                   try
                   {
                       DataTable minhaTabela = MetodoExposto.DevolveDataTable("", server, fPathCampo, strSql);
                       Single retorno = 0;
                       if (minhaTabela.Rows.Count > 0)
                           retorno = float.Parse(minhaTabela.Rows[0][0].ToString());
                       return retorno;

                   }
                   catch (Exception Ex)
                   {
                       throw Ex;
                   }
               }
               else
               {*/



            SqlCommand OleDbCommand1 = new SqlCommand();
            OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);



            OleDbCommand1.CommandText = strSql;

            if (OleDbCommand1.Connection.State == ConnectionState.Closed)
                OleDbCommand1.Connection.Open();

            /*OleDbCommand1.Parameters.Clear();

            OleDbParameter param = new OleDbParameter("pCod", OleDbType.VarChar, 3);
            param.Value = ocod; ;
            OleDbCommand1.Parameters.Add(param);*/

            SqlDataReader leitor;
            try
            {
                leitor = OleDbCommand1.ExecuteReader();
                if (leitor.Read())
                {
                    return float.Parse(leitor[0].ToString());
                }
                else return 0;


            }
            catch (Exception Ex)
            {
                throw Ex;
            }

            //}


        }



        public DataTable PegProducaoEmCurso()
        {
            Single conversao = Conversao_CatProd(fproduto);

            CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "-";


            string strinicio, strfim;

            strinicio = Periodos[0].Inicio.ToShortDateString();
            strfim = Periodos[0].Fim.ToShortDateString();

            // retornado formato datar

            Thread.CurrentThread.CurrentCulture = currentCulture;


            /*string strSql = "Select produto.Setor ,produto.Qua, " +
              " (sum(NQuant)*" + conversao.ToString() + ") as  totProdVir " +
              "  FROM Produto " +
              "  where (PROD = '" + fproduto + "') and ( DATAE BETWEEN ctod('" + strinicio + "') and ctod('" + strfim + "') ) " +
              "and (QUANT = 0) and (NQUANT <> 0) AND (produto.qua <> '') ";
            */


            string strSql = "SELECT Produto.setor, Produto.qua, SUM(iif((lote.tipoprod = 0),(Produto.nquant *" + conversao.ToString() + ") ,0)) AS totProdVir," +
                      " SUM(iif((lote.tipoprod = 1),(Produto.nquant * " + conversao.ToString() + ") ,0)) AS totProdVir_FINO," +
                      "SUM(iif((lote.tipoprod = 11),Produto.nquant * " + conversao.ToString() + " ,0)) AS totProdVir_DALTON" +
                       " FROM Produto, LOTE " +
         " WHERE  (produto.lote = lote.lote) and (produto.setor = lote.setor) and (produto.safra = lote.safra) and (produto.prod = lote.prod) and " +
         " (Produto.prod = '" + fproduto + "') AND (Produto.datae BETWEEN dbo.ctod('" + strinicio + "') AND dbo.ctod('" + strfim + "')) AND (Produto.quant = 0) AND (Produto.nquant <> 0) " +
           " AND (Produto.qua <> '') ";





            string strgrupo = " group by produto.setor,produto.Qua order by produto.setor,produto.qua";

            //(produto.lote = lote.lote) and (produto.setor = lote.setor) and (produto.safra = lote.safra) and (produto.prod = lote.prod) and     

            if (fFiltroSetor != "")
            {
                strSql = strSql +
               " and ( Produto.setor = '" + fFiltroSetor + "' ) ";


            }
            else if (fFiltroQuadra != "")
            {
                strSql = strSql +
              " and ( Produto.Qua = '" + fFiltroQuadra + "' )";

            }

            strSql = strSql + strgrupo;

            DataTable minhaTabela = new DataTable();
        
            SqlCommand OleDbCommand1 = new SqlCommand();
            OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);
            //    DataTable minhaTabela = new DataTable();
            OleDbCommand1.CommandText = strSql;

            if (OleDbCommand1.Connection.State == ConnectionState.Closed)
            {
                OleDbCommand1.Connection.Open();
            }


            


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
            return minhaTabela;
        }



        public DataTable PegTipoProd()
        {

            string strSql = "Select DISTINCT COD,PROD,DESCRICAO,CATEGORIA,GRUPO from TIPOPROD ORDER BY DESCRICAO";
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
            return minhaTabela;


        }





        public DataTable PegAreas()
        {
            // fPathCampo = @"'C:\novo\campo\";

            string strSql = "select setores.cod as Setor,glebas.cod as Gleba,quadras.qua as Quadra,  ( (ar.ha *10000)+(ar.air * 100)+ar.cent) as totarea from Quadras " +
              " left join Glebas on (glebas.cod = quadras.gleba)" +
               " left join setores on (setores.cod = glebas.setor)" +
               " left join areas ar on (quadras.qua = ar.qua)" +
              " where (quadras.fim is NULL) and (glebas.fim is NULL) and " +
              " (setores.fim is NULL)  and (quadras.qua != '')";



            if (fFiltroSetor != "")
            {
                strSql = "select setores.cod as Setor,glebas.cod as Gleba,quadras.qua as Quadra, ((ar.ha *10000)+(ar.air * 100)+ar.cent) as totarea from Quadras " +
              " left join Glebas on (glebas.cod = quadras.gleba)" +
               " left join setores on (setores.cod = glebas.setor)" +
               " left join areas ar on (quadras.qua = ar.qua)" +
               " where (quadras.fim is NULL) and (glebas.fim is NULL) and " +
               " (setores.fim is NULL)  and (quadras.qua != '')" +
               " and (setores.cod = '" + fFiltroSetor.ToUpper().Trim() + "')";// order by setores.cod,glebas.cod,quadras.qua ";

            }
            else
                if (fFiltroQuadra != "")
            {
                strSql = "select setores.cod as Setor,glebas.cod as Gleba,quadras.qua as Quadra, ((ar.ha *10000)+(ar.air * 100)+ar.cent) as totarea from Quadras " +
               " left join Glebas on (glebas.cod = quadras.gleba)" +
                " left join setores on (setores.cod = glebas.setor)" +
                " left join areas ar on (quadras.qua = ar.qua)" +
                " where (quadras.fim is NULL) and (glebas.fim is NULL) and " +
                " (setores.fim is NULL)  and (quadras.qua != '')" +
                " and (Quadras.qua = '" + fFiltroQuadra.ToUpper().Trim() + "')";// order by setores.cod,glebas.cod,quadras.qua ";

            };



            // Criando Tabela para converter decimal em single
            DataTable myDataTable = new DataTable("TabAreas");
            DataColumn myDataColumn;

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "Setor";
            myDataColumn.MaxLength = 2;
            myDataColumn.ReadOnly = false;

            myDataTable.Columns.Add(myDataColumn);

            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "Gleba";
            myDataColumn.MaxLength = 4;
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);

            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 3;
            myDataColumn.ColumnName = "Quadra";
            myDataColumn.DefaultValue = "";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);
            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Single");   //System.Type.GetType(S;//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "totarea";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);
            DataRow oDataRow;


            /*if (AcessoJson)
              {
                try
                {
                    DataTable minhaTabela = MetodoExposto.DevolveDataTable("", server, fPathCampo, strSql);
                    foreach (DataRow orow in minhaTabela.AsEnumerable())
                    {
                        oDataRow = myDataTable.Rows.Add();
                        oDataRow["Setor"] = orow["Setor"];
                        oDataRow["Gleba"] = orow["Gleba"];
                        oDataRow["Quadra"] = orow["Quadra"];
                        oDataRow["totarea"] = Math.Round((Convert.ToSingle(orow["totarea"]) / 10000), 4);

                    }

                    return myDataTable;

                }
                catch (Exception Ex)
                {
                    throw Ex;
                }
             }
            else
            {
            */


            SqlCommand OleDbCommand1 = new SqlCommand();
            OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);
            //DataTable minhaTabela = new DataTable();
            OleDbCommand1.CommandText = strSql;

            OleDbCommand1.Connection.Open();

            OleDbCommand1.Parameters.Clear();

            try
            {

                SqlDataReader Leitor = OleDbCommand1.ExecuteReader();
                while (Leitor.Read())
                {
                    oDataRow = myDataTable.Rows.Add();
                    oDataRow["Setor"] = Leitor["Setor"];
                    oDataRow["Gleba"] = Leitor["Gleba"];
                    oDataRow["Quadra"] = Leitor["Quadra"];
                    if (!Convert.IsDBNull(Leitor["totarea"]))
                    { oDataRow["totarea"] = Math.Round((Convert.ToSingle(Leitor["totarea"]) / 10000), 4); ;
                    }
                    else { oDataRow["totarea"] = 0; }



                }

                //minhaTabela.Load(Leitor);

            }
            catch (Exception Ex)
            {
                throw Ex;
            }


            OleDbCommand1.Connection.Close();

            return myDataTable;
            // }

        }





        public string DescricaoSetor(string ocod)
        {
            string strSql = "SELECT DESCRI as DESCRICAO  " +
                            " FROM  SETORES WHERE  (cod = '" + ocod + "') ";


            /* if (AcessoJson)
             {
                 try
                 {
                     DataTable minhaTabela = MetodoExposto.DevolveDataTable("", server, fPathCampo, strSql);
                     string retorno = "";
                     if (minhaTabela.Rows.Count > 0)
                         retorno = minhaTabela.Rows[0][0].ToString();
                     return retorno;

                 }
                 catch (Exception Ex)
                 {
                     throw Ex;
                 }
             }
             else
             {*/



            SqlCommand OleDbCommand1 = new SqlCommand();
            OleDbCommand1.Connection = ConnectionPooling.GetConnectionSql(servidorSql);

            OleDbCommand1.CommandText = strSql;

            OleDbCommand1.Connection.Open();

            /*  OleDbCommand1.Parameters.Clear();

              OleDbParameter param = new OleDbParameter("pCod", OleDbType.VarChar, 2);
              param.Value = ocod; ;
              OleDbCommand1.Parameters.Add(param);
              */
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




        }

        public DataTable PegDadosPlantas(Boolean Simples)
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
            //   SqlCommand1.CommandText = strSql;

            //        SqlCommand1.Connection.Open();

            /*MySqlParameter param = new MySqlParameter("@FAIXA", MySqlDbType.VarChar,10);
            SqlCommand1.Parameters.Add(param);  //

             param = new MySqlParameter("@INICIO", MySqlDbType.Double);
            SqlCommand1.Parameters.Add(param);  //

            param = new MySqlParameter("@FIM", MySqlDbType.Double);
            SqlCommand1.Parameters.Add(param);  //
            */
            // plantas jovens
            try
            {
                //   SqlCommand1.Parameters[0].Value = "TODAS";
                //  SqlCommand1.Parameters[1].Value = 0;
                //  SqlCommand1.Parameters[2].Value = 100 ;
                //MySqlDataReader Leitor = SqlCommand1.ExecuteReader();
                //  minhaTabela.Load(Leitor);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            /*try
            {
                SqlCommand1.Parameters[0].Value = "ADULTAS";
                SqlCommand1.Parameters[1].Value = 5.01 ;
                SqlCommand1.Parameters[2].Value = 100;
                MySqlDataReader Leitor = SqlCommand1.ExecuteReader();
                minhaTabela.Load(Leitor);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }*/
            //SqlCommand1.Connection.Close();
            return minhaTabela;

        }


    }

    public class TConnectionPooling
    {


        public TConnectionPooling()
        {
            // CurrentDiretorio = Directory.GetCurrentDirectory();
            //CurrentDiretorio = CurrentDiretorio + "/";
        }

        private
        // OdbcConnection FParadoxOdbcConnection, FExcelOdbcConnection;
      //  OleDbConnection FOleDbConnection;
        //FbConnection FFbConnection;
        SqlConnection FSqlConnection;
        SqlConnection FSqlConnMLIBANIODADOS;

        // string CurrentDiretorio;



        /*void ActiveConnectionExcel()
        {
            string connectionstring;

            connectionstring = "Driver={Microsoft Excel Driver(*.xls)};DQB=" + ExcelPathInfo;//c:\teste\planilha.xls
            FExcelOdbcConnection = new OdbcConnection(connectionstring);
            FExcelOdbcConnection.Open();

        }
        */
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
