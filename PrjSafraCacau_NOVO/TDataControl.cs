using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Data.Odbc;
using System.Windows.Forms;
using System.Globalization;
using System.Collections;

namespace PrjCadastraPlantas
{

    static class TSession
    {
        public static TDataControl DataControl()
        {
            return new TDataControl();
        }
    }


    public enum TState { stEdit, stInsert }

    class TDiretorio
    {
        private TState FState;
        public
       string FSistema, FCaminho;
        public
       Boolean Update()
        {
            return TDataControl.Update_Diretorio(this); //TSession.DataControl().Update_Diretorio(this); ;

        }
        Boolean Add()
        {
            return TDataControl.Add_Diretorio(this);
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

    class TDataControl
    {
        private DataTable FTabClone = null;

        public DataTable TabelaClone
        {
            get
            {
                try
                {
                    if (FTabClone != null) return FTabClone;

                    FTabClone = new DataTable("CLONES");

                    DataColumn mydatacolumn = new DataColumn();
                    mydatacolumn.DataType = typeof(Int16);
                    mydatacolumn.ColumnName = "CODINT";
                    mydatacolumn.ReadOnly = false;
                    FTabClone.Columns.Add(mydatacolumn);

                    DataColumn myDataColumn = new DataColumn();
                    myDataColumn.DataType = System.Type.GetType("System.String");
                    myDataColumn.ColumnName = "DESC";
                    myDataColumn.MaxLength = 30;
                    myDataColumn.ReadOnly = false;
                    FTabClone.Columns.Add(myDataColumn);

                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = typeof(Int16);
                    myDataColumn.ColumnName = "VARIEDADE";
                    myDataColumn.ReadOnly = false;
                    FTabClone.Columns.Add(myDataColumn);

                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = typeof(Int32);
                    myDataColumn.ColumnName = "COR";
                    myDataColumn.ReadOnly = false;
                    FTabClone.Columns.Add(myDataColumn);

                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = typeof(Int32);
                    myDataColumn.ColumnName = "ESTILO";
                    myDataColumn.ReadOnly = false;
                    FTabClone.Columns.Add(myDataColumn);

                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = typeof(Int32);
                    myDataColumn.ColumnName = "CORFRENTE";
                    myDataColumn.ReadOnly = false;
                    FTabClone.Columns.Add(myDataColumn);

                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = typeof(Int32);
                    myDataColumn.ColumnName = "CORFUNDO";
                    myDataColumn.ReadOnly = false;
                    FTabClone.Columns.Add(myDataColumn);

                    try
                    {
                        OdbcDataReader leitor = Get_Clones("");
                        DataRow odatarow;
                        while (leitor.Read())
                        {
                            odatarow = FTabClone.NewRow();
                            odatarow["codint"] = leitor["cod"];
                            odatarow["DESC"] = leitor["Nome"];
                            odatarow["VARIEDADE"] = leitor["VARIEDADE"];
                            odatarow["COR"] = leitor["COR"];
                            odatarow["ESTILO"] = leitor["ESTILO"];
                            odatarow["CORFRENTE"] = leitor["CORFRENTE"];
                            odatarow["CORFUNDO"] = leitor["CORFUNDO"];
                            FTabClone.Rows.Add(odatarow);
                        }
                        leitor.Close();

                    }
                    catch (Exception)
                    {
                        //"Não pude acessar Tabela Clones"
                        throw;
                    }

                    DataColumn[] PrimaryKeyColumns = new DataColumn[1];

                    PrimaryKeyColumns[0] = FTabClone.Columns["CODINT"];
                    FTabClone.PrimaryKey = PrimaryKeyColumns;
                }
                catch (Exception)
                {
                    throw;
                }
                return FTabClone;
            }
        }

        public string DescricaoClone(Int32 cod)
        {
            if (cod == 0)
                return "FALHA";
            string result = "";
            DataRow odatarow = TabelaClone.Rows.Find(cod);
            if (odatarow != null)
                result = odatarow["DESC"].ToString().Trim();
            return result;
        }






        static public TConnectionPooling ConnectionPooling = new TConnectionPooling();
        static public Boolean Add_Diretorio(TDiretorio Diretorio)
        {
            OdbcCommand OdbcComm;
            string str;
            OdbcComm = null;
            str = "INSERT INTO DIRETORI (SISTEMA,CAMINHO) VALUES('" +
                         Diretorio.Sistema + "','" +
                         Diretorio.Caminho + "')";

            try
            {
                OdbcComm = new OdbcCommand(str, ConnectionPooling.GetConnection());
                return (OdbcComm.ExecuteNonQuery() == 1);
            }
            finally
            {
                if (OdbcComm != null)
                    OdbcComm.Dispose();
            };

        }
        static public Boolean Update_Diretorio(TDiretorio Diretorio)
        {
            OdbcCommand OdbcComm;
            string str;
            OdbcComm = null;
            str = "UPDATE DIRETORI SET " +
                 " CAMINHO ='" + Diretorio.Caminho + "'" +
                " WHERE SISTEMA = '" + Diretorio.Sistema + "'";
            try
            {
                OdbcComm = new OdbcCommand(str, ConnectionPooling.GetConnection());
                return (OdbcComm.ExecuteNonQuery() == 1);
            }
            finally
            {
                if (OdbcComm != null)
                    OdbcComm.Dispose();
            };

        }
        static public OdbcDataReader Get_Diretorios(string Diretorio)
        {

            OdbcCommand ODBCComm;
            OdbcDataReader ODBCRead;
            string strODBC;
            if (Diretorio == "")
            { strODBC = "SELECT SISTEMA,CAMINHO FROM DIRETORI"; }
            else
                strODBC = "SELECT SISTEMA,CAMINHO FROM DIRETORI WHERE SISTEMA LIKE '" + Diretorio + "%'";

            ODBCComm = new OdbcCommand(strODBC, ConnectionPooling.GetConnection());

            try
            {

                ODBCRead = ODBCComm.ExecuteReader();
                return ODBCRead;
            }
            finally
            {
                ODBCComm.Dispose();

            }
        }

        static public string Get_Path(string Sistema)
        {

            OdbcCommand odbccomm;
            OdbcDataReader odbcread;
            string strodbc, result = string.Empty;

            if (Sistema == string.Empty)
                return string.Empty;
            strodbc = "SELECT SISTEMA,CAMINHO FROM DIRETORI WHERE SISTEMA LIKE '" + Sistema.Trim().ToUpper() + "%'";
            odbccomm = new OdbcCommand(strodbc, ConnectionPooling.GetConnection());
            odbcread = odbccomm.ExecuteReader();
            try
            {


                while (odbcread.Read() == true)
                    result = odbcread["CAMINHO"].ToString().Trim();

                odbcread.Close();

            }
            finally
            {
                odbcread.Close();
                odbccomm.Dispose();

            }
            return result;
        }

        static public OdbcDataReader Get_Setores()
        {
            OdbcCommand odbccomm;
            string strodbc, path;
            path = Get_Path("PATRIMONIO");
            strodbc = "SELECT * FROM " + path + "SETORES where fim = ctod('  /  /  ')";
            try
            {
                odbccomm = new OdbcCommand(strodbc, ConnectionPooling.GetConnection());
                return odbccomm.ExecuteReader();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("{0}Não foi possivel acessar", path + "SETORES"));
            }

        }

        static public OdbcDataReader Get_Quadras(string CodSetor)
        {
            OdbcCommand odbccomm;
            string strodbc, path;
            path = Get_Path("PATRIMONIO");
            strodbc = "SELECT * FROM " + path + "QUADRAS where fim = ctod('  /  /  ')  and " +
             " SETOR = '" + CodSetor + "' order by qua";
            try
            {
                odbccomm = new OdbcCommand(strodbc, ConnectionPooling.GetConnection());
                return odbccomm.ExecuteReader();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("{0}Não foi possivel acessar", path + "QUADRAS"));
            }

        }

        static public DataSet SetoresQuadras()
        {
            OdbcCommand odbccomm;
            string setorodbc, path;
            DataSet result;
            path = Get_Path("PATRIMONIO");
            setorodbc = "SELECT * FROM " + path + "SETORES where fim = ctod('  /  /  ');" +
              "SELECT * FROM " + path + "QUADRAS where fim = ctod('  /  /  ') and qua <> ''" +
                 " and setor <> '' order by qua";
            try
            {
                odbccomm = new OdbcCommand(setorodbc, ConnectionPooling.GetConnection());
                OdbcDataAdapter odbcda = new OdbcDataAdapter(odbccomm);
                odbcda.TableMappings.Add("Table", "SETORES");
                odbcda.TableMappings.Add("Table1", "QUADRAS");
                result = new DataSet();
                odbcda.Fill(result);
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
                odbcda.Dispose();
                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não Foi Possivel acessar a tabela Setores/Quadras no caminho:", path));
            }
        }

        static public OdbcDataReader Get_Clones(string tipo)
        {
            OdbcCommand odbccomm;
            string strodbc, path;
            //  path = ConnectionPooling.ParadoxPathInfo;
            path = Get_Path("PATRIMONIO");
            if (tipo == "")
                strodbc = "SELECT cod, Nome, variedade,COR,ESTILO,CORFRENTE,CORFUNDO FROM " + path + "TABCLONE2 ";
            else
                strodbc = "SELECT cod, Nome, variedade,COR,ESTILO,CORFRENTE,CORFUNDO FROM " + path + "TABCLONE2 " +
                       " where (variedade = " + tipo + ") order by Nome";


            try
            {
                odbccomm = new OdbcCommand(strodbc, ConnectionPooling.GetConnection());
                return odbccomm.ExecuteReader();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("{0}Não foi possivel acessar", path + "CLONES"));
            }

        }

        static public SqlDataReader Get_IncluidasQuadras(string CodSetor)
        {
            SqlCommand comando;
            string str;
            if (CodSetor != "")
                str = "select distinct quadra from plantasid where " +
                  " SETOR = '" + CodSetor + "'" + " order by quadra";
            else
                str = "select distinct quadra from plantasid " +
                       " order by quadra";
            SqlConnection conexao = ConnectionPooling.GetConnectionSql();
            conexao.Open();


            try
            {
                comando = new SqlCommand(str, conexao);
                return comando.ExecuteReader();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não foi possivel acessar Quadras"));
            }

        }


        public static string TransformeDateToString(object odate)
        {
            if (Convert.IsDBNull(odate))
                return null;
            DateTime date = Convert.ToDateTime(odate);
            if (date.Year == 1) return "";
            if ((date.Month == 1) && (date.Day == 1))
                return date.Year.ToString();
            if ((date.Month != 1) && (date.Day == 1))
                return date.Month.ToString() + "/" + date.Year.ToString();
            return date.ToString("d");
        }
        public static Boolean TransformeCharToBoolean(object ochar)
        {
            if (Convert.IsDBNull(ochar))
                return false;
            if (Convert.ToInt16(ochar) == 0)
                return false;
            else
                return true;

        }

        public DataSet FilaPlantasCavaloClone(string setor, string quadra, int fila)
        {
            DataSet result = AcessoFilaPlantasCavaloClone(setor, quadra, fila);

            DataTable odatatable = TabelaClone;

            DataColumn myDataColumn;

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "ANOS";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(DateTime);
            myDataColumn.ColumnName = "DPLANTIO";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "VARIEDADE";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "txDDESMAME";
            myDataColumn.MaxLength = 8;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(DateTime);
            myDataColumn.ColumnName = "DDESMAME";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "CLONE1";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "TXDENXERTO1";
            myDataColumn.MaxLength = 10;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Boolean);
            myDataColumn.ColumnName = "BASAL1";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "QUANT1";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "CLONE2";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "TXDENXERTO2";
            myDataColumn.MaxLength = 10;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Boolean);
            myDataColumn.ColumnName = "BASAL2";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "QUANT2";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "CLONE3";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "TXDENXERTO3";
            myDataColumn.MaxLength = 10;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Boolean);
            myDataColumn.ColumnName = "BASAL3";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "QUANT3";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "CLONE4";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "TXDENXERTO4";
            myDataColumn.MaxLength = 10;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Boolean);
            myDataColumn.ColumnName = "BASAL4";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = typeof(Int16);
            myDataColumn.ColumnName = "QUANT4";
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "VAR_DESC";
            myDataColumn.MaxLength = 30;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "CLONE_DESC1";
            myDataColumn.MaxLength = 30;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "CLONE_DESC2";
            myDataColumn.MaxLength = 30;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "CLONE_DESC3";
            myDataColumn.MaxLength = 30;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "CLONE_DESC4";
            myDataColumn.MaxLength = 30;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "SITUACAO_DESC";
            myDataColumn.MaxLength = 25;
            myDataColumn.ReadOnly = false;
            result.Tables["PLANTASID"].Columns.Add(myDataColumn);

            DataColumn[] PrimaryKeyColumns = new DataColumn[4];


            PrimaryKeyColumns[0] = result.Tables["PLANTASID"].Columns["SETOR"];
            PrimaryKeyColumns[1] = result.Tables["PLANTASID"].Columns["QUADRA"];
            PrimaryKeyColumns[2] = result.Tables["PLANTASID"].Columns["IDFILA"];
            PrimaryKeyColumns[3] = result.Tables["PLANTASID"].Columns["NUMPLANTA"];
            result.Tables["PLANTASID"].PrimaryKey = PrimaryKeyColumns;
            DataRow odatarow, fdatarow, cdatarow;
            string filtro;
            try
            {
                for (int i = 0; i < result.Tables["PLANTASID"].Rows.Count; i++)
                {
                    odatarow = result.Tables["PLANTASID"].Rows[i];
                    odatarow.BeginEdit();
                    filtro =
                     "(SETOR = " + "'" + odatarow["SETOR"].ToString() + "') and" +
                     "(QUADRA = " + "'" + odatarow["QUADRA"].ToString() + "') and" +
                     "(IDFILA = " + odatarow["IDFILA"].ToString() + ") and" +
                     "(NUMPLANTA = " + odatarow["NUMPLANTA"].ToString() + ")";

                    DataRow[] cavalo_rows = result.Tables["PLCAVALO"].Select(filtro);
                    DataRow[] clone_rows = result.Tables["PLCLONE"].Select(filtro);

                    for (int j = 0; j < cavalo_rows.Length; j++)
                    {
                        fdatarow = cavalo_rows[j];
                        odatarow["VARIEDADE"] = fdatarow["VARIEDADE"];
                        if (Convert.IsDBNull(fdatarow["VARIEDADE"]) == true)
                            odatarow["VAR_DESC"] = "";
                        else
                        {
                            cdatarow = odatatable.Rows.Find(fdatarow["VARIEDADE"]);
                            if (cdatarow != null)
                                odatarow["VAR_DESC"] = cdatarow["DESC"];
                        }
                        odatarow["ANOS"] = (((DateTime)odatarow["DCADASTRO"]).Year - (((DateTime)fdatarow["DPLANTIO"]).Year));
                        odatarow["DPLANTIO"] = fdatarow["DPLANTIO"];
                        odatarow["DDesmame"] = fdatarow["DDesmame"];
                        odatarow["txDDESMAME"] = (object)TransformeDateToString(fdatarow["DDesmame"]);
                    }
                    for (int j = 1; j < 5; j++)
                    {
                        odatarow["QUANT" + j.ToString()] = (object)0;
                    }
                    int ind = 0;
                    for (int j = 0; j < clone_rows.Length; j++)
                    {

                        fdatarow = clone_rows[j];
                        Boolean repetido = false;
                        for (int z = 1; z < 5; z++)
                        {
                            if (Convert.IsDBNull(odatarow["CLONE" + z.ToString()]) == true)
                                break;
                            string clone1 = odatarow["CLONE" + z.ToString()].ToString();
                            string clone2 = fdatarow["CLONE"].ToString();
                            string data1 = odatarow["txDENXERTO" + z.ToString()].ToString();
                            string data2 = TransformeDateToString(fdatarow["DEnxerto"]);
                            Boolean basal1 = Convert.ToBoolean(odatarow["BASAL" + z.ToString()]);
                            Boolean basal2 = TransformeCharToBoolean(fdatarow["BASAL"]);

                            if ((data1 == data2) && (basal1 == basal2) &&
                               (clone1 == clone2))
                            {
                                repetido = true;
                                odatarow["QUANT" + z.ToString()] = (object)(Convert.ToInt16(odatarow["QUANT" + z.ToString()]) + 1);
                            }
                        }
                        if (repetido == false)
                        {
                            ind += 1;
                            if (ind > 4)
                                throw new Exception("Registros Clones > 4???");
                            odatarow["CLONE" + ind.ToString()] = fdatarow["CLONE"];
                            if (Convert.IsDBNull(fdatarow["CLONE"]) == true)
                                odatarow["CLONE_DESC" + ind.ToString()] = "Clone Vazio??";
                            else
                            {
                                cdatarow = odatatable.Rows.Find(fdatarow["CLONE"]);
                                if (cdatarow != null)
                                    odatarow["CLONE_DESC" + ind.ToString()] = cdatarow["DESC"];
                                else
                                    odatarow["CLONE_DESC" + ind.ToString()] = fdatarow["CLONE"].ToString();
                            }
                        }

                        odatarow["txDENXERTO" + ind.ToString()] = (object)TransformeDateToString(fdatarow["DEnxerto"]);
                        odatarow["BASAL" + ind.ToString()] = (object)TransformeCharToBoolean(fdatarow["BASAL"]);
                        odatarow["QUANT" + ind.ToString()] = (object)1;
                    }


                    odatarow.EndEdit();
                    odatarow.AcceptChanges();

                }

            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public static DataTable DataTabFila(string setor, string quadra)
        {
            string wherestring, strodbc;
            SqlCommand comando;
            SqlDataAdapter odbcda;
            DataSet odataset;

            DataTable result = null;
            try
            {
                wherestring = "";
                if ((quadra != "") && (setor == ""))
                    return result;
                if (setor != "")
                    wherestring = "(setor = '" + setor + "')";
                if (quadra != "")
                    if (wherestring != "")
                        wherestring = wherestring + " and " + "(quadra = '" + quadra + "')";
                    else
                        wherestring = "(quadra = '" + quadra + "')";

                if (wherestring == "")
                    strodbc = "SELECT * FROM FILA ;";
                else
                {
                    wherestring = " WHERE " + wherestring + ";";
                    strodbc = "SELECT * FROM FILA" + wherestring;
                }

                comando = new SqlCommand(strodbc, ConnectionPooling.GetConnectionSql());

                odbcda = new SqlDataAdapter(comando);


                odbcda.TableMappings.Add("Table", "FILA");
                odataset = new DataSet();
                odbcda.Fill(odataset);

                result = odataset.Tables["FILA"];

                DataColumn[] PrimaryKeyColumns = new DataColumn[3];
                PrimaryKeyColumns[0] = result.Columns["setor"];
                PrimaryKeyColumns[1] = result.Columns["quadra"];
                PrimaryKeyColumns[2] = result.Columns["IDFILA"];
                result.PrimaryKey = PrimaryKeyColumns;
                return result;
            }
            catch
            { throw; }// raise Exception.Create("TabFila Erro");
        }



        // Rotina que retorna dados brutos do banco de dados

        public  DataSet AcessoFilaPlantasCavaloClone(string setor, string quadra, int fila)
        {
            try
            {
                string setorodbc = "";
                string wherestring = "";
                if ((fila.ToString() != "") && ((setor == "") || (quadra == "")))
                    return null;
                if ((quadra != "") && (setor == ""))
                    return null;
                if (setor != "")
                    wherestring = "(setor = '" + setor + "')";
                if (quadra != "")
                    if (wherestring != "")
                        wherestring = wherestring + " and " + "(quadra = '" + quadra + "')";
                    else
                        wherestring = "(quadra = '" + quadra + "')";
                if ((fila.ToString() != "") && (fila.ToString() != "0"))
                    wherestring = wherestring + " and " + "(IDFILA = " + fila.ToString() + ")";


                if (wherestring == "")
                    setorodbc = "SELECT * FROM PLANTASID order by setor,quadra,idfila,numplanta;";
                else
                {
                    setorodbc = "SELECT * FROM PLANTASID WHERE" + wherestring + "order by setor,quadra,idfila,numplanta;";
                }

                SqlCommand odbccomm = new SqlCommand(setorodbc, ConnectionPooling.GetConnectionSql());

                SqlDataAdapter odbcda = new SqlDataAdapter(odbccomm);


                odbcda.TableMappings.Add("Table", "PLANTASID");
                DataSet result = new DataSet();
                odbcda.Fill(result);

                if (wherestring == "")
                    setorodbc = "SELECT * FROM PLCAVALO order by setor,quadra,idfila,numplanta;";
                else
                {
                    setorodbc = "SELECT * FROM PLCAVALO WHERE" + wherestring + " order by setor,quadra,idfila,numplanta;";
                }

                odbccomm = new SqlCommand(setorodbc, ConnectionPooling.GetConnectionSql());

                odbcda = new SqlDataAdapter(odbccomm);


                odbcda.TableMappings.Add("Table", "PLCAVALO");
                odbcda.Fill(result);

                if (wherestring == "")
                    setorodbc = "SELECT * FROM PLCLONE order by setor,quadra,idfila,numplanta;";
                else
                {
                    setorodbc = "SELECT * FROM PLCLONE WHERE " + wherestring + " order by setor,quadra,idfila,numplanta;";
                }

                odbccomm = new SqlCommand(setorodbc, ConnectionPooling.GetConnectionSql());

                odbcda = new SqlDataAdapter(odbccomm);
                odbcda.TableMappings.Add("Table", "PLCLONE");
                odbcda.Fill(result);

                return result;

            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não Foi Possivel acessar as tabelas do SQLPLANTAS"));
            }
        }

        #region Acesso a Plantas

        public static Boolean Get_Plantas(TFila Fila)
        {
            string str;
            SqlCommand comando;
            SqlConnection conexao;
            SqlDataReader leitor;
            str = "SELECT * FROM PlantasID where " +
               " (SETOR ='" + Fila.Setor + "') and " +
               " (QUADRA ='" + Fila.Quadra + "') and " +
               " (IDFILA =" + Fila.IdFila.ToString() + ")";
            Boolean result = false;
            try
            {
                conexao = ConnectionPooling.GetConnectionSql();
                conexao.Open();
                comando = new SqlCommand(str, conexao);
                leitor = comando.ExecuteReader();
                result = leitor.Read();
                conexao.Close();
                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não Foi Possivel acessar a tabela PLANTASID"));
            }


        }

        public static DataTable TabelaMaxNumPlantas(string setor, string quadra)
        {
            string str, wherestring;
            SqlCommand comando;
            SqlDataAdapter sqlDA;

            DataTable result = null;
            try
            {
                wherestring = "";
                if ((quadra != "") && (setor == ""))
                    return result;
                if (setor != "")
                    wherestring = "(setor = '" + setor + "')";
                if (quadra != "")
                    if (wherestring != "")
                        wherestring = wherestring + " and " + "(quadra = '" + quadra + "')";
                    else
                        wherestring = "(quadra = '" + quadra + "')";

                if (wherestring == "")
                    str = "SELECT IDFILA,MAX(NUMPLANTA)as MAX FROM PLANTASID GROUP BY IDFILA ORDER BY IDFILA;";
                else
                {
                    wherestring = " WHERE " + wherestring + " GROUP BY IDFILA ORDER BY IDFILA;";
                    str = "SELECT IDFILA,MAX(NUMPLANTA)as MAX FROM " + "PLANTASID" + wherestring;
                }

                comando = new SqlCommand(str, ConnectionPooling.GetConnectionSql());

                sqlDA = new SqlDataAdapter(comando);


                sqlDA.TableMappings.Add("Table", "MAXNUMPLANTA");
                DataSet odataset = new DataSet();
                sqlDA.Fill(odataset);

                result = odataset.Tables["MAXNUMPLANTA"];

                DataColumn[] PrimaryKeyColumns = new DataColumn[1];
                PrimaryKeyColumns[0] = result.Columns["IDFILA"];
                result.PrimaryKey = PrimaryKeyColumns;
                return result;
            }
            catch (Exception)
            {
                throw new Exception("MAXPLANTAS Erro");
            }

        }

        public static DataTable TabelaPlantas(string setor, string quadra)
        {
            string strsql;
            DataTable result = null;
            try
            {
                string wherestring = "";
                if ((quadra != "") && (setor == "")) return result;
                if (setor != "") wherestring = "(setor = '" + setor + "')";
                if (quadra != "")
                    if (wherestring != "")
                        wherestring = wherestring + " and " + "(quadra = '" + quadra + "')";
                    else
                        wherestring = "(quadra = '" + quadra + "')";

                if (wherestring == "")
                    strsql = "SELECT setor,quadra,IDFILA,NUMPLANTA FROM PLANTASID ;";
                else
                {
                    wherestring = " WHERE " + wherestring + ";";
                    strsql = "SELECT setor,quadra,IDFILA,NUMPLANTA FROM PLANTASID" + wherestring;
                }

                SqlCommand sqlcomm = new SqlCommand(strsql, ConnectionPooling.GetConnectionSql());
                SqlDataAdapter sqlda = new SqlDataAdapter(sqlcomm);
                sqlda.TableMappings.Add("Table", "PLANTASID");
                DataSet odataset = new DataSet();
                sqlda.Fill(odataset);
                result = odataset.Tables["PLANTASID"];
                DataColumn[] PrimaryKeyColumns = new DataColumn[4];
                PrimaryKeyColumns[0] = result.Columns["setor"];
                PrimaryKeyColumns[1] = result.Columns["quadra"];
                PrimaryKeyColumns[2] = result.Columns["IDFILA"];
                PrimaryKeyColumns[3] = result.Columns["NUMPLANTA"];
                result.PrimaryKey = PrimaryKeyColumns;
                return result;
            }
            catch
            {
                throw new Exception("TabPLANTAS Erro");
            }
        }
        public static Int32 ProximaPlanta(TPlantaId PLanta)
        {
            int result = 0;
            string str = "SELECT MAX(NUMPLANTA)  FROM PLANTASID where " +
                       " (SETOR ='" + PLanta.Setor + "') and " +
                   " (QUADRA ='" + PLanta.Quadra + "') and " +
                    " (IDFILA =" + PLanta.IdFila.ToString() + ")";
            SqlCommand comando = new SqlCommand(str, ConnectionPooling.GetConnectionSql());
            try
            {
                comando.Connection.Open();
                object objteste = comando.ExecuteScalar();
                if (!Convert.IsDBNull(objteste))
                    result = Convert.ToInt32(objteste);
                result = result + 1;
                comando.Connection.Close();
                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não Foi Possivel acessar a tabela PLANTASID"));
            }
        }

        public static Boolean Existe_NumPlanta(TPlantaId PLanta)
        {
            Boolean result = false;
            string str = "SELECT NUMPLANTA FROM PLANTASID where " +
                       " (SETOR ='" + PLanta.Setor + "') and " +
                        " (IDFILA =" + PLanta.IdFila.ToString() + ") and " +
                        " (NUMPLANTA =" + PLanta.NumPlanta.ToString() + ") and " +
                   " (QUADRA ='" + PLanta.Quadra + "')";
            SqlCommand comando = new SqlCommand(str, ConnectionPooling.GetConnectionSql());
            try
            {
                comando.Connection.Open();
                object objteste = comando.ExecuteScalar();
                if (!Convert.IsDBNull(objteste))
                    result = true;
                comando.Connection.Close();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não Foi Possivel acessar a tabela PLANTASID"));
            }
            return result;
        }

        public static Boolean Existe_Cavalo(TPlantaId PLanta)
        {
            Boolean result = false;
            string str = "SELECT NUMPLANTA FROM PLCAVALO where " +
                       " (SETOR ='" + PLanta.Setor + "') and " +
                        " (IDFILA =" + PLanta.IdFila.ToString() + ") and " +
                        " (NUMPLANTA =" + PLanta.NumPlanta.ToString() + ") and " +
                   " (QUADRA ='" + PLanta.Quadra + "')";
            SqlCommand comando = new SqlCommand(str, ConnectionPooling.GetConnectionSql());
            try
            {
                comando.Connection.Open();
                object objteste = comando.ExecuteScalar();
                if (!Convert.IsDBNull(objteste))
                    result = true;
                comando.Connection.Close();
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Não Foi Possivel acessar a tabela PLCAVALO"));
            }
            return result;
        }



        static public Boolean Add_Fila(TFila Fila)
        {
            string str;
            SqlCommand comando;
            SqlConnection conexao;
            SqlTransaction transacao;
            str = "INSERT INTO FILA (SETOR,QUADRA,IDFILA) VALUES(" +
                        "'" + Fila.Setor + "','" +
                          Fila.Quadra + "'," +
                          Fila.IdFila.ToString() + ");";
            Boolean result = false;
            try
            {
                conexao = ConnectionPooling.GetConnectionSql();
                conexao.Open();
                transacao = conexao.BeginTransaction();
                comando = new SqlCommand(str, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);
                if (result == true)
                    transacao.Commit();
                else
                    transacao.Rollback();
                conexao.Close();
                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format(" Não Foi Possivel Inserir Fila"));
            }


        }
        public static Boolean Delete_Fila(TFila Fila)
        {
            string str;
            SqlCommand comando;
            SqlConnection conexao;
            SqlTransaction transacao;
            Boolean result = false;
            if (Get_Plantas(Fila) == true)
            {
                MessageBox.Show("Não é possivel excluir enquanto houver Planta Cadastrada nesta fila!", "",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return result;
            }
            str = "DELETE  FROM FILA WHERE " +
                  " (SETOR ='" + Fila.Setor + "') and " +
                 " (QUADRA ='" + Fila.Quadra + "') and " +
                 " (IDFILA =" + Fila.IdFila.ToString() + ")";


            try
            {
                conexao = ConnectionPooling.GetConnectionSql();
                conexao.Open();
                transacao = conexao.BeginTransaction();
                comando = new SqlCommand(str, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);
                if (result == true)
                    transacao.Commit();
                else
                    transacao.Rollback();
                conexao.Close();
            }
            catch (Exception)
            {
                throw new Exception(string.Format(" Não Foi Possivel Excluir Fila"));
            }
            return result;
        }


        public static Int32 ProximaFila(TFila Fila)
        {
            string str;
            SqlCommand comando;
            SqlConnection conexao;
            SqlTransaction transacao;
            Int32 result = 0;

            str = "SELECT MAX(IDFILA) Max_fila  FROM FILA where " +
                  " (SETOR ='" + Fila.Setor + "') and " +
                  " (QUADRA ='" + Fila.Quadra + "')";
            try
            {
                conexao = ConnectionPooling.GetConnectionSql();
                conexao.Open();
                transacao = conexao.BeginTransaction();
                comando = new SqlCommand(str, conexao, transacao);

                SqlDataReader leitor;
                leitor = comando.ExecuteReader();
                if (leitor.Read() == true)
                {
                    if (Convert.IsDBNull(leitor["max_fila"]) == true)
                        result = result + 1;
                    else
                        result = (Convert.ToInt16(leitor["max_fila"]) + 1);
                }
                else
                    result = result + 1;

                leitor.Close();

                conexao.Close();
            }
            catch (Exception)
            {
                throw new Exception(string.Format(" Não Foi Possivel Acessar Proxima Fila"));
            }
            return result;
        }

        public static Boolean ExisteIdFila(TFila Fila)
        {
            string str;
            SqlCommand comando;
            SqlConnection conexao;

            str = "SELECT * FROM FILA where " +
                  " (SETOR ='" + Fila.Setor + "') and " +
                  " (IDFILA =" + Fila.IdFila.ToString() + ") and " +
                  " (QUADRA ='" + Fila.Quadra + "')";


            Boolean result = false;
            try
            {
                conexao = ConnectionPooling.GetConnectionSql();
                conexao.Open();
                comando = new SqlCommand(str, conexao);
                SqlDataReader leitor = comando.ExecuteReader();
                result = leitor.Read();
                leitor.Close();
                conexao.Close();
                return result;
            }
            catch (Exception)
            {
                throw new Exception(string.Format(" Não Foi Encontrada Fila"));
            }


        }

        public static Boolean Del_TodasPlantas(TFila Fila)
        {

            SqlCommand comando;
            SqlConnection conexao;
            SqlTransaction transacao;
            Boolean result = false;


            string strcavalo =
               "DELETE FROM PLCAVALO " +
                       " WHERE " +
               "( SETOR = " + "'" + Fila.Setor + "') and " +
                "(QUADRA = " + "'" + Fila.Quadra + "') and " +
                 "(IDFILA = " + Fila.IdFila.ToString() + ")";
            string strclones =
                   "DELETE FROM PLCLONE WHERE " +
                 "( SETOR = " + "'" + Fila.Setor + "') and " +
                 "(QUADRA = " + "'" + Fila.Quadra + "') and " +
                 "(IDFILA = " + Fila.IdFila.ToString() + ")";

            conexao = ConnectionPooling.GetConnectionSql();
            conexao.Open();
            transacao = conexao.BeginTransaction();
            try
            {

                comando = new SqlCommand(strclones, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);
                comando = new SqlCommand(strcavalo, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);
                string str = "DELETE FROM PLANTASID " +
                     " WHERE " +
                       "( SETOR = " + "'" + Fila.Setor + "') and " +
                        "(QUADRA = " + "'" + Fila.Quadra + "') and " +
                         "(IDFILA = " + Fila.IdFila.ToString() + ")";

                comando = new SqlCommand(str, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);

                if (result == true)
                    transacao.Commit();
                else
                    transacao.Rollback();
                conexao.Close();
            }
            catch (Exception)
            {
                transacao.Rollback();
                throw new Exception(string.Format(" Não Foi Possivel Excluir Fila"));
            }
            return result;
        }


        static string FormatDataGravar(DateTime odatetime)
        {
            CultureInfo ci;
            ci = new CultureInfo("en-US");
            string result = odatetime.ToString("d", ci);
            result = "'" + result + "'";
            return result;
        }



        public static Boolean Add_ClassPlanta(TClassPlanta ClassPlanta)
        {
            Boolean result = false;
            if (ClassPlanta.PlantaId == null)
                return result;
            TPlantaId PlantaId = ClassPlanta.PlantaId;
            // algoritmo numero unico da planta
            Int32 idplantacalc = (Convert.ToInt16(PlantaId.Quadra) * 25000) +
                    (PlantaId.IdFila * 250) +
                              PlantaId.NumPlanta;
            string str, strcavalo = "";
            str = "INSERT INTO PLANTASID (IDPLANTA,SETOR,QUADRA,IDFILA,NumPlanta,CULTURA,SITUACAO,DCADASTRO) VALUES(" +
                            idplantacalc.ToString() + "," +
                            "'" + PlantaId.Setor + "'," +
                            "'" + PlantaId.Quadra + "'," +
                              PlantaId.IdFila.ToString() + "," +
                              PlantaId.NumPlanta.ToString() + "," +
                             "'" + PlantaId.Cultura + "'," +
                              "'" + PlantaId.Situacao + "'," +
                                FormatDataGravar(PlantaId.DCadastro) +
                                    ");";

            if (ClassPlanta.PlCavalo != null)
            {
                strcavalo = "INSERT INTO PLCAVALO (IDPLANTA,SETOR,QUADRA,IDFILA,NumPlanta," +
                    "VARIEDADE,DPLANTIO,DDESMAME) VALUES(" +
                                 idplantacalc.ToString() + "," +
                               "'" + ClassPlanta.PlCavalo.Setor + "'," +
                               "'" + ClassPlanta.PlCavalo.Quadra + "'," +
                                 ClassPlanta.PlCavalo.IdFila.ToString() + "," +
                                 ClassPlanta.PlCavalo.NumPlanta.ToString() + "," +
                                 ClassPlanta.PlCavalo.Variedade.ToString() + "," +
                                   FormatDataGravar(ClassPlanta.PlCavalo.DPlantio) + "," +
                                     FormatDataGravar(ClassPlanta.PlCavalo.DDesmame) +
                                       ");";

            };

            SqlConnection conexao;
            SqlTransaction transacao;
            SqlCommand comando;
            conexao = ConnectionPooling.GetConnectionSql();
            conexao.Open();

            transacao = conexao.BeginTransaction();
            try
            {

                    result = (comando.ExecuteNonQuery() == 1);
                if ((result) && (strcavalo != ""))
                {
                    comando = new SqlCommand(strcavalo, conexao, transacao);
                    result = (comando.ExecuteNonQuery() == 1);
                };

                if ((result) && (ClassPlanta.OsClones.Count > 0))
                {
                    string basalstring, strclones;
                    for (int i = 0; i < ClassPlanta.OsClones.Count; i++)
                    {

                        TPlClone plclone = (TPlClone)ClassPlanta.OsClones[i];
                        plclone.IdClone = (i + 1);
                        if (plclone.Basal)
                            basalstring = "1";
                        else
                            basalstring = "0";
                        strclones =
                             "INSERT INTO PLCLONE (IDCLONE,IDPLANTA,SETOR,QUADRA,IDFILA,NUMPLANTA," +
                             "CLONE,DENXERTO,BASAL) VALUES(" +
                             plclone.IdClone.ToString() + "," +
                          idplantacalc.ToString() + "," +
                          "'" + plclone.Setor + "'," +
                          "'" + plclone.Quadra + "'," +
                          plclone.IdFila.ToString() + "," +
                           plclone.NumPlanta.ToString() + "," +
                             plclone.Clone.ToString() + "," +
                             FormatDataGravar(plclone.DEnxerto) + "," +
                           "'" + basalstring + "'" +
                              ");";
                        comando = new SqlCommand(strclones, conexao, transacao);
                        result = (comando.ExecuteNonQuery() == 1);

                        if (!result) break;
                    }

                }
                transacao.Commit();

                return result;
            }
            catch (Exception)
            {
                transacao.Rollback();
                conexao.Close();
                throw;
            }


        }


        public static Boolean UpDate_ClassPlanta(TClassPlanta ClassPlanta)
        {
            Boolean result = false;
            if (ClassPlanta.PlantaId == null)
                return result;
            TPlantaId PlantaId = ClassPlanta.PlantaId;
            if (!PlantaId.ExisteNumPlanta())
            {
                throw new Exception("Este Registro não Existe");
            }
            string str, strcavalo = "";
            Boolean existecavalo = Existe_Cavalo(PlantaId);


            Int32 idplantacalc = PlantaId.IdPlanta;

            str = "UPDATE PLANTASID SET " +
                           " CULTURA = " + "'" + PlantaId.Cultura + "'," +
                          " SITUACAO = " + "'" + PlantaId.Situacao + "'," +
                          " DCADASTRO = " + FormatDataGravar(PlantaId.DCadastro) +
                          " WHERE " +
                                 "( SETOR = " + "'" + PlantaId.Setor + "') and" +
                           "(QUADRA = " + "'" + PlantaId.Quadra + "') and" +
                           "(IDFILA = " + PlantaId.IdFila.ToString() + ") and" +
                           "(NumPlanta = " + PlantaId.NumPlanta.ToString() + ")";


            strcavalo = "";
            if (ClassPlanta.PlCavalo != null)
            {
                if (existecavalo)
                {
                    strcavalo =
                     "UPDATE PLCAVALO SET " +
                       "VARIEDADE = " + ClassPlanta.PlCavalo.Variedade.ToString() + "," +
                       "DPLANTIO = " + FormatDataGravar(ClassPlanta.PlCavalo.DPlantio) + "," +
                       "DDESMAME = " + FormatDataGravar(ClassPlanta.PlCavalo.DDesmame) +
                         " WHERE " +
                       "(SETOR = " + "'" + ClassPlanta.PlCavalo.Setor + "') and" +
                       "(QUADRA = " + "'" + ClassPlanta.PlCavalo.Quadra + "') and" +
                        "(NumPlanta = " + ClassPlanta.PlCavalo.NumPlanta.ToString() + ") and " +
                       "(IDFILA = " + ClassPlanta.PlCavalo.IdFila.ToString() + ")";
                }
                else
                {//with classplanta.PLCavalo do begin
                    strcavalo =
                      "INSERT INTO PLCAVALO (IDPLANTA,SETOR,QUADRA,IDFILA,NumPlanta," +
                     "VARIEDADE,DPLANTIO,DDESMAME) VALUES(" +
                                  idplantacalc.ToString() + "," +
                                "'" + ClassPlanta.PlCavalo.Setor + "'," +
                                "'" + ClassPlanta.PlCavalo.Quadra + "'," +
                                  ClassPlanta.PlCavalo.IdFila.ToString() + "," +
                                  ClassPlanta.PlCavalo.NumPlanta.ToString() + "," +
                                  ClassPlanta.PlCavalo.Variedade.ToString() + "," +
                                    FormatDataGravar(ClassPlanta.PlCavalo.DPlantio) + "," +
                                      FormatDataGravar(ClassPlanta.PlCavalo.DDesmame) +
                                        ")";

                }
            }
            else
            {
                strcavalo =
                 "DELETE FROM PLCAVALO " +
                         " WHERE " +
                           "( SETOR = " + "'" + PlantaId.Setor + "') and" +
                           "(QUADRA = " + "'" + PlantaId.Quadra + "') and" +
                           "(IDFILA = " + PlantaId.IdFila.ToString() + ") and" +
                           "(NumPlanta = " + PlantaId.NumPlanta.ToString() + ")";


            }
            SqlConnection conexao;
            SqlTransaction transacao;
            SqlCommand comando;
            conexao = ConnectionPooling.GetConnectionSql();
            conexao.Open();

            transacao = conexao.BeginTransaction();
            try
            {

                comando = new SqlCommand(str, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);
                if ((result) && (strcavalo != ""))
                {
                    comando = new SqlCommand(strcavalo, conexao, transacao);
                    result = (comando.ExecuteNonQuery() == 1);
                };
                if (result)
                {
                    string strclones =
                       "DELETE FROM PLCLONE WHERE " +
                     "( SETOR = " + "'" + PlantaId.Setor + "') and" +
                     "(QUADRA = " + "'" + PlantaId.Quadra + "') and" +
                     "(IDFILA = " + PlantaId.IdFila.ToString() + ") and" +
                     "(NUMPlantA = " + PlantaId.NumPlanta.ToString() + ")";

                    comando = new SqlCommand(strclones, conexao, transacao);
                    result = (comando.ExecuteNonQuery() == 1);
                }
                if ((result) && (ClassPlanta.OsClones.Count > 0))
                {
                    string basalstring, strclones;
                    for (int i = 0; i < ClassPlanta.OsClones.Count; i++)
                    {
                        TPlClone plclone = (TPlClone)ClassPlanta.OsClones[i];
                        plclone.IdClone = (i + 1);
                        if (plclone.Basal)
                            basalstring = "1";
                        else
                            basalstring = "0";
                        strclones =
                             "INSERT INTO PLCLONE (IDCLONE,IDPLANTA,SETOR,QUADRA,IDFILA,NUMPLANTA," +
                             "CLONE,DENXERTO,BASAL) VALUES(" +
                             plclone.IdClone.ToString() + "," +
                          idplantacalc.ToString() + "," +
                          "'" + plclone.Setor + "'," +
                          "'" + plclone.Quadra + "'," +
                          plclone.IdFila.ToString() + "," +
                           plclone.NumPlanta.ToString() + "," +
                             plclone.Clone.ToString() + "," +
                             FormatDataGravar(plclone.DEnxerto) + "," +
                           "'" + basalstring + "'" +
                              ");";
                        comando = new SqlCommand(strclones, conexao, transacao);
                        result = (comando.ExecuteNonQuery() == 1);

                        if (!result) break;

                    }
                }
                transacao.Commit();

                return result;
            }
            catch (Exception)
            {
                transacao.Rollback();
                conexao.Close();
                throw;
            }


        }

        public static Boolean Delete_ClassPlanta(TClassPlanta ClassPlanta)
        {
            Boolean result = false;
            if (ClassPlanta.PlantaId == null)
                return result;
            TPlantaId PlantaId = ClassPlanta.PlantaId;
            if (!PlantaId.ExisteNumPlanta())
            {
                throw new Exception("Este Registro não Existe");
            }
            int onumplanta = PlantaId.ProximaPlanta();
            if ((onumplanta - 1) != PlantaId.NumPlanta)
            {
                MessageBox.Show("Só é POssivel deletar ultima planta da Fila", "",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return result;
            }



            string str, strcavalo, strclones;
            strcavalo =
                 "DELETE FROM PLCAVALO " +
               " WHERE ( SETOR = " + "'" + PlantaId.Setor + "') and " +
                       "(QUADRA = " + "'" + PlantaId.Quadra + "') and " +
                       "(IDFILA = " + PlantaId.IdFila.ToString() + ") and " +
                       "(NUMPLANTA = " + PlantaId.NumPlanta.ToString() + ")";

            str = "DELETE FROM PLANTASID " +
                     " WHERE " +
                   "( SETOR = " + "'" + PlantaId.Setor + "') and " +
                    "(QUADRA = " + "'" + PlantaId.Quadra + "') and " +
                     "(IDFILA = " + PlantaId.IdFila.ToString() + ") and " +
                    "(NUMPLANTA = " + PlantaId.NumPlanta.ToString() + ")";
            strclones =
                  "DELETE FROM  PLCLONE WHERE " +
                "( SETOR = " + "'" + PlantaId.Setor + "') and " +
                "(QUADRA = " + "'" + PlantaId.Quadra + "') and " +
                "(IDFILA = " + PlantaId.IdFila.ToString() + ") and " +
                "(NUMPLANTA = " + PlantaId.NumPlanta.ToString() + ")";

            SqlConnection conexao;
            SqlTransaction transacao;
            SqlCommand comando;
            conexao = ConnectionPooling.GetConnectionSql();
            conexao.Open();

            transacao = conexao.BeginTransaction();
            try
            {

                comando = new SqlCommand(strcavalo, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);

                comando = new SqlCommand(strclones, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);


                comando = new SqlCommand(str, conexao, transacao);
                result = (comando.ExecuteNonQuery() == 1);


                transacao.Commit();
                conexao.Close();
                return result;
            }
            catch (Exception)
            {
                transacao.Rollback();
                conexao.Close();
                throw;
            }


        }

        public static DataTable LeiaTabelaExcel(string path_excel, string setor, string quadra)
        {
            string wherestring, strodbc, connectionstring;
            OdbcCommand odbccomm;
            OdbcConnection excelodbcconnection;
            DataTable result = null;
            OdbcDataReader leitor;
            try
            {
                wherestring = "";
                if ((quadra != "") && (setor == ""))
                    return result;
                if (setor != "")
                    wherestring = "(setor = '" + setor + "')";
                if (quadra != "")
                    if (wherestring != "")
                        wherestring = wherestring + " and " + "(quadra = '" + quadra + "')";
                    else
                        wherestring = "(quadra = '" + quadra + "')";


                strodbc = " select * from `DadosMLSA$` where (`DadosMLSA$`.`SETOR` <> null) order by `DadosMLSA$`.`SETOR`,`DadosMLSA$`.`QUADRA`, `DadosMLSA$`.`FILA`, `DadosMLSA$`.`Numplanta`";
                connectionstring = "PageTimeout=5;FIL=excel 8.0;MaxBufferSize=2048;DSN=Arquivos do Excel;DBQ="
                 + path_excel + ";DriverId=790";

                excelodbcconnection = new OdbcConnection(connectionstring);
                excelodbcconnection.Open();
                odbccomm = new OdbcCommand(strodbc, excelodbcconnection);

                try
                { leitor = odbccomm.ExecuteReader(); }
                catch { throw new Exception("Nao Pude ler Excel"); }



                result = new DataTable("DADOSMLSA$");

                DataColumn myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "SETOR";
                myDataColumn.MaxLength = 2;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "QUADRA";
                myDataColumn.MaxLength = 3;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "FILA";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "NUMPLANTA";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "DATA";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "CAVALO";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "ANOS";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "RECEPA";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "CLONE_1";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "BASAL_1";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "ENXERTIA_1";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "N_1";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "CLONE_2";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "BASAL_2";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "ENXERTIA_2";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "N_2";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "CLONE_3";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "BASAL_3";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "ENXERTIA_3";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "N_3";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "CLONE_4";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "BASAL_4";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "ENXERTIA_4";
                myDataColumn.MaxLength = 25;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.String");//typeof(datetime);//System.Type.GetType("System.Datetime");
                myDataColumn.ColumnName = "N_4";
                myDataColumn.MaxLength = 5;
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = typeof(Int16);
                myDataColumn.ColumnName = "CAVALO_INT";   //
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = typeof(Int16);
                myDataColumn.ColumnName = "CLONEINT_1";   //
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = typeof(Int16);
                myDataColumn.ColumnName = "CLONEINT_2";   //
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = typeof(Int16);
                myDataColumn.ColumnName = "CLONEINT_3";   //
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = typeof(Int16);
                myDataColumn.ColumnName = "CLONEINT_4";   //
                myDataColumn.ReadOnly = false;
                result.Columns.Add(myDataColumn);


                result.Rows.Clear();
                string datastring = "";
                while (leitor.Read())
                {
                    DataRow odatarow = result.NewRow();
                    odatarow["SETOR"] = leitor["SETOR"].ToString().Trim();
                    odatarow["QUADRA"] = leitor["QUADRA"].ToString().Trim();
                    odatarow["FILA"] = leitor["FILA"].ToString().Trim();
                    odatarow["NUMPLANTA"] = leitor["NUMPLANTA"].ToString().Trim();
                    try
                    {
                        datastring = "";
                        for (int i = 0; i <= leitor["DATA"].ToString().Trim().Length; i++)
                        {
                            if (leitor["DATA"].ToString().Trim().Substring(i, 1) == " ") break;
                            datastring = datastring + leitor["DATA"].ToString().Trim().Substring(i, 1);
                        }
                    }
                    catch { }


                    odatarow["DATA"] = datastring;
                    odatarow["CAVALO"] = leitor["CAVALO"].ToString().Trim();
                    odatarow["ANOS"] = leitor["ANOS"].ToString().Trim();
                    odatarow["RECEPA"] = leitor["RECEPA"].ToString().Trim();
                    odatarow["CLONE_1"] = leitor["CLONE_1"].ToString().Trim();
                    odatarow["BASAL_1"] = leitor["BASAL_1"].ToString().Trim();
                    odatarow["ENXERTIA_1"] = leitor["ENXERTIA_1"].ToString().Trim();
                    datastring = leitor["N_1"].ToString().Trim();
                    odatarow["N_1"] = leitor["N_1"].ToString().Trim();
                    result.Rows.Add(odatarow);

                }
                leitor.Close();
                excelodbcconnection.Close();
                return result;
            }
            catch (Exception)
            {
                throw new Exception("DadosMLsa Erro");
            }
        }

        public static DataTable LeiaExcelVizinho(string path_excel, string setor, string quadra)
        {
            string wherestring, strodbc, connectionstring;
            OdbcCommand odbccomm;
            OdbcDataAdapter odbcda;
            DataSet odataset;
            OdbcConnection excelodbcconnection;
            DataTable result = null;
            try
            {
                wherestring = "";
                if ((quadra != "") && (setor == ""))
                    return result;
                if (setor != "")
                    wherestring = "(setor = '" + setor + "')";
                if (quadra != "")
                    if (wherestring != "")
                        wherestring = wherestring + " and " + "(quadra = '" + quadra + "')";
                    else
                        wherestring = "(quadra = '" + quadra + "')";


                strodbc = " select * " +
                     " from `Vizinhos$` where (`Vizinhos$`.`SETOR` <> null) and (`Vizinhos$`.`VIZNUMPLANTA` <> null)" +
                       " order by `Vizinhos$`.`SETOR`,`Vizinhos$`.`QUADRA`, `Vizinhos$`.`FILA`, `Vizinhos$`.`Numplanta`";
                connectionstring = "PageTimeout=5;FIL=excel 8.0;MaxBufferSize=2048;DSN=Arquivos do Excel;DBQ="
                 + path_excel + ";DriverId=790";

                excelodbcconnection = new OdbcConnection(connectionstring);
                excelodbcconnection.Open();
                odbccomm = new OdbcCommand(strodbc, excelodbcconnection);



                odbcda = new OdbcDataAdapter(odbccomm);


                odbcda.TableMappings.Add("Table", "Vizinhos$");
                odataset = new DataSet();
                odbcda.Fill(odataset);

                result = odataset.Tables["Vizinhos$"];

                // verifica se existe todos os campos requeridos


                excelodbcconnection.Close();
                return result;
            }
            catch (Exception)
            {
                throw new Exception("Erro leitura Excel");
            }

        }


        #endregion

        public static ArrayList TabPlanta(string strsql)
        {


            SqlDataReader leitor;
            SqlConnection conexao;
            SqlCommand SqlComm;
            // DataRow odatarow;
            TClassPlanta oresult;
            //path : string;
            //DataColumn myDataColumn;
            TPlClone plclone;
            Boolean chavefim, leia;

            ArrayList result = new ArrayList();

            conexao = ConnectionPooling.GetConnectionSql();
            if (conexao.State != ConnectionState.Open)
                conexao.Open();
            SqlComm = new SqlCommand(strsql, conexao);
            leitor = SqlComm.ExecuteReader();
            if (leitor == null) return result;
            chavefim = leitor.HasRows;
            leia = true;
            while (chavefim)
            {
                if (leia)
                {
                    chavefim = leitor.Read();
                    if (!chavefim) continue;
                }
                else
                    leia = true;
                oresult = new TClassPlanta();
                oresult.PlantaId = new TPlantaId();
                oresult.PlantaId.Quadra = leitor["QUADRA"].ToString();
                oresult.PlantaId.Setor = leitor["SETOR"].ToString();
                oresult.PlantaId.IdFila = Convert.ToInt16(leitor["IDFILA"]);
                oresult.PlantaId.NumPlanta = Convert.ToInt16(leitor["NUMPLANTA"]);
                oresult.PlantaId.DCadastro = Convert.ToDateTime(Convert.ToDateTime(leitor["DCADASTRO"]).ToString("d"));
                oresult.PlantaId.Cultura = leitor["CULTURA"].ToString();
                if (!Convert.IsDBNull(leitor["VARIEDADE"]))
                {
                    oresult.PlCavalo = new TPlCavalo();
                    oresult.PlCavalo.Quadra = oresult.PlantaId.Quadra;
                    oresult.PlCavalo.Setor = oresult.PlantaId.Setor;
                    oresult.PlCavalo.IdFila = oresult.PlantaId.IdFila;
                    oresult.PlCavalo.NumPlanta = oresult.PlantaId.NumPlanta;
                    oresult.PlCavalo.Variedade = Convert.ToInt16(leitor["VARIEDADE"]);
                    oresult.PlCavalo.DPlantio = Convert.ToDateTime(leitor["DPLANTIO"]);
                    if (!Convert.IsDBNull(leitor["DDESMAME"]))
                        oresult.PlCavalo.DDesmame = Convert.ToDateTime(leitor["DDESMAME"]);
                }
                else
                {
                    result.Add(oresult);
                    continue;
                }
                if (Convert.IsDBNull(leitor["CLONE"]))
                {
                    result.Add(oresult);
                    continue;
                }
                while (((chavefim) && (oresult.PlantaId.Quadra == leitor["QUADRA"].ToString()) &&
                  (oresult.PlantaId.Setor == leitor["SETOR"].ToString()) &&
                  (oresult.PlantaId.IdFila == Convert.ToInt16(leitor["IDFILA"])) &&
                   (oresult.PlantaId.NumPlanta == Convert.ToInt16(leitor["NUMPLANTA"]))))
                {
                    plclone = new TPlClone();
                    plclone.Quadra = oresult.PlantaId.Quadra;
                    plclone.Setor = oresult.PlantaId.Setor;
                    plclone.IdFila = oresult.PlantaId.IdFila;
                    plclone.NumPlanta = oresult.PlantaId.NumPlanta;
                    plclone.Clone = Convert.ToInt16(leitor["CLONE"]);
                    plclone.DEnxerto = Convert.ToDateTime(leitor["DEnxerto"]);
                    plclone.Basal = TransformeCharToBoolean(leitor["BASAL"]);
                    oresult.OsClones.Add(plclone);
                    chavefim = leitor.Read();
                    leia = false;
                }
                result.Add(oresult);
            }
            return result;
        }
        public static ArrayList QuickFilaPlantasCavaloClone(String setor, string quadra, int fila)
        {
            ArrayList result = new ArrayList();
            string setorODBC, wherestring;
           // cultura = "  1"; //cacau default
            try
            {
                wherestring = "";
                if ((fila.ToString() != "0") && ((setor == "") || (quadra == "")))
                    return result;
                if (setor != "") wherestring = "(pl.setor = '" + setor + "')";
                if (quadra != "") if (wherestring != "")
                        wherestring = wherestring + " and " + "(pl.quadra = '" + quadra + "')";
                    else
                        wherestring = "(pl.quadra = '" + quadra + "')";

                if ((fila.ToString() != "") && (fila.ToString() != "0"))
                    wherestring = wherestring + " and " + "(pl.IDFILA = " + fila.ToString() + ")";

                if (wherestring == "")
                    setorODBC = "select pl.setor,pl.quadra,pl.idfila,pl.numplanta,DCADASTRO,CULTURA,variedade,dplantio,ddesmame, " +
                   "clone,denxerto,basal from ( " +
                   "(plantasid pl LEFT OUTER JOIN PLCAVALO cv ON " +
                   "(pl.setor = cv.setor) and (pl.quadra = cv.quadra) and (pl.idfila = cv.idfila) and " +
                   "(pl.numplanta = cv.numplanta) ) " +
                   " left OUTER JOIN PLCLONE CL ON (cv.setor = cl.setor) and (cv.quadra = cl.quadra) and (cv.idfila = cl.idfila) and " +
                   " (cv.numplanta = cl.numplanta)) order by pl.SETOR,pl.QUADRA,pl.IDFILA,pl.NUMPLANTA;";

                else

                    wherestring = " WHERE " + wherestring + " order by pl.SETOR,pl.QUADRA,pl.IDFILA,pl.NUMPLANTA;";
                setorODBC = "select pl.setor,pl.quadra,pl.idfila,pl.numplanta,DCADASTRO,CULTURA,variedade,dplantio,ddesmame, " +
                "clone,denxerto,basal from ( " +
                "(plantasid pl LEFT OUTER JOIN PLCAVALO cv ON " +
              "(pl.setor = cv.setor) and (pl.quadra = cv.quadra) and (pl.idfila = cv.idfila) and " +
              "(pl.numplanta = cv.numplanta) ) " +
              " left OUTER JOIN PLCLONE CL ON (cv.setor = cl.setor) and (cv.quadra = cl.quadra) and (cv.idfila = cl.idfila) and " +
              " (cv.numplanta = cl.numplanta))" + wherestring;
                return result = TabPlanta(setorODBC);
            }
            catch (Exception)
            {
                throw;// new Exception("Não Foi Possivel Acessar QuickFilaPlantacvaloClone");
            }

        }

        public static Boolean GraveTabelaExcel(string path_excel, string setor, string quadra, DataTable otabela)
        {

            /*PrimaryKeyColumns: array of DataColumn;
            wherestring : string;
            path,strOdbc : string;
            ODBCComm : ODBCCommand;
            od : ODBCtransaction;
          leitor:ODBCDataReader;
            Excelodbcconnection : ODBCCOnnection;
            connectionstring : string;
            mydatacolumn : DataColumn;
            odatarow : datarow;
            i : integer;
            plannome : string;
            conta_reg : int16;
            datastring : string;

            :string;
          begin*/
            Int16 conta_reg;
            string  strodbc, connectionstring, plannome, anos, n_1, recepa;
            OdbcCommand OdbcComm;
            OdbcConnection excelodbcconnection = null;
            //OdbcDataReader leitor;
            Boolean result = false;
            DataRow odatarow = null;  



            try
            {

                connectionstring = "PageTimeout=5;FIL=excel 8.0;MaxBufferSize=2048;DSN=Arquivos do Excel;DBQ="
                 + path_excel + ";DriverId=790";

                excelodbcconnection = new OdbcConnection(connectionstring);
                excelodbcconnection.Open();
            }
            catch
            {
                excelodbcconnection.Close();
                throw new Exception("Não Foi POssivel Abrir Arquivo:" + path_excel);

            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                plannome = "Quadra_" + quadra.Trim();


                strodbc = " select * from `" + plannome + "$` ;";

                OdbcComm = new OdbcCommand(strodbc, excelodbcconnection);
                try
                {
                    if (!Convert.IsDBNull(OdbcComm.ExecuteScalar()))
                    {

                        if (MessageBox.Show("Planilha Já Existe: " + plannome + " Deleta?", "",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
                              DialogResult.Yes)
                        {
                            strodbc = "DROP TABLE " + plannome;
                            OdbcComm = new OdbcCommand(strodbc, excelodbcconnection);
                            result = (OdbcComm.ExecuteNonQuery() == 1);
                        }
                        else
                        {
                            excelodbcconnection.Close();
                            Cursor.Current = Cursors.Default;
                            return result;
                        }
                    }
                }
                catch
                {

                }


                strodbc = "CREATE TABLE " + plannome + " ( " +
                " SETOR double,QUADRA double,FILA double, NUMPLANTA double," +
                " DATA VARCHAR(15),CAVALO VARCHAR(25),ANOS double, RECEPA DOUBLE," +
                " CLONE_1 VARCHAR(25),BASAL_1 VARCHAR(5),ENXERTIA_1 VARCHAR(12), N_1 double );";

                OdbcComm = new OdbcCommand(strodbc, excelodbcconnection);
                result = (OdbcComm.ExecuteNonQuery() == 1);
            }
            catch
            {
                Cursor.Current = Cursors.Default;
                excelodbcconnection.Close();
                throw;
               // MessageBox.Show("Erro ao tentar criar Planilha" + plannome, "",
               //  MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
//
  //              return false;
            }

            plannome = "`" + plannome + "$`";
            try
            {
                conta_reg = 0;
                for (int i = 0; i < otabela.Rows.Count; i++)
                {
                    odatarow = otabela.Rows[i];
                    anos = odatarow["ANOS"].ToString();
                    n_1 = odatarow["N_1"].ToString();
                    recepa = odatarow["RECEPA"].ToString();
                    if (anos == "") anos = "null";
                    if (n_1 == "") n_1 = "null";
                    if (recepa == "") recepa = "null";

                    strodbc = "INSERT INTO " + plannome + " ( `SETOR`," +
                       "`QUADRA`," + "`FILA`," + "`NUMPLANTA`," +
                       "`DATA`," + "`CAVALO`," + "`ANOS`," +
                      "`RECEPA`," + "`CLONE_1`," + "`BASAL_1`," +
                      "`ENXERTIA_1`," + "`N_1`) VALUES ( "
                         + odatarow["SETOR"].ToString() + "," +
                     odatarow["QUADRA"].ToString() + "," +
                        odatarow["FILA"].ToString() + "," +
                        odatarow["NUMPLANTA"].ToString() + ",'" +
                        odatarow["DATA"].ToString() + "','" +
                        odatarow["CAVALO"].ToString() + "'," +
                          anos + "," +
                         recepa + ",'" + odatarow["CLONE_1"].ToString() + "','" +
                         odatarow["BASAL_1"].ToString() + "','" + odatarow["ENXERTIA_1"].ToString() + "'," +
                          n_1 + ");";

                    OdbcComm = new OdbcCommand(strodbc, excelodbcconnection);
                    result = (OdbcComm.ExecuteNonQuery() == 1);
                    conta_reg += 1;
                    if (conta_reg > 500)
                    {
                        excelodbcconnection.Close();
                        excelodbcconnection = new OdbcConnection(connectionstring);
                        excelodbcconnection.Open();
                        conta_reg = 0;
                    }
                }

                // od.Commit;
                excelodbcconnection.Close();
                Cursor.Current = Cursors.Default;
            }

            catch
            {
                Cursor.Current = Cursors.Default;
                excelodbcconnection.Close();
                MessageBox.Show("Erro Na Inclusao de Dados " +
                   " Fila:" + odatarow["FILA"].ToString() +
                   " PLANTA:" + odatarow["NUMPLANTA"].ToString(), "",
               MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                throw;
            }
            return true;

        }



              
    }
}




