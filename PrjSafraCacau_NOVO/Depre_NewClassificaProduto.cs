using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace PrjSafraCacau1
{
    class Depre_NewClassificaProduto
    {
        private DataTable Segue;
        private DataTable Producao;
        private DataTable TipoProd;
        private IEnumerable<IGrouping<object,DataRow>> queryNestedGroups;
        public DataSet DataSet1;
        public SafraEstatisticaSql.PeriodosEnum oper;
        public SafraEstatisticaSql.PeriodoInfo operiodo;
        public System.ComponentModel.BackgroundWorker worker;
        private DataTable SetorSegue_DataTable;
        public SafraEstatisticaSql.AcessoDados acess;
        public bool resumido;
        public DataSet Monte_Quadra_Segue()
        {
            resumido = false;
            DataSet DataSetClass = new DataSet();
            try
            {
                //    if (worker != null)
                //      worker.ReportProgress(Convert.ToInt32(1));

                Segue = DataSet1.Tables["SEGUE"].Copy();
                Producao = DataSet1.Tables["PRODUTO"].Copy();
                TipoProd = acess.PegTipoProd().Copy();

                int[] tiposFora = { 21, 61, 62, 5, 3, 22, 23, 25, 24 };

               queryNestedGroups =
               from tpproduto in TipoProd.AsEnumerable().Where(sa => (!tiposFora.Contains(sa.Field<Int32>("COD"))))
               group tpproduto by tpproduto["COD"];



                // DataTable AgrupaSegue_DataTable;
                // AgrupaSegue_DataTable = NovaTabelaSegue("QuadraSegue_Agrupadas");
                // DataTable QuaSegue_DataTable;//              AgrupaSegue_DataTable.Clone();

                var setor_distinto = from s in Producao.Select("", "Setor").AsEnumerable()
                                        group s by new
                                        {
                                            Setor = s.Field<string>("Setor"),
                                        }
                                        into g
                                        orderby  g.Key.Setor
                                        select new
                                        {
                                            Setor = g.Key.Setor,
                                           

                                        };


                var producao_agrupada = from s in Producao.Select("", "Setor, PeriodoN").AsEnumerable()
                                        group s by new
                                        {
                                            Setor = s.Field<string>("Setor"),
                                            PeriodoN = s.Field<Int32>("PeriodoN")
                                        }
                                         into g
                                        orderby g.Key.Setor, g.Key.PeriodoN
                                        select new
                                        {
                                            Setor = g.Key.Setor,
                                            // Safra = g.Key.Safra,
                                            // Lote = g.Key.Lote,
                                            PeriodoN = g.Key.PeriodoN,
                                            TotalSegue = g.Sum(s => s.Field<Decimal>("Quant_FR") +
                                               s.Field<Decimal>("Quant_PA") + s.Field<Decimal>("Quant_RI"))

                                        };

                // Começa a pesquisar a tabela produção agrupando os valores por setor/safra/lote para
                // verificar se os totais são coerentes com o do SEGUE

                var setor_agrupado = from s in Producao.Select("", "Setor,PeriodoN").AsEnumerable()
                                     group s by new
                                     {
                                         Setor = s.Field<string>("Setor"),
                                         // Safra = s.Field<string>("Safra"),
                                         // Lote = s.Field<string>("Lote"),
                                         // TipoProd = s.Field<Int32>("TipoProd"),
                                         PeriodoN = s.Field<int>("PeriodoN")
                                     }
                                  into g
                                     orderby g.Key.Setor //, g.Key.Safra, g.Key.Lote
                                     select new
                                     {
                                         Setor = g.Key.Setor,
                                         // Safra = g.Key.Safra,
                                         // Lote = g.Key.Lote,
                                         PeriodoN = g.Key.PeriodoN,
                                         // TipoProd = g.Key.TipoProd,
                                         TotProd = g.Sum(s => s.Field<Decimal>("Quant_Fr") + s.Field<Decimal>("Quant_Ri") + s.Field<Decimal>("Quant_PA")),
                                         Bulk_kg = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             return
                                              ((tipo == 0) || (tipo == 21) || (tipo == 61) || (tipo == 62)) ? s.Field<Decimal>("Quant_Fr") - s.Field<Decimal>("PO") : 0;

                                         }),
                                         //SUM(iif((tipoprod = 1)or(tipoprod=11),((desaprove+peq) -(quant_Pa+quant_ri)),0)) as bulk_fino,
                                         Bulk_Fino = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             if ((tipo != 1) && (tipo != 11)) { return 0; }
                                             Decimal returned =
                                              ((tipo == 1) || (tipo == 11)) ? (s.Field<Decimal>("desaprove") + s.Field<Decimal>("peq")) -
                                              (s.Field<Decimal>("quant_PA") + s.Field<Decimal>("QUANT_RI")) : 0;
                                             return returned;
                                         }),
                                         // SUM(iif((tipoprod = 1)or(tipoprod = 11), MOFO, 0)) as bulk_mofo,
                                         Bulk_Mofo = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             if ((tipo != 1) && (tipo != 11)) { return 0; }
                                             return
                                              ((tipo == 1) || (tipo == 11)) ? s.Field<Decimal>("mofo") : 0;
                                         }),
                                         // SUM(iif((tipoprod = 1), (bom - mofo), 0)) as fino
                                         Fino = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             return
                                              (tipo == 1) ? s.Field<Decimal>("bom") - s.Field<Decimal>("mofo") : 0;
                                         }),

                                         //SUM(iif((tipoprod = 1),iif((bom+peq+po) =0 ,aprove, iif(((bom+peq+po) < aprove ) and aprove > 0,
                                         //(aprove - (bom+peq+po)),0 )),0 ) ) 
                                         //as fino_catar,
                                         Fino_catar = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             if (tipo != 1) { return 0; }
                                             decimal bom = s.Field<Decimal>("bom");
                                             decimal pequeno = s.Field<Decimal>("peq");
                                             decimal aprove = s.Field<Decimal>("aprove");
                                             decimal desaprove = s.Field<Decimal>("desaprove");
                                             decimal po = s.Field<Decimal>("po");
                                             return
                                              ((bom + pequeno + po) == 0) ? aprove :
                                                   ((((bom + pequeno + po) < aprove) && (aprove > 0)) ? (aprove - (bom + pequeno + po)) : 0);
                                         }),
                                         //SUM(iif((tipoprod = 1) or (tipoprod = 11), po ,0 )) as po,
                                         Po = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             return
                                              (tipo == 1) | (tipo == 11) ? s.Field<Decimal>("PO") : 0;
                                         }),
                                         PO_BULK = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             return
                                              ((tipo == 0) || (tipo == 21) || (tipo == 61) || (tipo == 62)) ? s.Field<Decimal>("PO") : 0;

                                         }),

                                         Dalton = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             if (tipo != 11) { return 0; }
                                             return
                                              (tipo == 11) ? s.Field<Decimal>("bom") - s.Field<Decimal>("mofo") : 0;
                                         }),
                                         Dalton_catar = g.Sum(s =>
                                         {
                                             Int32 tipo = s.Field<Int32>("tipoProd");
                                             if (tipo != 11) { return 0; }
                                             decimal bom = s.Field<Decimal>("bom");
                                             decimal pequeno = s.Field<Decimal>("peq");
                                             decimal aprove = s.Field<Decimal>("aprove");
                                             decimal desaprove = s.Field<Decimal>("desaprove");
                                             decimal po = s.Field<Decimal>("po");
                                             return
                                              ((bom + pequeno + po) == 0) ? aprove :
                                                   ((((bom + pequeno + po) < aprove) && (aprove > 0)) ? (aprove - (bom + pequeno + po)) : 0);

                                         })


                                         /*TotProd2 = op > 1 ? g.Sum(s => s.Field<Decimal>("TotProd2")) : 0,
                                         TotProd3 = op > 2 ? g.Sum(s => s.Field<Decimal>("TotProd3")) : 0*/

                                     };





                SetorSegue_DataTable = SetorTabelaSegue("SetorSegue1");

                try
                {
                    DataColumn[] PKAgrupaSetor = { SetorSegue_DataTable.Columns["Setor"] };
                    SetorSegue_DataTable.PrimaryKey = PKAgrupaSetor;
                    DataRow orowtotal = SetorSegue_DataTable.NewRow();
                    orowtotal.BeginEdit();
                    orowtotal["Descricao"] = "TOTAIS ";
                    orowtotal["Setor"] = "99";
                    
                    orowtotal.EndEdit();

                    foreach (var setorDistinto in setor_distinto)
                    {
                        DataRow novosegue = SetorSegue_DataTable.NewRow();
                        novosegue.BeginEdit();
                        novosegue["SETOR"] = setorDistinto.Setor;
                        novosegue["DESCRICAO"] = acess.DescricaoSetor(setorDistinto.Setor);

                        foreach (var segue in producao_agrupada.Where(a => a.Setor == setorDistinto.Setor) )
                        {
                            if (segue.TotalSegue == 0) continue;
                            Decimal resto = segue.TotalSegue;
                            Decimal perc = 1;
                            int maiortipo = -1;
                            Decimal maiorperc = -1;
                            
                            novosegue["TOTAL" + segue.PeriodoN.ToString().Trim()] = segue.TotalSegue;
                            novosegue["PERIODO"] = Convert.ToInt16(segue.PeriodoN);
                            

                            foreach (var orow in setor_agrupado.Where(a => (a.Setor == segue.Setor)
                                      && (a.PeriodoN == segue.PeriodoN)).OrderBy(z => z.Setor))
                            {

                                try
                                {
                                    if (worker != null)
                                    {
                                        if ((worker.CancellationPending == true))
                                        {
                                            return DataSetClass;

                                        }
                                    }
                                    int tipoSegue = -1;
                                    int periodo = orow.PeriodoN;
                                    /*
0   BULK Bulk_kg // 21  VASSOURA ,  61  FAPESB ,    62  FAPESB / DESC , 5  BK_FN_ARMZ,
1   FINO 
11  DALTON 
2   BULK_FN   // 3 Bulk_Fino_peq , 22  BULK_DLT , 23 BK_DLT_PEQ, 25 BK_DLT_ARMZ 
4   PO_FN   //24 PO_DALTON
10  FINO_CATAR // 20  DALTON_CATAR
33  PO_BULK */

                                    if (orow.Bulk_kg != 0)
                                    {
                                        tipoSegue = 0;
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString().Trim()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString().Trim()]) + orow.Bulk_kg;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString().Trim()]) + orow.Bulk_kg;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] = 
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) +
                                            orow.Bulk_kg;

                                    }
                                    if (orow.PO_BULK != 0)
                                    {
                                        tipoSegue = 33;
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.PO_BULK;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.PO_BULK;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] = 
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.PO_BULK;


                                    }
                                    if (orow.Fino != 0)
                                    {
                                        tipoSegue = 1;
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Fino;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Fino;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Fino;

                                    }
                                    
                                    if (orow.Dalton != 0)
                                    {
                                        tipoSegue = 11;
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Dalton;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                           Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Dalton;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Dalton;
                                    }
                                    if (orow.Dalton_catar != 0)
                                    {
                                        if (resumido) { tipoSegue = 11; }
                                        else { tipoSegue = 20; }
                                        
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Dalton_catar;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                           Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Dalton_catar;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Dalton_catar;
                                    }
                                    if (orow.Fino_catar != 0)
                                    {
                                        if (resumido) { tipoSegue = 1; }
                                        else { tipoSegue = 10; }
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Fino_catar;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Fino_catar;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Fino_catar;
                                    }

                                    if (orow.Bulk_Fino != 0)
                                    {
                                        //  tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                        tipoSegue = 2;
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Bulk_Fino;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                           Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Bulk_Fino;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Bulk_Fino;
                                    }

                                    if (orow.Po != 0)
                                    {
                                        // 4   PO_FN Po              // tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                        tipoSegue = 4;
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Po;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                         Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Po;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Po;
                                    }

                                    if (orow.Bulk_Mofo != 0)
                                    {
                                        // 4   PO_FN Po              // tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                        tipoSegue = 2;
                                        novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                            Convert.ToDecimal(novosegue["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Bulk_Mofo;
                                        orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()] =
                                           Convert.ToDecimal(orowtotal["QUANT" + periodo.ToString() + "_Tp" + tipoSegue.ToString()]) + orow.Bulk_Mofo;
                                        orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                            Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Bulk_Mofo;
                                    }


                                }
                                catch (Exception Ex)
                                {
                                    Console.WriteLine(Ex.Message.ToString());
                                }
                            }
                            novosegue.EndEdit();

                           

                        }
                        SetorSegue_DataTable.Rows.Add(novosegue);


                    }
                    SetorSegue_DataTable.Rows.Add(orowtotal);

                }
                catch { }
                if (SetorSegue_DataTable != null)
                {

                    // depois de pegar os dados, retira da tabela as colunas que estão com os dados vazios 

                    for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
                    {
                        int periodo = (i + 1);
                        int tipos = queryNestedGroups.Count();
                        foreach (var otipo in queryNestedGroups)
                        {
                            int ti = Convert.ToInt32(otipo.Key);
                            string ColumnName = "Quant" + periodo.ToString() + "_Tp" + (ti).ToString().Trim();
                            Decimal soma = -1;
                            try
                            {
                                soma = Math.Round(SetorSegue_DataTable.AsEnumerable().Sum(dr => dr.Field<Decimal>(ColumnName)));
                            }
                            catch (Exception Ex) { }
                            if (soma == 0)
                            {
                                DataColumn myDataColumn;
                                if (SetorSegue_DataTable.Columns.Contains(ColumnName))
                                {
                                    myDataColumn = SetorSegue_DataTable.Columns[ColumnName];
                                    if (SetorSegue_DataTable.Columns.CanRemove(myDataColumn))
                                    {
                                        SetorSegue_DataTable.Columns.Remove(myDataColumn);
                                    }
                                }
                               // DataColumn myDataColumn = SetorSegue_DataTable.Columns.Contains(ColumnName)
                                
                            }

                        }
                    }



                    SetorSegue_DataTable.TableName = "SetorSegue1";
                    DataSetClass.Tables.Add(SetorSegue_DataTable);
                }
            }
            catch
            {
            }
            return DataSetClass;
        }


        private DataTable SetorTabelaSegue(string oTableName)
        {
            DataTable myDataTable = new DataTable(oTableName);
            DataColumn myDataColumn;


            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "Setor";
            myDataColumn.MaxLength = 2;
            myDataColumn.ReadOnly = false;

            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "Descricao";
            myDataColumn.MaxLength = 35;
            myDataColumn.ReadOnly = false;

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
          /*  int[] tiposFora = { 21, 61, 62, 5, 3, 22, 23, 25, 24  };

            var queryNestedGroups =
           from tpproduto in TipoProd.AsEnumerable().Where(sa => (!tiposFora.Contains(sa.Field<Int32>("COD"))))
           group tpproduto by tpproduto["COD"];
           */
            // from segue in Segue.AsEnumerable()
            // group tpproduto by tpproduto["COD"];// into novogrupo
            //select novogrupo;
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                int periodo = (i + 1);
                int tipos = queryNestedGroups.Count();

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Decimal");
                myDataColumn.ColumnName = "Total" + periodo.ToString();//
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataColumn.AllowDBNull = true;
                myDataTable.Columns.Add(myDataColumn);

                foreach (var otipo in queryNestedGroups)
                {
                    int ti = Convert.ToInt32(otipo.Key);
                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = System.Type.GetType("System.Decimal");
                    myDataColumn.ColumnName = "Quant" + periodo.ToString() + "_Tp" + (ti).ToString().Trim();
                    myDataColumn.ReadOnly = false;
                    myDataColumn.DefaultValue = 0;
                    myDataTable.Columns.Add(myDataColumn);
                }

                foreach (var otipo in queryNestedGroups)
                {
                    int ti = Convert.ToInt32(otipo.Key);
                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = System.Type.GetType("System.Decimal");
                    myDataColumn.ColumnName = "Perc" + periodo.ToString() + "_Tp" + (ti).ToString().Trim();
                    myDataColumn.ReadOnly = false;
                    myDataColumn.DefaultValue = 0;
                    myDataTable.Columns.Add(myDataColumn);
                }
            }

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Int16");
            myDataColumn.ColumnName = "Periodo";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataTable.Columns.Add(myDataColumn);


            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Decimal");
            myDataColumn.ColumnName = "QuantNovo";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);



            return myDataTable;


        }

        private DataTable QuadraTabelaSegue(string oTableName)
        {
            DataTable myDataTable = new DataTable(oTableName);
            DataColumn myDataColumn;


            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "Setor";
            myDataColumn.MaxLength = 2;
            myDataColumn.ReadOnly = false;

            myDataTable.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.String");
            myDataColumn.ColumnName = "Descricao";
            myDataColumn.MaxLength = 35;
            myDataColumn.ReadOnly = false;

            myDataTable.Columns.Add(myDataColumn);


            /* myDataColumn = new DataColumn();
             myDataColumn.DataType = System.Type.GetType("System.String");
             myDataColumn.ColumnName = "Safra";
             myDataColumn.MaxLength = 4;
             myDataColumn.ReadOnly = false;

             myDataTable.Columns.Add(myDataColumn);

             myDataColumn = new DataColumn();
             myDataColumn.DataType = System.Type.GetType("System.String");
             myDataColumn.ColumnName = "Lote";
             myDataColumn.MaxLength = 3;
             myDataColumn.ReadOnly = false;

             myDataTable.Columns.Add(myDataColumn);
             */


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
           // int[] tiposFora = { 21, 61, 62, 5, 3, 22, 23, 25, 24 };

           /* var queryNestedGroups =
          from tpproduto in TipoProd.AsEnumerable().Where(sa => (!tiposFora.Contains(sa.Field<Int32>("COD")))) 
          group tpproduto by tpproduto["COD"];
         
         /*  var queryNestedGroups =
            from produto in Producao.AsEnumerable().Where(sa => (!tiposFora.Contains(sa.Field<Int32>("tipoProd"))))
                // from segue in Segue.AsEnumerable()
            group produto by produto["tipoProd"];// into novogrupo

/*            var queryNestedGroups =
           from segue in Segue.AsEnumerable().Where(sa => (!tiposFora.Contains(sa.Field<Int32>("tipoProd"))))
            group segue by segue["tipoProd"];// into novogrupo
            */
            //

            //select novogrupo;
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                int periodo = (i + 1);
                int tipos = queryNestedGroups.Count();

                myDataColumn = new DataColumn();
                myDataColumn.DataType = System.Type.GetType("System.Single");
                myDataColumn.ColumnName = "Total" + periodo.ToString();//
                myDataColumn.ReadOnly = false;
                myDataColumn.DefaultValue = 0;
                myDataColumn.AllowDBNull = true;
                myDataTable.Columns.Add(myDataColumn);

                foreach (var otipo in queryNestedGroups)
                {
                    int ti = Convert.ToInt32(otipo.Key);
                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = System.Type.GetType("System.Single");
                    myDataColumn.ColumnName = "Quant" + periodo.ToString() + "_Tp" + (ti).ToString().Trim();
                    myDataColumn.ReadOnly = false;
                    myDataColumn.DefaultValue = 0;
                    myDataTable.Columns.Add(myDataColumn);
                }

                foreach (var otipo in queryNestedGroups)
                {
                    int ti = Convert.ToInt32(otipo.Key);
                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = System.Type.GetType("System.Single");
                    myDataColumn.ColumnName = "Perc" + periodo.ToString() + "_Tp" + (ti).ToString().Trim();
                    myDataColumn.ReadOnly = false;
                    myDataColumn.DefaultValue = 0;
                    myDataTable.Columns.Add(myDataColumn);
                }
            }

            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Int16");
            myDataColumn.ColumnName = "Periodo";
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataTable.Columns.Add(myDataColumn);


            myDataColumn = new DataColumn();
            myDataColumn.DataType = System.Type.GetType("System.Single");
            myDataColumn.ColumnName = "QuantNovo";//+ convert.tostring(i+1);
            myDataColumn.ReadOnly = false;
            myDataColumn.DefaultValue = 0;
            myDataColumn.AllowDBNull = true;
            myDataTable.Columns.Add(myDataColumn);



            return myDataTable;


        }



    }
}

/*
0   BULK Bulk_kg // 21  VASSOURA ,  61  FAPESB ,    62  FAPESB / DESC , 5  BK_FN_ARMZ,
1   FINO 
11  DALTON 
2   BULK_FN   // 3 Bulk_Fino_peq , 22  BULK_DLT , 23 BK_DLT_PEQ, 25 BK_DLT_ARMZ 
4   PO_FN   //24 PO_DALTON
10  FINO_CATAR // 20  DALTON_CATAR
33  PO_BULK */
/* 
 * 
 * 
 *             0   BULK Bulk_kg

               1   FINO Fino
             10  FINO_CATAR Fino_Catar
             2   BULK_FN Bulk_Fino
             3   BK_FN_PEQ Bulk_Fino
             4   PO_FN Po
             21  VASSOURA Bulk_kg
             61  FAPESB Bulk_kg
             62  FAPESB / DESC   Bulk_kg
             11  DALTON Dalton
             20  DALTON_CATAR Dalton_Catar
             22  BULK_DLT Bulk_Fino
             23 BK_DLT_PEQ Bulk_Fino
             24 PO_DALTON Po
             5  BK_FN_ARMZ Bulk_Mofo
             25 BK_DLT_ARMZ Bulk_Mofo
             33 PO_BULK PO_BULK
             */

/*    novosegue["PERC_TP" + tipo.ToString()] = Convert.ToDecimal(novosegue["PERC_TP" + tipo.ToString()]) +
        (Convert.ToDecimal(orow["QUANT"]) / segue.TotalSegue);
    if (Convert.ToDecimal(novosegue["PERC_TP" + tipo.ToString()]) > maiorperc)
    {
        maiorperc = Convert.ToDecimal(novosegue["PERC_TP" + tipo.ToString()]);
        maiortipo = tipo;
    }
    resto = resto - Convert.ToDecimal(orow["QUANT"]);

    perc = perc - (Convert.ToDecimal(orow["QUANT"]) / segue.TotalSegue);

}
if (perc != 0)
{
    novosegue["QUANT_TP" + maiortipo.ToString()] = Convert.ToDecimal(novosegue["QUANT_TP" + maiortipo.ToString()]) + resto;
    novosegue["PERC_TP" + maiortipo.ToString()] = Convert.ToDecimal(novosegue["PERC_TP" + maiortipo.ToString()]) + perc;
}*/




/*                DataColumn[] PKAgrupa = { AgrupaSegue_DataTable.Columns["Setor"], AgrupaSegue_DataTable.Columns["Safra"], AgrupaSegue_DataTable.Columns["Lote"] };
                AgrupaSegue_DataTable.PrimaryKey = PKAgrupa;


                int op = Convert.ToInt16(oper) + 1;



               var queryNestedGroups =
              from segue in Segue.AsEnumerable()
              group segue by segue["TIPOPROD"];// into novogrupo

                object[] encontreobjs = new object[1];
                foreach (var setor in producao_agrupada)
                {
                    encontreobjs[0] = setor.Setor;
                    //encontreobjs[1] = setor.Safra;
                    //encontreobjs[2] = setor.Lote;
                    DataRow orowsegue = AgrupaSegue_DataTable.Rows.Find(encontreobjs);
                    // necessariamnete tem que corresponder
                    if (orowsegue == null)
                    { continue; }
                    // compara valores do total
                    Single valor = Convert.ToSingle(setor.TotalSegue);
                    if (valor == Convert.ToSingle(orowsegue["Total"]))
                    {
                        Int16 maiortipo = -1;
                        Single maiorperc = -1;
                        Dictionary<Int16, Single> percent_tipos = new Dictionary<short, float>();
                        foreach (var otipo in queryNestedGroups)
                        {
                            Int16 ti = Convert.ToInt16(otipo.Key);
                            if (Convert.ToSingle(orowsegue["Perc_Tp" + (ti).ToString().Trim()]) > 0)
                            {
                                percent_tipos.Add(ti, Convert.ToSingle(orowsegue["Perc_Tp" + (ti).ToString().Trim()]));
                                if (Convert.ToSingle(orowsegue["Perc_Tp" + (ti).ToString().Trim()]) > maiorperc)
                                {
                                    maiorperc = Convert.ToSingle(orowsegue["Perc_Tp" + (ti).ToString().Trim()]);
                                    maiortipo = ti;
                                }
                            }
                        }

                        //checado o valor começe a lancar as quadras com a informação do tipo de cacau
                        foreach (DataRow orowprod in Producao.Select("setor = '" + setor.Setor + "' AND " + "safra = '" + setor.Safra + "' AND "
                                                       + "lote= '" + setor.Lote + "'", "QUA"))
                        {
                            Single resto = Convert.ToSingle(orowprod["QUANT_FR"]) + Convert.ToSingle(orowprod["QUANT_RI"]) + Convert.ToSingle(orowprod["QUANT_PA"]); 
                            DataRow quasegue = QuaSegue_DataTable.NewRow();
                            quasegue.BeginEdit();
                            quasegue["SETOR"] = orowprod["SETOR"];
                            quasegue["SAFRA"] = orowprod["SAFRA"];
                            quasegue["LOTE"] = orowprod["LOTE"];
                            quasegue["QUADRA"] = orowprod["QUA"];
                            quasegue["PERIODO"] = Convert.ToInt16(orowsegue["Periodo"]);
                            //quasegue["TOTAL"] = Convert.ToSingle(orowprod["TOTPROD" + Convert.ToInt32(orowsegue["Periodo"]).ToString()]);
                            quasegue["TOTAL"] = Convert.ToSingle(orowprod["QUANT_FR"]) + Convert.ToSingle(orowprod["QUANT_RI"]) + Convert.ToSingle(orowprod["QUANT_PA"]);
                            foreach (var operc in percent_tipos)
                            {

                                quasegue["Quant_Tp" + (operc.Key).ToString().Trim()] =
                                    Math.Round((Convert.ToSingle(quasegue["TOTAL"]) * operc.Value), 2);
                                quasegue["Perc_Tp" + (operc.Key).ToString().Trim()] = operc.Value;
                                resto = resto - Convert.ToSingle(quasegue["Quant_Tp" + (operc.Key).ToString().Trim()]);
                            }

                            // if (resto != 0)
                               //  quasegue["Quant_Tp" + (maiortipo).ToString().Trim()] = Convert.ToSingle(quasegue["Quant_Tp" + (maiortipo).ToString().Trim()]) + resto;
                            quasegue.EndEdit();
                            QuaSegue_DataTable.Rows.Add(quasegue);
                        }
                    }
                }






                SetorSegue_DataTable = SetorTabelaSegue("SetorSegue");

                try
                {
                    DataColumn[] PKAgrupaSetor = { SetorSegue_DataTable.Columns["Setor"] };
                    SetorSegue_DataTable.PrimaryKey = PKAgrupaSetor
                    DataRow orowtotal = SetorSegue_DataTable.NewRow();
                    orowtotal.BeginEdit();
                    orowtotal["Descricao"] = "TOTAIS ";
                    orowtotal["Setor"] = "99";
                    orowtotal.EndEdit();

                    //encontreobjs = new object[2];
                    foreach (var tipo in queryNestedGroups)
                    {
                        int ti = Convert.ToInt32(tipo.Key);
                        string otipo = "Quant_Tp" + (ti).ToString().Trim();
                        var somaperiodo_Tipo = from s in QuaSegue_DataTable.Select("", "Setor").AsEnumerable()
                                               group s by new
                                               {
                                                   Setor = s.Field<string>("Setor"),
                                                   Periodo = s.Field<Int16>("PERIODO")
                                               }
                                                   into g
                                               orderby g.Key.Setor
                                               select new
                                               {
                                                   Setor = g.Key.Setor,
                                                   Periodo = g.Key.Periodo,
                                                   TotalTipo = g.Sum(s => s.Field<Single>(otipo))

                                               };
                        foreach (var somasetor in somaperiodo_Tipo)
                        {
                            if (somasetor.TotalTipo == 0) continue;
                            DataRow orow = SetorSegue_DataTable.Rows.Find(somasetor.Setor);

                            if (worker != null)
                            {
                                if ((worker.CancellationPending == true))
                                {
                                    return DataSetClass;

                                }
                            }

                            if (orow == null)
                            {
                                orow = SetorSegue_DataTable.NewRow();
                                orow.BeginEdit();
                                orow["Descricao"] = acess.DescricaoSetor(somasetor.Setor);
                                orow["Setor"] = somasetor.Setor;
                                orow.EndEdit();
                                SetorSegue_DataTable.Rows.Add(orow);
                            }
                            string periodo_tipo = "Quant" + somasetor.Periodo.ToString().Trim() + "_Tp" + (ti).ToString().Trim();
                            string periodo = "total" + somasetor.Periodo.ToString().Trim();
                            orow.BeginEdit();
                            orow[periodo_tipo] = Convert.ToSingle(orow[periodo_tipo]) + Convert.ToSingle(somasetor.TotalTipo);
                            orow[periodo] = Convert.ToSingle(orow[periodo]) + Convert.ToSingle(somasetor.TotalTipo);
                            orow.EndEdit();
                            orowtotal.BeginEdit();
                            orowtotal[periodo_tipo] = Convert.ToSingle(orowtotal[periodo_tipo]) + Convert.ToSingle(somasetor.TotalTipo);
                            orowtotal[periodo] = Convert.ToSingle(orowtotal[periodo]) + Convert.ToSingle(somasetor.TotalTipo);
                            orowtotal.EndEdit();
                        }
                    }
                    if (SetorSegue_DataTable.Rows.Count > 0)
                        SetorSegue_DataTable.Rows.Add(orowtotal);
                    foreach (DataRow orow in SetorSegue_DataTable.Rows)
                    {
                        orow.BeginEdit();
                        for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
                        {
                            int periodo = (i + 1);
                            string strperiodo = "total" + periodo.ToString().Trim();
                            Single total = Convert.ToSingle(orow[strperiodo]);
                            string maiorquant = "";
                            Single quantmaior = -1;
                            Single resto = 100;
                            if (total > 0)
                            {
                                foreach (var otipo in queryNestedGroups)
                                {
                                    int ti = Convert.ToInt32(otipo.Key);
                                    string campoperc = "Perc" + periodo.ToString() + "_Tp" + (ti).ToString().Trim();
                                    string campoquant = "Quant" + periodo.ToString() + "_Tp" + (ti).ToString().Trim();
                                    if (!(Convert.ToSingle(orow[campoquant]) > 0)) continue;
                                    orow[campoperc] = Math.Round(((Convert.ToSingle(orow[campoquant]) / total) * 100), 2);
                                    if (Convert.ToSingle(orow[campoperc]) > quantmaior)
                                    {
                                        quantmaior = Convert.ToSingle(orow[campoperc]);
                                        maiorquant = campoperc;
                                    }
                                    resto = resto - Convert.ToSingle(orow[campoperc]);
                                }
                                if ((resto != 0) && (maiorquant != ""))
                                    orow[maiorquant] = Convert.ToSingle(orow[maiorquant]) + resto;
                            }
                        }

                        orow.EndEdit();
                    }

                }


                catch
                {
  }*/

/* private DataTable NovaTabelaSegue(string oTableName)
 {
     DataTable myDataTable = new DataTable(oTableName);
     DataColumn myDataColumn;


     myDataColumn = new DataColumn();
     myDataColumn.DataType = System.Type.GetType("System.String");
     myDataColumn.ColumnName = "Setor";
     myDataColumn.MaxLength = 2;
     myDataColumn.ReadOnly = false;

     myDataTable.Columns.Add(myDataColumn);

     myDataColumn = new DataColumn();
     myDataColumn.DataType = System.Type.GetType("System.String");
     myDataColumn.ColumnName = "Descricao";
     myDataColumn.MaxLength = 35;
     myDataColumn.ReadOnly = false;

     myDataTable.Columns.Add(myDataColumn);

      myDataColumn = new DataColumn();
      myDataColumn.DataType = System.Type.GetType("System.String");
      myDataColumn.ColumnName = "Safra";
      myDataColumn.MaxLength = 4;
      myDataColumn.ReadOnly = false;

      myDataTable.Columns.Add(myDataColumn);

      myDataColumn = new DataColumn();
      myDataColumn.DataType = System.Type.GetType("System.String");
      myDataColumn.ColumnName = "Lote";
      myDataColumn.MaxLength = 3;
      myDataColumn.ReadOnly = false;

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

     var queryNestedGroups =
    from segue in Segue.AsEnumerable()
    group segue by segue["TIPOPROD"];// into novogrupo

     int tipos = queryNestedGroups.Count();
     foreach (var otipo in queryNestedGroups)
     {
         int ti = Convert.ToInt32(otipo.Key);
         myDataColumn = new DataColumn();
         myDataColumn.DataType = System.Type.GetType("System.Single");
         myDataColumn.ColumnName = "Quant_Tp" + (ti).ToString().Trim();
         myDataColumn.ReadOnly = false;
         myDataColumn.DefaultValue = 0;
         myDataTable.Columns.Add(myDataColumn);
     }

     foreach (var otipo in queryNestedGroups)
     {
         int ti = Convert.ToInt32(otipo.Key);
         myDataColumn = new DataColumn();
         myDataColumn.DataType = System.Type.GetType("System.Single");
         myDataColumn.ColumnName = "Perc_Tp" + (ti).ToString().Trim();
         myDataColumn.ReadOnly = false;
         myDataColumn.DefaultValue = 0;
         myDataTable.Columns.Add(myDataColumn);
     }


     myDataColumn = new DataColumn();
     myDataColumn.DataType = System.Type.GetType("System.Int16");
     myDataColumn.ColumnName = "Periodo";
     myDataColumn.ReadOnly = false;
     myDataColumn.DefaultValue = 0;
     myDataTable.Columns.Add(myDataColumn);


     myDataColumn = new DataColumn();
     myDataColumn.DataType = System.Type.GetType("System.Single");
     myDataColumn.ColumnName = "QuantNovo";//+ convert.tostring(i+1);
     myDataColumn.ReadOnly = false;
     myDataColumn.DefaultValue = 0;
     myDataColumn.AllowDBNull = true;
     myDataTable.Columns.Add(myDataColumn);

     myDataColumn = new DataColumn();
     myDataColumn.DataType = System.Type.GetType("System.Single");
     myDataColumn.ColumnName = "Total";//+ convert.tostring(i+1);
     myDataColumn.ReadOnly = false;
     myDataColumn.DefaultValue = 0;
     myDataColumn.AllowDBNull = true;
     myDataTable.Columns.Add(myDataColumn);


     return myDataTable;


 }*/


/*
         * 
0   BULK         Bulk_kg                
1   FINO         Fino            
10  FINO_CATAR   Fino_Catar            
2   BULK_FN      Bulk_Fino              
3   BK_FN_PEQ    Bulk_Fino            
4   PO_FN         Po           
21  VASSOURA      Bulk_kg           
61  FAPESB        Bulk_kg              
62  FAPESB/DESC   Bulk_kg           
11  DALTON         Dalton           
20  DALTON_CATAR   Dalton_Catar           
22  BULK_DLT     Bulk_Fino            
23 BK_DLT_PEQ    Bulk_Fino           
24 PO_DALTON    Po            
5  BK_FN_ARMZ   Bulk_Mofo            
25 BK_DLT_ARMZ  Bulk_Mofo            
33 PO_BULK      PO_BULK  
         */

