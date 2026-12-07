using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using AcessoSqlSPLib.Models;

namespace AcessoSqlLib
{
    public class PreparaTabelas
    {
        public DataTable Producao, EmCurso, Areas, Plantas, QuadraGlebaSetor, Segue, TipoProduto;
        public DataTable Qua_DataTable, Gle_DataTable, Set_DataTable, Total_DataTable, TabPlantio;
        public DataTable QuaSegue_DataTable, GleSegue_DataTable, SetSegue_DataTable;
        public DataTable QuaPlanta_DT, GlePlanta_DT, SetPlanta_DT, TotPlanta_DT, CadCultura_DT;

        public List<CacauSafraBrowse> lst_Qua, lst_Gle, lst_Set, lst_Total; 
        
        
        
        public FrequenciaPeriodoInfo oPeriodoColecao;
        public DataSet DataSetSafra;
        //public AcessoSqlSPLib.Models.ModelComparaSafra dadosComparaSafra;
        public AcessoSqlSPLib.Models.ComparaSafra dadosComparaSafra;
        Boolean NaoPegaasPLantas;
        AcessoDados acess;
        String produto;
        public Int16 filtroQuadras = 0;  // 0 = todos , 1 = quadras PREMIO, 2 = SAF,  4 = NAOPREMIO

       // private ComparaSafra comparaSafra = null;


        public PreparaTabelas(DataSet oDataSet, FrequenciaPeriodoInfo ooPeriodoColecao, AcessoDados oacess
            , Int16 filtro)
        {
            filtroQuadras = filtro;
            DataSetSafra = oDataSet;
            oPeriodoColecao = ooPeriodoColecao;
            acess = oacess;
            NaoPegaasPLantas = false;
            produto = "  1";
        }


        public async System.Threading.Tasks.Task ExecuteAsync()
        {
            
          // Acesso direto ao servidor
           //  dadosComparaSafra = acess.Pesquisa_SP_Inicial_ComparaSafra();
          // acesso pela Apimlsa10
          //  await Execute2Async();
            dadosComparaSafra  = await acess.ApiComparaSafraAsync();
            TransformaTabelasComparaSafra dadoscomparaSafratransforme = new TransformaTabelasComparaSafra(dadosComparaSafra);
            //       List<DataTable> tableSchemas = new List<DataTable>();
            // datasetTabelas = dadosComparaSafra.Tabelas;
            dadoscomparaSafratransforme.criaTabelas();


            DataSet datasetTabelas = dadoscomparaSafratransforme.dataSet.Copy();
            if (datasetTabelas.Tables.Count < 5)
            {
                return;
            }   
            acess.TipoProd = datasetTabelas.Tables[datasetTabelas.Tables.Count-2].Copy(); // TIPOPROD
            acess.SetorCodDescricao = datasetTabelas.Tables[datasetTabelas.Tables.Count - 1].Copy(); // setor codigo descricao
            // Data de campo: a SP so devolve a coluna MODODATA (eco) quando aplicou o modo. SP ou API antigas
            // ignoram o pedido e mandam os dados por apronte -> o form avisa o usuario.
            if (acess.ModoData == 1)
                acess.ModoDataConfirmado = acess.SetorCodDescricao.Columns.Contains("MODODATA");
          // remove as duas ultimas tabelas
            datasetTabelas.Tables.RemoveAt(datasetTabelas.Tables.Count - 1);
            datasetTabelas.Tables.RemoveAt(datasetTabelas.Tables.Count - 1);


            Producao = datasetTabelas.Tables[0];
            Producao.TableName = "PRODUTO";
            if (Producao.Rows.Count == 1)
            {
                DataRow[] dtsetor = Producao.Select();
                if ( (dtsetor[0].Field<String>("setor")).Trim() == "") { Producao.Rows.Clear(); }
            }
            EmCurso = datasetTabelas.Tables[1];
            {
                DataRow[] dtsetor = EmCurso.Select();
                if ((dtsetor[0].Field<String>("setor")).Trim() == "") { EmCurso.Rows.Clear(); }
            }


            Areas = datasetTabelas.Tables[2];
            // Segue = acess.PegTabelaSegue();


            if (NaoPegaasPLantas == false)
            {
                CadCultura_DT = datasetTabelas.Tables[3];//acess.CadastroCultura();
                DataColumn[] PKCultura = { CadCultura_DT.Columns["Cultura"], CadCultura_DT.Columns["Variedade"] };
                CadCultura_DT.PrimaryKey = PKCultura;

                Plantas = datasetTabelas.Tables[4];    //acess.PegPlantas();
            }

           
            Monte(filtroQuadras);
        }

        //Pegar pela Apimlsa10.exe
        public async System.Threading.Tasks.Task Execute2Async()
        {
         

            dadosComparaSafra = await acess.ApiComparaSafraAsync();
            
         
        }





        public void Monte(Int16 filtro)
        {

            DataSetSafra.BeginInit();
            for (int i = DataSetSafra.Tables.Count - 1; (i > -1); i--)
            {
                for (int iCount = DataSetSafra.Tables[i].ChildRelations.Count - 1; iCount >= 0; iCount--)
                {
                    DataSetSafra.Tables[i].ChildRelations[iCount].ChildTable.Constraints.Remove(DataSetSafra.Tables[i].ChildRelations[iCount].RelationName);
                    //DataSetSafra.Tables[i].ChildRelations.RemoveAt(iCount);
                }
                DataSetSafra.Tables[i].ChildRelations.Clear();
                DataSetSafra.Tables[i].ParentRelations.Clear();
                DataSetSafra.Tables[i].Constraints.Clear();
            }

            DataSetSafra.Relations.Clear();
            DataSetSafra.Tables.Clear();
            DataSetSafra.EndInit();

            DataSetSafra.Tables.Add(Producao.Copy());
            DataSetSafra.Tables.Add(EmCurso.Copy());

            filtroQuadras = filtro;
          //  Monte_Quadra_soma();
            Monte_Quadra_Soma_Novo();
            Monte_Quadra_soma_Alternativa();

            if (NaoPegaasPLantas == false)
            {
                //Monte_TabelasPlantio();
                Monte_TabelasPlantio_RECONTAGEM(); // sem atentar para tipos de variedade
               // Monte_TabelasPlantio_Novo();
                ProdutividadeArea();
                ProdutividadePlantas();
            }
            
            
         
        }



        public void Monte_Quadra_Soma_Novo()
        {
            lst_Qua = new List<CacauSafraBrowse>();
            lst_Gle = new List<CacauSafraBrowse>();
            lst_Set = new List<CacauSafraBrowse>();
            lst_Total = new List<CacauSafraBrowse>();
            //  lstQua, lstGle, lst_Set, lst_Total;
            List<Int16> Filtros = new List<Int16>();
            if (filtroQuadras == 0)
            {
                Filtros.Add(1); //
                Filtros.Add(2);
                Filtros.Add(4);
            }
            else
               Filtros.Add(filtroQuadras);



            var somaquadras = from soma in dadosComparaSafra.dadosQuadras.Where(a =>
                               Filtros.Contains(a.Filtro))
                              group soma by new { soma.Setor, soma.Qua,soma.Gleba, soma.Filtro, soma.PeriodoN } into g
                              select new
                              {
                                  Setor = g.Key.Setor,
                                  Gleba = g.Key.Gleba,
                                  Quadra = g.Key.Qua,
                                  Filtro = g.Key.Filtro,
                                  PeriodoN = g.Key.PeriodoN-1,
                                  TotProd = Math.Round(g.Sum(p => p.Quant_Fr + p.Quant_Pa + p.Quant_Ri),2,MidpointRounding.AwayFromZero),
                              };
            

            foreach(var obj in  somaquadras.OrderBy(a=> a.Quadra))
            {
                //obj.Filtro = filtroQuadras == 0 ?  0 : obj.Filtro;
                Int16 filtro = filtroQuadras == 0 ? (short) 0 : obj.Filtro;
                CacauSafraBrowse cacauQuadra = lst_Qua.Where(a => (a.Quadra == obj.Quadra) && (a.Filtro == filtro)).FirstOrDefault();
                if (cacauQuadra == null) { 
                    cacauQuadra = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauQuadra.Setor = obj.Setor;
                    cacauQuadra.Gleba = obj.Gleba;
                    cacauQuadra.Quadra = obj.Quadra;
                    cacauQuadra.Filtro = filtro;
                    lst_Qua.Add(cacauQuadra);

                }
                cacauQuadra.quantPeriodos[obj.PeriodoN].Quant = cacauQuadra.quantPeriodos[obj.PeriodoN].Quant + obj.TotProd;
              
            }
            // NAS GLEBAS O FILTRO DE TIPO NÃO DEVE FUNCIONAR
            var somaGlebas = from soma in somaquadras
                              group soma by new { soma.Setor,  soma.Gleba,  soma.PeriodoN , soma.Filtro} into g
                              select new
                              {
                                  Setor = g.Key.Setor,
                                  Gleba = g.Key.Gleba,
                                  
                                  Filtro = g.Key.Filtro,
                                  PeriodoN = g.Key.PeriodoN,
                                  TotProd = g.Sum(p => p.TotProd),
                              };

            foreach (var obj in somaGlebas.OrderBy(a => a.Gleba) )
            {
                // Glebas
                 Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                CacauSafraBrowse cacauGleba = lst_Gle.Where(a => a.Gleba == obj.Gleba && (a.Filtro == filtro)  ).FirstOrDefault();
                if (cacauGleba == null)
                {
                    cacauGleba = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauGleba.Setor = obj.Setor;
                    cacauGleba.Gleba = obj.Gleba;
                    cacauGleba.Filtro = filtro;
                    if (!(cacauGleba.Gleba is null))
                       lst_Gle.Add(cacauGleba);
                }
                cacauGleba.quantPeriodos[obj.PeriodoN].Quant = cacauGleba.quantPeriodos[obj.PeriodoN].Quant + obj.TotProd;
            }

            var somaSetores = from soma in somaquadras
                             group soma by new { soma.Setor,soma.Filtro, soma.PeriodoN } into g
                             select new
                             {
                                 Setor = g.Key.Setor,
                                 Filtro = g.Key.Filtro,
                                 PeriodoN = g.Key.PeriodoN,
                                 TotProd = g.Sum(p => p.TotProd),
                             };
            // Setores
            foreach (var obj in somaSetores.OrderBy(a => a.Setor))
            {
                Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                CacauSafraBrowse cacauSetor = lst_Set.Where(a => a.Setor == obj.Setor && (a.Filtro == filtro) ).FirstOrDefault();
                if (cacauSetor == null)
                {
                    cacauSetor = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauSetor.Setor = obj.Setor;
                    cacauSetor.Filtro = filtro;
                    cacauSetor.Descricao = acess.DescricaoSetor(obj.Setor);
                    lst_Set.Add(cacauSetor);

                }
                cacauSetor.quantPeriodos[obj.PeriodoN].Quant = cacauSetor.quantPeriodos[obj.PeriodoN].Quant + obj.TotProd;
            }

            var somaTotal = from soma in somaSetores
                              group soma by new {  soma.Filtro, soma.PeriodoN } into g
                              select new
                              {
                                  Filtro = g.Key.Filtro,
                                  PeriodoN = g.Key.PeriodoN,
                                  TotProd = g.Sum(p => p.TotProd),
                              };
            // Totais
            foreach (var obj in somaTotal)
            {
                Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                CacauSafraBrowse cacauSetor = lst_Total.Where(a => (a.Filtro == filtro)).FirstOrDefault();
                if (cacauSetor == null)
                {
                    cacauSetor = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauSetor.Setor = "99";
                    cacauSetor.Filtro = filtro;
                    cacauSetor.Descricao = "TOTAIS";
                    lst_Total.Add(cacauSetor);

                }
                cacauSetor.quantPeriodos[obj.PeriodoN].Quant = cacauSetor.quantPeriodos[obj.PeriodoN].Quant + obj.TotProd;
            }

            var somaEmCurso = from soma in dadosComparaSafra.producaoEmCursos.Where(a =>
                              Filtros.Contains(a.Filtro))
                              group soma by new { soma.Setor, soma.Qua, soma.Filtro, } into g
                              select new
                              {   Setor = g.Key.Setor,
                                  Quadra = g.Key.Qua,
                                  Filtro = g.Key.Filtro,
                                  ProdVir = g.Sum(p => p.TotProdVir),
                                  ProdVir_Fino = g.Sum(p => p.TotProdVir_FINO),
                                  ProdVir_Dalton = g.Sum(p => p.TotProdVir_Dalton),
                                  ProdVir_Tipo1 = g.Sum(p => p.TotProdVir_TIPO1),
                              };

            foreach (var obj in somaEmCurso.OrderBy(a => a.Quadra))
            {
                Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                CacauSafraBrowse cacauSetor = lst_Set.Where(a => (a.Setor == obj.Setor) && (a.Filtro == filtro)).FirstOrDefault();
                if (cacauSetor == null)
                {
                    cacauSetor = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauSetor.Setor = obj.Setor;
                    cacauSetor.Filtro = filtro;
                    cacauSetor.Descricao = acess.DescricaoSetor(obj.Setor);
                    lst_Set.Add(cacauSetor);

                }
                cacauSetor.ProdVir = cacauSetor.ProdVir + obj.ProdVir;
                cacauSetor.ProdVir_Fino = cacauSetor.ProdVir_Fino + obj.ProdVir_Fino;
                cacauSetor.ProdVir_Dalton = cacauSetor.ProdVir_Dalton + obj.ProdVir_Dalton;
                cacauSetor.ProdVir_Tipo1 = cacauSetor.ProdVir_Tipo1 + obj.ProdVir_Tipo1;

                CacauSafraBrowse cacauQuadra = lst_Qua.Where(a => (a.Quadra == obj.Quadra) && (a.Filtro == filtro)).FirstOrDefault();
                if (cacauQuadra == null)
                {
                    cacauQuadra = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauQuadra.Setor = obj.Setor;
                    cacauQuadra.Quadra = obj.Quadra;
                    cacauQuadra.Filtro = filtro;
                    lst_Qua.Add(cacauQuadra);

                }
                cacauQuadra.ProdVir = cacauQuadra.ProdVir + obj.ProdVir;
                cacauQuadra.ProdVir_Fino = cacauQuadra.ProdVir_Fino + obj.ProdVir_Fino;
                cacauQuadra.ProdVir_Dalton = cacauQuadra.ProdVir_Dalton + obj.ProdVir_Dalton;
                cacauQuadra.ProdVir_Tipo1 = cacauQuadra.ProdVir_Tipo1 + obj.ProdVir_Tipo1;


                CacauSafraBrowse cacauTotal = lst_Total.Where(a => (a.Filtro == filtro)).FirstOrDefault();
                if (cacauTotal == null)
                {
                    cacauTotal = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauTotal.Setor = "99";
                    cacauTotal.Filtro = filtro;
                    cacauTotal.Descricao = "TOTAIS";
                    lst_Total.Add(cacauTotal);
                }
                cacauTotal.ProdVir = cacauTotal.ProdVir + obj.ProdVir;
                cacauTotal.ProdVir_Fino = cacauTotal.ProdVir_Fino + obj.ProdVir_Fino;
                cacauTotal.ProdVir_Dalton = cacauTotal.ProdVir_Dalton + obj.ProdVir_Dalton;
                cacauTotal.ProdVir_Tipo1 = cacauTotal.ProdVir_Tipo1 + obj.ProdVir_Tipo1;
            }


            var area = from soma in dadosComparaSafra.setorAreas
                       group soma by new { soma.Setor, soma.Quadra, soma.Filtro } into g
                       select new
                       {
                           Setor = g.Key.Setor,
                           Quadra = g.Key.Quadra,
                           Filtro = g.Key.Filtro,
                           TotArea = g.Sum(p => p.TotArea),
                              };

            foreach (var obj in area.OrderBy(a => a.Quadra))
            {
                var existe = lst_Qua.Where(b => b.Quadra == obj.Quadra).FirstOrDefault();
                if (existe == null) continue;
                Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                string gleba = existe.Gleba;
                CacauSafraBrowse cacauSetor = lst_Set.Where(a => (a.Setor == obj.Setor) && (a.Filtro == filtro)).FirstOrDefault();
                if (cacauSetor == null)
                {
                    cacauSetor = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauSetor.Setor = obj.Setor;
                    cacauSetor.Filtro = filtro;
                    cacauSetor.Descricao = acess.DescricaoSetor(obj.Setor);
                    lst_Set.Add(cacauSetor);

                }
                cacauSetor.Area = cacauSetor.Area + obj.TotArea;

                CacauSafraBrowse cacauGleba = lst_Gle.Where(a => (a.Gleba == gleba) && (a.Filtro == filtro)).FirstOrDefault();
                if (cacauGleba == null)
                {
                    cacauGleba = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauGleba.Setor = obj.Setor;
                    cacauGleba.Filtro = filtro;
                    cacauGleba.Gleba = gleba;
                  //  if (cacauGleba.Gleba is null)
                    //    cacauGleba.Gleba = "";
                    if (!(cacauGleba.Gleba is null))
                        lst_Gle.Add(cacauGleba);

                }
                cacauGleba.Area = cacauGleba.Area + obj.TotArea;





                CacauSafraBrowse cacauQuadra = lst_Qua.Where(a => (a.Quadra == obj.Quadra) && (a.Filtro == filtro) ).FirstOrDefault();
                if (cacauQuadra == null)
                {
                    cacauQuadra = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauQuadra.Setor = obj.Setor;
                    cacauQuadra.Quadra = obj.Quadra;
                    cacauQuadra.Filtro = filtro;
                    lst_Qua.Add(cacauQuadra);

                }
                cacauQuadra.Area = cacauQuadra.Area + obj.TotArea;
             

                CacauSafraBrowse cacauTotal = lst_Total.Where(a =>  a.Filtro == filtro).FirstOrDefault();
                if (cacauTotal == null)
                {
                    cacauTotal = new CacauSafraBrowse(oPeriodoColecao.FrequenciaCount);
                    cacauTotal.Setor = "99";
                    cacauTotal.Filtro = filtro;
                    cacauTotal.Descricao = "TOTAIS";
                    lst_Total.Add(cacauTotal);
                }
                cacauTotal.Area = cacauTotal.Area + obj.TotArea;
            }

            

        }

        public void Monte_Quadra_soma_Alternativa()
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



            DataRow odatarow;//, set_datarow, gle_datarow, total_datarow; //set_datarow,gle_datarow,


            foreach (var obj in lst_Qua)
            {
                odatarow = Qua_DataTable.NewRow();
                odatarow["Quadra"] = obj.Quadra;
                odatarow["Gleba"] = obj.Gleba;
                odatarow["Setor"] = obj.Setor;
                foreach (var item in obj.quantPeriodos)
                {
                    odatarow["Quant" + Convert.ToString(item.Periodo + 1)] = item.Quant;
                }
                // producao em curso
                odatarow["ProdVir"] = obj.ProdVir;
                odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                odatarow["Area"] = obj.Area;
                
                Qua_DataTable.Rows.Add(odatarow);
            }

            foreach (var obj in lst_Gle)
            {
                odatarow = Gle_DataTable.NewRow();
                
                
                odatarow["Setor"] = obj.Setor;
                //if (obj.Gleba is null)
                 //   obj.Gleba = obj.Setor+"60";
                odatarow["Gleba"] = obj.Gleba;
                foreach (var item in obj.quantPeriodos)
                {
                    odatarow["Quant" + Convert.ToString(item.Periodo + 1)] = item.Quant;
                }
                // producao em curso
                odatarow["ProdVir"] = obj.ProdVir;
                odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                odatarow["Area"] = obj.Area;
                Gle_DataTable.Rows.Add(odatarow);
            }

            foreach (var obj in lst_Set)
            {
                odatarow = Set_DataTable.NewRow();
                odatarow["DESCRICAO"] = obj.Descricao;
                odatarow["Setor"] = obj.Setor;
                foreach (var item in obj.quantPeriodos)
                {
                    odatarow["Quant" + Convert.ToString(item.Periodo + 1)] = item.Quant;
                }
                // producao em curso
                odatarow["ProdVir"] = obj.ProdVir;
                odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                odatarow["Area"] = obj.Area;
                Set_DataTable.Rows.Add(odatarow);
            }
            foreach (var obj in lst_Total)
            {
                odatarow = Total_DataTable.NewRow();
                odatarow["DESCRICAO"] = obj.Descricao;
                odatarow["Setor"] = obj.Setor;
                foreach (var item in obj.quantPeriodos)
                {
                    odatarow["Quant" + Convert.ToString(item.Periodo + 1)] = item.Quant;
                }
                // producao em curso
                odatarow["ProdVir"] = obj.ProdVir;
                odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                odatarow["Area"] = obj.Area;
                Total_DataTable.Rows.Add(odatarow);
            }


            DataSetSafra.Tables.Add(Qua_DataTable);
            DataSetSafra.Tables.Add(Set_DataTable);
            DataSetSafra.Tables.Add(Gle_DataTable);
            DataSetSafra.Tables.Add(Total_DataTable);

        }





        public void Monte_TabelasPlantio_Novo()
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

            DataRow  mydatarow, odatarow, set_datarow, gle_datarow, total_datarow; //set_datarow,gle_datarow,

            var plantas_ = from soma in dadosComparaSafra.plantios.Where(a =>
                             (a.Cultura == "  1") && (!Convert.IsDBNull(a.TotPlantio)))

                           group soma by new { soma.Qua,  soma.Cultura, soma.Variedade, soma.Data_plant } into g
                           join cadplanta in dadosComparaSafra.tipoCulturas on new
                           {
                               g.FirstOrDefault().Cultura
                               ,
                               g.FirstOrDefault().Variedade
                           } equals
                           new
                           {
                               cadplanta.Cultura
                             ,
                               cadplanta.Variedade
                           } into ps
                           from cadplanta in ps.DefaultIfEmpty()
                           select new
                           {
                               Quadra = g.Key.Qua,
                               
                               Cultura = g.Key.Cultura,
                               Variedade = g.Key.Variedade,
                               Data_plant = g.Key.Data_plant,

                               Novas = g.Sum(p => (DateTime.Now < g.Key.Data_plant.AddYears(cadplanta.Inicio_Pro)) ? p.TotPlantio : 0.0)
                                  ,
                               Adultas = g.Sum(p => (DateTime.Now >= g.Key.Data_plant.AddYears(cadplanta.Inicio_Pro)) ? p.TotPlantio : 0.0)
                           };

            var plantas_sinte = from soma in plantas_
                                group soma by new { soma.Quadra,  soma.Cultura, soma.Variedade } into g
                                join cadplanta in dadosComparaSafra.tipoCulturas on new
                                {
                                    g.FirstOrDefault().Cultura
                                ,
                                    g.FirstOrDefault().Variedade
                                } equals
                            new
                            {
                                cadplanta.Cultura
                              ,
                                cadplanta.Variedade
                            } into ps
                                from cadplanta in ps.DefaultIfEmpty()
                                select new
                                {
                                    Quadra = g.Key.Quadra,
                                    
                                    Cultura = g.Key.Cultura,
                                    Variedade = g.Key.Variedade,
                                    Cult_Desc = cadplanta.Cult_Desc,
                                    Var_Desc = cadplanta.Var_Desc
                                    ,
                                    Novas = g.Sum(p => p.Novas)
                                    ,
                                    Adultas = g.Sum(p => p.Adultas)
                                    ,
                                    Plantas = g.Sum(p => p.Adultas + p.Novas)
                                };

            foreach (var obj in plantas_sinte.OrderBy(a => a.Quadra))
            {
                odatarow = Qua_DataTable.Rows.Find(obj.Quadra);
                if (odatarow == null) continue;


                odatarow["Plantas"] = Convert.ToInt32(odatarow["Plantas"]) + Convert.ToInt32(obj.Plantas);
                odatarow["Novas"] = Convert.ToInt32(odatarow["Novas"]) + Convert.ToInt32(obj.Novas);
                odatarow["Adultas"] = Convert.ToInt32(odatarow["Adultas"]) + Convert.ToInt32(obj.Adultas);
                
                mydatarow = QuaPlanta_DT.NewRow();
                mydatarow["Setor"] = odatarow["Setor"].ToString();
                mydatarow["Gleba"] = odatarow["Gleba"].ToString();
                mydatarow["Quadra"] = obj.Quadra;
                mydatarow["Cultura"] = obj.Cultura;
                mydatarow["Variedade"] = obj.Variedade;
                mydatarow["Cult_desc"] = obj.Cult_Desc;
                mydatarow["Var_desc"] = obj.Var_Desc;
                mydatarow["Adultas"] = Convert.ToInt32(obj.Adultas);
                mydatarow["Novas"] = Convert.ToInt32(obj.Novas);
                mydatarow["Plantas"] = Convert.ToInt32(obj.Plantas);
                mydatarow.EndEdit();
                QuaPlanta_DT.Rows.Add(mydatarow);
            }

            object[] findTheseVals2 = new object[2];

            object[] findTheseVals = new object[3];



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


        public void Monte_TabelasPlantio_RECONTAGEM() // sem atentar para tipos de variedade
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
            /*DataColumn[] PrimaryKeyColumns = { TotPlanta_DT.Columns["Cultura"], TotPlanta_DT.Columns["Variedade"] };
            // PrimaryKeyColumns[2] = TOTPlanta_DT.Columns["DataPLantio"];
            TotPlanta_DT.PrimaryKey = PrimaryKeyColumns;
            */

            DataColumn[] PKSet = { SetPlanta_DT.Columns["Setor"] }; //, SetPlanta_DT.Columns["Cultura"], SetPlanta_DT.Columns["Variedade"] };
            SetPlanta_DT.PrimaryKey = PKSet;

            DataColumn[] PKGle = { GlePlanta_DT.Columns["Gleba"] };//, GlePlanta_DT.Columns["Cultura"], GlePlanta_DT.Columns["Variedade"] };
            GlePlanta_DT.PrimaryKey = PKGle;

            DataColumn[] PKQua = { QuaPlanta_DT.Columns["Quadra"] };// , QuaPlanta_DT.Columns["Cultura"], QuaPlanta_DT.Columns["Variedade"] };
            QuaPlanta_DT.PrimaryKey = PKQua;

            DataRow mydatarow, odatarow, set_datarow, gle_datarow, total_datarow; //set_datarow,gle_datarow,

            var plantas_ = from soma in dadosComparaSafra.plantiosNovo.Where(a =>
                              (!Convert.IsDBNull(a.TotPlantio)))

                           group soma by new { soma.Quadra } into g
                           select new
                           {
                               Quadra = g.Key.Quadra,


                               Novas = g.Sum(p => p.Novas)
                                  ,
                               Adultas = g.Sum(p => p.Adultas)
                               ,
                               Plantas = g.Sum(p => p.TotPlantio)
                           };

            foreach (var obj in plantas_.OrderBy(a => a.Quadra))
            {
                odatarow = Qua_DataTable.Rows.Find(obj.Quadra);
                if (odatarow == null) continue;


                odatarow["Plantas"] = Convert.ToInt32(odatarow["Plantas"]) + Convert.ToInt32(obj.Plantas);
                odatarow["Novas"] = Convert.ToInt32(odatarow["Novas"]) + Convert.ToInt32(obj.Novas);
                odatarow["Adultas"] = Convert.ToInt32(odatarow["Adultas"]) + Convert.ToInt32(obj.Adultas);

                mydatarow = QuaPlanta_DT.NewRow();
                mydatarow["Setor"] = odatarow["Setor"].ToString();
                mydatarow["Gleba"] = odatarow["Gleba"].ToString();
                mydatarow["Quadra"] = obj.Quadra;
                /*mydatarow["Cultura"] = obj.Cultura;
                mydatarow["Variedade"] = obj.Variedade;
                mydatarow["Cult_desc"] = obj.Cult_Desc;
                mydatarow["Var_desc"] = obj.Var_Desc;*/
                mydatarow["Adultas"] = Convert.ToInt32(obj.Adultas);
                mydatarow["Novas"] = Convert.ToInt32(obj.Novas);
                mydatarow["Plantas"] = Convert.ToInt32(obj.Plantas);
                mydatarow.EndEdit();
                QuaPlanta_DT.Rows.Add(mydatarow);
            }

            object[] findTheseVals2 = new object[2];

            object[] findTheseVals = new object[1];



            /////atualizacoes
            //GLEBAS...
            for (int i = 0; i < QuaPlanta_DT.Rows.Count; i++)
            {
                mydatarow = QuaPlanta_DT.Rows[i];
                if (Convert.IsDBNull(mydatarow["Gleba"])) continue;

                findTheseVals[0] = mydatarow["Gleba"].ToString();
                // findTheseVals[1] = mydatarow["cultura"].ToString();
                // findTheseVals[2] = mydatarow["variedade"].ToString();
                gle_datarow = GlePlanta_DT.Rows.Find(findTheseVals);
                if (gle_datarow == null)
                {
                    gle_datarow = GlePlanta_DT.NewRow();
                    gle_datarow["setor"] = mydatarow["setor"];
                    gle_datarow["Gleba"] = mydatarow["Gleba"];
                    //   gle_datarow["Cultura"] = mydatarow["Cultura"];
                    //  gle_datarow["Variedade"] = mydatarow["Variedade"];
                    //  gle_datarow["Cult_desc"] = mydatarow["Cult_desc"];
                    //  gle_datarow["Var_Desc"] = mydatarow["Var_desc"];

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
                //if (mydatarow["Cultura"].ToString() == produto)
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
                //  findTheseVals[1] = mydatarow["cultura"].ToString();
                //  findTheseVals[2] = mydatarow["variedade"].ToString();
                set_datarow = SetPlanta_DT.Rows.Find(findTheseVals);
                if (set_datarow == null)
                {
                    set_datarow = SetPlanta_DT.NewRow();
                    set_datarow["setor"] = mydatarow["setor"];
                    /* set_datarow["Cultura"] = mydatarow["Cultura"];
                     set_datarow["Variedade"] = mydatarow["Variedade"];
                     set_datarow["Cult_desc"] = mydatarow["Cult_desc"];
                     set_datarow["Var_Desc"] = mydatarow["Var_desc"];*/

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
                //if (mydatarow["Cultura"].ToString() == produto)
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
            DataRow tot_datarow = null;
            // cria o geral das variedades...
            for (int i = 0; i < SetPlanta_DT.Rows.Count; i++)
            {
                mydatarow = SetPlanta_DT.Rows[i];
                /* findTheseVals2[0] = mydatarow["cultura"].ToString();
                 findTheseVals2[1] = mydatarow["variedade"].ToString();
                 */
                if( TotPlanta_DT.Rows.Count == 0)
                { 
                    tot_datarow = TotPlanta_DT.NewRow();
                    tot_datarow["setor"] = 99;
                   

                    TotPlanta_DT.Rows.Add(tot_datarow);
                };
                tot_datarow.BeginEdit();
                tot_datarow["Adultas"] = Convert.ToInt32(tot_datarow["Adultas"]) +
                           Convert.ToInt32(mydatarow["Adultas"]);
                tot_datarow["Novas"] = Convert.ToInt32(tot_datarow["Novas"]) +
                           Convert.ToInt32(mydatarow["Novas"]);
                tot_datarow.EndEdit();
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
                          Convert.ToSingle(odatarow["ProdVir_FINO"]) +
                          Convert.ToSingle(odatarow["ProdVir_Tipo1"]);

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

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "ProdVir_Tipo1";//+ convert.tostring(i+1);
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





    }
}
