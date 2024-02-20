using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using ClassFiltroEdite;

namespace PrjSafraCacauNOVO
{
    public partial class WinFrmTipoProduto : Form
    {
        
        public List<MonteGrid> lstoSetorProdutoTp;
        private List<string> lstTitPlanilhas = new List<string>();
        public WinFrmTipoProduto()
        {
            InitializeComponent();
        }


        private void btnExcel_Click(object sender, EventArgs e)
        {
            lstTitPlanilhas.Clear();
            if ((lstoSetorProdutoTp == null) || (lstoSetorProdutoTp.Count == 0)) return;
            try
            {
                var tabcontrol = Controls.OfType<TabControl>().First();
                var tabpages = GetAllTabPageControls(tabcontrol); //  this.Controls[1]);

                foreach (Control control in tabpages)
                {
                    if (control is TabPage)
                    {
                        lstTitPlanilhas.Add(control.Text.Trim(). Replace("\n","").Replace("/"," de "));
                    }
                }
                int i = 0;
                while (( i < lstoSetorProdutoTp.Count) && (lstTitPlanilhas.Count < lstoSetorProdutoTp.Count))
                {
                    string tit = lstoSetorProdutoTp[i].TituloExcel.Trim();
                    if (tit == "") { tit = "Planilha" + (i + 1).ToString(); }
                    lstTitPlanilhas.Add(lstoSetorProdutoTp[i].TituloExcel);
                    i++;
                }
                ExcelMulti excelMulti = new ExcelMulti();
                excelMulti.lstoSetorProdutoTp = lstoSetorProdutoTp;
                excelMulti.lstTitPlanilhas = lstTitPlanilhas;
                excelMulti.ExcelMestre();
                // ExcelMestre();
            }
            catch {
                MessageBox.Show("Erro ao tentar abrir tabela Excel ", "");


            }
        }
            

        private IEnumerable<Control> GetAllTabPageControls(Control container)
        {
            List<Control> controlList = new List<Control>();
            foreach (Control c in container.Controls)
            {
                controlList.AddRange(GetAllTabPageControls(c));
                if (c is TabPage)
                    controlList.Add(c);
            }
            return controlList;
        }

        private void ConstruaGraficos()
        {
           /* tabControl2.Visible = false;
            if ((novoDATAGRIDVIEW.DisplaySetor == null) || (novoDATAGRIDVIEW.DisplaySetor.Count == 0))
            {
                lstGraphicos.Clear();
                return;
            }

            List<string> list = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                list.Add(ano.Inicio.Year.ToString());
            }

            foreach (Control otab in tabControl2.Controls)
            {
                foreach (Control ocontrol in otab.Controls)
                {
                    if (ocontrol is LiveCharts.WinForms.CartesianChart)
                    {
                        otab.Controls.Remove(ocontrol);
                    }
                }
                tabControl2.Controls.Remove(otab);
            }
            tabControl2.TabPages.Clear();


            lstGraphicos.Clear();
            lstGraphicos.Add(new LiveCharts.WinForms.CartesianChart());

            tabControl2.Controls.Add(new TabPage("Geral"));
            tabControl2.Controls[tabControl2.Controls.Count - 1].Controls.Add((lstGraphicos[0] as LiveCharts.WinForms.CartesianChart));

            ClassGraficos.ConstruaGrafico((lstGraphicos[0] as LiveCharts.WinForms.CartesianChart), 0
                , Series()
                );
            (lstGraphicos[0] as LiveCharts.WinForms.CartesianChart).AxisX[0].Labels = list.ToArray();
            if (menuItem_Arroba.Checked)
                (lstGraphicos[0] as LiveCharts.WinForms.CartesianChart).AxisY[0].Title = "Produçao Cacau (@)";
            else
                (lstGraphicos[0] as LiveCharts.WinForms.CartesianChart).AxisY[0].Title = "Produçao Cacau (kg)";
            (tabControl2.Controls[tabControl2.Controls.Count - 1] as TabPage).AutoScroll = true;
            tabControl2.Controls[tabControl2.Controls.Count - 1].Refresh();
            /// STACKED tipo = 1

            lstGraphicos.Add(new LiveCharts.WinForms.CartesianChart());
            tabControl2.Controls.Add(new TabPage("Participação"));
            tabControl2.Controls[tabControl2.Controls.Count - 1].Controls.Add((lstGraphicos[1] as LiveCharts.WinForms.CartesianChart));

            ClassGraficos.ConstruaGrafico((lstGraphicos[1] as LiveCharts.WinForms.CartesianChart), 0
                , Series(1)
                );
            (lstGraphicos[1] as LiveCharts.WinForms.CartesianChart).AxisX[0].Labels = list.ToArray();
            if (menuItem_Arroba.Checked)
                (lstGraphicos[1] as LiveCharts.WinForms.CartesianChart).AxisY[0].Title = "Produçao Cacau (@)";
            else
                (lstGraphicos[1] as LiveCharts.WinForms.CartesianChart).AxisY[0].Title = "Produçao Cacau (kg)";
            (tabControl2.Controls[tabControl2.Controls.Count - 1] as TabPage).AutoScroll = true;
            tabControl2.Controls[tabControl2.Controls.Count - 1].Refresh();




            tabControl2.Visible = true;*/
        }

       
        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
