using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace PrjSafraCacau1
{
     class Depre_ClassificaProduto
    {
       
         private DataTable Segue;
         public DataSet DataSet1;
         public SafraEstatisticaSql.PeriodosEnum oper;
         public SafraEstatisticaSql.PeriodoInfo operiodo;
         public System.ComponentModel.BackgroundWorker worker;
         private DataTable SetorSegue_DataTable;
         public SafraEstatisticaSql.AcessoDados acess;
         public DataSet Monte_Quadra_Segue()
        {
            DataSet DataSetClass = new DataSet();
            try
            {
                Segue = DataSet1.Tables["SEGUE"].Copy();
                DataTable Producao = DataSet1.Tables["PRODUTO"].Copy();


                DataTable AgrupaSegue_DataTable = NovaTabelaSegue("QuadraSegue_Agrupadas");
                DataTable QuaSegue_DataTable = AgrupaSegue_DataTable.Clone();

                var segue_agrupada = from s in Segue.Select("", "Setor,Safra,Lote").AsEnumerable()
                                     group s by new
                                     {
                                         Setor = s.Field<string>("Setor"),
                                         Safra = s.Field<string>("Safra"),
                                         Lote = s.Field<string>("Lote")
                                     }
                                         into g
                                         orderby g.Key.Setor, g.Key.Safra, g.Key.Lote
                                         select new
                                         {
                                             Setor = g.Key.Setor,
                                             Safra = g.Key.Safra,
                                             Lote = g.Key.Lote,
                                             TotalSegue = g.Sum(s => s.Field<Decimal>("Quant"))

                                         };

                foreach (var segue in segue_agrupada)
                {
                    if (segue.TotalSegue != 0)
                    {
                        DataRow novosegue = AgrupaSegue_DataTable.NewRow();
                        novosegue.BeginEdit();
                        Decimal resto = segue.TotalSegue;
                        Decimal perc = 1;
                        int maiortipo = -1;
                        Decimal maiorperc = -1;
                        foreach (DataRow orow in Segue.Select("setor = '" + segue.Setor + "' AND " + "safra = '" + segue.Safra + "' AND "
                                                       + "lote= '" + segue.Lote + "'", "tipoProd"))
                        {

                            if (worker != null)
                            {
                                if ((worker.CancellationPending == true))
                                {
                                    return DataSetClass;

                                }
                            }


                            if ((Convert.IsDBNull(novosegue["Safra"])) || (novosegue["Safra"].ToString() == ""))
                            {
                                novosegue["Safra"] = segue.Safra;
                                novosegue["LOTE"] = segue.Lote;
                                novosegue["SETOR"] = segue.Setor;
                                novosegue["TOTAL"] = Convert.ToSingle(segue.TotalSegue);
                                for (int j = 1; j <= (Convert.ToInt16(oper) + 1); j++)
                                {

                                    if ((Convert.ToDateTime(orow["DATA"]) >= operiodo.AddAnos(-(j - 1)).Inicio) &&
                                        ((Convert.ToDateTime(orow["DATA"]) <= operiodo.AddAnos(-(j - 1)).Fim)))
                                    {
                                        novosegue["periodo"] = j;
                                        break;
                                    }

                                }
                            }
                            int tipo = Convert.ToInt32(orow["tipoprod"]);
                            novosegue["QUANT_TP" + tipo.ToString()] = Convert.ToDecimal(novosegue["QUANT_TP" + tipo.ToString()]) +
                                                  Convert.ToDecimal(orow["QUANT"]);
                            novosegue["PERC_TP" + tipo.ToString()] = Convert.ToDecimal(novosegue["PERC_TP" + tipo.ToString()]) +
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
                        }
                        novosegue.EndEdit();
                        AgrupaSegue_DataTable.Rows.Add(novosegue);

                    }
                }
                DataColumn[] PKAgrupa = { AgrupaSegue_DataTable.Columns["Setor"], AgrupaSegue_DataTable.Columns["Safra"], AgrupaSegue_DataTable.Columns["Lote"] };
                AgrupaSegue_DataTable.PrimaryKey = PKAgrupa;


                int op = Convert.ToInt16(oper) + 1;
                /*if (worker != null)
                {
                    if ((worker.CancellationPending == true))
                    {
                        return DataSetClass;

                    }
                }*/

                // Começa a pesquisar a tabela produção agrupando os valores por setor/safra/lote para
                // verificar se os totais são coerentes com o do SEGUE
                var setor_agrupado = from s in Producao.Select("", "Setor,Safra,Lote").AsEnumerable()
                                     group s by new
                                     {
                                         Setor = s.Field<string>("Setor"),
                                         Safra = s.Field<string>("Safra"),
                                         Lote = s.Field<string>("Lote"),
                                         DataP = s.Field<DateTime>("DATAP")
                                     }
                                         into g
                                         orderby g.Key.Setor, g.Key.Safra, g.Key.Lote
                                         select new
                                         {
                                             Setor = g.Key.Setor,
                                             Safra = g.Key.Safra,
                                             Lote = g.Key.Lote,
                                             DataP = g.Key.DataP,
                                             TotProd = g.Sum(s => s.Field<Decimal>("QUANT_FR") + s.Field<Decimal>("QUANT_PA") + s.Field<Decimal>("QUANT_RI"))
                                             /*TotProd2 = op > 1 ? g.Sum(s => s.Field<Decimal>("TotProd2")) : 0,
                                             TotProd3 = op > 2 ? g.Sum(s => s.Field<Decimal>("TotProd3")) : 0*/
                                             
                                         };


                var queryNestedGroups =
              from segue in Segue.AsEnumerable()
              group segue by segue["tipoProd"];// into novogrupo

                object[] encontreobjs = new object[3];
                foreach (var setor in setor_agrupado)
                {
                    encontreobjs[0] = setor.Setor;
                    encontreobjs[1] = setor.Safra;
                    encontreobjs[2] = setor.Lote;
                    DataRow orowsegue = AgrupaSegue_DataTable.Rows.Find(encontreobjs);
                    // necessariamnete tem que corresponder
                    if (orowsegue == null)
                    { continue; }
                    // compara valores do total
                    Single valor = Convert.ToSingle(setor.TotProd);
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
                            // Single resto = Convert.ToSingle(orowprod["TOTPROD" + Convert.ToInt32(orowsegue["Periodo"]).ToString()]);
                           /* if (worker != null)
                            {
                                if ((worker.CancellationPending == true))
                                {
                                    return DataSetClass;

                                }
                            }
                            */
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
                            if (resto != 0)
                                quasegue["Quant_Tp" + (maiortipo).ToString().Trim()] = Convert.ToSingle(quasegue["Quant_Tp" + (maiortipo).ToString().Trim()]) + resto;
                            quasegue.EndEdit();
                            QuaSegue_DataTable.Rows.Add(quasegue);
                        }
                        /*if (worker != null)
                        {

                            if ((worker.CancellationPending == true))
                            {
                                return DataSetClass;

                            }
                        }*/

                    }
                }

                SetorSegue_DataTable = SetorTabelaSegue("SetorSegue1");

                try
                {
                    DataColumn[] PKAgrupaSetor = { SetorSegue_DataTable.Columns["Setor"]};
                    SetorSegue_DataTable.PrimaryKey = PKAgrupaSetor;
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
                                    orow[campoperc] = Math.Round(((Convert.ToSingle(orow[campoquant]) / total)*100), 2);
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
                }
                if (SetorSegue_DataTable != null)
                {
                    SetorSegue_DataTable.TableName = "SetorSegue1";
                    DataSetClass.Tables.Add(SetorSegue_DataTable);
                }
            }
            catch 
            { 
            }
            return DataSetClass;
         }

         private DataTable NovaTabelaSegue(string oTableName)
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
           group segue by segue["tipoProd"];// into novogrupo
            //select novogrupo;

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
            group segue by segue["tipoProd"];// into novogrupo
             //select novogrupo;
             for (int i = 0; i < Convert.ToInt16(oper)+1; i++)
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
                     myDataColumn.ColumnName = "Quant"+periodo.ToString()+"_Tp" + (ti).ToString().Trim();
                     myDataColumn.ReadOnly = false;
                     myDataColumn.DefaultValue = 0;
                     myDataTable.Columns.Add(myDataColumn);
                 }

                 foreach (var otipo in queryNestedGroups)
                 {
                     int ti = Convert.ToInt32(otipo.Key);
                     myDataColumn = new DataColumn();
                     myDataColumn.DataType = System.Type.GetType("System.Single");
                     myDataColumn.ColumnName = "Perc"+periodo.ToString()+"_Tp" + (ti).ToString().Trim();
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
