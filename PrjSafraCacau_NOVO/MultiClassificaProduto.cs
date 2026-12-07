using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;

namespace PrjSafraCacauNOVO
{
    class MultiClassificaProduto
    {
       // private DataTable Segue;
        private DataTable Producao;
        private DataTable TipoProd;
        private IEnumerable<IGrouping<object, DataRow>> queryNestedGroups;
        public DataSet DataSet1;
        public AcessoSqlLib.PeriodosEnum oper;
        public AcessoSqlLib.PeriodoInfo operiodo;
        public System.ComponentModel.BackgroundWorker worker;
        private DataTable SetorSegue_DataTable;
        public AcessoSqlLib.AcessoDados acess;
        public bool resumido;
        public DataSet Monte_Quadra_Segue()
        {
            resumido = false;
            DataSet DataSetClass = new DataSet();
            try
            {
                if (DataSet1.Tables.Count == 0)
                {
                    return DataSetClass;
                    
                }
                Producao = DataSet1.Tables["PRODUTO"].Copy();
                TipoProd = acess.PegTipoProd().Copy();

                Double[] tiposFora = { 21, 61, 62, 5,   25, 24 };
                
                queryNestedGroups =
                from tpproduto in TipoProd.AsEnumerable().Where(sa => (!tiposFora.Contains(sa.Field<double>("COD"))))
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
                                     orderby g.Key.Setor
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
                                         PeriodoN = s.Field<Int32>("PeriodoN")
                                     }
                                  into g
                                     orderby g.Key.Setor //, g.Key.Safra, g.Key.Lote
                                     select new
                                     {
                                         Setor = g.Key.Setor,
                                         PeriodoN = g.Key.PeriodoN,
                                         TotProd = g.Sum(s => s.Field<Decimal>("Quant_Fr") + s.Field<Decimal>("Quant_Ri") + s.Field<Decimal>("Quant_PA")),
                                         Bulk_kg = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             return
                                              ((tipo == 0) || (tipo == 21) || (tipo == 61) || (tipo == 62)) ? s.Field<Decimal>("Quant_Fr") - s.Field<Decimal>("PO") : 0;

                                         }),
                                         //SUM(iif((tipoprod = 1)or(tipoprod=11),((desaprove+peq) -(quant_Pa+quant_ri)),0)) as bulk_fino,
                                         Bulk_Fino = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if (tipo != 1)  { return 0; }
                                             Decimal returned =
                                              (tipo == 1)  ? s.Field<Decimal>("desaprove")  -
                                              (s.Field<Decimal>("quant_PA") + s.Field<Decimal>("QUANT_RI")) : 0;
                                             return returned;
                                         }),
                                         Bulk_Dalton = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if (tipo != 11) { return 0; }
                                             Decimal returned =
                                              (tipo == 11) ? s.Field<Decimal>("desaprove") -
                                              (s.Field<Decimal>("quant_PA") + s.Field<Decimal>("QUANT_RI")) : 0;
                                             return returned;
                                         }),

                                         Bulk_Fn_Peq = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if (tipo != 1)  { return 0; }
                                             Decimal returned =
                                              (tipo == 1)  ?  s.Field<Decimal>("peq") -
                                              (s.Field<Decimal>("quant_PA") + s.Field<Decimal>("QUANT_RI")) : 0;
                                             return returned;
                                         }),
                                         Bulk_Dlt_Peq = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if (tipo != 11) { return 0; }
                                             Decimal returned =
                                              (tipo == 11) ? s.Field<Decimal>("peq") -
                                              (s.Field<Decimal>("quant_PA") + s.Field<Decimal>("QUANT_RI")) : 0;
                                             return returned;
                                         }),

                                         // SUM(iif((tipoprod = 1)or(tipoprod = 11), MOFO, 0)) as bulk_mofo,
                                         Bulk_Mofo = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if ((tipo != 1) && (tipo != 11)) { return 0; }
                                             return
                                              ((tipo == 1) || (tipo == 11)) ? s.Field<Decimal>("mofo") : 0;
                                         }),
                                         // SUM(iif((tipoprod = 1), (bom - mofo), 0)) as fino
                                         Fino = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             return
                                              (tipo == 1) ? s.Field<Decimal>("bom") - s.Field<Decimal>("mofo") : 0;
                                         }),

                                         Fino_catar = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if (tipo != 1) { return 0; }
                                             Decimal bom = s.Field<Decimal>("bom");
                                             Decimal pequeno = s.Field<Decimal>("peq");
                                             Decimal aprove = s.Field<Decimal>("aprove");
                                             Decimal desaprove = s.Field<Decimal>("desaprove");
                                             Decimal po = s.Field<Decimal>("po");
                                             return
                                              ((bom + pequeno + po) == 0) ? aprove :
                                                   ((((bom + pequeno + po) < aprove) && (aprove > 0)) ? (aprove - (bom + pequeno + po)) : 0);
                                         }),
                                         //SUM(iif((tipoprod = 1) or (tipoprod = 11), po ,0 )) as po,
                                         Po = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             return
                                              (tipo == 1) | (tipo == 11) ? s.Field<Decimal>("PO") : 0;
                                         }),
                                         PO_BULK = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             return
                                              ((tipo == 0) || (tipo == 21) || (tipo == 61) || (tipo == 62)) ? s.Field<Decimal>("PO") : 0;

                                         }),

                                         Dalton = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if (tipo != 11) { return 0; }
                                             return
                                              (tipo == 11) ? s.Field<Decimal>("bom") - s.Field<Decimal>("mofo") : 0;
                                         }),
                                         Dalton_catar = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             if (tipo != 11) { return 0; }
                                             Decimal bom = s.Field<Decimal>("bom");
                                             Decimal pequeno = s.Field<Decimal>("peq");
                                             Decimal aprove = s.Field<Decimal>("aprove");
                                             Decimal desaprove = s.Field<Decimal>("desaprove");
                                             Decimal po = s.Field<Decimal>("po");
                                             return
                                              ((bom + pequeno + po) == 0) ? aprove :
                                                   ((((bom + pequeno + po) < aprove) && (aprove > 0)) ? (aprove - (bom + pequeno + po)) : 0);

                                         }),

                                         // TIPO1 (cod 31): graduado, comporta-se como o Fino -> KG liquido = bom - mofo.
                                         // "Limpo": so QUANT_TP31; as fracoes (desaprove/peq/po) ja sao contabilizadas no fino de origem.
                                         Tipo1 = g.Sum(s =>
                                         {
                                             Decimal tipo = s.Field<Decimal>("tipoProd");
                                             return
                                              (tipo == 31) ? s.Field<Decimal>("bom") - s.Field<Decimal>("mofo") : 0;
                                         })


                                     };



                for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
                {
                    int periodo = (i + 1);


                    SetorSegue_DataTable = SetorTabelaSegue("SetorSegue" + periodo.ToString(), periodo);

                    try
                    {
                        DataColumn[] PKAgrupaSetor = { SetorSegue_DataTable.Columns["Setor"] };
                        SetorSegue_DataTable.PrimaryKey = PKAgrupaSetor;
                        DataRow orowtotal = SetorSegue_DataTable.NewRow();
                        orowtotal.BeginEdit();
                        orowtotal["Descricao"] = "TOTAIS ";
                        orowtotal["Setor"] = "99";

                        orowtotal.EndEdit();

                        Decimal percResto = 100.0M;
                        int maiortipo = -1;
                        Decimal maiorperc = -1;

                        foreach (var setorDistinto in setor_distinto)
                        {
                            DataRow novosegue = SetorSegue_DataTable.NewRow();
                            novosegue.BeginEdit();
                            novosegue["SETOR"] = setorDistinto.Setor;
                            novosegue["DESCRICAO"] = acess.DescricaoSetor(setorDistinto.Setor);

                            foreach (var segue in producao_agrupada.Where(a => (a.Setor == setorDistinto.Setor) && (a.PeriodoN == periodo)))
                            {
                                if (segue.TotalSegue == 0) continue;
                              
                               // novosegue["TOTAL" + segue.PeriodoN.ToString().Trim()] = segue.TotalSegue;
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

                                        Decimal totalSetor = orow.Bulk_kg + orow.PO_BULK + orow.Fino + orow.Dalton + orow.Dalton_catar +
                                            orow.Fino_catar + orow.Bulk_Fino + orow.Bulk_Dalton + orow.Bulk_Fn_Peq + orow.Bulk_Dlt_Peq +
                                            orow.Po + orow.Bulk_Mofo + orow.Tipo1;
                                       // percResto = 100.0M;
                                       // maiortipo = -1;
                                       // maiorperc = -1;
                                        novosegue["TOTAL" + segue.PeriodoN.ToString().Trim()] = totalSetor;

                                        if (orow.Bulk_kg != 0)
                                        {
                                            tipoSegue = 0;
                                            novosegue["QUANT_TP" + tipoSegue.ToString().Trim()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString().Trim()]) + orow.Bulk_kg;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString().Trim()]) + orow.Bulk_kg;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) +
                                                orow.Bulk_kg;
                                           /* Decimal percRateio = (orow.Bulk_kg / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }*/
                                        }
                                        if (orow.PO_BULK != 0)
                                        {
                                            tipoSegue = 33;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.PO_BULK;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.PO_BULK;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.PO_BULK;

                                            /*Decimal percRateio = (orow.PO_BULK / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */
                                        }
                                        if (orow.Fino != 0)
                                        {
                                            tipoSegue = 1;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Fino;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Fino;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Fino;

                                           /* Double percRateio = (orow.Fino / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */
                                        }

                                        if (orow.Tipo1 != 0)
                                        {
                                            tipoSegue = 31;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Tipo1;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Tipo1;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Tipo1;
                                        }

                                        if (orow.Dalton != 0)
                                        {
                                            tipoSegue = 11;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Dalton;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                               Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Dalton;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Dalton;

                                           /* Decimal percRateio = (orow.Dalton / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */
                                        }
                                        if (orow.Dalton_catar != 0)
                                        {
                                            if (resumido) { tipoSegue = 11; }
                                            else { tipoSegue = 20; }

                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Dalton_catar;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                               Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Dalton_catar;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Dalton_catar;

                                           /* Double percRateio = (orow.Dalton_catar / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */

                                        }
                                        if (orow.Fino_catar != 0)
                                        {
                                            if (resumido) { tipoSegue = 1; }
                                            else { tipoSegue = 10; }
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Fino_catar;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Fino_catar;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Fino_catar;

                                           /* Double percRateio = (orow.Fino_catar / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }

                                            */

                                        }

                                        if (orow.Bulk_Fino != 0)
                                        {
                                            //  tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                            tipoSegue = 2;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Fino;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                               Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Fino;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Bulk_Fino;

                                           /* Double percRateio = (orow.Bulk_Fino / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */
                                        }
                                        if (orow.Bulk_Dalton != 0)
                                        {
                                            //  tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                            tipoSegue = 22;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Dalton;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                               Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Dalton;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Bulk_Dalton;


                                           /* Double percRateio = (orow.Bulk_Dalton / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */

                                        }

                                        if (orow.Bulk_Fn_Peq != 0)
                                        {
                                            //  tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                            tipoSegue = 3;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Fn_Peq;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                               Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Fn_Peq;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Bulk_Fn_Peq;

                                           /* Double percRateio = (orow.Bulk_Fn_Peq / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }*/

                                        }
                                        if (orow.Bulk_Dlt_Peq != 0)
                                        {
                                            //  tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                            tipoSegue = 23;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Dlt_Peq;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                               Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Dlt_Peq;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Bulk_Dlt_Peq;

                                           /* Double percRateio = (orow.Bulk_Dlt_Peq / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }*/

                                        }

                                        if (orow.Po != 0)
                                        {
                                            // 4   PO_FN Po              // tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                            tipoSegue = 4;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Po;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                             Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Po;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Po;

                                           /* Double percRateio = (orow.Po / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */
                                        }

                                        if (orow.Bulk_Mofo != 0)
                                        {
                                            // 4   PO_FN Po              // tipoSegue = orow.TipoProd == 1 ? 2 : 22;
                                            tipoSegue = 2;
                                            novosegue["QUANT_TP" + tipoSegue.ToString()] =
                                                Convert.ToDecimal(novosegue["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Mofo;
                                            orowtotal["QUANT_TP" + tipoSegue.ToString()] =
                                               Convert.ToDecimal(orowtotal["QUANT_TP" + tipoSegue.ToString()]) + orow.Bulk_Mofo;
                                            orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()] =
                                                Convert.ToDecimal(orowtotal["TOTAL" + segue.PeriodoN.ToString().Trim()]) + orow.Bulk_Mofo;

                                           /* Double percRateio = (orow.Bulk_Mofo / totalSetor) * 100;
                                            novosegue["PERC_TP" + tipoSegue.ToString().Trim()] = percRateio;
                                            percResto = percResto - percRateio;
                                            if (percRateio > maiorperc)
                                            {
                                                maiorperc = percRateio;
                                                maiortipo = tipoSegue;
                                            }
                                            */
                                        }
                                       /* if ((percResto != 0.0M)  && (maiortipo != -1))
                                        {
                                            novosegue["PERC_TP" + maiortipo.ToString().Trim()] = Convert.ToDecimal(
                                                      novosegue["PERC_TP" + maiortipo.ToString().Trim()]) + percResto;
                                        }*/
                                        


                                    }
                                    catch (Exception Ex)
                                    {
                                        Console.WriteLine(Ex.Message.ToString());
                                    }
                                }
                                novosegue.EndEdit();
                                TransfQuant_Perc(novosegue, periodo);
                                // Rotina para calcular percentual de cada campo ativo



                            }
                            SetorSegue_DataTable.Rows.Add(novosegue);


                        }
                        /*
                        string ColumnName = "Total" + periodo.ToString();//
                        Decimal totalSetores = Convert.ToDecimal(orowtotal[ColumnName]);
                        percResto = 100.0M;
                        maiortipo = -1;
                        maiorperc = -1;
                        foreach (var otipo in queryNestedGroups)
                        {
                            int ti = Convert.ToInt32(otipo.Key);
                            string quantName = "Quant_Tp" + (ti).ToString().Trim();
                            string percName = "Perc_Tp" + (ti).ToString().Trim();
                            if ( Convert.ToDecimal(orowtotal[quantName]) == 0) { continue; }
                            Decimal percRateio = (Convert.ToDecimal(orowtotal[quantName]) / totalSetores) * 100;
                            orowtotal[percName] = percRateio;
                            percResto = percResto - percRateio;
                            if (percRateio > maiorperc)
                            {
                                maiorperc = percRateio;
                                maiortipo = ti;
                            }
                        }
                        if ((percResto != 0.0M) && (maiortipo != -1))
                        {
                            orowtotal["PERC_TP" + maiortipo.ToString().Trim()] = Convert.ToDecimal(
                                      orowtotal["PERC_TP" + maiortipo.ToString().Trim()]) + percResto;
                        }

                        */

                        TransfQuant_Perc(orowtotal, periodo);
                        SetorSegue_DataTable.Rows.Add(orowtotal);

                    }
                    catch(Exception e) {
                        //MessageBox(e.Message);
                       
                    }
                    if (SetorSegue_DataTable != null)
                    {

                        // depois de pegar os dados, retira da tabela as colunas que estão com os dados vazios 

                        // for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
                        // {
                        //   int periodo = (i + 1);
                      //  int tipos = queryNestedGroups.Count();
                        foreach (var otipo in queryNestedGroups)
                        {
                            int ti = Convert.ToInt32(otipo.Key);
                            string ColumnName = "QUANT_TP" + (ti).ToString().Trim();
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
                            }
                        }
                        foreach (var otipo in queryNestedGroups)
                        {
                            int ti = Convert.ToInt32(otipo.Key);
                            string ColumnName = "PERC_TP" + (ti).ToString().Trim();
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
                            }
                        }
                    }

                    SetorSegue_DataTable.TableName = "SetorSegue" + periodo.ToString();
                    DataSetClass.Tables.Add(SetorSegue_DataTable);
                }
            }
            catch
            {
            }
            return DataSetClass;
        }



        private void TransfQuant_Perc(DataRow orowtotal, int periodo)
        {
            string ColumnName = "Total" + periodo.ToString();//
            Decimal totalSetores = Convert.ToDecimal(orowtotal[ColumnName]);
            Decimal percResto = 100.0M;
            int maiortipo = -1;
            Decimal maiorperc = -1;
            foreach (var otipo in queryNestedGroups)
            {
                int ti = Convert.ToInt32(otipo.Key);
                string quantName = "Quant_Tp" + (ti).ToString().Trim();
                string percName = "Perc_Tp" + (ti).ToString().Trim();
                if (Convert.ToDecimal(orowtotal[quantName]) == 0) { continue; }
                Decimal percRateio = (Convert.ToDecimal(orowtotal[quantName]) / totalSetores) * 100;
                orowtotal[percName] = percRateio;
                percResto = percResto - percRateio;
                if (percRateio > maiorperc)
                {
                    maiorperc = percRateio;
                    maiortipo = ti;
                }
            }
            if ((percResto != 0.0M) && (maiortipo != -1))
            {
                orowtotal["PERC_TP" + maiortipo.ToString().Trim()] = Convert.ToDecimal(
                          orowtotal["PERC_TP" + maiortipo.ToString().Trim()]) + percResto;
            }


        }




        private DataTable SetorTabelaSegue(string oTableName, int periodo)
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

           // for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
           // {
             //   int periodo = (i + 1);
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
                    myDataColumn.ColumnName = "Quant_Tp" + (ti).ToString().Trim();
                    myDataColumn.ReadOnly = false;
                    myDataColumn.DefaultValue = 0;
                    myDataTable.Columns.Add(myDataColumn);
                }

                foreach (var otipo in queryNestedGroups)
                {
                    int ti = Convert.ToInt32(otipo.Key);
                    myDataColumn = new DataColumn();
                    myDataColumn.DataType = System.Type.GetType("System.Decimal");
                    myDataColumn.ColumnName = "Perc_Tp" + (ti).ToString().Trim();
                    myDataColumn.ReadOnly = false;
                    myDataColumn.DefaultValue = 0;
                    myDataTable.Columns.Add(myDataColumn);
                }
            //}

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

      /*  private DataTable QuadraTabelaSegue(string oTableName)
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
            // int[] tiposFora = { 21, 61, 62, 5, 3, 22, 23, 25, 24 };

            /* var queryNestedGroups =
           from tpproduto in TipoProd.AsEnumerable().Where(sa => (!tiposFora.Contains(sa.Field<Int32>("COD")))) 
           group tpproduto by tpproduto["COD"];

        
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
                    myDataColumn.ColumnName = "QUANT_TP" + (ti).ToString().Trim();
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


        }*/
    }
}
