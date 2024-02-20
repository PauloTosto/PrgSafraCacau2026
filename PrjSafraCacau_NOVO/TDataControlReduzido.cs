using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Globalization;
using System.IO;

namespace PrjSafraCacauNOVO
{
    static class TSession
    {
        public static TDataControlReduzido DataControl()
        {
            return new TDataControlReduzido();
        }
    }


    enum TState { stEdit, stInsert }

    class TDiretorio
    {
        private TState FState;
        public
        string FSistema, FCaminho;
        public
       Boolean Update()
        {
            return TDataControlReduzido.Update_Diretorio(this); //TSession.DataControl().Update_Diretorio(this); ;

        }
        Boolean Add()
        {
            return TDataControlReduzido.Add_Diretorio(this);
        }


        TState State
        {
            get { return FState; }
            set { FState = value; }
        }
        public string Sistema
        {
            get { return FSistema; }
            set { FSistema = value; }
        }
        public string Caminho
        {
            get { return FCaminho; }
            set { FCaminho = value; }
        }


    }


    static public class AcessosStream
    {
        static public Dictionary<string,string> LeiaLista(string filename)
        {
            //DirectoryInfo[] cDirs = new DirectoryInfo(@"c:\").GetDirectories();

            // Write each directory name to a file. 
            /*using (StreamWriter sw = new StreamWriter("CDriveDirs.txt"))
            {
                foreach (DirectoryInfo dir in cDirs)
                {
                    sw.WriteLine(dir.Name);

                }
            }*/
            
            // Read and show each line from the file. 
            Dictionary<string, string> oresultado = new Dictionary<string, string>();
            string line = "";
            using (StreamReader sr = new StreamReader(filename))
            {
                while ((line = sr.ReadLine()) != null)
                {
                  if  (line.Contains("="))
                  {
                      int pos = line.IndexOf("=");
                      string chave = line.Substring(0,pos);
                      string valor = line.Substring(pos+1);
                      oresultado.Add(chave,valor);    
                  }
                }
            }
            return oresultado;
        }
        static public void WriteLista(string filename, Dictionary<string,string> oLista)
        {

            FileMode oenum = FileMode.Truncate;
            if (File.Exists(filename) == false)
                oenum = FileMode.CreateNew;

            using (FileStream fs = new FileStream(filename, oenum))
            {
                using (StreamWriter writer = new StreamWriter(fs))
                {
                   foreach (var olinha in oLista)
                       writer.WriteLine(olinha.Key + "="+olinha.Value);
                }
                fs.Close();
            }     
                       
            
        
        
            

        }



    }





    class TDataControlReduzido
    {
        static public TConnectionPooling ConnectionPooling = new TConnectionPooling();
        static public Boolean Add_Diretorio(TDiretorio Diretorio)
        {
            OleDbCommand OleDbComm;
            string str;
            OleDbComm = null;
            str = "INSERT INTO DIRETORI (SISTEMA,CAMINHO) VALUES('" +
                         Diretorio.Sistema + "','" +
                         Diretorio.Caminho + "')";

            try
            {
                OleDbComm = new OleDbCommand(str, ConnectionPooling.GetConnectionOleDb());
                return (OleDbComm.ExecuteNonQuery() == 1);
            }
            finally
            {
                if (OleDbComm != null)
                    OleDbComm.Dispose();
            };

        }
        static public Boolean Update_Diretorio(TDiretorio Diretorio)
        {
            OleDbCommand OleDbComm;
            string str;
            OleDbComm = null;
            str = "UPDATE DIRETORI SET " +
                 " CAMINHO ='" + Diretorio.Caminho + "'" +
                " WHERE SISTEMA = '" + Diretorio.Sistema + "'";
            try
            {
                OleDbComm = new OleDbCommand(str, ConnectionPooling.GetConnectionOleDb());
                return (OleDbComm.ExecuteNonQuery() == 1);
            }
            finally
            {
                if (OleDbComm != null)
                    OleDbComm.Dispose();
            };

        }
        static public OleDbDataReader Get_Diretorios(string Diretorio)
        {

            OleDbCommand OleDbComm;
            OleDbDataReader OleDbRead;
            string strOleDb;
            if (Diretorio == "")
            { strOleDb = "SELECT SISTEMA,CAMINHO FROM DIRETORI"; }
            else
                strOleDb = "SELECT SISTEMA,CAMINHO FROM DIRETORI WHERE SISTEMA LIKE '" + Diretorio + "%'";

            OleDbComm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());

            try
            {

                OleDbRead = OleDbComm.ExecuteReader();
                return OleDbRead;
            }
            finally
            {
                OleDbComm.Dispose();

            }
        }

        static string FormatDataGravar(DateTime odatetime)
        {
            CultureInfo ci;
            ci = new CultureInfo("en-US");
            string result = odatetime.ToString("d", ci);
            result = "'" + result + "'";
            return result;
        }


        static public DataTable Get_ParceirosPeriodo(DateTime data)
        {

            if (data > DateTime.Now)
                data = DateTime.Now;
            System.Data.DataTable oTable = new System.Data.DataTable("Parceiros");
            DataColumn myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "CODIGO";
            myDataColumn.MaxLength = 6;
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "NOME";
            myDataColumn.MaxLength = 50;
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "GLEBA";
            myDataColumn.MaxLength = 4;
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.DateTime");
            myDataColumn.ColumnName = "Inicio";
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.DateTime");
            myDataColumn.ColumnName = "Fim";
            myDataColumn.ReadOnly = false;
            oTable.Columns.Add(myDataColumn);

            OleDbCommand OleDbcomm;
            string strOleDb, path;
            string oprod = "  1";
            path = Get_Path("PATRIMONIO");
            strOleDb = "SELECT distinct parceiro.cod as CODIGO, prgarea.ncontra, prgarea.cod, prgarea.gleba , parceiro.nome, prgarea.inicio, prgarea.fim" +
              " FROM " + path + "PARCEIRO, " + path + "PRGAREA " +
              "WHERE   (PROD = '" + oprod + "') AND( prgarea.cod = parceiro.cod) AND (CTOD(" + FormatDataGravar(data) + ") BETWEEN prgarea.inicio AND prgarea.fim)";


            OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());
            OleDbDataReader leitor = OleDbcomm.ExecuteReader();
            try
            {
                DataRow odatarow;
                while (leitor.Read())
                {
                    odatarow = oTable.NewRow();
                    odatarow["codigo"] = leitor["codigo"];
                    odatarow["NOME"] = leitor["Nome"];
                    odatarow["Gleba"] = leitor["Gleba"];
                    odatarow["Inicio"] = leitor["inicio"];
                    odatarow["fim"] = leitor["fim"];

                    oTable.Rows.Add(odatarow);
                }
                leitor.Close();
            }
            catch (Exception)
            {
                throw;
            }

            return oTable;

        }
        /*static public OleDbDataReader Get_ParceirosProducao(DateTime inicio,DateTime fim)
        {
            OleDbCommand OleDbcomm;
            string strOleDb, path;
            path = Get_Path("TRABALHO");
            string oprod = "  1";
            strOleDb = "SELECT codparc, SUM(quant_pa) AS TOTAL, SUM(quant_fr) AS TOTALEMP, SUM(quant_ri) AS TOTALRI, ncontra " +
              " FROM " + path + "PRODUTO " +
              "WHERE (PROD = '"+oprod+"')  AND (DATAP  BETWEEN  CTOD(" + FormatDataGravar(inicio) + ") AND CTOD(" + FormatDataGravar(fim) + ") )"+
              "GROUP BY codparc, ncontra "+
              " ORDER BY codparc, ncontra ";
            try
            {
                OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());
                return OleDbcomm.ExecuteReader();
            }
            catch (Exception)
            {
                throw;// new Exception(string.Format("{0}Não foi possivel acessar", path + "SETORES"));
            }

        }*/
      /*  
        static public DataSet Get_CLTPontosPeriodo(DateTime inicio, DateTime fim,string tipo)
        {
            OleDbCommand OleDbcomm;
            string strOleDb, path;
            path = Get_Path("TRABALHO");
            strOleDb = "Select SETOR,FAZMOV,BL,NUM_MOD,CODSER,DATA,TRAB ,OK,DIA1,DIA2,DIA3,DIA4,DIA5,DIA6,DIA7,QUANT  FROM " +
                    path + "CLTPONTO " +
                    "WHERE (TIPOMOV = '" + tipo + "')  AND (DATA  BETWEEN  CTOD(" + FormatDataGravar(inicio) + ") AND CTOD(" + FormatDataGravar(fim) + ") ) " +
                     " AND ( BL <> '' ) AND ( CODSER <> '' )  " +
                         "AND  ( (FAZMOV <> '') OR (NUM_MOD <> '')  "+
                        " OR (DIA1 <> '') OR (DIA2 <> '') OR (DIA3 <> '') OR (DIA4 <> '') "+
                       " OR (DIA5 <> '') OR (DIA6 <> '') OR (DIA7 <> '')) " +
                        
                     " ORDER BY BL,CODSER,DATA DESC,OK DESC ";
            try
            {
                OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());

                OleDbDataReader leitor = OleDbcomm.ExecuteReader();

                DataTable dtcltponto = new DataTable("CLTPONTO");

                if (leitor.HasRows)
                {
                    DataTable esquema = leitor.GetSchemaTable();
                    for (int i = 0; i < esquema.Rows.Count; i++)
                    {
                        DataRow row = esquema.Rows[i];
                        int tam = 0;
                        if (System.Type.GetType(row["DataType"].ToString()) == typeof(string))
                            tam = Convert.ToInt16(row["ColumnSize"]);
                        dtcltponto.Columns.Add(TAtualizaFolha.Coluna(System.Type.GetType(row["DataType"].ToString()), row["ColumnName"].ToString(), tam, false));
                    }
                    dtcltponto.Columns.Add(TAtualizaFolha.Coluna(typeof(Double), "HEfetivas", 0, false));

                    //DateTime linicio = TAtualizaFolha.DiaDoPonto(inicio, TAtualizaFolha._DIADASEMANA);//ENCodeDate(ano,mes,1);
                    //DateTime lfim = TAtualizaFolha.DiaDoPonto(fim, TAtualizaFolha._DIAFIMDASEMANA);  //UltimoDiaMes(tdata);

                    Dictionary<DateTime, TAtualizaFolha.TObjPonto> ListPonto = TAtualizaFolha.Peg_Ponto_LongoPeriodo(inicio, fim);
                    Dictionary<string, TAtualizaFolha.TCLTCodigo> ListCodigo = GetDict_CLTCodigo();
                    TAtualizaFolha.TObjPonto oponto = null;
                    DateTime comparadta = DateTime.MinValue;
                    DateTime ultimopontolido = DateTime.MinValue;
                    DateTime pontofim = DateTime.MinValue;
                    DateTime chavefim = DateTime.MinValue;
                    DateTime chaveinicio = DateTime.MinValue;
           
                    
                    DataRow orow = null;
                    string bl_codser = "";
                    while (leitor.Read())
                    {
                        if (bl_codser != (leitor["BL"].ToString() + leitor["CODSER"].ToString()))
                        {
                            if (leitor["OK"].ToString().Trim() != "X")
                                continue;
                            bl_codser = (leitor["BL"].ToString() + leitor["CODSER"].ToString());
                        }
                        // calculo de horas efetivas
                        if (comparadta != Convert.ToDateTime(leitor["DATA"]))
                        {
                            comparadta = Convert.ToDateTime(leitor["DATA"]);
                            oponto = ListPonto[comparadta.Date];
                            if (oponto == null)
                            {
                                MessageBox.Show("Erro pegada dias ponto");
                                continue;
                            }

                        }
                        double horas_efetivas = 0;
                        int ultimodia_efetivo = 0;
                        int primeirodia_efetivo = 0;
                        int j;
                        for (j = oponto.diainicial; j <= oponto.diafinal; j++)
                        {
                            string campo = "DIA" + j.ToString().Trim();
                            if ((leitor[campo] == null) || (leitor[campo].ToString().Trim() == "")) continue;
                            TAtualizaFolha.TCLTCodigo ocodigo = ListCodigo[leitor[campo].ToString()];
                            // DataRow orow = dtCLTCodig.Rows.Find(ponto[campo]);
                            if (ocodigo == null)
                            {
                                MessageBox.Show("Tabela de Codigo Incoerente :" + Convert.ToString(leitor[campo]));
                                continue;
                            }

                            if (ocodigo.horas_efetivas > 0)
                            {
                                if (primeirodia_efetivo == 0)
                                    primeirodia_efetivo = j;
                                if (((oponto.inddomingo - 1) == j) && (ocodigo.indcod == "X "))

                                    horas_efetivas = horas_efetivas + (ocodigo.horas_efetivas / 2F);
                                else
                                    horas_efetivas = horas_efetivas + ocodigo.horas_efetivas;
                                ultimodia_efetivo = j;
                            }
                        }
                        if (horas_efetivas == 0)
                        {
                            continue;
                        }
                       

                        orow =  dtcltponto.Rows.Add();
                        for (int i = 0; i < leitor.FieldCount; i++)
                        {
                            orow[i] = leitor[i];
                        }
                        orow["Hefetivas"] = (object)horas_efetivas;


                        
                    }
                }
                leitor.Close();
                DataSet result = new DataSet();
                result.Tables.Add(dtcltponto);
                return result;
            }
            catch (Exception)
            {
                throw;// new Exception(string.Format("{0}Não foi possivel acessar", path + "SETORES"));
            }

        }


        static public Dictionary<string, TAtualizaFolha.TCLTCodigo> GetDict_CLTCodigo()
        {
            OleDbCommand OleDbcomm;
            string strOleDb, path;
            path = Get_Path("TRABALHO");
            strOleDb = "SELECT  cltcodig.* FROM " + path + "CLTCODIG"; //+
            Dictionary<string, TAtualizaFolha.TCLTCodigo> result = new Dictionary<string,TAtualizaFolha.TCLTCodigo>();
            try
            {
                OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());

                OleDbDataReader leitor = OleDbcomm.ExecuteReader();

              //  DataTable dtcltcodig = new DataTable("CLTCODIG");

                if (leitor.HasRows)
                {
                    TAtualizaFolha.TCLTCodigo oCodigo;
                    while (leitor.Read())
                    {
                        if (Convert.IsDBNull(leitor["INDCOD"])) continue;
                        oCodigo = new TAtualizaFolha.TCLTCodigo();
                        oCodigo.desccod = leitor["DESCCOD"].ToString();
                        oCodigo.indcod = leitor["INDCOD"].ToString();
                        oCodigo.diarias = Convert.ToDouble(leitor["FATOR"]); // 3  horas normais
                        oCodigo.horas_efetivas = Convert.ToDouble(leitor["HORAS"]); // 4 horas efetivas
                        oCodigo.horas50 = Convert.ToDouble(leitor["X_HORAS"]); // 5 horas 50
                        oCodigo.horas100 = Convert.ToDouble(leitor["NOTURNO"]); // 6  horas 100
                        oCodigo.compati = leitor["COMPATI"].ToString();  // 7
                        oCodigo.horasfe = Convert.ToDouble(leitor["H_NORMAL"]); // 8 horas Feriado
                        result.Add(oCodigo.indcod, oCodigo);
                    }
                }
                leitor.Close();
                return result;
            }
            catch (Exception)
            {
                throw;// new Exception(string.Format("{0}Não foi possivel acessar", path + "SETORES"));
            }
        }
       */ 
      /*   static public DataSet TabelasCLT()
         {

             OleDbCommand OleDbcomm;
             OleDbDataReader leitor;
             string strOleDb, path;
             path = Get_Path("TRABALHO");
             DataSet result;
             try
             {
                 result = new DataSet();
                 //result.Tables.Add(dtcltcodig);

                 strOleDb = " SELECT  modelo.* FROM " + path + "MODELO";
                 OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());

                 leitor = OleDbcomm.ExecuteReader();

                 DataTable dtmodelo = new DataTable("MODELO");

                 if (leitor.HasRows)
                 {
                     DataTable esquema = leitor.GetSchemaTable();
                     for (int i = 0; i < esquema.Rows.Count; i++)
                     {
                         DataRow row = esquema.Rows[i];
                         int tam = 0;
                         if (System.Type.GetType(row["DataType"].ToString()) == typeof(string))
                             tam = Convert.ToInt16(row["ColumnSize"]);
                         dtmodelo.Columns.Add(TAtualizaFolha.Coluna(System.Type.GetType(row["DataType"].ToString()), row["ColumnName"].ToString(), tam, false));
                     }
                     DataRow orow = null;
                     while (leitor.Read())
                     {
                         orow = dtmodelo.Rows.Add();
                         for (int i = 0; i < leitor.FieldCount; i++)
                         {
                             orow[i] = leitor[i];
                         }
                     }
                 }
                 leitor.Close();
                 result.Tables.Add(dtmodelo);

                 
                 strOleDb =  " SELECT  servic.* FROM " + path + "SERVIC";

                 OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());

                 leitor = OleDbcomm.ExecuteReader();

                 DataTable dtservico = new DataTable("SERVIC");

                 if (leitor.HasRows)
                 {
                     DataTable esquema = leitor.GetSchemaTable();
                     for (int i = 0; i < esquema.Rows.Count; i++)
                     {
                         DataRow row = esquema.Rows[i];
                         int tam = 0;
                         if (System.Type.GetType(row["DataType"].ToString()) == typeof(string))
                             tam = Convert.ToInt16(row["ColumnSize"]);
                         dtservico.Columns.Add(TAtualizaFolha.Coluna(System.Type.GetType(row["DataType"].ToString()), row["ColumnName"].ToString(), tam, false));
                     }
                     DataRow orow = null;
                     while (leitor.Read())
                     {
                         orow = dtservico.Rows.Add();
                         for (int i = 0; i < leitor.FieldCount; i++)
                         {
                             orow[i] = leitor[i];
                         }


                     }
                 }
                 leitor.Close();
                 result.Tables.Add(dtservico);



               //  DataColumn[] PrimaryKeyColumns = new DataColumn[1];
                // PrimaryKeyColumns[0] = result.Tables["CLTCODIG"].Columns["INDCOD"];
                 //result.Tables["CLTCODIG"].PrimaryKey = PrimaryKeyColumns;

                 DataColumn[]  PrimaryKeyColumns = new DataColumn[1];
                 PrimaryKeyColumns[0] = result.Tables["SERVIC"].Columns["COD"];
                 result.Tables["SERVIC"].PrimaryKey = PrimaryKeyColumns;

      
         

        

  //               oledbda.Dispose();
                 return result;

             //    return OleDbcomm.ExecuteReader();
             }
             catch (Exception)
             {
                 throw;// new Exception(string.Format("{0}Não foi possivel acessar", path + "SETORES"));
             }
         }

        


        
        /*



                 oledbda.Dispose();
                 return result;

             //    return OleDbcomm.ExecuteReader();
             }
             catch (Exception)
             {
                 throw;// new Exception(string.Format("{0}Não foi possivel acessar", path + "SETORES"));
             }
         }

        */



        static public string Get_Path(string Sistema)
        {

            OleDbCommand OleDbcomm;
            OleDbDataReader OleDbread;
            string strOleDb, result = string.Empty;

            if (Sistema == string.Empty)
                return string.Empty;
            strOleDb = "SELECT SISTEMA,CAMINHO FROM DIRETORI WHERE SISTEMA LIKE '" + Sistema.Trim().ToUpper() + "%'";
            OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());
            OleDbread = OleDbcomm.ExecuteReader();
            try
            {


                while (OleDbread.Read() == true)
                    result = OleDbread["CAMINHO"].ToString().Trim();

                OleDbread.Close();

            }
            finally
            {
                OleDbread.Close();
                OleDbcomm.Dispose();

            }
            return result;
        }
        /*static public OleDbDataReader Get_Setores()
        {
            OleDbCommand OleDbcomm;
            string strOleDb, path;
            path = Get_Path("PATRIMONIO");
            strOleDb = "SELECT * FROM " + path + "SETORES where fim = ctod('  /  /  ')";
            try
            {
                OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());
                return OleDbcomm.ExecuteReader();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("{0}Não foi possivel acessar", path + "SETORES"));
            }

        }

        */
        static public double peghectares(string quadra)
        {
            double result = 0;
            OleDbCommand oledbcomm;
            string strodbc, path;
            path = Get_Path("PATRIMONIO");
            
            strodbc = "SELECT qua, ha, air, cent, aceiro, estrada, real FROM " + path + "AREAS where " +
             " (QUA = '" + quadra + "')";
            try
            {
                oledbcomm = new OleDbCommand(strodbc, ConnectionPooling.GetConnectionOleDb());
                OleDbDataReader leitor = oledbcomm.ExecuteReader();
                if (leitor.HasRows) 
                {
                    leitor.Read();
                    result = ((Convert.ToSingle(leitor["HA"]) * 10000) + (Convert.ToSingle(leitor["AIR"]) * 100)
                        + Convert.ToSingle(leitor["CENT"])) / 10000;
                }
                return result;
            }
            catch (Exception)
            {
                throw;// new Exception(string.Format("{0}Não foi possivel acessar", path + "AREAS"));
            }

        }

        static public double pegcaixas(string quadra,DateTime dtaponto,DateTime dtafim)
        {
            double result = 0;
            OleDbCommand oledbcomm;
            string strodbc, path;
            path = Get_Path("TRABALHO");
            strodbc = "Select QUA,DATAE,NQUANT FROM " + path + "PRODUTO " +
                  " where "+
                  " (DATAP  BETWEEN  CTOD(" + FormatDataGravar(dtaponto.AddDays(-2)) + ") AND CTOD(" + FormatDataGravar(dtafim.AddDays(7)) + ") )"+
                      " (QUA = '" + quadra + "')";  
            try
            {
                oledbcomm = new OleDbCommand(strodbc, ConnectionPooling.GetConnectionOleDb());
                OleDbDataReader leitor = oledbcomm.ExecuteReader();
                if (leitor.HasRows)
                {
                    while (leitor.Read())
                      result += Convert.ToDouble(leitor["NQUANT"]) ;
                }

                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format("{0}Não foi possivel acessar", path + "QUADRAS"));
            }

        }

        static public double pegplantas(string quadra, string cult)
        {
            double result = 0;
            OleDbCommand oledbcomm;
            string strodbc, path;
            path = Get_Path("TRABALHO");

            strodbc = "Select    qua, cultura, variedade, cavalo, data_plant, dcavalo, quant, data, tipomov, hist, setor " + path + "PLANTIO " +
                  " where " +
                      " (QUA = '" + quadra + "') AND "+
                      " (CULTURA = '" + cult + "')";
            
            try
            {
                oledbcomm = new OleDbCommand(strodbc, ConnectionPooling.GetConnectionOleDb());
                OleDbDataReader leitor = oledbcomm.ExecuteReader();
                if (leitor.HasRows)
                {
                    while (leitor.Read())
                    {
                        if (leitor["TIPOMOV"].ToString() == "S")
                            result -= Convert.ToDouble(leitor["QUANT"]);
                        else
                            result += Convert.ToDouble(leitor["QUANT"]);
                    }
                }

                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format("{0}Não foi possivel acessar", path + "QUADRAS"));
            }
        }
        /*static public OleDbDataReader Get_Quadras(string CodSetor)
        {
            OleDbCommand OleDbcomm;
            string strOleDb, path;
            path = Get_Path("PATRIMONIO");
            strOleDb = "SELECT * FROM " + path + "QUADRAS where fim = ctod('  /  /  ')  and " +
             " SETOR = '" + CodSetor + "' order by qua";
            try
            {
                OleDbcomm = new OleDbCommand(strOleDb, ConnectionPooling.GetConnectionOleDb());
                return OleDbcomm.ExecuteReader();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("{0}Não foi possivel acessar", path + "QUADRAS"));
            }

        }*/
        /*
        static public DataSet SetoresQuadras()
        {
            OleDbCommand OleDbcomm;
            string setorOleDb, path;
            DataSet result;
            path = Get_Path("PATRIMONIO");
            setorOleDb = "SELECT * FROM " + path + "SETORES where fim = ctod('  /  /  ');" +
              "SELECT * FROM " + path + "QUADRAS where fim = ctod('  /  /  ') and qua <> ''" +
                 " and setor <> ''";
            try
            {
                OleDbcomm = new OleDbCommand(setorOleDb, ConnectionPooling.GetConnectionOleDb());
                OleDbDataAdapter OleDbda = new OleDbDataAdapter(OleDbcomm);
                OleDbda.TableMappings.Add("Table", "SETORES");
                OleDbda.TableMappings.Add("Table1", "QUADRAS");
                result = new DataSet();
                OleDbda.Fill(result);
                DataColumn[] PrimaryKeyColumns = new DataColumn[1];
                PrimaryKeyColumns[0] = result.Tables["SETORES"].Columns["COD"];
                result.Tables["SETORES"].PrimaryKey = PrimaryKeyColumns;

                //DataColumn[] PrimaryKeyColumns = new DataColumn[1];
                PrimaryKeyColumns[0] = result.Tables["QUADRAS"].Columns["QUA"];
                result.Tables["QUADRAS"].PrimaryKey = PrimaryKeyColumns;
                DataColumn[] parentcolumn = new DataColumn[1];
                DataColumn[] childcolumn = new DataColumn[1];
                DataRelation[] mydatarelation = new DataRelation[1];

                parentcolumn[0] = result.Tables["SETORES"].Columns["Cod"];
                childcolumn[0] = result.Tables["QUADRAS"].Columns["Setor"];
                mydatarelation[0] = new DataRelation("Setor_QUADRAS", parentcolumn, childcolumn, true);

                result.Relations.AddRange(mydatarelation);
                OleDbda.Dispose();
                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não Foi Possivel acessar a tabela Setores/Quadras no caminho:", path));
            }
        }
        */

    }
}
