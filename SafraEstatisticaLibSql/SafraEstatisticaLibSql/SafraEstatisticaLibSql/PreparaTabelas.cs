using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace SafraEstatisticaSql
{
    public class PreparaTabelas
    {
        public DataTable Producao, EmCurso, Areas, Plantas, QuadraGlebaSetor, Segue, TipoProduto;
        public DataTable Qua_DataTable, Gle_DataTable, Set_DataTable, Total_DataTable, TabPlantio;
        public DataTable QuaSegue_DataTable, GleSegue_DataTable, SetSegue_DataTable;
        public DataTable QuaPlanta_DT, GlePlanta_DT, SetPlanta_DT, TotPlanta_DT, CadCultura_DT;
        public FrequenciaPeriodoInfo oPeriodoColecao;
        public DataSet DataSetSafra;
        Boolean NaoPegaasPLantas;
        AcessoDados acess;
        String produto;

        public PreparaTabelas(DataSet oDataSet, FrequenciaPeriodoInfo ooPeriodoColecao, AcessoDados oacess)
        {

            DataSetSafra = oDataSet;
            //ProducaoemCurso = oProducaoEmCurso;
            oPeriodoColecao = ooPeriodoColecao;
            acess = oacess;
            NaoPegaasPLantas = false;
            produto = "  1";
        }

        public void Execute()
        {

            Producao = acess.PegTabelaProducao();
            EmCurso = acess.PegProducaoEmCurso();
            Areas = acess.PegAreas();
           
                      
            Segue = acess.PegTabelaSegue();
            

            if (NaoPegaasPLantas == false)
            {
                CadCultura_DT = acess.CadastroCultura();
                Plantas = acess.PegPlantas();
            }


            Monte_Quadra_soma();
            


            if (NaoPegaasPLantas == false)
            {
                Monte_TabelasPlantio();
                ProdutividadeArea();
                ProdutividadePlantas();
            }
            DataSetSafra.Tables.Add(Producao);
            DataSetSafra.Tables.Add(Segue);
            DataSetSafra.Tables.Add(EmCurso);
        }


        public void Monte_Quadra_soma()
        {
            if (Qua_DataTable == null)
            {
                Qua_DataTable = NovaTabelaPadrao("Quadra_Soma");
            }
            else Qua_DataTable.Rows.Clear();
            // prepara as tabelas e as relacoes
            Set_DataTable = Qua_DataTable.Clone();

            Gle_DataTable = Qua_DataTable.Clone();

            Set_DataTable.TableName = "Setor_Soma";
            Gle_DataTable.TableName = "Gleba_Soma";


            Set_DataTable.Constraints.Clear();
            Gle_DataTable.Constraints.Clear();

            // prepara a tabela setor removendo os campos desnecessários
            Set_DataTable.Columns["Setor"].AllowDBNull = false;

            if (Set_DataTable.Columns.CanRemove(Set_DataTable.Columns["Gleba"]))
                Set_DataTable.Columns.RemoveAt(Set_DataTable.Columns["Gleba"].Ordinal);

            if (Set_DataTable.Columns.CanRemove(Set_DataTable.Columns["Quadra"]))
                Set_DataTable.Columns.RemoveAt(Set_DataTable.Columns["Quadra"].Ordinal);

            for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
                if (Set_DataTable.Columns.CanRemove(Set_DataTable.Columns["PosSetor" + (i + 1).ToString()]))
                    Set_DataTable.Columns.RemoveAt(Set_DataTable.Columns["PosSetor" + (i + 1).ToString()].Ordinal);

            // Cria a tabela total dos setores
            Total_DataTable = Set_DataTable.Clone();
            Total_DataTable.TableName = "Total_Soma";

            //DataSetSafra.Tables.Add(Total_DataTable);

            // prepara a tabela Gleba removendo os campos desnecessários
            Gle_DataTable.Columns["Gleba"].AllowDBNull = true;
            if (Gle_DataTable.Columns.CanRemove(Gle_DataTable.Columns["Quadra"]))
                Gle_DataTable.Columns.RemoveAt(Gle_DataTable.Columns["Quadra"].Ordinal);

            // cria constrains p/ setor e gleba
            DataColumn[] PrimaryKeyColumns = { Set_DataTable.Columns["Setor"] };
            Set_DataTable.PrimaryKey = PrimaryKeyColumns;



            DataColumn[] PKGleba = { Gle_DataTable.Columns["Setor"], Gle_DataTable.Columns["Gleba"] };
            Gle_DataTable.PrimaryKey = PKGleba;
            //
            DataColumn[] PKQuadra = { Qua_DataTable.Columns["Quadra"] };
            Qua_DataTable.PrimaryKey = PKQuadra;



            DataRow odatarow, set_datarow, gle_datarow, total_datarow; //set_datarow,gle_datarow,



            //bool bRead = false;
            //odatarow = Qua_DataTable.Rows.Add();
            object[] findTheseVals = new object[2];

            foreach (DataRow DTRProducao in Producao.Select("", "Qua"))
            {
                set_datarow = Set_DataTable.Rows.Find(DTRProducao["Setor"].ToString());
                if (set_datarow == null)
                {
                    set_datarow = Set_DataTable.NewRow();
                    set_datarow["Setor"] = DTRProducao["Setor"].ToString();
                    set_datarow["DESCRICAO"] = acess.DescricaoSetor(DTRProducao["Setor"].ToString());
                    Set_DataTable.Rows.Add(set_datarow);
                }

                findTheseVals[0] = DTRProducao["Setor"].ToString();
                findTheseVals[1] = DTRProducao["Gleba"].ToString();

                gle_datarow = Gle_DataTable.Rows.Find(findTheseVals);
                if (gle_datarow == null)
                {
                    gle_datarow = Gle_DataTable.NewRow();
                    gle_datarow["Setor"] = DTRProducao["Setor"].ToString();
                    gle_datarow["Gleba"] = DTRProducao["Gleba"].ToString();
                    Gle_DataTable.Rows.Add(gle_datarow);
                }
                odatarow = Qua_DataTable.Rows.Find(DTRProducao["Qua"].ToString());

                if (odatarow == null)
                {
                    odatarow = Qua_DataTable.NewRow();
                    odatarow["Quadra"] = DTRProducao["Qua"].ToString();
                    odatarow["Setor"] = DTRProducao["Setor"].ToString();
                    Qua_DataTable.Rows.Add(odatarow);
                }

                gle_datarow.BeginEdit();
                set_datarow.BeginEdit();
                odatarow.BeginEdit();
                int i=-1; 
                for (int j = 0; j < oPeriodoColecao.FrequenciaCount; j++)
                {
                    if ((Convert.ToDateTime(DTRProducao["DATAP"]) >= oPeriodoColecao[j].Inicio) &&
                              ((Convert.ToDateTime(DTRProducao["DATAP"]) <= oPeriodoColecao[j].Fim)))
                    {
                        i = j;
                        break;
                    }
                }
                if (i != -1)
                {
                    odatarow["Quant" + Convert.ToString(i + 1)] = Convert.ToSingle(odatarow["Quant" + Convert.ToString(i + 1)]) +
                          Convert.ToSingle(DTRProducao["Quant_FR"])  + Convert.ToSingle(DTRProducao["Quant_PA"]) + Convert.ToSingle(DTRProducao["Quant_RI"]);
                    gle_datarow["Quant" + Convert.ToString(i + 1)] = (Convert.ToSingle(gle_datarow["Quant" + Convert.ToString(i + 1)]) +
                        Convert.ToSingle(DTRProducao["Quant_FR"]) + Convert.ToSingle(DTRProducao["Quant_PA"]) + Convert.ToSingle(DTRProducao["Quant_RI"]));
                    set_datarow["Quant" + Convert.ToString(i + 1)] = (Convert.ToSingle(set_datarow["Quant" + Convert.ToString(i + 1)]) +
                        Convert.ToSingle(DTRProducao["Quant_FR"]) + Convert.ToSingle(DTRProducao["Quant_PA"]) + Convert.ToSingle(DTRProducao["Quant_RI"]));

                }
                set_datarow.EndEdit();
                gle_datarow.EndEdit();
                odatarow.EndEdit();
            }

            // criação do total...
            total_datarow = Total_DataTable.NewRow();
            total_datarow["Setor"] = 99;
            total_datarow["Descricao"] = "TOTAIS";
            Total_DataTable.Rows.Add(total_datarow);
            foreach (DataRow set_row in Set_DataTable.AsEnumerable())
            {

                total_datarow.BeginEdit();
                for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
                {

                    total_datarow["Quant" + Convert.ToString(i + 1)] = (Convert.ToSingle(total_datarow["Quant" + Convert.ToString(i + 1)]) +
                        Convert.ToSingle(set_row["Quant" + Convert.ToString(i + 1)]));
                }
                total_datarow.EndEdit();

            }


            //// Lançamento da Produção em Curso...
            foreach (DataRow DTRProducao in EmCurso.Select("", "Qua"))
            {
                set_datarow = Set_DataTable.Rows.Find(DTRProducao["Setor"].ToString());
                if (set_datarow == null)
                {
                    set_datarow = Set_DataTable.NewRow();
                    set_datarow["Setor"] = DTRProducao["Setor"].ToString();

                    Set_DataTable.Rows.Add(set_datarow);
                }

                odatarow = Qua_DataTable.Rows.Find(DTRProducao["Qua"].ToString());

                if (odatarow == null)
                {
                    odatarow = Qua_DataTable.NewRow();
                    odatarow["Quadra"] = DTRProducao["Qua"].ToString();
                    //odatarow["Gleba"] = DTRProducao["Gleba"].ToString();
                    odatarow["Setor"] = DTRProducao["Setor"].ToString();

                    Qua_DataTable.Rows.Add(odatarow);
                }

                //gle_datarow.BeginEdit();
                set_datarow.BeginEdit();
                odatarow.BeginEdit();
                odatarow["ProdVir"] = (Convert.ToSingle(odatarow["ProdVir"]) + Convert.ToSingle(DTRProducao["TotProdVir"]));
                
                set_datarow["ProdVir"] = (Convert.ToSingle(set_datarow["ProdVir"]) +
                    Convert.ToSingle(DTRProducao["TotProdVir"]));

                odatarow["ProdVir_FINO"] = (Convert.ToSingle(odatarow["ProdVir_FINO"]) + Convert.ToSingle(DTRProducao["TotProdVir_FINO"]));

                set_datarow["ProdVir_FINO"] = (Convert.ToSingle(set_datarow["ProdVir_FINO"]) +
                    Convert.ToSingle(DTRProducao["TotProdVir_FINO"]));

                odatarow["ProdVir_DALTON"] = (Convert.ToSingle(odatarow["ProdVir_DALTON"]) + Convert.ToSingle(DTRProducao["TotProdVir_DALTON"]));

                set_datarow["ProdVir_DALTON"] = (Convert.ToSingle(set_datarow["ProdVir_DALTON"]) +
                    Convert.ToSingle(DTRProducao["TotProdVir_DALTON"]));


                set_datarow.EndEdit();
                odatarow.EndEdit();
            }
            // criação do total...
            if (Total_DataTable.Rows.Count == 0)
            {
                total_datarow = Total_DataTable.NewRow();
                total_datarow["Setor"] = 99;
                total_datarow["Descricao"] = "TOTAIS";
                Total_DataTable.Rows.Add(total_datarow);
            }
            foreach (DataRow set_row in Set_DataTable.AsEnumerable())
            {
                total_datarow.BeginEdit();
                total_datarow["ProdVir"] = (Convert.ToSingle(total_datarow["ProdVir"]) +
                        Convert.ToSingle(set_row["ProdVir"]));
                total_datarow["ProdVir_DALTON"] = (Convert.ToSingle(total_datarow["ProdVir_DALTON"]) +
                        Convert.ToSingle(set_row["ProdVir_DALTON"]));
                total_datarow["ProdVir_FINO"] = (Convert.ToSingle(total_datarow["ProdVir_FINO"]) +
                        Convert.ToSingle(set_row["ProdVir_FINO"]));

                total_datarow.EndEdit();
            }

            /*          ///// Pegue as Áreas do
             * 
             */
            foreach (DataRow DTRProducao in Areas.Select("", "Quadra"))
            {
                if (Convert.IsDBNull(DTRProducao["TotArea"])) continue;
                odatarow = Qua_DataTable.Rows.Find(DTRProducao["Quadra"].ToString());
                if (odatarow == null) continue;
                odatarow.BeginEdit();
                odatarow["AREA"] = DTRProducao["TotArea"];
                odatarow.EndEdit();
                set_datarow = Set_DataTable.Rows.Find(DTRProducao["Setor"].ToString());
                findTheseVals[0] = DTRProducao["Setor"].ToString();
                findTheseVals[1] = DTRProducao["Gleba"].ToString();
                                                                                                                                                                    
                gle_datarow = Gle_DataTable.Rows.Find(findTheseVals);

                if (set_datarow != null)
                {
                    set_datarow.BeginEdit();
                    set_datarow["Area"] = (Convert.ToSingle(set_datarow["Area"]) +
                        Convert.ToSingle(DTRProducao["TotArea"]));
                    set_datarow.EndEdit();
                }       

                if (gle_datarow != null)
                {
                    gle_datarow.BeginEdit();
                    gle_datarow["Area"] = (Convert.ToSingle(gle_datarow["Area"]) +
                        Convert.ToSingle(DTRProducao["TotArea"]));
                    gle_datarow.EndEdit();
                }

            }

            // criação do total...
            if (Total_DataTable.Rows.Count == 0)
            {
                total_datarow = Total_DataTable.NewRow();
                total_datarow["Setor"] = 99;
                total_datarow["Descricao"] = "TOTAIS";
                Total_DataTable.Rows.Add(total_datarow);
            }
            foreach (DataRow set_row in Set_DataTable.AsEnumerable())
            {
                total_datarow.BeginEdit();
                total_datarow["Area"] = (Convert.ToSingle(total_datarow["Area"]) +
                        Convert.ToSingle(set_row["Area"]));
                total_datarow.EndEdit();
            }

            DataSetSafra.Tables.Add(Qua_DataTable);
            DataSetSafra.Tables.Add(Set_DataTable);
            DataSetSafra.Tables.Add(Gle_DataTable);
            DataSetSafra.Tables.Add(Total_DataTable);

        }

        


        public void Monte_TabelasPlantio()
        {

            QuaPlanta_DT = TabelaPlantio("QuadraPLantas");
            QuaPlanta_DT.Constraints.Clear();

            SetPlanta_DT = QuaPlanta_DT.Clone();
            GlePlanta_DT = QuaPlanta_DT.Clone();

            SetPlanta_DT.TableName = "SetorPlantas";
            GlePlanta_DT.TableName = "GlebaPlantas";

            SetPlanta_DT.Constraints.Clear();
            GlePlanta_DT.Constraints.Clear();

            if (SetPlanta_DT.Columns.CanRemove(SetPlanta_DT.Columns["Gleba"]))
                SetPlanta_DT.Columns.RemoveAt(SetPlanta_DT.Columns["Gleba"].Ordinal);

            if (SetPlanta_DT.Columns.CanRemove(SetPlanta_DT.Columns["Quadra"]))
                SetPlanta_DT.Columns.RemoveAt(SetPlanta_DT.Columns["Quadra"].Ordinal);

            // Cria a tabela total dos setores
            TotPlanta_DT = SetPlanta_DT.Clone();
            TotPlanta_DT.TableName = "TotalPlantas";


            // prepara a tabela Gleba removendo os campos desnecessários

            if (GlePlanta_DT.Columns.CanRemove(GlePlanta_DT.Columns["Quadra"]))
                GlePlanta_DT.Columns.RemoveAt(GlePlanta_DT.Columns["Quadra"].Ordinal);

            GlePlanta_DT.Columns["Gleba"].AllowDBNull = true;


            // cria constrains p/ total,setor , gleba e quadra
            DataColumn[] PrimaryKeyColumns = { TotPlanta_DT.Columns["Cultura"], TotPlanta_DT.Columns["Variedade"] };
            // PrimaryKeyColumns[2] = TOTPlanta_DT.Columns["DataPLantio"];
            TotPlanta_DT.PrimaryKey = PrimaryKeyColumns;


            DataColumn[] PKSet = { SetPlanta_DT.Columns["Setor"], SetPlanta_DT.Columns["Cultura"], SetPlanta_DT.Columns["Variedade"] };
            SetPlanta_DT.PrimaryKey = PKSet;

            DataColumn[] PKGle = { GlePlanta_DT.Columns["Gleba"], GlePlanta_DT.Columns["Cultura"], GlePlanta_DT.Columns["Variedade"] };
            GlePlanta_DT.PrimaryKey = PKGle;

            DataColumn[] PKQua = { QuaPlanta_DT.Columns["Quadra"], QuaPlanta_DT.Columns["Cultura"], QuaPlanta_DT.Columns["Variedade"] };
            QuaPlanta_DT.PrimaryKey = PKQua;

            DataRow cad_datarow, mydatarow, odatarow, set_datarow, gle_datarow, total_datarow; //set_datarow,gle_datarow,





            object[] findTheseVals2 = new object[2];

            object[] findTheseVals = new object[3];

            foreach (DataRow DTRPlanta in Plantas.Select("Cultura = '  1'", "Qua"))
            {
                if (Convert.IsDBNull(DTRPlanta["TotPlantio"])) continue;
                odatarow = Qua_DataTable.Rows.Find(DTRPlanta["Qua"].ToString());
                if (odatarow == null) continue;


                findTheseVals[0] = DTRPlanta["Qua"].ToString();
                findTheseVals[1] = DTRPlanta["CULTURA"].ToString();
                findTheseVals[2] = DTRPlanta["VARIEDADE"].ToString();
                mydatarow = QuaPlanta_DT.Rows.Find(findTheseVals);


                findTheseVals2[0] = DTRPlanta["CULTURA"].ToString();
                findTheseVals2[1] = DTRPlanta["VARIEDADE"].ToString();
                cad_datarow = CadCultura_DT.Rows.Find(
                        findTheseVals2);

                if (mydatarow == null)
                {

                    mydatarow = QuaPlanta_DT.NewRow();
                    mydatarow["Setor"] = odatarow["Setor"];
                    mydatarow["Gleba"] = odatarow["Gleba"];
                    mydatarow["Quadra"] = DTRPlanta["Qua"];
                    mydatarow["Cultura"] = DTRPlanta["Cultura"];
                    mydatarow["Variedade"] = DTRPlanta["Variedade"];
                    if (cad_datarow != null)
                    {
                        mydatarow["Cult_desc"] = cad_datarow["Cult_desc"];
                        mydatarow["Var_desc"] = cad_datarow["Var_desc"];
                    }
                    QuaPlanta_DT.Rows.Add(mydatarow);
                }



                DateTime datahoje = Convert.ToDateTime(DTRPlanta["data_plant"]);
                string campo = "Adultas";
                if (DateTime.Now < datahoje.AddYears(Convert.ToInt32(cad_datarow["inicio_pro"])))
                    campo = "Novas";

                odatarow.BeginEdit();
                mydatarow.BeginEdit();
                if (DTRPlanta["Tipomov"].ToString() == "E")
                {
                    mydatarow[campo] = Convert.ToInt32(mydatarow[campo]) +
                        Convert.ToInt32(DTRPlanta["totPlantio"]);
                    /////
                    odatarow["plantas"] = Convert.ToInt32(odatarow["plantas"]) +
                      Convert.ToInt32(DTRPlanta["totPlantio"]);
                    odatarow[campo] = Convert.ToInt32(odatarow[campo]) +
                     Convert.ToInt32(DTRPlanta["totPlantio"]);

                }
                else
                    if (DTRPlanta["Tipomov"].ToString() == "S")
                    {
                        mydatarow[campo] = Convert.ToInt32(mydatarow[campo]) -
                         Convert.ToInt32(DTRPlanta["totPlantio"]);

                        odatarow["plantas"] = Convert.ToInt32(odatarow["Plantas"]) -
                            Convert.ToInt32(DTRPlanta["totPlantio"]);
                        odatarow[campo] = Convert.ToInt32(odatarow[campo]) -
                        Convert.ToInt32(DTRPlanta["totPlantio"]);

                    }
                odatarow.EndEdit();
                mydatarow.EndEdit();

            }


            /////atualizacoes
            //GLEBAS...
            for (int i = 0; i < QuaPlanta_DT.Rows.Count; i++)
            {
                mydatarow = QuaPlanta_DT.Rows[i];
                if (Convert.IsDBNull(mydatarow["Gleba"])) continue;

                findTheseVals[0] = mydatarow["Gleba"].ToString();
                findTheseVals[1] = mydatarow["cultura"].ToString();
                findTheseVals[2] = mydatarow["variedade"].ToString();
                gle_datarow = GlePlanta_DT.Rows.Find(findTheseVals);
                if (gle_datarow == null)
                {
                    gle_datarow = GlePlanta_DT.NewRow();
                    gle_datarow["setor"] = mydatarow["setor"];
                    gle_datarow["Gleba"] = mydatarow["Gleba"];
                    gle_datarow["Cultura"] = mydatarow["Cultura"];
                    gle_datarow["Variedade"] = mydatarow["Variedade"];
                    gle_datarow["Cult_desc"] = mydatarow["Cult_desc"];
                    gle_datarow["Var_Desc"] = mydatarow["Var_desc"];

                    GlePlanta_DT.Rows.Add(gle_datarow);
                };
                gle_datarow.BeginEdit();
                gle_datarow["Adultas"] = Convert.ToInt32(gle_datarow["Adultas"]) +
                           Convert.ToInt32(mydatarow["Adultas"]);
                gle_datarow["Novas"] = Convert.ToInt32(gle_datarow["Novas"]) +
                         Convert.ToInt32(mydatarow["Novas"]);
                gle_datarow.EndEdit();

                // Atualize as plantas da Gleba Aqui
                findTheseVals2[0] = mydatarow["setor"].ToString();
                findTheseVals2[1] = mydatarow["Gleba"].ToString();

                total_datarow = Gle_DataTable.Rows.Find(findTheseVals2);
                if (total_datarow != null)
                    if (mydatarow["Cultura"].ToString() == produto)
                    {
                        total_datarow.BeginEdit();
                        total_datarow["Plantas"] = Convert.ToInt32(total_datarow["Plantas"]) +
                             Convert.ToInt32(mydatarow["Novas"])
                            + Convert.ToInt32(mydatarow["Adultas"]);
                        total_datarow["Novas"] = Convert.ToInt32(total_datarow["Novas"]) +
                             Convert.ToInt32(mydatarow["Novas"]);
                        total_datarow["Adultas"] = Convert.ToInt32(total_datarow["Adultas"]) +
                             Convert.ToInt32(mydatarow["Adultas"]);
                        total_datarow.EndEdit();
                    }

            }
            //// SETOR
            for (int i = 0; i < QuaPlanta_DT.Rows.Count; i++)
            {
                mydatarow = QuaPlanta_DT.Rows[i];
                findTheseVals[0] = mydatarow["setor"].ToString();
                findTheseVals[1] = mydatarow["cultura"].ToString();
                findTheseVals[2] = mydatarow["variedade"].ToString();
                set_datarow = SetPlanta_DT.Rows.Find(findTheseVals);
                if (set_datarow == null)
                {
                    set_datarow = SetPlanta_DT.NewRow();
                    set_datarow["setor"] = mydatarow["setor"];
                    set_datarow["Cultura"] = mydatarow["Cultura"];
                    set_datarow["Variedade"] = mydatarow["Variedade"];
                    set_datarow["Cult_desc"] = mydatarow["Cult_desc"];
                    set_datarow["Var_Desc"] = mydatarow["Var_desc"];

                    //  set_datarow["DataPLantio"] =mydatarow["Dataplantio"];
                    //  set_datarow["PLantas"] =Tobject(0);
                    SetPlanta_DT.Rows.Add(set_datarow);
                };
                set_datarow.BeginEdit();
                set_datarow["Adultas"] = Convert.ToInt32(set_datarow["Adultas"]) +
                           Convert.ToInt32(mydatarow["Adultas"]);
                set_datarow["Novas"] = Convert.ToInt32(set_datarow["Novas"]) +
                           Convert.ToInt32(mydatarow["Novas"]);
                set_datarow.EndEdit();

                // setor cadastro geral

                total_datarow = Set_DataTable.Rows.Find(mydatarow["setor"]);
                if (total_datarow != null)
                    if (mydatarow["Cultura"].ToString() == produto)
                    {
                        total_datarow.BeginEdit();
                        total_datarow["Plantas"] = Convert.ToInt32(total_datarow["Plantas"]) +
                             Convert.ToInt32(mydatarow["Novas"])
                            + Convert.ToInt32(mydatarow["Adultas"]);
                        total_datarow["Novas"] = Convert.ToInt32(total_datarow["Novas"]) +
                             Convert.ToInt32(mydatarow["Novas"]);
                        total_datarow["Adultas"] = Convert.ToInt32(total_datarow["Adultas"]) +
                             Convert.ToInt32(mydatarow["Adultas"]);
                        total_datarow.EndEdit();
                    }

            }

            // cria o geral das variedades...
            for (int i = 0; i < SetPlanta_DT.Rows.Count; i++)
            {
                mydatarow = SetPlanta_DT.Rows[i];
                findTheseVals2[0] = mydatarow["cultura"].ToString();
                findTheseVals2[1] = mydatarow["variedade"].ToString();

                set_datarow = TotPlanta_DT.Rows.Find(findTheseVals2);

                if (set_datarow == null)
                {
                    set_datarow = TotPlanta_DT.NewRow();
                    set_datarow["setor"] = 99;
                    set_datarow["Cultura"] = mydatarow["Cultura"];
                    set_datarow["Variedade"] = mydatarow["Variedade"];
                    set_datarow["Cult_desc"] = mydatarow["Cult_desc"];
                    set_datarow["Var_Desc"] = mydatarow["Var_desc"];


                    TotPlanta_DT.Rows.Add(set_datarow);
                };
                set_datarow.BeginEdit();
                set_datarow["Adultas"] = Convert.ToInt32(set_datarow["Adultas"]) +
                           Convert.ToInt32(mydatarow["Adultas"]);
                set_datarow["Novas"] = Convert.ToInt32(set_datarow["Novas"]) +
                           Convert.ToInt32(mydatarow["Novas"]);
                set_datarow.EndEdit();
                if ((Total_DataTable != null) && (Total_DataTable.Rows.Count > 0))
                {
                    total_datarow = Total_DataTable.Rows[0];
                    total_datarow.BeginEdit();
                    total_datarow["Plantas"] = Convert.ToInt32(total_datarow["Plantas"]) +
                       Convert.ToInt32(mydatarow["Novas"])
                      + Convert.ToInt32(mydatarow["Adultas"]);

                    total_datarow["Adultas"] = Convert.ToInt32(total_datarow["Adultas"]) +
                               Convert.ToInt32(mydatarow["Adultas"]);
                    total_datarow["Novas"] = Convert.ToInt32(total_datarow["Novas"]) +
                               Convert.ToInt32(mydatarow["Novas"]);
                    total_datarow.EndEdit();



                    // Atualize as plantas da Total geral  Aqui
                }
            }



            QuaPlanta_DT.Constraints.Clear();
            GlePlanta_DT.Constraints.Clear();
            SetPlanta_DT.Constraints.Clear();
            TotPlanta_DT.Constraints.Clear();
            DataSetSafra.Tables.Add(QuaPlanta_DT);
            DataSetSafra.Tables.Add(GlePlanta_DT);
            DataSetSafra.Tables.Add(SetPlanta_DT);
            DataSetSafra.Tables.Add(TotPlanta_DT);

        }

        public void ProdutividadeArea()
        {
            DataTable[] listadatatable = new DataTable[4];
            listadatatable[0] = Qua_DataTable;
            listadatatable[1] = Gle_DataTable;
            listadatatable[2] = Set_DataTable;
            listadatatable[3] = Total_DataTable;
            for (int z = 0; z < listadatatable.Count(); z++)
            {
                foreach (DataRow odatarow in listadatatable[z].AsEnumerable())
                {
                    if (Convert.ToSingle(odatarow["area"]) != 0)
                    {
                        for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
                        {
                            try
                            {
                                if (!Convert.IsDBNull(odatarow["Quant" + Convert.ToString(i + 1)]))
                                    odatarow["Produtiv" + Convert.ToString(i + 1)] =
                                   Math.Round(Convert.ToSingle(odatarow["Quant" + Convert.ToString(i + 1)]) /
                                 Convert.ToSingle(odatarow["area"]), 2);

                            }
                            catch (Exception)
                            {

                                throw;
                            }

                        }
                    }
                }
            }
            //Gleba
            /*  foreach (DataRow odatarow in Gle_DataTable.AsEnumerable())
              {
                  if (Convert.ToSingle(odatarow["area"]) != 0)
                  {
                      for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
                      {
                          try
                          {
                              if (!Convert.IsDBNull(odatarow["Quant" + Convert.ToString(i + 1)]))
                                  odatarow["Produtiv" + Convert.ToString(i + 1)] =
                                 Math.Round(Convert.ToSingle(odatarow["Quant" + Convert.ToString(i + 1)]) /
                               Convert.ToSingle(odatarow["area"]), 2);

                          }
                          catch (Exception)
                          {

                              throw;
                          }

                      }
                  }
              }
              //Setor
              foreach (DataRow odatarow in Set_DataTable.AsEnumerable())
              {
                  if (Convert.ToSingle(odatarow["area"]) != 0)
                  {
                      for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
                      {
                          try
                          {
                              if (!Convert.IsDBNull(odatarow["Quant" + Convert.ToString(i + 1)]))
                                  odatarow["Produtiv" + Convert.ToString(i + 1)] =
                                 Math.Round(Convert.ToSingle(odatarow["Quant" + Convert.ToString(i + 1)]) /
                               Convert.ToSingle(odatarow["area"]), 2);

                          }
                          catch (Exception)
                          {

                              throw;
                          }

                      }
                  }
              }
              //Total
              foreach (DataRow odatarow in Total_DataTable.AsEnumerable())
              {
                  if (Convert.ToSingle(odatarow["area"]) != 0)
                  {
                      for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
                      {
                          try
                          {
                              if (!Convert.IsDBNull(odatarow["Quant" + Convert.ToString(i + 1)]))
                                  odatarow["Produtiv" + Convert.ToString(i + 1)] =
                                 Math.Round(Convert.ToSingle(odatarow["Quant" + Convert.ToString(i + 1)]) /
                               Convert.ToSingle(odatarow["area"]), 2);

                          }
                          catch (Exception)
                          {

                              throw;
                          }

                      }
                  }
              }*/

        }

        public void ProdutividadePlantas()
        {
            // quadra
            DataTable[] listadatatable = new DataTable[4];
            listadatatable[0] = Qua_DataTable;
            listadatatable[1] = Gle_DataTable;
            listadatatable[2] = Set_DataTable;
            listadatatable[3] = Total_DataTable;
            for (int z = 0; z < listadatatable.Count(); z++)
            {
                foreach (DataRow odatarow in listadatatable[z].AsEnumerable())
                {
                    odatarow.BeginEdit();
                    odatarow["QuantNovo"] =
                        Convert.ToSingle(odatarow["Quant1"]) +
                        Convert.ToSingle(odatarow["ProdVir"]) +
                        Convert.ToSingle(odatarow["ProdVir_DALTON"])+
                          Convert.ToSingle(odatarow["ProdVir_FINO"]);

                    if (Convert.ToSingle(odatarow["Area"]) != 0)
                        odatarow["ProdutivNovo"] =
                              Math.Round(Convert.ToSingle(odatarow["QuantNovo"]) /
                       Convert.ToSingle(odatarow["Area"]), 2);

                    if (Convert.ToSingle(odatarow["Adultas"]) != 0)
                        odatarow["ProdPlantNovo"] =
                             Math.Round(Convert.ToSingle(odatarow["QuantNovo"]) /
                        (Convert.ToSingle(odatarow["Adultas"]) / 1000), 2);

                    odatarow.EndEdit();

                    if (Convert.ToSingle(odatarow["adultas"]) != 0)
                    {
                        for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
                        {
                            try
                            {
                                if (!Convert.IsDBNull(odatarow["Quant" + Convert.ToString(i + 1)]))
                                    odatarow["ProdPlant" + Convert.ToString(i + 1)] =
                                   Math.Round(Convert.ToSingle(odatarow["Quant" + Convert.ToString(i + 1)]) /
                                 (Convert.ToSingle(odatarow["adultas"]) / 1000), 2);

                            }
                            catch (Exception)
                            {

                                throw;
                            }

                        }
                    }

                }
            }
     
        }


     



        private DataTable NovaTabelaPadrao(string oTableName)
        {

           
            
            DataTable myDataTable = new DataTable(oTableName);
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
            // myDataColumn.Unique = true;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);


            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
           /* myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Int32");
            myDataColumn.ColumnName = "Tipo";
            myDataColumn.DefaultValue = 0;
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);
            */


            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 35;
            myDataColumn.ColumnName = "Descricao";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);


            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "Area";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Single");   //System.Type.GetType(S;//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "Plantas";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "Novas";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataColumn.DefaultValue = 0;

            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "Adultas";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "ProdVir";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "ProdVir_FINO";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "ProdVir_DALTON";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);


            // Coluna p/ definir producao em curso



            // Create new DataColumn, set DataType, ColumnName and add to DataTable.

            for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
            {
                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Single");
                myDataColumn.ColumnName = "Quant" + (i + 1).ToString().Trim();
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataTable.Columns.Add(myDataColumn);

            }
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "QuantNovo";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            for (int i = 0; i < oPeriodoColecao.FrequenciaCount; i++)
            {

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Single");
                myDataColumn.ColumnName = "Produtiv" + (i + 1).ToString().Trim();
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataTable.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Single");
                myDataColumn.ColumnName = "ProdPlant" + (i + 1).ToString().Trim();
                myDataColumn.DefaultValue = 0;
                myDataColumn.ReadOnly = false;
                myDataTable.Columns.Add(myDataColumn);


                myDataColumn = new DataColumn();
                myDataColumn.DataType = typeof(System.Int16);
                myDataColumn.ColumnName = "PosSetor" + (i + 1).ToString().Trim();
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataTable.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = typeof(Int16);
                myDataColumn.ColumnName = "PosGeral" + (i + 1).ToString().Trim();
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataTable.Columns.Add(myDataColumn);
            }
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "ProdutivNovo";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "ProdPlantNovo";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataTable.Columns.Add(myDataColumn);


            return myDataTable;
            /*
                 setLength(PrimaryKeyColumns,1);
        PrimaryKeyColumns[0] := mydatatable.Columns["Quadra"];
        mydataTable.PrimaryKey := PrimaryKeyColumns;
*/




        }
    /*
                 setLength(PrimaryKeyColumns,1);
        PrimaryKeyColumns[0] := mydatatable.Columns["Quadra"];
        mydataTable.PrimaryKey := PrimaryKeyColumns;
*/




        




        private DataTable TabelaPlantio(string oTableName)
        {
            DataTable myDataTable = new DataTable(oTableName);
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

            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 3;
            myDataColumn.ColumnName = "Cultura";
            myDataColumn.DefaultValue = "";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);


            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Int16");
            myDataColumn.ColumnName = "Variedade";
            myDataColumn.DefaultValue = 0;
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;

            myDataTable.Columns.Add(myDataColumn);

            // Create new DataColumn, set DataType, ColumnName and add to DataTable.


            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 25;
            myDataColumn.ColumnName = "Cult_Desc";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 25;
            myDataColumn.ColumnName = "Var_Desc";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);



            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Single");   //System.Type.GetType(S;//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "Plantas";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "NOVAS";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataColumn.DefaultValue = 0;

            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "IdadeNovas";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataColumn.DefaultValue = 0;

            myDataTable.Columns.Add(myDataColumn);



            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "ADULTAS";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");//System.Type.GetType("System.Double");
            myDataColumn.ColumnName = "IdadeAdultas";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataColumn.DefaultValue = 0;

            myDataTable.Columns.Add(myDataColumn);
            return myDataTable;


        }

      /*  static void MergeTabProd()
        {
        }
        */


        public void Monte_TabelaPlantio(string otabname)
        {
            if (TabPlantio == null)
            {
                TabPlantio = TabelaPlantio(otabname);
            }
            else TabPlantio.Rows.Clear();
            // prepara as tabelas e as relacoes
            // Cria a tabela total dos setores
            //   Total_DataTable = Set_DataTable.Clone();
            //  Total_DataTable.TableName = "Total_Soma";


            // cria constrains p/ setor e gleba
            // DataColumn[] PrimaryKeyColumns = { Set_DataTable.Columns["Setor"] };
            //Set_DataTable.PrimaryKey = PrimaryKeyColumns;


            DataRow oDataRow;

            bool bRead = false;
            oDataRow = TabPlantio.Rows.Add();
            foreach (DataRow DTRPlantas in Plantas.Select("", "Quadra,Variedade"))
            {
                if ((oDataRow["Quadra"].ToString() != DTRPlantas["Quadra"].ToString())
                    || (oDataRow["Variedade"].ToString() != DTRPlantas["Variedade"].ToString()))
                {
                    if (bRead == true)
                        oDataRow = TabPlantio.Rows.Add();
                    else bRead = true;

                    oDataRow["Quadra"] = DTRPlantas["Quadra"];
                    oDataRow["Variedade"] = DTRPlantas["Variedade"];
                    oDataRow["Setor"] = DTRPlantas["Setor"];
                }
                oDataRow["PLANTAS"] = Convert.ToDouble(oDataRow["PLANTAS"]) + Convert.ToDouble(DTRPlantas["PLANTAS"]);
                //oDataRow["Gleba"] = DTRPlantas["Gleba"];
                if (Convert.ToDouble(DTRPlantas["Anos"]) > 5)
                {
                    Single idademe = 0;
                    if (Convert.ToSingle(oDataRow["IDADEADULTAS"]) != 0)
                    {
                        idademe = Convert.ToSingle(oDataRow["IDADEADULTAS"]) * Convert.ToSingle(oDataRow["ADULTAS"]);

                    }
                    oDataRow["ADULTAS"] = Convert.ToSingle(oDataRow["ADULTAS"]) + Convert.ToSingle(DTRPlantas["PLANTAS"]);
                    if (idademe != 0)
                    {
                        oDataRow["IDADEADULTAS"] = idademe +
                         (Convert.ToSingle(DTRPlantas["ANOS"]) * Convert.ToSingle(DTRPlantas["PLANTAS"])) /
                              Convert.ToSingle(oDataRow["ADULTAS"]);
                    }
                    else
                        oDataRow["IDADEADULTAS"] = Convert.ToSingle(DTRPlantas["ANOS"]);


                }
                else
                {
                    Single idademe = 0;
                    if (Convert.ToSingle(oDataRow["IDADENOVAS"]) != 0)
                    {
                        idademe = Convert.ToSingle(oDataRow["IDADENOVAS"]) * Convert.ToSingle(oDataRow["NOVAS"]);

                    }
                    oDataRow["NOVAS"] = Convert.ToSingle(oDataRow["NOVAS"]) + Convert.ToSingle(DTRPlantas["PLANTAS"]);
                    if (idademe != 0)
                    {
                        oDataRow["IDADENOVAS"] = idademe +
                         (Convert.ToSingle(DTRPlantas["ANOS"]) * Convert.ToSingle(DTRPlantas["PLANTAS"])) /
                              Convert.ToSingle(oDataRow["NOVAS"]);
                    }
                    else
                        oDataRow["IDADENOVAS"] = Convert.ToSingle(DTRPlantas["ANOS"]);


                }


            }






        }
    }
}
