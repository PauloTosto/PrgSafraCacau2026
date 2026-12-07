using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using ClassFiltroEdite;
using AcessoSqlLib;

namespace PrjSafraCacauNOVO
{
    class ClassProducaoMensal
    {
        public BindingSource oSource;
        public DataSet  DataSetView;
        public  ToolStripMenuItem MenuItem4, MenuItem5, menuItem_Arroba, menuItem_Percentual;
        //out2019
        public List<DataGridView> lstDGView = new List<DataGridView>();
        public List<StatusStrip> lstsbTotal = new List<StatusStrip>();
        public List<System.Data.DataView> lstDisplay = new List<DataView>();

        public AcessoSqlLib.PeriodoInfo operiodo;



        public AcessoSqlLib.PeriodosEnum oper;
        

        private string unidade;
        private string formate_numero;
        
        public List<MonteGrid> lstMonteGrid = new List<MonteGrid>();

     

        public AcessoSqlLib.AcessoDados acess;

        
        public const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        public const uint MOUSEEVENTF_LEFTUP = 0x04;
        public const uint MOUSEEVENTF_RIGHTDOWN = 0x08;
        public const uint MOUSEEVENTF_RIGHTUP = 0x10;
        char zero = new char();
        

        Int16 filtro = 0;

        PrepareTabelasMensal oPreparaMensal;

        public void ModeleTabelas(AcessoSqlLib.PreparaTabelas oPrepara,
            AcessoSqlLib.FrequenciaPeriodoInfo periodoInfo, Int16 Filtro)
        {
            zero = Convert.ToChar(0);
            try
            {
                filtro = Filtro;
                oPreparaMensal = new PrepareTabelasMensal(oPrepara.dadosComparaSafra,
                    oPrepara.DataSetSafra, periodoInfo, acess, filtro, MenuItem4.Checked);
                oPreparaMensal.oper = oper;
                oPreparaMensal.operiodo = operiodo;
                oPreparaMensal.acess = acess;
                /// IMPLEMENTADO EM 19/10/2019
                oPreparaMensal.Execute();

                DataSetView = oPreparaMensal.DataSetMensal;

            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("INSUCESSO ao Carregar Tabelas", "",
           MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                throw;
            }
        }

        // Att: Os COMPONENTES CRIADOS (DataGridView e STATUSBAR serão configurados na chamada do winFORM (principal)
        public void CrieComponents()
        {
            int ultimoi = 0; 
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                lstMonteGrid.Add(new MonteGrid());
                lstMonteGrid[i].Clear();
                lstMonteGrid[i].AddValores("Setor", "Setor", 6, "", false, 0, "");

                lstDGView.Add(new DataGridView());
                lstDGView[i].Name = "DGView_Mensal" + i.ToString();
           
                lstDisplay.Add(new DataView());


                lstsbTotal.Add(new StatusStrip());
                lstsbTotal[i].Name = "sbTotal_Mensal" + i.ToString();
                ultimoi = i;
            }
            ultimoi= ultimoi + 1;
            for (int i = ultimoi; i < Convert.ToInt16(oper) + 1 + ultimoi; i++)
            {
                lstMonteGrid.Add(new MonteGrid());
                lstMonteGrid[i].Clear();
                lstMonteGrid[i].AddValores("Setor", "Setor", 6, "", false, 0, "");

                lstDGView.Add(new DataGridView());
                lstDGView[i].Name = "DGView_Mensal" + i.ToString();
           
                lstDisplay.Add(new DataView());


                lstsbTotal.Add(new StatusStrip());
                lstsbTotal[i].Name = "sbTotal_Mensal" + i.ToString();
            }
        }

        public void PrepareSetorMensal()
        {
            formate_numero = "##,##0.00";
            if (menuItem_Arroba.Checked) { unidade = "@"; }
            else
            {
                unidade = "kgs";
                formate_numero = "####,##0.00";
            }

            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                DataView otable = DataSetView.Tables["Setor_Mensal" + (i + 1).ToString()].DefaultView; //
                                                                                                      //.Select().Where(a => a.Field<Int16>("periodo") == (i + 1));
                lstDisplay[i] = otable;
                MonteGrids_SetorMensal(lstMonteGrid[i], lstDisplay[i]);
            }

            int ultimoi = 0;
            for (int i = 0; i <= Convert.ToInt16(oper) ; i++)
            {
                lstMonteGrid[i].oDataGridView = lstDGView[i];
                lstMonteGrid[i].oDataGridView.DataSource = DataSetView;// DisplaySetorProdutoTp;// oSource;
                lstMonteGrid[i].oDataGridView.DataMember = "Setor_Mensal" + (i + 1).ToString();
                lstMonteGrid[i].ssTotal = lstsbTotal[i];
                lstMonteGrid[i].ConfigureDBGridView();
                lstMonteGrid[i].ssTotal.Left = 44;

                lstMonteGrid[i].oDataGridView.Columns[0].Frozen = true;
                lstMonteGrid[i].oDataGridView.Columns[1].Frozen = true;

                DataView odata = lstDisplay[i];
                foreach (DataRowView orow2 in odata)
                {
                    for (int j = 0; j < lstMonteGrid[i].LinhasCampo.Count; j++)
                    {
                        if (lstMonteGrid[i].LinhasCampo[j].soma)
                        {
                            try
                            { lstMonteGrid[i].LinhasCampo[j].total = lstMonteGrid[i].LinhasCampo[j].total +  Convert.ToDouble(orow2.Row[lstMonteGrid[i].LinhasCampo[j].titulo]); }
                            catch
                            { }
                        }
                    }
                }
                
                ultimoi = i;
            }
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                AtualizeSetorMensal(lstDisplay[i]); //Verificar
                AtualizeUnidSbTotal(lstMonteGrid[i]);
                lstMonteGrid[i].ColocaTotais();
            }


            // QUADRAS
            ultimoi = ultimoi + 1;
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                int ilst = ultimoi + i;
                DataView otable = DataSetView.Tables["Quadra_Mensal" + (i + 1).ToString()].DefaultView; //
                                                                                                       //.Select().Where(a => a.Field<Int16>("periodo") == (i + 1));
                lstDisplay[ilst] = otable;
                MonteGrids_QuadraMensal(lstMonteGrid[ilst], lstDisplay[ilst]);
            }


            for (int i = 0; i <= Convert.ToInt16(oper); i++)
            {
                int ilst = ultimoi + i;
                lstMonteGrid[ilst].oDataGridView = lstDGView[ilst];
                lstMonteGrid[ilst].oDataGridView.DataSource = DataSetView;// DisplaySetorProdutoTp;// oSource;
                lstMonteGrid[ilst].oDataGridView.DataMember = "Quadra_Mensal" + (i + 1).ToString();
                lstMonteGrid[ilst].ssTotal = lstsbTotal[ilst];
                lstMonteGrid[ilst].ConfigureDBGridView();
                lstMonteGrid[ilst].ssTotal.Left = 44;

                lstMonteGrid[ilst].oDataGridView.Columns[0].Frozen = true;
                lstMonteGrid[ilst].oDataGridView.Columns[1].Frozen = true;

                // o Somatorio Total das quadras muda em relação ao setor
                // deve ser realizado aqui!
                DataView odata = lstDisplay[ilst];

              //  DataRowView orow2 = odata[odata.Count - 1];
                // Escrever o somatorio AQUI
                foreach (DataRowView orow2 in odata)
                {
                    for (int j = 0; j < lstMonteGrid[ilst].LinhasCampo.Count; j++)
                    {
                        if (lstMonteGrid[ilst].LinhasCampo[j].soma)
                        {
                            try
                            { lstMonteGrid[ilst].LinhasCampo[j].total =
                                    lstMonteGrid[ilst].LinhasCampo[j].total +
                                    Convert.ToDouble(orow2.Row[lstMonteGrid[ilst].LinhasCampo[j].titulo]); }
                            catch
                            { }

                        }
                    }
                }
                
                
            }
            for (int i = 0; i < Convert.ToInt16(oper) + 1; i++)
            {
                int ilst = ultimoi + i;

                AtualizeSetorMensal(lstDisplay[ilst]); //Verificar
                AtualizeUnidSbTotal(lstMonteGrid[ilst]);
                lstMonteGrid[ilst].ColocaTotais();
            }


        }

        private void AtualizeSetorMensal(DataView DisplayView)
        {
            int i;
            if (menuItem_Arroba.Checked)
            {
                for (i = 0; i <= (DisplayView.Table.Rows.Count - 1); i++)
                {

                    foreach (System.Data.DataColumn oculuna in DisplayView.Table.Columns)
                    {
                        if (oculuna.ColumnName.ToString().Length > 5) //&& (oculuna.DataType == System.Single
                        {
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "QUANT")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  ConvertToArrobas(DisplayView.Table.Rows[i][oculuna.ColumnName]);
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "TOTAL")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  ConvertToArrobas(DisplayView.Table.Rows[i][oculuna.ColumnName]);

                        }

                    }
                }
            }
            else
            {
                for (i = 0; i <= (DisplayView.Table.Rows.Count - 1); i++)
                {

                    foreach (System.Data.DataColumn oculuna in DisplayView.Table.Columns)
                    {
                        if (oculuna.ColumnName.ToString().Length > 5) //&& (oculuna.DataType == System.Single
                        {
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "QUANT")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  DisplayView.Table.Rows[i][oculuna.ColumnName];
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "TOTAL")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  DisplayView.Table.Rows[i][oculuna.ColumnName];

                        }

                    }
                }
            }
        }

        private void AtualizeUnidSbTotal(MonteGrid omonte)
        {
            int i;
            if (menuItem_Arroba.Checked)
            {
                for (int j = 0; j < omonte.LinhasCampo.Count; j++)
                {
                    if (omonte.LinhasCampo[j].soma)
                    {
                        try
                        {
                            if ((omonte.LinhasCampo[j].titulo.ToUpper().Substring(0, 5) == "QUANT") || (omonte.LinhasCampo[j].titulo.ToUpper().Substring(0, 5) == "TOTAL"))
                            {
                                omonte.LinhasCampo[j].total = ConvertToArrobas(omonte.LinhasCampo[j].total);
                            }

                        }
                        catch
                        { }

                    }
                } 
            }
            /*else
            {
                for (i = 0; i <= (DisplayView.Table.Rows.Count - 1); i++)
                {

                    foreach (System.Data.DataColumn oculuna in DisplayView.Table.Columns)
                    {
                        if (oculuna.ColumnName.ToString().Length > 5) //&& (oculuna.DataType == System.Single
                        {
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "QUANT")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  DisplayView.Table.Rows[i][oculuna.ColumnName];
                            if (oculuna.ColumnName.ToString().ToUpper().Substring(0, 5) == "TOTAL")
                                DisplayView.Table.Rows[i][oculuna.ColumnName] =
                                  DisplayView.Table.Rows[i][oculuna.ColumnName];

                        }

                    }
                }
            }*/
        }

        
        private double ConvertToArrobas(object kilos)
        {
            int resto;
            double result;
            try
            {
                //     resto = Convert.ToInt32(kilos);
                result = Math.DivRem(Convert.ToInt32(kilos), 15, out resto);
                double frac = Convert.ToSingle(resto) / 100;
                result = result + frac;
            }
            catch
            {
                result = 0;
            }
            return result;
        }


        
        private void PrepareMonteGridPadrao(MonteGrid oMonte)
        {

            int j;
            oMonte.AddValores("Plantas", "Plantas", 0, "####,##0", true, 0, "");
            oMonte.AddValores("Novas", "Novas", 0, "###,##0", true, 0, "");
            oMonte.AddValores("QuantTotal", "Total", 0, formate_numero, true, 0, "");
            // oMonte.AddValores("Densidade", "(Pls/Ha)", 0, "###,##0", true, 0, "");

           

            List<int> meses = oPreparaMensal.oPeriodoColecao.ListMeses();
            List<DateTime> mesesDate = oPreparaMensal.oPeriodoColecao.ListMesesDate();
            //+mes.ToString().PadLeft(2, zero)]
            for (int i = 0; i < mesesDate.Count ; i++)
            {
                //TextCol = new DataGridTextBoxColumn();
                string MappingName, HeaderText;
                // CONSERTAR AQUI!!
             //   if ((MenuItem4.Checked) & (i == (mesesDate.Count - 1)))
               //     MappingName = "QuantNovo";
              //  else
                    MappingName = "Quant" + meses[i].ToString().PadLeft(2, zero);

                HeaderText = mesesDate[i].ToString("MMMM" )+ " \n " + "(" + unidade + ")"; 
                  //  meses[i].ToString().PadLeft(2, zero) + "/" + mesesDate[i].Year.ToString().Substring(2) + " \n " + "(" + unidade + ")"; ;

                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

            }

            if (MenuItem4.Checked)
            {
                string MappingName = "ProdVir";

                string HeaderText = "Proc(BK)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

                MappingName = "ProdVir_FINO";

                HeaderText = "Proc(FN)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

                MappingName = "ProdVir_DALTON";

                HeaderText = "Proc(DLT)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

                MappingName = "ProdVir_Tipo1";

                HeaderText = "Proc(T1)";
                oMonte.AddValores(MappingName, HeaderText, 0, formate_numero, true, 0, "");

            }

          
        }


        private void MonteGrids_SetorMensal(MonteGrid oSetorMensal, DataView DisplaySetorProdutoTp)
        {
            oSetorMensal.Clear();
            oSetorMensal.AddValores("Setor", "Setor", 6, "", false, 0, "");
            oSetorMensal.AddValores("Descricao", "Descricao", 20, "", false, 0, "");
            PrepareMonteGridPadrao(oSetorMensal);
        }
        private void MonteGrids_QuadraMensal(MonteGrid oQuadraMensal, DataView DisplaySetorProdutoTp)
        {
            oQuadraMensal.Clear();
            oQuadraMensal.AddValores("Quadra", "Quadra", 6, "", false, 0, "");
            oQuadraMensal.AddValores("Setor", "Setor", 6, "", false, 0, "");
            PrepareMonteGridPadrao(oQuadraMensal);
        }
    }
}
