using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using SafraEstatisticaLib;
using System.Data;

namespace PrjSafraCacau1
{
    public class ClassOldDATAGRID
    {
        public DataGrid Datagrid1, DGTotal, DGQuadras, DGQuadrasSetor, DGGlebas;
        public DataSet DataSet1;

        public SafraEstatisticaLib.PeriodoInfo operiodo;
  
        public SafraEstatisticaLib.PeriodosEnum oper;

        public System.Data.DataView DisplaySetor, DisplayTotal, DisplayGleba, DisplayQuadra, DisplayQuadraSetor;
        public MenuItem MenuItem4, MenuItem5,menuItem_Arroba;

        


        public void ModeleTabelas(DataSet dataSet2)
        {

            try
            {
                DataSet1 = dataSet2.Copy();
                DataColumn[] parentColumn = new DataColumn[1];

                DataColumn[] childColumn = new DataColumn[1];
                DataRelation[] myDataRelation = new DataRelation[7];
                parentColumn[0] = DataSet1.Tables["Setor_Soma"].Columns["Setor"];
                childColumn[0] = DataSet1.Tables["Gleba_Soma"].Columns["Setor"];
                myDataRelation[0] = new DataRelation("SetorGlebas_Soma", parentColumn, childColumn, true);

                parentColumn[0] = DataSet1.Tables["Gleba_Soma"].Columns["Gleba"];
                childColumn[0] = DataSet1.Tables["Quadra_Soma"].Columns["Gleba"];
                myDataRelation[1] = new DataRelation("GlebaQuadra_Soma", parentColumn, childColumn, true);

                parentColumn[0] = DataSet1.Tables["Quadra_Soma"].Columns["Quadra"];
                childColumn[0] = DataSet1.Tables["QuadraPlantas"].Columns["Quadra"];
                myDataRelation[2] = new DataRelation("Quadra_Plantio", parentColumn, childColumn, true);

                parentColumn[0] = DataSet1.Tables["Gleba_Soma"].Columns["Gleba"];
                childColumn[0] = DataSet1.Tables["GlebaPlantas"].Columns["Gleba"];
                myDataRelation[3] = new DataRelation("Gleba_Plantio", parentColumn, childColumn, true);

                parentColumn[0] = DataSet1.Tables["Setor_Soma"].Columns["Setor"];
                childColumn[0] = DataSet1.Tables["SetorPlantas"].Columns["Setor"];
                myDataRelation[4] = new DataRelation("Setor_Plantio", parentColumn, childColumn, true);

                parentColumn[0] = DataSet1.Tables["Total_Soma"].Columns["Setor"];
                childColumn[0] = DataSet1.Tables["TotalPlantas"].Columns["Setor"];
                myDataRelation[5] = new DataRelation("Total_Plantio", parentColumn, childColumn, true);

                parentColumn[0] = DataSet1.Tables["Setor_Soma"].Columns["Setor"];
                childColumn[0] = DataSet1.Tables["Quadra_Soma"].Columns["Setor"];
                myDataRelation[6] = new DataRelation("SetorQuadras_Soma", parentColumn, childColumn, true);


                // campo calculado densidade
                DataSet1.Tables["Setor_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");
                DataSet1.Tables["Gleba_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");
                DataSet1.Tables["Quadra_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");
                DataSet1.Tables["Total_Soma"].Columns.Add("Densidade", typeof(System.Single), "iif(area=0,0,Plantas/area)");

                DataSet1.Relations.AddRange(myDataRelation);

                DisplaySetor = DataSet1.Tables["Setor_Soma"].DefaultView;
                DisplayGleba = DataSet1.Tables["Gleba_Soma"].DefaultView;
                DisplayTotal = DataSet1.Tables["Total_Soma"].DefaultView;
                DisplayQuadra = DataSet1.Tables["Quadra_Soma"].DefaultView;
                DisplayQuadraSetor = DataSet1.Tables["Quadra_Soma"].DefaultView;


                AtualizeDefaultView(DisplaySetor);
                AtualizeDefaultView(DisplayGleba);
                AtualizeDefaultView(DisplayTotal);
                AtualizeDefaultView(DisplayQuadra);
                // AtualizeDefaultView(DisplayQuadraSetor);
            }
            catch
            {
                MessageBox.Show("INSUCESSO ao Carregar Tabelas", "",
           MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            }
        }

        private void AtualizeDefaultView(DataView DisplayView)
        {
            int i, j;
            if (menuItem_Arroba.Checked)
            {
                for (i = 0; i <= (DisplayView.Table.Rows.Count - 1); i++)
                {
                    DisplayView.Table.Rows[i]["QuantNovo"] =
                    ConvertToArrobas(DisplayView.Table.Rows[i]["QuantNovo"]);

                    DisplayView.Table.Rows[i]["ProdutivNovo"] =
                      ConvertToArrobas(DisplayView.Table.Rows[i]["ProdutivNovo"]);

                    DisplayView.Table.Rows[i]["ProdPlantNovo"] =
                     ConvertToArrobas(DisplayView.Table.Rows[i]["ProdPlantNovo"]);
                    DisplayView.Table.Rows[i]["ProdVir"] =
                     ConvertToArrobas(DisplayView.Table.Rows[i]["ProdVir"]);

                    for (j = 1; j <= (Convert.ToInt16(oper) + 1); j++)
                    {
                        DisplayView.Table.Rows[i]["Quant" + j.ToString()] =
                        ConvertToArrobas(DisplayView.Table.Rows[i]["Quant" + j.ToString()]);

                        DisplayView.Table.Rows[i]["Produtiv" + j.ToString()] =
                        ConvertToArrobas(DisplayView.Table.Rows[i]["Produtiv" + j.ToString()]);

                        DisplayView.Table.Rows[i]["ProdPlant" + j.ToString()] =
                        ConvertToArrobas(DisplayView.Table.Rows[i]["ProdPlant" + j.ToString()]);
                    }
                }
            }
        }






        private double ConvertToArrobas(object kilos)
        {
            int resto;

            double result;
            try
            {
                //     resto = Convert.ToInt32(kilos);
                result = Math.DivRem(Convert.ToInt32(kilos), 15, out  resto);
                result = result + (resto / 15.0);
            }
            catch
            {
                result = 0;
            }
            return result;

        }

        public void AddCustomDataTableStyle()
        {

            System.Windows.Forms.DataGridTableStyle ts1, tsTotal, tsGleba, tsquadra, tsQuadraSetor,
                tsGlebaSo, tsQuadraSo;
            System.Windows.Forms.DataGridColumnStyle TextCol;
            {
                //  Datagrid1, DGTotal, DGGlebas, DGQuadras, DGQuadrasSetor;
                Datagrid1.TableStyles.Clear();
                DGTotal.TableStyles.Clear();
                DGGlebas.TableStyles.Clear();
                DGQuadras.TableStyles.Clear();

                DGQuadrasSetor.TableStyles.Clear();



                //  //setor geral
                Datagrid1.DataSource = DisplaySetor;
                ts1 = new DataGridTableStyle();
                ts1.MappingName = "Setor_Soma";

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Setor";
                TextCol.HeaderText = "Setor";

                TextCol.Width = 40;

                ts1.GridColumnStyles.Add(TextCol);

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Descricao";
                TextCol.HeaderText = "Descricao";
                TextCol.Width = 150;
                ts1.GridColumnStyles.Add(TextCol);


                PrepareTableStyle(ts1);
                Datagrid1.TableStyles.Clear();
                Datagrid1.TableStyles.Add(ts1);


                //FCSetor = BindingContext[Datagrid1.DataSource] as CurrencyManager;

                // Total soma
                DGTotal.DataSource = DisplayTotal;
                tsTotal = new DataGridTableStyle();
                tsTotal.MappingName = "Total_Soma";

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Setor";
                TextCol.HeaderText = "";
                TextCol.Width = 50;
                tsTotal.GridColumnStyles.Add(TextCol);

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Descricao";
                TextCol.HeaderText = "Descricao";
                TextCol.Width = 150;

                tsTotal.GridColumnStyles.Add(TextCol);
                PrepareTableStyle(tsTotal);
                DGTotal.TableStyles.Clear();
                tsTotal.ReadOnly = true;
                DGTotal.TableStyles.Add(tsTotal);



                tsGleba = new DataGridTableStyle();

                tsGleba.MappingName = "Gleba_Soma";

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Gleba";
                TextCol.HeaderText = "Gleba";
                TextCol.Width = 50;
                tsGleba.GridColumnStyles.Add(TextCol);
                PrepareTableStyle(tsGleba);
                Datagrid1.TableStyles.Add(tsGleba);


                tsGlebaSo = new DataGridTableStyle();
                tsGlebaSo.MappingName = "Gleba_Soma";

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Gleba";
                TextCol.HeaderText = "Gleba";
                TextCol.Width = 50;
                tsGlebaSo.GridColumnStyles.Add(TextCol);

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Setor";
                TextCol.HeaderText = "Setor";
                TextCol.Width = 40;
                tsGlebaSo.GridColumnStyles.Add(TextCol);

                PrepareTableStyle(tsGlebaSo);

                DGGlebas.DataSource = DisplayGleba;
                DGGlebas.TableStyles.Add(tsGlebaSo);


                tsquadra = new DataGridTableStyle();
                tsquadra.MappingName = "Quadra_soma";
                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Quadra";
                TextCol.HeaderText = "Quadra";
                TextCol.Width = 50;
                tsquadra.GridColumnStyles.Add(TextCol);

                PrepareTableStyle(tsquadra);
                Datagrid1.TableStyles.Add(tsquadra);


                tsQuadraSo = new DataGridTableStyle();
                tsQuadraSo.MappingName = "Quadra_soma";

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Quadra";
                TextCol.HeaderText = "Quadra";
                TextCol.Width = 50;
                tsQuadraSo.GridColumnStyles.Add(TextCol);

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Gleba";
                TextCol.HeaderText = "Gleba";
                TextCol.Width = 40;
                tsQuadraSo.GridColumnStyles.Add(TextCol);


                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Setor";
                TextCol.HeaderText = "Setor";
                TextCol.Width = 40;
                tsQuadraSo.GridColumnStyles.Add(TextCol);
                PrepareTableStyle(tsQuadraSo);
                DGQuadras.DataSource = DisplayQuadra;
                DGQuadras.TableStyles.Add(tsQuadraSo);



                tsQuadraSetor = new DataGridTableStyle();


                tsQuadraSetor.MappingName = "Quadra_soma";

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Quadra";
                TextCol.HeaderText = "Quadra";
                TextCol.Width = 50;
                tsQuadraSetor.GridColumnStyles.Add(TextCol);

                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Gleba";
                TextCol.HeaderText = "Gleba";
                TextCol.Width = 40;
                tsQuadraSetor.GridColumnStyles.Add(TextCol);


                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "Setor";
                TextCol.HeaderText = "Setor";
                TextCol.Width = 40;
                tsQuadraSetor.GridColumnStyles.Add(TextCol);

                PrepareTableStyle(tsQuadraSetor);
                DGQuadrasSetor.DataSource = DisplayQuadraSetor;
                DGQuadrasSetor.TableStyles.Add(tsQuadraSetor);



                // Dataset1.Tables{"SetorPlantas"].DefaultView.Sort = "Cult_desc, var_desc";
                //View_plantasSetor = Dataset1.Tables{"SetorPlantas"].DefaultView;
                Datagrid1.TableStyles.Add(TableStylePlantio("SetorPlantas"));
                Datagrid1.TableStyles.Add(TableStylePlantio("GlebaPlantas"));
                Datagrid1.TableStyles.Add(TableStylePlantio("QuadraPlantas"));
                DGTotal.TableStyles.Add(TableStylePlantio("TotalPlantas"));
                DGGlebas.TableStyles.Add(TableStylePlantio("GlebaPlantas"));
                DGQuadras.TableStyles.Add(TableStylePlantio("QuadraPlantas"));

            }






        }



        private DataGridTableStyle TableStylePlantio(string tablename)
        {
            DataGridTableStyle odatagrid = new DataGridTableStyle();
            DataGridTextBoxColumn TextCol;
           // DataGrid

            odatagrid.MappingName = tablename;



            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Cult_desc";
            TextCol.HeaderText = "Cultura";
            TextCol.Width = 80;
            odatagrid.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Var_desc";
            TextCol.HeaderText = "Variedade";
            TextCol.Width = 120;
            odatagrid.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Novas";
            TextCol.HeaderText = "Novas";
            TextCol.Width = 70;
            (TextCol as DataGridTextBoxColumn).Format = "###,##0";
            odatagrid.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Adultas";
            TextCol.HeaderText = "Adultas";
            TextCol.Width = 70;
            (TextCol as DataGridTextBoxColumn).Format = "###,##0";
            odatagrid.GridColumnStyles.Add(TextCol);

            odatagrid.ReadOnly = true;



            return odatagrid;
        }



        private void PrepareTableStyle(DataGridTableStyle tableStyle)
        {
            DataGridTextBoxColumn TextCol;
            int j;

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Plantas";
            TextCol.HeaderText = "Plantas";
            TextCol.Width = 50;
            TextCol.Alignment = HorizontalAlignment.Right;

            (TextCol as DataGridTextBoxColumn).Format = "#,###,##0";
            tableStyle.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Novas";
            TextCol.HeaderText = "Novas";
            TextCol.Width = 50;
            TextCol.Alignment = HorizontalAlignment.Right;
            (TextCol as DataGridTextBoxColumn).Format = "#,###,##0";
            tableStyle.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Adultas";
            TextCol.HeaderText = "Adultas";
            TextCol.Width = 50;
            TextCol.Alignment = HorizontalAlignment.Right;
            (TextCol as DataGridTextBoxColumn).Format = "#,###,##0";
            tableStyle.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Area";
            TextCol.HeaderText = "Area(ha)";
            TextCol.Width = 50;
            TextCol.Alignment = HorizontalAlignment.Right;
            (TextCol as DataGridTextBoxColumn).Format = "###,##0.00";
            tableStyle.GridColumnStyles.Add(TextCol);

            TextCol = new DataGridTextBoxColumn();
            TextCol.MappingName = "Densidade";
            TextCol.HeaderText = "Pls/Ha";
            TextCol.Width = 50;
            TextCol.Alignment = HorizontalAlignment.Right;
            (TextCol as DataGridTextBoxColumn).Format = "##,##0";
            tableStyle.GridColumnStyles.Add(TextCol);


            for (j = Convert.ToInt16(oper) + 1; (j >= 1); j--)
            {
                TextCol = new DataGridTextBoxColumn();

                if ((MenuItem4.Checked) & (j == 1))
                    TextCol.MappingName = "QuantNovo";
                else
                    TextCol.MappingName = "Quant" + j.ToString();
                TextCol.Alignment = HorizontalAlignment.Right;
                TextCol.Width = 75;
                //  TextCol.HeaderText;
                if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                    TextCol.HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + "  ";
                else
                    TextCol.HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString() + " a " + operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + "  ";
                TextCol.HeaderText = TextCol.HeaderText.PadRight(10);// = true;
                (TextCol as DataGridTextBoxColumn).Format = "####,##0.00";
                tableStyle.GridColumnStyles.Add(TextCol);
            }

            if (MenuItem4.Checked)
            {
                TextCol = new DataGridTextBoxColumn();
                TextCol.MappingName = "ProdVir";
                TextCol.Alignment = HorizontalAlignment.Right;
                TextCol.Width = 70;
                TextCol.HeaderText = "Em Curso";

                (TextCol as DataGridTextBoxColumn).Format = "###,##0.00";
                tableStyle.GridColumnStyles.Add(TextCol);
            }

            for (j = Convert.ToInt16(oper) + 1; j >= 1; j--)
            {
                // utilizei uma classe herdada para alterar o comportamento do paint
                //TextCol = DataGridTextBoxColumn.();
                if (tableStyle.MappingName != "Total_Soma")
                    TextCol = new ClassOldDATAGRID.MyGridColumn();
                //TextCol = new DataGridTextBoxColumn();
                else
                    TextCol = new DataGridTextBoxColumn();

                if (MenuItem5.Checked)
                {
                    TextCol.MappingName = "ProdPlant" + j.ToString();
                    if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                        TextCol.HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + "\n    [Un/pl] ";
                    else
                        TextCol.HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString() + " a " + operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + "\n     [Un/pl] ";


                }
                else
                {
                    TextCol.MappingName = "Produtiv" + j.ToString();
                    if (operiodo.AddAnos(-(j - 1)).Inicio.Year != operiodo.AddAnos(-(j - 1)).Fim.Year)
                        TextCol.HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Year.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString().Substring(2) + "\n    [Un/ha] ";
                    else
                        TextCol.HeaderText = operiodo.AddAnos(-(j - 1)).Inicio.Month.ToString() + " a " + operiodo.AddAnos(-(j - 1)).Fim.Month.ToString() + "/" + operiodo.AddAnos(-(j - 1)).Fim.Year.ToString() + "\n    [Un/ha] ";

                }
                if ((MenuItem4.Checked) & (j == 1))
                {
                    if (MenuItem5.Checked)
                        TextCol.MappingName = "ProdPlantNovo";
                    else
                        TextCol.MappingName = "ProdutivNovo";
                }


                TextCol.Alignment = HorizontalAlignment.Right;
                TextCol.Width = 70;
                (TextCol as DataGridTextBoxColumn).Format = "###0.00";

                if (tableStyle.MappingName != "Total_Soma")
                {
                    try
                    {
                        (TextCol as ClassOldDATAGRID.MyGridColumn).media =
                        Convert.ToSingle(DataSet1.Tables["Total_Soma"].DefaultView[0][TextCol.MappingName]);
                    }
                    catch
                    {
                        (TextCol as ClassOldDATAGRID.MyGridColumn).media = 0;
                    }
                }


                tableStyle.GridColumnStyles.Add(TextCol);

            }
            tableStyle.ReadOnly = true;



        }







        public class MyGridColumn : DataGridTextBoxColumn
        {
            public double media;
            public MyGridColumn()
            {
            }
            protected override
                void Paint(Graphics g,
            System.Drawing.Rectangle bounds, CurrencyManager source,
            int rowNum, Boolean alignToRight)
            {
                Paint(g, bounds,
                source,
               rowNum,
               Brushes.Red,
              Brushes.Blue,
                   alignToRight);
            }
            protected override
                void Paint(Graphics g,
             System.Drawing.Rectangle bounds, CurrencyManager source,
            int rowNum, Brush backBrush, Brush foreBrush, Boolean alignToRight)
            {
                string campo;
                System.Drawing.Rectangle rect;

                System.Drawing.StringFormat drawFormat = new System.Drawing.StringFormat();//new System.Drawing.StringFormat(StringFormatFlags.DirectionVertical);

                double numcoluna;

                numcoluna = Convert.ToDouble(GetColumnValueAtRow(source, rowNum));
                if (Format != null)
                {
                    campo = numcoluna.ToString(Format, FormatInfo);
                }
                else
                    campo = numcoluna.ToString();

                if (media != 0)
                {
                    if (media > numcoluna)
                        foreBrush = Brushes.Red;
                    else
                        foreBrush = Brushes.Blue;
                }

                rect = bounds;
                g.FillRectangle(backBrush, rect);
                rect.Offset(0, 2);// ajusta
                rect.Height = rect.Height - 2;

                drawFormat.Alignment = StringAlignment.Far;             //new System.Drawing.StringFormat
                g.DrawString(campo, this.DataGridTableStyle.DataGrid.Font,
                       foreBrush, rect, drawFormat);


            }

        }

    }




}
