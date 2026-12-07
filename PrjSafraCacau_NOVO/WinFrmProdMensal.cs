using ClassFiltroEdite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrjSafraCacauNOVO
{
    public partial class WinFrmProdMensal : Form
    {
        public List<MonteGrid> lstMonteGrid;
        public void Titulo(string titulo)
        {
            lbTitulo.Text = titulo;
        }
        private List<string> lstTitPlanilhas = new List<string>();
        public WinFrmProdMensal()
        {
            InitializeComponent();
            foreach (Control obj in tabControl1.Controls)
            {

                if (obj.Name.Substring(0, 3).ToUpper() == "TAB")
                {
                    int altura = obj.ClientSize.Height - 20;
                    foreach (Control objfilhos in obj.Controls)
                    {
                        if (objfilhos.Name.Substring(0, 13).ToUpper() == "DGVIEW_MENSAL")
                        {
                            int linhas = (objfilhos as DataGridView).Rows.Count;
                            int alturaLin = (objfilhos as DataGridView).RowTemplate.Height;
                            int size = (linhas * alturaLin) + 10;
                            if (size > altura)
                                size = altura;
                            objfilhos.Height = size;
                        }

                    }

                }
            }

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            lstTitPlanilhas.Clear();
            if ((lstMonteGrid == null) || (lstMonteGrid.Count == 0)) return;
            try
            {
                var tabcontrol = Controls.OfType<TabControl>().First();
                var tabpages = GetAllTabPageControls(tabcontrol); //  this.Controls[1]);

                foreach (Control control in tabpages)
                {
                    if (control is TabPage)
                    {
                        lstTitPlanilhas.Add(control.Text.Trim().Replace("\n", "").Replace("/", " de "));
                    }
                }
                int i = 0;
                while ((i < lstMonteGrid.Count) && (lstTitPlanilhas.Count < lstMonteGrid.Count))
                {
                    string tit = lstMonteGrid[i].TituloExcel.Trim();
                    if (tit == "") { tit = "Planilha" + (i + 1).ToString(); }
                    lstTitPlanilhas.Add(lstMonteGrid[i].TituloExcel);
                    i++;
                }
                ExcelMulti excelMulti = new ExcelMulti();
                excelMulti.lstoSetorProdutoTp = lstMonteGrid;
                excelMulti.lstTitPlanilhas = lstTitPlanilhas;
                excelMulti.ExcelMestre();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao tentar abrir tabela Excel: {ex.Message}\n\nDetalhes: {ex.ToString()}", "Erro Excel", MessageBoxButtons.OK, MessageBoxIcon.Error);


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

        private void WinFrmProdMensal_Load(object sender, EventArgs e)
        {
            int altTabControl = tabControl1.ClientSize.Height; //tabControl1.ClientSize.Height;
            //int scroolH = tabControl1.ClientSize.Height;
            foreach (Control obj in tabControl1.Controls)
            {

                if (obj.Name.Substring(0, 3).ToUpper() == "TAB")
                {
                    int altura = altTabControl - obj.Top - 50;
                       // obj.ClientSize.Height - 45;
                    int bottom = 0;
                    foreach (Control objfilhos in obj.Controls)
                    {
                        int size = 0;
                        if (objfilhos.Name.Substring(0, 13).ToUpper() == "DGVIEW_MENSAL")
                        {
                            
                            int linhas = (objfilhos as DataGridView).Rows.Count;
                            int alturaLin = (objfilhos as DataGridView).RowTemplate.Height;
                            size = (linhas * alturaLin) +  (objfilhos as DataGridView).ColumnHeadersHeight+ alturaLin;
                            if (size > altura)
                            {
                                size = altura-22;
                            }
                            objfilhos.Height = size;
                           
                            bottom = objfilhos.Bottom;
                        }
                        if ((objfilhos.Name.Substring(0, 14).ToUpper() == "SBTOTAL_MENSAL") && (bottom > 0 ))
                        {
                            int Y = bottom + 2; 
                            (objfilhos as StatusStrip).Location = new System.Drawing.Point((objfilhos as StatusStrip).Location.X, Y);
                            bottom = 0;


                        }
                    }

                }
            }

        }
    }
}
