using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using PrjSafraCacauNOVO.Models;
using AcessoSqlLib;

namespace PrjSafraCacauNOVO
{
    class PrepareTabelasMensal
    {
        List<ModelProdMensal> lst_Qua;
        List<ModelProdMensal> lst_Gle;
        List<ModelProdMensal> lst_Set;
        List<ModelProdMensal> lst_Total;
        // private DataTable Segue;
        public DataSet DataSetMensal;
     


       
        private AcessoSqlSPLib.Models.ComparaSafra dadosComparaSafra_mensal;
        
        public AcessoSqlLib.PeriodosEnum oper;
        public AcessoSqlLib.PeriodoInfo operiodo;
       // public System.ComponentModel.BackgroundWorker worker;
       // private DataTable SetorSegue_DataTable;
        public AcessoSqlLib.AcessoDados acess;
        public bool resumido;

        public FrequenciaPeriodoInfo oPeriodoColecao;
     

     //   public AcessoSqlSPLib.Models.ModelComparaSafra dadosComparaSafra;
        
        public Int16 filtroQuadras = 0;  // 0 = todos , 1 = quadras PREMIO, 2 = SAF,  4 = NAOPREMIO
      //  bool NaoPegaasPLantas = false;
      //  string    produto = "  1";

        // DAtaTables que são comumns 
        public DataTable QuaPlanta_DT, GlePlanta_DT, SetPlanta_DT, TotPlanta_DT;// , CadCultura_DT;

       

        char zero = new char();
        bool emCurso;
        
        public PrepareTabelasMensal(AcessoSqlSPLib.Models.ComparaSafra DadosComparaSafra_mensal,
            DataSet oDataSetSafra,  
            FrequenciaPeriodoInfo oper, AcessoDados oacess
            , Int16 filtro, bool EmCurso)
        {
            emCurso = EmCurso;
            DataSetMensal = new DataSet();
           filtroQuadras = filtro;
            dadosComparaSafra_mensal = DadosComparaSafra_mensal;
          // Pegue uma copia das tables referente a ares e plantas na rotina principal 
           /* if (oDataSetSafra.Tables.Contains("QuadraPLantas"))
            {
                QuaPlanta_DT = oDataSetSafra.Tables["QuadraPLantas"].Copy();
            }
            else { QuaPlanta_DT = new DataTable(); }
    
            if (oDataSetSafra.Tables.Contains("GlebaPlantas"))
            {
                GlePlanta_DT = oDataSetSafra.Tables["GlebaPlantas"].Copy();
            }
            else { GlePlanta_DT = new DataTable(); }

            if (oDataSetSafra.Tables.Contains("SetorPlantas"))
            {
                SetPlanta_DT = oDataSetSafra.Tables["SetorPlantas"].Copy();
            }
            else { SetPlanta_DT = new DataTable(); }

            if (oDataSetSafra.Tables.Contains("TotalPlantas"))
            {
                TotPlanta_DT = oDataSetSafra.Tables["TotalPlantas"].Copy();
            }
            else { TotPlanta_DT = new DataTable(); }

            DataSetMensal.Tables.Add(QuaPlanta_DT);
            DataSetMensal.Tables.Add(GlePlanta_DT);
            DataSetMensal.Tables.Add(SetPlanta_DT);
            DataSetMensal.Tables.Add(TotPlanta_DT);*/
            oPeriodoColecao = oper;
            acess = oacess;
           // NaoPegaasPLantas = false;
           // produto = "  1";
            zero = Convert.ToChar(0);
        }
        public void Execute()
        {
            
            
           // DataSet DataSetSafra = new DataSet();
            // DataSet datasetTabelas = acess.Pesquisa_SP_Inicial();

            // dadosComparaSafra = acess.Pesquisa_SP_Inicial_ComparaSafra(datasetTabelas);
            //Servico_Dados();

            //Producao = datasetTabelas.Tables[0];
            // Producao.TableName = "PRODUTO";
            // if (Producao.Rows.Count == 1)
            // {
            //   DataRow[] dtsetor = Producao.Select();
            //  if ((dtsetor[0].Field<String>("setor")).Trim() == "") { Producao.Rows.Clear(); }
            /// }

            /*EmCurso = datasetTabelas.Tables[1];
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
            */

            Monte(filtroQuadras);
        }

        public void Monte(Int16 filtro)
        {
            /*
            DataSetMensal.BeginInit();
            for (int i = DataSetMensal.Tables.Count - 1; (i > -1); i--)
            {
                for (int iCount = DataSetMensal.Tables[i].ChildRelations.Count - 1; iCount >= 0; iCount--)
                {
                    DataSetMensal.Tables[i].ChildRelations[iCount].ChildTable.Constraints.Remove(DataSetMensal.Tables[i].ChildRelations[iCount].RelationName);
                    //DataSetMensal.Tables[i].ChildRelations.RemoveAt(iCount);
                }
                DataSetMensal.Tables[i].ChildRelations.Clear();
                DataSetMensal.Tables[i].ParentRelations.Clear();
                DataSetMensal.Tables[i].Constraints.Clear();
            }

            DataSetMensal.Relations.Clear();
            DataSetMensal.Tables.Clear();
            DataSetMensal.EndInit();
            */
          /*  DataSetSafra.Tables.Add(Producao.Copy());
            DataSetSafra.Tables.Add(EmCurso.Copy());
            */
            filtroQuadras = filtro;
            
            Monte_Quadra_Soma_Novo();
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            { 
                Monte_Quadra_Mensal(i);
            }
            //Monte_Quadra_soma_Alternativa();
            /*
            if (NaoPegaasPLantas == false)
            {
              
                Monte_TabelasPlantio_Novo();
                ProdutividadeArea();
                ProdutividadePlantas();
            }

            */

        }



        public void Monte_Quadra_Soma_Novo()
        {
            List<int> meses = oPeriodoColecao.ListMeses();
            List<DateTime> mesesDatas = oPeriodoColecao.ListMesesDate();
            
            lst_Qua = new List<ModelProdMensal>();
            lst_Gle = new List<ModelProdMensal>();
            lst_Set = new List<ModelProdMensal>();
            lst_Total = new List<ModelProdMensal>();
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
            var somaquadras = from soma in dadosComparaSafra_mensal.dadosQuadras.Where(a =>

                               Filtros.Contains(a.Filtro))
                              group soma by new { soma.Setor, soma.Qua, soma.Gleba, soma.Filtro, soma.PeriodoN, soma.DataP.Year, soma.DataP.Month } into g
                              select new
                              {
                                  Setor = g.Key.Setor,
                                  Gleba = g.Key.Gleba,
                                  Quadra = g.Key.Qua,
                                  Ano = g.Key.Year,
                                  Mes = g.Key.Month,
                                  Filtro = g.Key.Filtro,
                                  PeriodoN = g.Key.PeriodoN - 1,
                                  TotProd = Math.Round(g.Sum(p => p.Quant_Fr + p.Quant_Pa + p.Quant_Ri), 2, MidpointRounding.AwayFromZero),
                              };


            foreach (var obj in somaquadras.OrderBy(a => a.Quadra))
            {
                //obj.Filtro = filtroQuadras == 0 ?  0 : obj.Filtro;
                Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                ModelProdMensal cacauQuadra = lst_Qua.Where(a => (a.Quadra == obj.Quadra) && (a.Filtro == filtro) && (a.Periodo == obj.PeriodoN)).FirstOrDefault();
                if (cacauQuadra == null)
                {
                    cacauQuadra = new ModelProdMensal(meses.Count);
                    cacauQuadra.Setor = obj.Setor;
                    cacauQuadra.Gleba = obj.Gleba;
                    cacauQuadra.Quadra = obj.Quadra;
                    cacauQuadra.Filtro = filtro;
                    cacauQuadra.Periodo = obj.PeriodoN;
                    cacauQuadra.Ano = obj.Ano.ToString();
                    lst_Qua.Add(cacauQuadra);
                }
                try { cacauQuadra.quantMeses[meses.IndexOf(obj.Mes)].Quant = cacauQuadra.quantMeses[meses.IndexOf(obj.Mes)].Quant + obj.TotProd; }
                catch (Exception) { }
            }
            var somaGlebas = from soma in somaquadras
                             group soma by new { soma.Setor, soma.Gleba,  soma.PeriodoN ,soma.Ano, soma.Mes, soma.Filtro } into g
                             select new
                             {
                                 Setor = g.Key.Setor,
                                 Gleba = g.Key.Gleba,
                                 Ano = g.Key.Ano,
                                 Mes = g.Key.Mes,
                                Filtro = g.Key.Filtro,
                                 PeriodoN = g.Key.PeriodoN,
                                 TotProd = g.Sum(p => p.TotProd),
                             };
           // NAS GLEBAS O FILTRO NÃO DEVE FUNCIONAR
            foreach (var obj in somaGlebas.OrderBy(a => a.Gleba))
            {
                // Glebas
               Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                ModelProdMensal cacauGleba = lst_Gle.Where(a => a.Gleba == obj.Gleba 
                 && (a.Filtro == filtro) 
                && (a.Periodo == obj.PeriodoN) ).FirstOrDefault();
                if (cacauGleba == null)
                {
                    cacauGleba = new ModelProdMensal(meses.Count);
                    cacauGleba.Setor = obj.Setor;
                    cacauGleba.Gleba = obj.Gleba;
                    cacauGleba.Filtro = filtro;
                    cacauGleba.Ano = obj.Ano.ToString();
                    cacauGleba.Periodo = obj.PeriodoN;
                    lst_Gle.Add(cacauGleba);
                }

                try {cacauGleba.quantMeses[meses.IndexOf(obj.Mes)].Quant = cacauGleba.quantMeses[meses.IndexOf(obj.Mes)].Quant + obj.TotProd;}
                catch (Exception)  { }
                
            }

            var somaSetores = from soma in somaquadras
                              group soma by new { soma.Setor, soma.Filtro, soma.PeriodoN , soma.Ano, soma.Mes} into g
                              select new
                              {
                                  Setor = g.Key.Setor,
                                  Filtro = g.Key.Filtro,
                                  PeriodoN = g.Key.PeriodoN,
                                  Ano = g.Key.Ano,
                                  Mes = g.Key.Mes,
                                  TotProd = g.Sum(p => p.TotProd),
                              };
            // Setores
            foreach (var obj in somaSetores.OrderBy(a => a.Setor))
            {
                Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                ModelProdMensal cacauSetor = lst_Set.Where(a => a.Setor == obj.Setor && (a.Filtro == filtro) && (a.Periodo == obj.PeriodoN) ).FirstOrDefault();
                if (cacauSetor == null)
                {
                    cacauSetor = new ModelProdMensal(meses.Count);
                    cacauSetor.Setor = obj.Setor;
                    cacauSetor.Filtro = filtro;
                    cacauSetor.Descricao = acess.DescricaoSetor(obj.Setor);
                    cacauSetor.Ano = obj.Ano.ToString();
                    cacauSetor.Periodo = obj.PeriodoN;
                    lst_Set.Add(cacauSetor);

                }

                try { cacauSetor.quantMeses[meses.IndexOf(obj.Mes)].Quant = cacauSetor.quantMeses[meses.IndexOf(obj.Mes)].Quant + obj.TotProd; }
                catch (Exception) { }
            }

            var somaTotal = from soma in somaSetores
                            group soma by new { soma.Filtro, soma.PeriodoN, soma.Ano, soma.Mes } into g
                            select new
                            {
                                Filtro = g.Key.Filtro,
                                PeriodoN = g.Key.PeriodoN,
                                Ano = g.Key.Ano,
                                Mes = g.Key.Mes,
                                TotProd = g.Sum(p => p.TotProd),
                            };
            // Totais
            foreach (var obj in somaTotal)
            {
                Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                ModelProdMensal cacauSetor = lst_Total.Where(a => (a.Filtro == filtro) && (a.Periodo == obj.PeriodoN) ).FirstOrDefault();
                if (cacauSetor == null)
                {
                    cacauSetor = new ModelProdMensal(meses.Count);
                    cacauSetor.Setor = "99";
                    cacauSetor.Filtro = filtro;
                    cacauSetor.Descricao = "TOTAIS";
                    cacauSetor.Periodo = obj.PeriodoN;
                    cacauSetor.Ano = obj.Ano.ToString();
                    lst_Total.Add(cacauSetor);

                }
                try { cacauSetor.quantMeses[meses.IndexOf(obj.Mes)].Quant = cacauSetor.quantMeses[meses.IndexOf(obj.Mes)].Quant + obj.TotProd; }
                catch (Exception) { }
            }
            if (emCurso)
            {
                var somaEmCurso_ = from soma in dadosComparaSafra_mensal.producaoEmCursos.Where(a =>
                                  Filtros.Contains(a.Filtro))
                                  group soma by new { soma.Setor, soma.Qua, soma.Filtro, soma.DataP.Year, soma.DataP.Month } into g
                                  select new
                                  {
                                      Setor = g.Key.Setor,
                                      Quadra = g.Key.Qua,
                                      Filtro = g.Key.Filtro,
                                      Ano = g.Key.Year,
                                      Mes = g.Key.Month,
                                     
                                      ProdVir = g.Sum(p => p.TotProdVir),
                                      ProdVir_Fino = g.Sum(p => p.TotProdVir_FINO),
                                      ProdVir_Dalton = g.Sum(p => p.TotProdVir_Dalton),
                                      ProdVir_Tipo1 = g.Sum(p => p.TotProdVir_TIPO1),
                                  };
                var somaEmCurso = from soma in somaEmCurso_
                                   group soma by new { soma.Setor, soma.Quadra, soma.Filtro, soma.Ano } into g
                                   select new
                                   {
                                       Setor = g.Key.Setor,
                                       Quadra = g.Key.Quadra,
                                       Filtro = g.Key.Filtro,
                                       Ano = g.Key.Ano,
                                       Mes = g.Max(p=> p.Mes),
                                       ProdVir = g.Sum(p => p.ProdVir),
                                       ProdVir_Fino = g.Sum(p => p.ProdVir_Fino),
                                       ProdVir_Dalton = g.Sum(p => p.ProdVir_Dalton),
                                       ProdVir_Tipo1 = g.Sum(p => p.ProdVir_Tipo1),
                                   };


                // Só POnha EM CURSO PARA O ULTIMO ANO e NO ULtimo MES

                foreach (var obj in somaEmCurso.OrderBy(a => a.Quadra))
                {
                    Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                    ModelProdMensal cacauSetor = lst_Set.Where(a => (a.Setor == obj.Setor) && (a.Filtro == filtro)
                      && (a.Periodo == 0)).FirstOrDefault();
                    if (cacauSetor == null)
                    {
                        cacauSetor = new ModelProdMensal(meses.Count);
                        cacauSetor.Setor = obj.Setor;
                        cacauSetor.Filtro = filtro;
                        cacauSetor.Ano = obj.Ano.ToString();
                        cacauSetor.Periodo = 0;
                        cacauSetor.Descricao = acess.DescricaoSetor(obj.Setor);
                        lst_Set.Add(cacauSetor);

                    }
                    cacauSetor.MesEmCurso = obj.Mes.ToString().PadLeft(2, zero);
                    cacauSetor.ProdVir = cacauSetor.ProdVir + obj.ProdVir;
                    cacauSetor.ProdVir_Fino = cacauSetor.ProdVir_Fino + obj.ProdVir_Fino;
                    cacauSetor.ProdVir_Dalton = cacauSetor.ProdVir_Dalton + obj.ProdVir_Dalton;
                    cacauSetor.ProdVir_Tipo1 = cacauSetor.ProdVir_Tipo1 + obj.ProdVir_Tipo1;

                    ModelProdMensal cacauQuadra = lst_Qua.Where(a => (a.Quadra == obj.Quadra) && (a.Filtro == filtro)
                     && (a.Periodo == 0) // o periodo Atual 
                    ).FirstOrDefault();
                    if (cacauQuadra == null)
                    {
                        cacauQuadra = new ModelProdMensal(meses.Count);
                        cacauQuadra.Setor = obj.Setor;
                        cacauQuadra.Quadra = obj.Quadra;
                        cacauQuadra.Filtro = filtro;
                        cacauQuadra.Periodo = 0;
                        cacauQuadra.Ano = obj.Ano.ToString();
                        lst_Qua.Add(cacauQuadra);

                    }
                    cacauQuadra.MesEmCurso = obj.Mes.ToString().PadLeft(2, zero);
                    cacauQuadra.ProdVir = cacauQuadra.ProdVir + obj.ProdVir;
                    cacauQuadra.ProdVir_Fino = cacauQuadra.ProdVir_Fino + obj.ProdVir_Fino;
                    cacauQuadra.ProdVir_Dalton = cacauQuadra.ProdVir_Dalton + obj.ProdVir_Dalton;
                    cacauQuadra.ProdVir_Tipo1 = cacauQuadra.ProdVir_Tipo1 + obj.ProdVir_Tipo1;


                    ModelProdMensal cacauTotal = lst_Total.Where(a => (a.Filtro == filtro)
                    && (a.Periodo == 0)
                    ).FirstOrDefault();
                    if (cacauTotal == null)
                    {
                        cacauTotal = new ModelProdMensal(meses.Count);
                        cacauTotal.Setor = "99";
                        cacauTotal.Filtro = filtro;
                        cacauTotal.Descricao = "TOTAIS";
                        cacauTotal.Periodo = 0;
                        cacauTotal.Ano = obj.Ano.ToString();
                        lst_Total.Add(cacauTotal);
                    }
                    cacauTotal.MesEmCurso = obj.Mes.ToString().PadLeft(2, zero);
                    cacauTotal.ProdVir = cacauTotal.ProdVir + obj.ProdVir;
                    cacauTotal.ProdVir_Fino = cacauTotal.ProdVir_Fino + obj.ProdVir_Fino;
                    cacauTotal.ProdVir_Dalton = cacauTotal.ProdVir_Dalton + obj.ProdVir_Dalton;
                    cacauTotal.ProdVir_Tipo1 = cacauTotal.ProdVir_Tipo1 + obj.ProdVir_Tipo1;
                }
            }
            var plantas_ = from soma in dadosComparaSafra_mensal.plantiosNovo.Where(a =>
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

            /*
            var plantas_ = from soma in dadosComparaSafra_mensal.plantios.Where(a =>
                             (a.Cultura == "  1") && (!Convert.IsDBNull(a.TotPlantio)))

                           group soma by new { soma.Qua, soma.Cultura, soma.Variedade, soma.Data_plant } into g
                           join cadplanta in dadosComparaSafra_mensal.tipoCulturas on new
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

            var plantasQuadra = from soma in plantas_
                                group soma by new { soma.Quadra } into g
                                select new
                                {
                                    Quadra = g.Key.Quadra,
                                    Novas = g.Sum(p => p.Novas),
                                    Adultas = g.Sum(p => p.Adultas)
                                };
            */

            var area = from soma in dadosComparaSafra_mensal.setorAreas
                       group soma by new { soma.Setor, soma.Quadra, soma.Filtro } into g
                       //join pl in plantasQuadra on  g.FirstOrDefault().Quadra equals pl.Quadra into ps
                      // from pl in ps.DefaultIfEmpty()

                       select new
                       {
                           Setor = g.Key.Setor,
                           Quadra = g.Key.Quadra,
                           Filtro = g.Key.Filtro,
                           TotArea = g.Sum(p => p.TotArea),
                         
                       };

            var periodos = oPeriodoColecao.FrequenciaCount;

            foreach (var obj in area.OrderBy(a => a.Quadra))
            {
                
                var existe = lst_Qua.Where(b => b.Quadra == obj.Quadra).FirstOrDefault();
                if (existe == null) continue;

                for (int periodo = 0; periodo <= periodos; periodo++)
                {
                    double Novas = 0;
                    double Adultas = 0;
                    double Plantas = 0;
                    var objpl = plantas_.Where(a => a.Quadra == obj.Quadra).FirstOrDefault();
                    if (objpl != null)
                    {

                        Plantas = objpl.Novas + objpl.Adultas;
                        Novas = objpl.Novas;
                        Adultas = objpl.Adultas;
                    }
                    Int16 filtro = filtroQuadras == 0 ? (short)0 : obj.Filtro;
                    string gleba = existe.Gleba;
                    ModelProdMensal cacauSetor = lst_Set.Where(a => (a.Setor == obj.Setor) && (a.Filtro == filtro)
                    && (a.Periodo == periodo) ).FirstOrDefault();
                    if (cacauSetor != null)
                    {
                        cacauSetor.Area = cacauSetor.Area + obj.TotArea;
                        cacauSetor.Plantas = cacauSetor.Plantas + Plantas;
                        cacauSetor.Novas = cacauSetor.Novas + Novas;
                        cacauSetor.Adultas = cacauSetor.Adultas + Adultas;
                    }

                    ModelProdMensal cacauGleba = lst_Gle.Where(a => (a.Gleba == gleba) && (a.Filtro == filtro) && (a.Periodo == periodo) ).FirstOrDefault();
                    if (cacauGleba != null)
                    {
                        cacauGleba.Area = cacauGleba.Area + obj.TotArea;
                        cacauGleba.Plantas = cacauGleba.Plantas + Plantas;
                        cacauGleba.Novas = cacauGleba.Novas + Novas;
                        cacauGleba.Adultas = cacauGleba.Adultas + Adultas;
                    }

                    ModelProdMensal cacauQuadra = lst_Qua.Where(a => (a.Quadra == obj.Quadra) && (a.Filtro == filtro)
                    && (a.Periodo == periodo)
                    ).FirstOrDefault();
                    if (cacauQuadra != null)
                    {
                        cacauQuadra.Area = cacauQuadra.Area + obj.TotArea;
                        cacauQuadra.Plantas = cacauQuadra.Plantas + Plantas;
                        cacauQuadra.Novas = cacauQuadra.Novas + Novas;
                        cacauQuadra.Adultas = cacauQuadra.Adultas + Adultas;
                    }


                    ModelProdMensal cacauTotal = lst_Total.Where(a => a.Filtro == filtro && (a.Periodo == periodo)).FirstOrDefault();
                    if (cacauTotal != null)
                    {
                        cacauTotal.Area = cacauTotal.Area + obj.TotArea;
                        cacauTotal.Plantas = cacauTotal.Plantas + Plantas;
                        cacauTotal.Novas = cacauTotal.Novas + Novas;
                        cacauTotal.Adultas = cacauTotal.Adultas + Adultas;
                    }
                }
            }
        }





        public void Monte_Quadra_Mensal(int periodoescolha )
        {
            DataTable Qua_DataTable, Gle_DataTable, Set_DataTable, Total_DataTable;
            Qua_DataTable = TabelaPadraoMensal("Quadra_Mensal"+(periodoescolha+1).ToString());
            
            // prepara as tabelas e as relacoes
            Set_DataTable = Qua_DataTable.Clone();

            Gle_DataTable = Qua_DataTable.Clone();

            Set_DataTable.TableName = "Setor_Mensal" + (periodoescolha+1).ToString();
            Gle_DataTable.TableName = "Gleba_Mensal" + (periodoescolha+1).ToString();


            Set_DataTable.Constraints.Clear();
            Gle_DataTable.Constraints.Clear();

            // prepara a tabela setor removendo os campos desnecessários
            Set_DataTable.Columns["Setor"].AllowDBNull = false;

            if (Set_DataTable.Columns.CanRemove(Set_DataTable.Columns["Gleba"]))
                Set_DataTable.Columns.RemoveAt(Set_DataTable.Columns["Gleba"].Ordinal);

            if (Set_DataTable.Columns.CanRemove(Set_DataTable.Columns["Quadra"]))
                Set_DataTable.Columns.RemoveAt(Set_DataTable.Columns["Quadra"].Ordinal);
                
           
            // Cria a tabela total dos setores
            Total_DataTable = Set_DataTable.Clone();
            Total_DataTable.TableName = "Total_Mensal" + (periodoescolha+1).ToString();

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
            List<int> meses = oPeriodoColecao.ListMeses();

            try
            {


                foreach (var obj in lst_Qua.Where(a => a.Periodo == periodoescolha))
                {

                    odatarow = Qua_DataTable.NewRow();
                    odatarow["Quadra"] = obj.Quadra;
                    odatarow["Gleba"] = obj.Gleba;
                    odatarow["Setor"] = obj.Setor;
                    foreach (var item in obj.quantMeses)
                    {
                        int mes = meses[item.Periodo];
                        odatarow["Quant" + mes.ToString().PadLeft(2, zero)] = item.Quant;
                        odatarow["QuantTotal"] =
                             Convert.ToDouble(odatarow["QuantTotal" ]) + item.Quant;
                        

                    }
                    // producao em curso
                    if (obj.MesEmCurso != null)
                    {
                       odatarow["MesEmCurso"] = obj.MesEmCurso;
                       odatarow["Quant" + obj.MesEmCurso] =
                             Convert.ToDouble(odatarow["Quant" + obj.MesEmCurso]) +
                             obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;
                        odatarow["QuantTotal"] =
                          Convert.ToDouble(odatarow["QuantTotal"]) +
                        obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;

                        odatarow["ProdVir"] = obj.ProdVir;
                        odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                        odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                        odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                    }
                    odatarow["Area"] = obj.Area;
                    odatarow["Plantas"] = obj.Plantas;
                    odatarow["Novas"] = obj.Novas;
                    odatarow["Adultas"] = obj.Adultas;

                    Qua_DataTable.Rows.Add(odatarow);
                }

                foreach (var obj in lst_Gle.Where(a => a.Periodo == periodoescolha))
                {
                    odatarow = Gle_DataTable.NewRow();
                    odatarow["Gleba"] = obj.Gleba;
                    odatarow["Setor"] = obj.Setor;
                    foreach (var item in obj.quantMeses)
                    {
                        int mes = meses[item.Periodo];
                        odatarow["Quant" + mes.ToString().PadLeft(2, zero)] = item.Quant;
                        odatarow["QuantTotal"] =
                             Convert.ToDouble(odatarow["QuantTotal"]) + item.Quant;

                    }
                    // producao em curso
                    if (obj.MesEmCurso != null)
                    {
                        odatarow["MesEmCurso"] = obj.MesEmCurso;
                        odatarow["Quant" + obj.MesEmCurso] =
                         Convert.ToDouble(odatarow["Quant" + obj.MesEmCurso]) +
                         obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;
                        odatarow["ProdVir"] = obj.ProdVir;
                        odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                        odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                        odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                        odatarow["QuantTotal"] =
                         Convert.ToDouble(odatarow["QuantTotal"]) +
                           obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;

                    }
                    odatarow["Area"] = obj.Area;
                    odatarow["Plantas"] = obj.Plantas;
                    odatarow["Novas"] = obj.Novas;
                    odatarow["Adultas"] = obj.Adultas;

                    Gle_DataTable.Rows.Add(odatarow);
                }

                foreach (var obj in lst_Set.Where(a => a.Periodo == periodoescolha))
                {
                    odatarow = Set_DataTable.NewRow();
                    odatarow["DESCRICAO"] = obj.Descricao;
                    odatarow["Setor"] = obj.Setor;
                    foreach (var item in obj.quantMeses)
                    {
                        int mes = meses[item.Periodo];
                        odatarow["Quant" + mes.ToString().PadLeft(2, zero)] = item.Quant;
                        odatarow["QuantTotal"] =
                             Convert.ToDouble(odatarow["QuantTotal"]) + item.Quant;


                    }
                    // producao em curso

                    if (obj.MesEmCurso != null)
                    {
                        odatarow["MesEmCurso"] = obj.MesEmCurso;
                        odatarow["Quant" + obj.MesEmCurso] =
                         Convert.ToDouble(odatarow["Quant" + obj.MesEmCurso]) +
                         obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;
                        odatarow["ProdVir"] = obj.ProdVir;
                        odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                        odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                        odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                        odatarow["QuantTotal"] =
                         Convert.ToDouble(odatarow["QuantTotal"]) +
                           obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;
                    }
                    odatarow["Area"] = obj.Area;
                    odatarow["Plantas"] = obj.Plantas;
                    odatarow["Novas"] = obj.Novas;
                    odatarow["Adultas"] = obj.Adultas;

                    Set_DataTable.Rows.Add(odatarow);
                }
                foreach (var obj in lst_Total.Where(a => a.Periodo == periodoescolha))
                {
                    odatarow = Total_DataTable.NewRow();
                    odatarow["DESCRICAO"] = obj.Descricao;
                    odatarow["Setor"] = obj.Setor;
                    foreach (var item in obj.quantMeses)
                    {
                        int mes = meses[item.Periodo];
                        odatarow["Quant" + mes.ToString().PadLeft(2, zero)] = item.Quant;
                        odatarow["QuantTotal"] =
                             Convert.ToDouble(odatarow["QuantTotal"]) + item.Quant;

                    }
                    // producao em curso
                    if (obj.MesEmCurso != null)
                    {
                        odatarow["MesEmCurso"] = obj.MesEmCurso;
                        odatarow["Quant" + obj.MesEmCurso] =
                         Convert.ToDouble(odatarow["Quant" + obj.MesEmCurso]) +
                         obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;
                        odatarow["ProdVir"] = obj.ProdVir;
                        odatarow["ProdVir_Fino"] = obj.ProdVir_Fino;
                        odatarow["ProdVir_Dalton"] = obj.ProdVir_Dalton;
                        odatarow["ProdVir_Tipo1"] = obj.ProdVir_Tipo1;
                        odatarow["QuantTotal"] =
                         Convert.ToDouble(odatarow["QuantTotal"]) +
                           obj.ProdVir + obj.ProdVir_Fino + obj.ProdVir_Dalton + obj.ProdVir_Tipo1;
                    }
                    odatarow["Area"] = obj.Area;
                    odatarow["Plantas"] = obj.Plantas;
                    odatarow["Novas"] = obj.Novas;
                    odatarow["Adultas"] = obj.Adultas;

                    Total_DataTable.Rows.Add(odatarow);
                }
            }
            catch (Exception e)
            {
                throw;

            }
            DataSetMensal.Tables.Add(Qua_DataTable);
            DataSetMensal.Tables.Add(Set_DataTable);
            DataSetMensal.Tables.Add(Gle_DataTable);
            DataSetMensal.Tables.Add(Total_DataTable);

        }




        // TAbelaPadrao



        private DataTable TabelaPadraoMensal(string oTableName)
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
            myDataColumn.DataType = System.Type.GetType("System.String");//System.Type.GetType("System.Double");
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.MaxLength = 2;
            myDataColumn.ColumnName = "MesEmCurso";
            myDataColumn.ReadOnly = false;
            myDataColumn.AllowDBNull = true;
            myDataColumn.DefaultValue = "";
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
            List<int> meses = oPeriodoColecao.ListMeses();
            foreach( var mes in meses)
            {    myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Single");
                myDataColumn.ColumnName = "Quant" + mes.ToString().PadLeft(2,zero);
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataTable.Columns.Add(myDataColumn);

            }
            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "QuantTotal";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);

            foreach (var mes in meses)
            {
                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Single");
                myDataColumn.ColumnName = "Produtiv" + mes.ToString().PadLeft(2, zero);
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataTable.Columns.Add(myDataColumn);

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Single");
                myDataColumn.ColumnName = "ProdPlant" + mes.ToString().PadLeft(2, zero);
                myDataColumn.DefaultValue = 0;
                myDataColumn.ReadOnly = false;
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
        }
    }
}
