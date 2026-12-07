using ClassFiltroEdite;
// LIVECHARTCORE 2.0 (migração concluída — imports do LiveCharts v0 removidos)
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using PrjSafraCacauNOVO.Graphics;
using PrjSafraCacauNOVO.Models;

//using Microsoft.Office.Interop.Excel;
using PrjSafraCacauNOVO.Servicos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;

//using System.Windows.Controls;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace SafraCacauMLSA
{
    public partial class FrmPrevisao : Form
    {
        public BindingSource bmFrutos;
        public BindingSource bmPecos;
        public BindingSource bmVassouras;
        public BindingSource bmOutros;
        public MonteGrid oFrutos;
        public MonteGrid oPecos;
        public MonteGrid oVassouras;
        public MonteGrid oOutros;
        
        DataSet dsResult;
        List<DataSet> lstDataSet;
        DataTable PrevFrutos;
        DataTable TotalPerdas;
        DataTable PrevPerdas;
        DataTable DtaColheitas;
        DataTable ProduzidoDtaColheitas;
        DataTable ProduzidoQuadrasDtaColheitas;
        DataTable QuadrasPlantas;
        
        
   
        public DataTable dtDtaColeta_Coleta;

        private bool porPlantas = false;
        private double divisorPlantas = 1;
        private float fontSize = 8;
        Dictionary<string, double> dicMaxFrutos;
        Dictionary<string, double> dicMaxPecos;
        Dictionary<string, double> dicMaxVassouras;
        Dictionary<string, double> dicMaxOutros;

        // MIGRADO: Mudou de ElementHost (WPF) para CartesianChart (WinForms) direto
        List<LiveChartsCore.SkiaSharpView.WinForms.CartesianChart> lstGraphicos = new List<LiveChartsCore.SkiaSharpView.WinForms.CartesianChart>();

        // Painéis laterais com checkboxes da legenda (substitui a legenda interna do v2).
        // Indices acompanham 1:1 com lstGraphicos.
        List<System.Windows.Forms.FlowLayoutPanel> lstPainelLegenda = new List<System.Windows.Forms.FlowLayoutPanel>();

        // Lista de títulos de séries que o usuário desmarcou. Compartilhada entre Geral e Participação
        // (ambos charts mostram os mesmos estágios — desmarcar em um = desmarca no outro).
        private List<string> SeriesRemovidasTitulos = new List<string>();

        // Flag de re-entrância para evitar loop quando sincronizamos checkboxes entre painéis.
        private bool _suprimeHandlerLegenda = false;

        // Rastreamento de quais charts ja foram recomputados na primeira ativacao da sub-tab.
        // Workaround para LiveChartsCore v2: charts cuja Series e atribuida enquanto eles estao
        // em tab inativa cacheiam estado de layout incorreto e nao renderizam quando ficam visiveis.
        // Re-atribuir Series na primeira ativacao do usuario forca o re-render.
        private HashSet<int> chartsRecomputedFP = new HashSet<int>();
        private bool _tabHandlerAttachedFP = false;

        DataGridView dgvDados;
        DataTable dtJunte;
        DataTable dtJunteAbsoluto;
        DataTable dtJunteAlter;
        BindingSource bmDados = new BindingSource();
        MonteGrid oDados;


        public FrmPrevisao()
        {
            InitializeComponent();

            bmFrutos = new BindingSource();
            bmPecos = new BindingSource();
            bmVassouras = new BindingSource();
            bmOutros = new BindingSource();
            dgvFrutos.Dock = System.Windows.Forms.DockStyle.Fill;
            lstDataSet = new List<DataSet>();

            dgvPecos.AllowUserToAddRows = false;
            dgvPecos.AllowUserToDeleteRows = false;
            dgvPecos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPecos.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvPecos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            dgvPecos.ReadOnly = true;

            dgvVassouras.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvVassouras.AllowUserToAddRows = false;
            dgvVassouras.AllowUserToDeleteRows = false;
            dgvVassouras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVassouras.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvVassouras.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            dgvVassouras.ReadOnly = true;

            dgvOutros.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvOutros.AllowUserToAddRows = false;
            dgvOutros.AllowUserToDeleteRows = false;
            dgvOutros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOutros.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvOutros.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            dgvOutros.ReadOnly = true;
            tabControl1.Visible = false;
            lbPlantas.Text = "Plantas Acompanhadas:";
            lbPlantas.Visible = false;
            cbPorPlanta.Enabled = false;

            dgvDados = new DataGridView();
            dgvDados.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvDados.AllowUserToAddRows = false;
            dgvDados.AllowUserToDeleteRows = false;
            dgvDados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDados.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvDados.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            dgvDados.ReadOnly = true;

            mtxDias.Text = "120";


        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.Visible = false;
            lbPlantas.Visible = false;
            cbPorPlanta.Enabled = false;
            mtxDias.Enabled = false;
            CargaInicial();

        }

        private async void CargaInicial()
        {
            int dias = (dtDate2.Value - dtDate1.Value).Days;
            if (dias > (365 + 20))
            {
                MessageBox.Show("Diferença Dias muito Grande");
                return;
            }
            Cursor = Cursors.WaitCursor;

            lstDataSet.Clear();
            //dtDate2.Value.CompareTo(dtDate1.Value);
            try
            {
                int dias1 = 21;
                if (mtxDias.Text.Trim() != "")
                {
                    try
                    {
                        dias1 = Convert.ToInt32(txmaskGrupo.Text.Trim());
                    }
                    catch (Exception) { }
                }

                string tquadra = txQuadra.Text.Trim();
                string tsetor = txSetor.Text.Trim();
                int grupo = -1;
                if (txmaskGrupo.Text.Trim() != "")
                {
                    try
                    {
                        grupo = Convert.ToInt32(txmaskGrupo.Text.Trim());
                    }
                    catch (Exception) { }
                }
                string tgrupo = grupo.ToString();
                if (tsetor != "")
                    tsetor = tsetor.PadLeft(2, ' ');
                if (tquadra != "")
                    tquadra = tquadra.PadLeft(3, ' ');
                List<string> lstquery = new List<string>();
                lstquery.Add("Setor=" + tsetor);
                lstquery.Add("Quadra=" + tquadra);
                lstquery.Add("Grupo=" + tgrupo);
                lstquery.Add("Inicio=" + dtDate1.Value.ToString("yyyy-MM-dd"));
                lstquery.Add("Fim=" + dtDate2.Value.ToString("yyyy-MM-dd"));
                if (dias1 > 21)
                {
                    lstquery.Add("Dias=" + dias1);
                }
                lstquery.Add("sp_numero=" + "104");  //[dbo].[PrevisaoSafra_DadosColeta_Relatorio1]

                dsResult = await ApiServices.Api_QuerySP(lstquery);
                if ((dsResult != null) && (dsResult.Tables.Count > 0))
                {
                    lstDataSet.Add(dsResult);
                    bool sim = await PegOutroPeriodo(dtDate1.Value, tsetor, tquadra, grupo);
                }
            }
            catch (Exception)
            {
                Cursor = Cursors.Default;
                MessageBox.Show("Erro Acesso");
                return;

            }

            if ((dsResult != null) && (dsResult.Tables.Count > 0))
            {

                PrevFrutos = dsResult.Tables[0];
                TotalPerdas = dsResult.Tables[1];
                PrevPerdas = dsResult.Tables[2];
                DtaColheitas = dsResult.Tables[3];
                ProduzidoDtaColheitas = dsResult.Tables[4];//dtacoleta1,  dtacoleta2 , CXS , KILOS
                ProduzidoQuadrasDtaColheitas = dsResult.Tables[5]; //dtacoleta1,  dtacoleta2 , CXS , KILOS (só para as quadras amostradas)
                QuadrasPlantas = dsResult.Tables[6]; // Quadra, Pesquisada(1=coletada), Plantas e areas

                /// Pegar um periodo anterior a este


                int quantPlantas = 0;
                if (DtaColheitas.Rows.Count > 0)
                {
                    quantPlantas = Convert.ToInt16(DtaColheitas.Rows[0]["Arvores"]);
                    lbPlantas.Visible = true;
                    lbPlantas.Text = "Plantas Acompanhadas:" + quantPlantas.ToString();
                }

            }
            else
            {
                Cursor = Cursors.Default;
                MessageBox.Show("Acesso tabelas Falhou");
                return;
            }
            if (DtaColheitas.Rows.Count == 0)
            {
                Cursor = Cursors.Default;
                MessageBox.Show("Não existe dados para este pedido");
                return;
            }
            cbPorPlanta.Enabled = true;
            PrepareTabelas();
            configureVies();
            ConstruaGraficos();
            Cursor = Cursors.Default;
        }
        private async Task<bool> PegOutroPeriodo(DateTime data, string tsetor, string tquadra, int grupo)
        {
            long coleta =
                   dtDtaColeta_Coleta.AsEnumerable().
                      Where(a => a.Field<DateTime>("DtaColeta") == data).Select(r => r.Field<System.Int64>("Coleta")).FirstOrDefault();
            DateTime fim = dtDtaColeta_Coleta.AsEnumerable().
                      Where(a => a.Field<System.Int64>("Coleta") == (coleta - 1)).Select(r => r.Field<DateTime>("DtaColeta")).FirstOrDefault();
            DateTime inicio = dtDtaColeta_Coleta.AsEnumerable().
                      Where(a => a.Field<System.Int64>("Coleta") == ((coleta - 1) - 17)).Select(r => r.Field<DateTime>("DtaColeta")).FirstOrDefault();


            string tgrupo = grupo.ToString();
            if (tsetor != "")
                tsetor = tsetor.PadLeft(2, ' ');
            if (tquadra != "")
                tquadra = tquadra.PadLeft(3, ' ');
            List<string> lstquery = new List<string>();
            lstquery.Add("Setor=" + tsetor);
            lstquery.Add("Quadra=" + tquadra);
            lstquery.Add("Grupo=" + tgrupo);
            lstquery.Add("Inicio=" + inicio.ToString("yyyy-MM-dd"));
            lstquery.Add("Fim=" + fim.ToString("yyyy-MM-dd"));
            lstquery.Add("sp_numero=" + "104");  //[dbo].[PrevisaoSafra_DadosColeta_Relatorio1]
            DataSet ds = await ApiServices.Api_QuerySP(lstquery);
            lstDataSet.Add(ds);
            bool sim = true;
            return sim;
        }

        private void PrepareTabelas()
        {
            if (porPlantas)
            {
                divisorPlantas = Convert.ToDouble(DtaColheitas.Rows[0]["Arvores"]);
            }
            else
            {
                divisorPlantas = 1;
            }
            // Constroi as tabelas para exibição
            PrevFrutos = dsResult.Tables[0].Clone();
            DataRow oRowNew;
            foreach (DataColumn col in PrevFrutos.Columns)
            {
                if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM")
                                          && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                {
                    col.DataType = Type.GetType("System.Double");
                }
            }
            foreach (DataRow oRow in dsResult.Tables[0].Rows)
            {
                oRowNew = PrevFrutos.NewRow();
                foreach (DataColumn col in dsResult.Tables[0].Columns)
                {
                    if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM")
                                              && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                    {
                        oRowNew[col.ColumnName] = Math.Round(Convert.ToDouble(oRow[col.ColumnName]) / divisorPlantas, 2);
                    }
                    else
                    {
                        oRowNew[col.ColumnName] = oRow[col.ColumnName];
                    }
                }
                PrevFrutos.Rows.Add(oRowNew);
            }

            // Acrescentar a linha de produção
            double fatorFrutos_Kg = 1;
            if (porPlantas)
            {
                fatorFrutos_Kg = 33.33;
            }
            double plantasQuadras = 1;
            if (porPlantas)
            {
                // resolve colocar produtividade por hectare
                plantasQuadras = QuadrasPlantas.AsEnumerable().Sum(r => r.Field<System.Double>("PLANTAS"));
                double area = QuadrasPlantas.AsEnumerable().Sum(r => r.Field<System.Double>("AREA"));
                if (plantasQuadras / area > 850)
                {
                    plantasQuadras = area * 850;
                }

                plantasQuadras = area;
                fatorFrutos_Kg = 1;

            }
            oRowNew = PrevFrutos.NewRow();
            oRowNew["NUM"] = 8;
            oRowNew["ESTAGIO"] = divisorPlantas == 1 ? "Produzido(Kgs)" : "Produzido(kgs/ha)";        // "Produzido(frutos/pl)";
            foreach (DataRow dataRow in ProduzidoDtaColheitas.Rows)
            {
                DateTime dtaColheita = Convert.ToDateTime(dataRow["dtaColeta1"]);
                string campo = "";
                try
                {
                    campo = dtaColheita.ToString("_dd_MM_yyyy");
                }
                catch (Exception)
                {
                    continue;

                }
                if (porPlantas)
                {
                    if (plantasQuadras == 0) plantasQuadras = 1;
                    oRowNew[campo] = Math.Round((Convert.ToDouble(dataRow["Kilos"]) * fatorFrutos_Kg) / plantasQuadras, 2);
                }
                else oRowNew[campo] = Convert.ToDouble(dataRow["Kilos"]);
            }
            PrevFrutos.Rows.Add(oRowNew);
            ////  FIM Acrescentar a linha de produção

            PrevPerdas = dsResult.Tables[2].Clone();
            foreach (DataColumn col in PrevPerdas.Columns)
            {
                if ((col.ColumnName.ToUpper() != "ESTRAGOS") && (col.ColumnName.ToUpper() != "NUM"))
                // && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                {
                    col.DataType = Type.GetType("System.Double");
                }
            }
            foreach (DataRow oRow in dsResult.Tables[2].Rows)
            {
                oRowNew = PrevPerdas.NewRow();
                foreach (DataColumn col in dsResult.Tables[2].Columns)
                {
                    if ((col.ColumnName.ToUpper() != "ESTRAGOS") && (col.ColumnName.ToUpper() != "NUM")
                                              ) //&& (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA")
                    {
                        oRowNew[col.ColumnName] = Math.Round(Convert.ToDouble(oRow[col.ColumnName]) / divisorPlantas, 2);
                    }
                    else
                    {
                        oRowNew[col.ColumnName] = oRow[col.ColumnName];
                    }
                }
                PrevPerdas.Rows.Add(oRowNew);
            }

        }
        private void configureVies()
        {


            MonteGrids();

            tabControl1.Visible = true;

            oFrutos.oDataGridView = dgvFrutos;
            bmFrutos.DataSource = PrevFrutos;
            dgvFrutos.DataSource = bmFrutos;
            oFrutos.ConfigureDBGridView();

            // dgvFrutos.TopLeftHeaderCell.Value = "Frutos";



            oPecos.oDataGridView = dgvPecos;
            bmPecos.DataSource = PrevPerdas.AsEnumerable().Where(r => r.Field<System.Int64>("num") < 5).AsDataView();
            dgvPecos.DataSource = bmPecos;
            oPecos.ConfigureDBGridView();

            oVassouras.oDataGridView = dgvVassouras;
            bmVassouras.DataSource = PrevPerdas.AsEnumerable().Where(r => r.Field<System.Int64>("num") != 2).AsDataView();
            dgvVassouras.DataSource = bmVassouras;
            oVassouras.ConfigureDBGridView();

            oOutros.oDataGridView = dgvOutros;
            bmOutros.DataSource = PrevPerdas.AsEnumerable().AsDataView();
            dgvOutros.DataSource = bmOutros;
            oOutros.ConfigureDBGridView();


            //dgvFrutos.AutoSize = true;
            foreach (DataGridViewColumn col in dgvFrutos.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                //col.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (col.Index == 0)
                {
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                }
                else
                {
                    col.Width = 61;
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize - 1, FontStyle.Regular);
                }
            }

            dgvFrutos.Columns[0].Frozen = true;
            foreach (DataGridViewRow orow in dgvFrutos.Rows)
            {
                orow.Height = 25;
            }

            foreach (DataGridViewRow orow in dgvFrutos.Rows)
            {
                double maxValue = 0;
                dicMaxFrutos.TryGetValue(orow.Cells[0].Value.ToString().ToUpper(), out maxValue);

                foreach (DataGridViewCell cel in orow.Cells)
                {
                    if (cel.ColumnIndex == 0)
                    {
                        //   cel.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                        continue;
                    }
                    if (cel.Value == DBNull.Value)
                    {
                        cel.Value = 0;
                    }
                    double valor = Convert.ToDouble(cel.Value);

                    var Start = System.Drawing.Color.FromArgb(255, 0, 255, 0);
                    var Center = System.Drawing.Color.FromArgb(255, 255, 165, 0);
                    var End = System.Drawing.Color.FromArgb(255, 255, 0, 0);
                    double perc = Math.Round((double)valor / (double)maxValue, 2);
                    var Pick = GradientPick(perc, Start, Center, End);
                    cel.Style.BackColor = Pick;// Color.FromArgb(255, 0, 255, 0);

                    cel.Style.ForeColor = Color.Black;
                    cel.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    cel.Style.Font
                        = new Font("Segoe UI", fontSize);// FontStyle.Bold

                    if ((Pick.R > 200) && (Pick.G < 100))
                    {
                        cel.Style.ForeColor = Color.White;
                    }
                    else
                    {
                        cel.Style.ForeColor = Color.Black;
                    }
                }
            }
            foreach (DataGridViewColumn col in dgvPecos.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (col.Index == 0)
                {
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                }
                else
                {
                    col.Width = 61;
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize - 1, FontStyle.Regular);
                }
            }

            dgvPecos.Columns[0].Frozen = true;
            foreach (DataGridViewRow orow in dgvPecos.Rows)
            {
                orow.Height = 25;
            }

            foreach (DataGridViewRow orow in dgvPecos.Rows)
            {
                double maxValue = 0;
                dicMaxPecos.TryGetValue(orow.Cells[0].Value.ToString().ToUpper(), out maxValue);

                foreach (DataGridViewCell cel in orow.Cells)
                {
                    if (cel.ColumnIndex == 0)
                    {
                        //   cel.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                        continue;
                    }

                    double valor = Convert.ToDouble(cel.Value);

                    var Start = System.Drawing.Color.FromArgb(255, 0, 255, 0);
                    var Center = System.Drawing.Color.FromArgb(255, 255, 165, 0);
                    var End = System.Drawing.Color.FromArgb(255, 255, 0, 0);
                    double perc = Math.Round((double)valor / (double)maxValue, 2);
                    var Pick = GradientPickPerdas(perc, Start, Center, End);
                    cel.Style.BackColor = Pick;// Color.FromArgb(255, 0, 255, 0);

                    cel.Style.ForeColor = Color.Black;
                    cel.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    cel.Style.Font
                        = new Font("Segoe UI", fontSize);// FontStyle.Bold

                    if ((Pick.R > 200) && (Pick.G < 100))
                    {
                        cel.Style.ForeColor = Color.White;
                    }
                    else
                    {
                        cel.Style.ForeColor = Color.Black;
                    }
                }
            }
            foreach (DataGridViewColumn col in dgvVassouras.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (col.Index == 0)
                {
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                }
                else
                {
                    col.Width = 61;
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize - 1, FontStyle.Regular);
                }
            }

            dgvVassouras.Columns[0].Frozen = true;
            foreach (DataGridViewRow orow in dgvVassouras.Rows)
            {
                orow.Height = 25;
            }
            foreach (DataGridViewRow orow in dgvVassouras.Rows)
            {
                double maxValue = 0;
                dicMaxVassouras.TryGetValue(orow.Cells[0].Value.ToString().ToUpper(), out maxValue);

                foreach (DataGridViewCell cel in orow.Cells)
                {
                    if (cel.ColumnIndex == 0)
                    {
                        //   cel.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                        continue;
                    }

                    double valor = Convert.ToDouble(cel.Value);

                    var Start = System.Drawing.Color.FromArgb(255, 0, 255, 0);
                    var Center = System.Drawing.Color.FromArgb(255, 255, 165, 0);
                    var End = System.Drawing.Color.FromArgb(255, 255, 0, 0);
                    double perc = Math.Round((double)valor / (double)maxValue, 2);
                    var Pick = GradientPickPerdas(perc, Start, Center, End);
                    cel.Style.BackColor = Pick;// Color.FromArgb(255, 0, 255, 0);

                    cel.Style.ForeColor = Color.Black;
                    cel.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    cel.Style.Font
                        = new Font("Segoe UI", fontSize);// FontStyle.Bold

                    if ((Pick.R > 200) && (Pick.G < 100))
                    {
                        cel.Style.ForeColor = Color.White;
                    }
                    else
                    {
                        cel.Style.ForeColor = Color.Black;
                    }
                }
            }

            foreach (DataGridViewColumn col in dgvOutros.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (col.Index == 0)
                {
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                }
                else
                {
                    col.Width = 61;
                    col.HeaderCell.Style.Font = new Font("Segoe UI", fontSize - 1, FontStyle.Regular);
                }
            }

            dgvOutros.Columns[0].Frozen = true;
            foreach (DataGridViewRow orow in dgvOutros.Rows)
            {
                orow.Height = 25;
            }

            foreach (DataGridViewRow orow in dgvOutros.Rows)
            {
                double maxValue = 0;
                dicMaxOutros.TryGetValue(orow.Cells[0].Value.ToString().ToUpper(), out maxValue);

                foreach (DataGridViewCell cel in orow.Cells)
                {
                    if (cel.ColumnIndex == 0)
                    {
                        //   cel.Style.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                        continue;
                    }

                    double valor = Convert.ToDouble(cel.Value);

                    var Start = System.Drawing.Color.FromArgb(255, 0, 255, 0);
                    var Center = System.Drawing.Color.FromArgb(255, 255, 165, 0);
                    var End = System.Drawing.Color.FromArgb(255, 255, 0, 0);
                    double perc = Math.Round((double)valor / (double)maxValue, 2);
                    var Pick = GradientPickPerdas(perc, Start, Center, End);
                    cel.Style.BackColor = Pick;// Color.FromArgb(255, 0, 255, 0);

                    cel.Style.ForeColor = Color.Black;
                    cel.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    cel.Style.Font
                        = new Font("Segoe UI", fontSize);// FontStyle.Bold

                    if ((Pick.R > 200) && (Pick.G < 100))
                    {
                        cel.Style.ForeColor = Color.White;
                    }
                    else
                    {
                        cel.Style.ForeColor = Color.Black;
                    }
                }
            }
            
        }











        public void MonteGrids()
        {
            string formatNumero = "##,###,##0";

            if (porPlantas)
            {
                formatNumero = "###,##0.00";
            }

            oFrutos = new MonteGrid();
            oFrutos.Clear();
            oFrutos.AddValores("ESTAGIO", "FRUTOS", 21, "", false, 0, "");
            foreach (DataColumn col in PrevFrutos.Columns)
            {//PERC, FrutosPlanta
                if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM")
                       && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                {
                    string cabecalho = col.ColumnName.Substring(1).Replace('_', '/');
                    oFrutos.AddValores(col.ColumnName, cabecalho, 12, formatNumero, false, 0, "");
                }
            }
            dicMaxFrutos = new Dictionary<string, double>();

            foreach (DataRow oRow in PrevFrutos.Rows)
            {
                double max = 0;
                foreach (DataColumn col in PrevFrutos.Columns)
                {
                    if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM")
                       && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                    {
                        if (oRow[col.ColumnName] != DBNull.Value)
                        {
                            if ((col.DataType == Type.GetType("System.Double")) && (Convert.ToDouble(oRow[col.ColumnName]) > max))
                            {
                                max = Convert.ToDouble(oRow[col.ColumnName]);
                            }
                        }
                        
                    }

                }
                dicMaxFrutos.Add(oRow["ESTAGIO"].ToString().ToUpper(), max);
            }

            oPecos = new MonteGrid();
            oPecos.Clear();
            oPecos.AddValores("ESTRAGOS", "PECOS", 21, "", false, 0, "");
            foreach (DataColumn col in PrevPerdas.Columns)
            {//PERC, FrutosPlanta
                try
                {
                    if (col.ColumnName.ToUpper().Substring(0, 3).ToUpper() == "PEC")
                    {
                        oPecos.AddValores(col.ColumnName, col.ColumnName.Substring(4).Replace('_', '/'), 12, formatNumero, false, 0, "");
                    }

                }
                catch (Exception)
                {
                }
            }
            dicMaxPecos = new Dictionary<string, double>();
            foreach (DataRow oRow in PrevPerdas.Rows)
            {
                double max = 0;
                foreach (DataColumn col in PrevPerdas.Columns)
                {
                    if (col.ColumnName.ToUpper().Substring(0, 3).ToUpper() == "PEC")
                    {
                        if ((col.DataType == Type.GetType("System.Double")) && (Convert.ToDouble(oRow[col.ColumnName]) > max))
                        {
                            max = Convert.ToDouble(oRow[col.ColumnName]);
                        }
                    }
                }
                dicMaxPecos.Add(oRow["ESTRAGOS"].ToString().ToUpper(), max);
            }


            oVassouras = new MonteGrid();
            oVassouras.Clear();
            oVassouras.AddValores("ESTRAGOS", "VASSOURAS", 21, "", false, 0, "");
            foreach (DataColumn col in PrevPerdas.Columns)
            {//PERC, FrutosPlanta
                try
                {
                    if (col.ColumnName.ToUpper().Substring(0, 3).ToUpper() == "VAS")
                    {
                        oVassouras.AddValores(col.ColumnName, col.ColumnName.Substring(4).Replace('_', '/'), 12, formatNumero, false, 0, "");
                    }

                }
                catch (Exception)
                {
                }
            }
            dicMaxVassouras = new Dictionary<string, double>();
            foreach (DataRow oRow in PrevPerdas.Rows)
            {
                double max = 0;
                foreach (DataColumn col in PrevPerdas.Columns)
                {
                    if (col.ColumnName.ToUpper().Substring(0, 3).ToUpper() == "VAS")
                    {
                        if ((col.DataType == Type.GetType("System.Double")) && (Convert.ToDouble(oRow[col.ColumnName]) > max))
                        {
                            max = Convert.ToDouble(oRow[col.ColumnName]);
                        }
                    }
                }
                dicMaxVassouras.Add(oRow["ESTRAGOS"].ToString().ToUpper(), max);
            }


            oOutros = new MonteGrid();
            oOutros.Clear();
            oOutros.AddValores("ESTRAGOS", "Perdas,Ratos,Podres", 21, "", false, 0, "");
            foreach (DataColumn col in PrevPerdas.Columns)
            {//PERC, FrutosPlanta
                try
                {
                    if (col.ColumnName.ToUpper().Substring(0, 3).ToUpper() == "OUT")
                    {
                        oOutros.AddValores(col.ColumnName, col.ColumnName.Substring(4).Replace('_', '/'), 12, formatNumero, false, 0, "");
                    }

                }
                catch (Exception)
                {
                }
            }
            dicMaxOutros = new Dictionary<string, double>();
            foreach (DataRow oRow in PrevPerdas.Rows)
            {
                double max = 0;
                foreach (DataColumn col in PrevPerdas.Columns)
                {
                    if (col.ColumnName.ToUpper().Substring(0, 3).ToUpper() == "OUT")
                    {
                        if ((col.DataType == Type.GetType("System.Double")) && (Convert.ToDouble(oRow[col.ColumnName]) > max))
                        {
                            max = Convert.ToDouble(oRow[col.ColumnName]);
                        }
                    }
                }
                dicMaxOutros.Add(oRow["ESTRAGOS"].ToString().ToUpper(), max);
            }
        }




        public System.Drawing.Color GradientPick(double percentage, System.Drawing.Color Start, System.Drawing.Color Center, System.Drawing.Color End)
        {
            double corMAx = 255;
            double red = End.R;
            double green = Start.G;
            if (red > corMAx) red = corMAx;
            if (green > corMAx) green = corMAx;

            if (percentage > 1) percentage = 1;
            if (percentage >= 0 && percentage <= 1.00)
            {
                double max = corMAx;
                double min = 0;
                double number = percentage * corMAx;
                // Calculate color channels
                double range = (max - min) / 2;
                number -= max - range;
                double factor = corMAx / range;
                green = number < 0 ? number * factor : (corMAx - 30);

                red = number > 0 ? (range - number) * factor : (corMAx - 30);
                //if (red < 30) red = 30;
                if (red > (corMAx - 30)) red = corMAx - 30;
                // Create and return brush
                // SolidColorBrush brush = new SolidColorBrush(color);
                // return brush;
            }

            return System.Drawing.Color.FromArgb(255, (byte)red, (byte)green, 0);

        }


        public System.Drawing.Color GradientPickPerdas(double percentage, System.Drawing.Color Start, System.Drawing.Color Center, System.Drawing.Color End)
        {
            double corMAx = 255;
            double red = End.R;
            double green = Start.G;
            if (red > corMAx) red = corMAx;
            if (green > corMAx) green = corMAx;

            if (percentage > 1) percentage = 1;
            if (percentage >= 0 && percentage <= 1.00)
            {
                double max = corMAx;
                double min = 0;
                double number = percentage * corMAx;
                // Calculate color channels
                double range = (max - min) / 2;
                number -= max - range;
                double factor = corMAx / range;
                red = number < 0 ? number * factor : (corMAx - 30);
                green = number > 0 ? (range - number) * factor : (corMAx - 30);
                if (red > (corMAx - 30)) red = corMAx - 30;
            }

            return System.Drawing.Color.FromArgb(255, (byte)red, (byte)green, 0);
        }

        private void FrmPrevisao_Load(object sender, EventArgs e)
        {
            DateTime data = Convert.ToDateTime(dtDtaColeta_Coleta.Rows[0]["dtaColeta"]);
            int coleta = Convert.ToInt32(dtDtaColeta_Coleta.Rows[0]["Coleta"]);
            DateTime AnoAnteriorDtaColeta = dtDtaColeta_Coleta.AsEnumerable().Where(a => a.Field<System.Int64>("coleta") == (coleta - 17)).Select(r => r.Field<DateTime>("dtaColeta")).FirstOrDefault();
            if (Math.Abs((data.AddYears(-1) - AnoAnteriorDtaColeta).Days) > 12)
            {
                AnoAnteriorDtaColeta = dtDtaColeta_Coleta.AsEnumerable().Where(a => a.Field<System.Int64>("coleta") == (coleta - 18)).Select(r => r.Field<DateTime>("dtaColeta")).FirstOrDefault();
            }

            dtDate2.Value = data;
            dtDate1.Value = AnoAnteriorDtaColeta;
        }

        private void cbPorPlanta_CheckedChanged(object sender, EventArgs e)
        {
            if ((dsResult == null) || (dsResult.Tables.Count == 0))
            {
                return;
            }
            if (cbPorPlanta.Checked)
            {
                porPlantas = true;

            }
            else
            {
                porPlantas = false;
            }
            Cursor = Cursors.WaitCursor;
            PrepareTabelas();
            configureVies();
            Cursor = Cursors.Default;
        }

        /// Graficos
        private void ConstruaGraficos()
        {
            tabControl2.Visible = false;
            
            if (dgvFrutos.Rows.Count == 0)
            {
                lstGraphicos.Clear();
                return;
            }
            JuntaAsDuasPesquisas();
            AltereCamposdtJunte();

            // MIGRADO: Limpar gráficos antigos
            foreach (System.Windows.Forms.Control otab in tabControl2.Controls)
            {
                foreach (System.Windows.Forms.Control ocontrol in otab.Controls)
                {
                    if (ocontrol is LiveChartsCore.SkiaSharpView.WinForms.CartesianChart)
                    {
                        otab.Controls.Remove(ocontrol);
                    }
                }
                tabControl2.Controls.Remove(otab);
            }
            tabControl2.TabPages.Clear();

            // MIGRADO v2 + checkbox legend: criar charts + painéis laterais via TableLayoutPanel
            lstGraphicos.Clear();
            lstPainelLegenda.Clear();

            // ---- Aba "Geral" ----
            var chart0 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            chart0.LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden; // legenda agora no painel WinForms
            lstGraphicos.Add(chart0);

            var painel0 = ClassGraficosV2.CriaPainelLegendaCheckbox();
            lstPainelLegenda.Add(painel0);

            var tabGeral = new TabPage("Geral");
            tabGeral.Controls.Add(ClassGraficosV2.BuildLayoutGraficoLegenda(chart0, painel0));
            tabControl2.Controls.Add(tabGeral);

            ReconstruaGraficos0();
            ClassGraficosV2.PopulaLegendaCheckbox(chart0, painel0, SeriesRemovidasTitulos, OnLegendaToggled);
            tabGeral.Refresh();

            // ---- Aba "Participação" ----
            var chart1 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            chart1.LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
            lstGraphicos.Add(chart1);

            var painel1 = ClassGraficosV2.CriaPainelLegendaCheckbox();
            lstPainelLegenda.Add(painel1);

            var tabParticip = new TabPage("Participação");
            tabParticip.Controls.Add(ClassGraficosV2.BuildLayoutGraficoLegenda(chart1, painel1));
            tabControl2.Controls.Add(tabParticip);
            
            
            bmDados = new BindingSource();

          
            oDados = new MonteGrid();
            oDados.Clear();
            foreach (DataColumn col in dtJunteAlter.Columns)
            {//PERC, FrutosPlanta
                try
                {
                    if ((col.ColumnName.ToUpper() != "DTACOLETA") )
                    {
                        oDados.AddValores(col.ColumnName, col.ColumnName, 9, "##,##0.00", false, 0, "");
                    }
                    else { oDados.AddValores(col.ColumnName, col.ColumnName, 9, "dd/MM/yyyy", false, 0, "");} 


                }
                catch (Exception)
                {
                }
            }

            
            oDados.oDataGridView = dgvDados;
            bmDados.DataSource = dtJunteAlter;
            dgvDados.DataSource = bmDados;
            oDados.ConfigureDBGridView();


            tabControl2.Controls.Add(new TabPage("Dados"));
            tabControl2.Controls[tabControl2.Controls.Count - 1].Controls.Add(dgvDados);

            //if (menuItem_Arroba.Checked)
            // (lstGraphicos[1] as LiveCharts.WinForms.CartesianChart).AxisY[0].Title = "Produçao Cacau (%)";
            //else
            //  (lstGraphicos[1] as LiveCharts.WinForms.CartesianChart).AxisY[0].Title = "Produçao Cacau (%)";
            (tabControl2.Controls[tabControl2.Controls.Count - 1] as TabPage).AutoScroll = true;








            ReconstruaGraficos1();

            // Popular checkbox do painel da Participação (similar ao Geral, agora que Series está atribuído)
            if (lstGraphicos.Count > 1 && lstPainelLegenda.Count > 1)
                ClassGraficosV2.PopulaLegendaCheckbox(lstGraphicos[1], lstPainelLegenda[1], SeriesRemovidasTitulos, OnLegendaToggled);



            tabControl2.Controls[tabControl2.Controls.Count - 1].Refresh();

            // FIX v2: Reset do tracking de charts recomputados (nova consulta = chance de tudo)
            chartsRecomputedFP.Clear();

            // Anexar handler APENAS UMA VEZ (ConstruaGraficos pode ser chamado varias vezes ao
            // longo da sessao se o usuario fizer novas consultas; ja a SelectedIndexChanged so
            // queremos uma assinatura).
            if (!_tabHandlerAttachedFP)
            {
                tabControl2.SelectedIndexChanged += TabControl2_RecomputeOnFirstActivation;
                _tabHandlerAttachedFP = true;
            }

            tabControl2.Visible = true;
        }

        /// <summary>
        /// Callback chamado quando o usuário marca/desmarca um checkbox no painel de legenda.
        /// Sincroniza visibilidade das séries em todos os charts, recomputa valores normalizados
        /// do gráfico de Participação (re-normalização em %), e atualiza o estado dos checkboxes
        /// nos painéis (caso o usuário tenha clicado em um, o outro reflete).
        /// </summary>
        private void OnLegendaToggled()
        {
            if (_suprimeHandlerLegenda) return;
            try
            {
                _suprimeHandlerLegenda = true;
                SincronizaIsVisibleEntreCharts();
                RecomputaValoresGraficoParticipacao();
                SincronizaCheckboxesEntrePaineis();
            }
            finally
            {
                _suprimeHandlerLegenda = false;
            }
        }

        private void SincronizaIsVisibleEntreCharts()
        {
            foreach (var chart in lstGraphicos)
            {
                if (chart?.Series == null) continue;
                foreach (var serie in chart.Series)
                {
                    if (serie == null || string.IsNullOrEmpty(serie.Name)) continue;
                    serie.IsVisible = !SeriesRemovidasTitulos.Contains(serie.Name);
                }
            }
        }

        private void RecomputaValoresGraficoParticipacao()
        {
            if (lstGraphicos.Count <= 1) return;
            var chart = lstGraphicos[1];
            if (chart?.Series == null || dtJunte == null) return;

            var totaisVisiveis = CalculaTotaisVisiveisFP(SeriesRemovidasTitulos);
            var colsRelevantes = dtJunte.Columns.Cast<DataColumn>()
                .Where(c => {
                    var nome = c.ColumnName.ToUpper();
                    return nome != "ESTAGIO" && nome != "NUM" && nome != "PERC" && nome != "FRUTOSPLANTA";
                }).ToList();

            foreach (var serie in chart.Series.OfType<StackedColumnSeries<double>>())
            {
                // Encontrar a row do estágio na tabela
                var row = dtJunte.AsEnumerable()
                    .FirstOrDefault(r => (r["ESTAGIO"]?.ToString() ?? "") == serie.Name);
                if (row == null) continue;

                var newValues = new double[colsRelevantes.Count];
                for (int i = 0; i < colsRelevantes.Count; i++)
                {
                    if (row[colsRelevantes[i].ColumnName] == DBNull.Value) { newValues[i] = 0; continue; }
                    try
                    {
                        double quant = Math.Round(Convert.ToDouble(row[colsRelevantes[i].ColumnName]), 0);
                        if (i < totaisVisiveis.Count && totaisVisiveis[i] > 0)
                            newValues[i] = (quant / totaisVisiveis[i]) * 100.0;
                        else
                            newValues[i] = 0;
                    }
                    catch { newValues[i] = 0; }
                }

                serie.Values = newValues;
            }
        }

        private void SincronizaCheckboxesEntrePaineis()
        {
            foreach (var painel in lstPainelLegenda)
            {
                if (painel == null) continue;
                foreach (System.Windows.Forms.Control ctrl in painel.Controls)
                {
                    if (!(ctrl is System.Windows.Forms.CheckBox cb)) continue;
                    string titulo = (cb.Tag as string) ?? cb.Text;
                    bool deveriaEstarChecked = !SeriesRemovidasTitulos.Contains(titulo);
                    if (cb.Checked != deveriaEstarChecked)
                        cb.Checked = deveriaEstarChecked;
                }
            }
        }

        /// <summary>
        /// Handler de SelectedIndexChanged do tabControl2 (sub-tabs Geral / Participacao / Dados).
        /// Na PRIMEIRA vez que o usuario ativa cada sub-tab, re-executa a logica de Reconstrua* —
        /// isso forca LiveChartsCore v2 a recomputar layout e renderizar (workaround para charts
        /// inicializados em tabs inativas que cacheiam estado errado).
        /// </summary>
        private void TabControl2_RecomputeOnFirstActivation(object sender, EventArgs e)
        {
            int idx = tabControl2.SelectedIndex;
            if (idx < 0 || idx >= lstGraphicos.Count) return;
            if (chartsRecomputedFP.Contains(idx)) return;
            chartsRecomputedFP.Add(idx);

            try
            {
                if (idx == 0)
                    ReconstruaGraficos0();
                else if (idx == 1)
                    ReconstruaGraficos1();

                // Repopular painel de legenda do chart correspondente — closures dos checkboxes
                // antigos podem apontar para Series substituídas; refresh garante que todos os
                // checkboxes referenciem as Series atuais.
                if (idx < lstPainelLegenda.Count && lstPainelLegenda[idx] != null)
                    ClassGraficosV2.PopulaLegendaCheckbox(
                        lstGraphicos[idx], lstPainelLegenda[idx], SeriesRemovidasTitulos, OnLegendaToggled);

                lstGraphicos[idx].Invalidate();
                lstGraphicos[idx].Refresh();
            }
            catch { /* defensivo */ }
        }

        // MIGRADO: ReconstruaGraficos0 para LiveChartsCore 2.0
        private void ReconstruaGraficos0()
        {
            List<string> list = new List<string>();

            foreach (var ano in lstDataSet[1].Tables[4].AsEnumerable().OrderBy(a => a.Field<DateTime>("dtaColeta1")))
            {
                list.Add(ano.Field<DateTime>("dtaColeta1").ToString("dd/MM/yy"));
            }
            foreach (var ano in lstDataSet[0].Tables[4].AsEnumerable().OrderBy(a => a.Field<DateTime>("dtaColeta1")))
            {
                list.Add(ano.Field<DateTime>("dtaColeta1").ToString("dd/MM/yy"));
            }

            // MIGRADO v2: passar SeriesRemovidasTitulos preserva séries desmarcadas
            var series = SeriesV2(0, SeriesRemovidasTitulos);
            ClassGraficosV2.ConstruaGrafico(lstGraphicos[0], 0, series);
            // Legenda interna fica hidden — painel WinForms é a legenda interativa
            lstGraphicos[0].LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;

            // MIGRADO: Configurar eixos com LiveChartsCore 2.0
            lstGraphicos[0].XAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Datas Coleta",
                    Labels = list.ToArray(),
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    SeparatorsAtCenter = false,
                    ForceStepToMin = true,
                    MinStep = 2.0
                }
            };

            lstGraphicos[0].YAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Frutos Estágios(unid)",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    Labeler = value => value.ToString("N0")
                }
            };

        }


        // MIGRADO: ReconstruaGraficos1 para LiveChartsCore 2.0
        private void ReconstruaGraficos1()
        {
            List<string> list = new List<string>();
            foreach (var ano in lstDataSet[1].Tables[4].AsEnumerable().OrderBy(a => a.Field<DateTime>("dtaColeta1")))
            {
                list.Add(ano.Field<DateTime>("dtaColeta1").ToString("dd/MM/yy"));
            }
            foreach (var ano in lstDataSet[0].Tables[4].AsEnumerable().OrderBy(a => a.Field<DateTime>("dtaColeta1")))
            {
                list.Add(ano.Field<DateTime>("dtaColeta1").ToString("dd/MM/yy"));
            }

            // MIGRADO v2: idem - preserva séries desmarcadas
            var series = SeriesV2(1, SeriesRemovidasTitulos);
            ClassGraficosV2.ConstruaGraficoPercent(lstGraphicos[1], 1, series);
            lstGraphicos[1].LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;

            // MIGRADO: Configurar eixos
            lstGraphicos[1].XAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Datas Coleta",
                    Labels = list.ToArray(),
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinStep = 2.0
                }
            };

            lstGraphicos[1].YAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Frutos Estagios(%)",
                    NameTextSize = 14,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,
                    MinLimit = 0,
                    // Formatação percentual (multiplica por 100)
                    Labeler = value => (100 * value).ToString("N1") + "%"
                }
            };
        }

        /// Rotinas Graficos <summary>
        /// Rotinas Graficos
        /// 
        /// 
        /// </summary>
        /// <param name="tipo"></param>
        /// <param name="TitulosRemovidos"></param>
        /// <returns></returns>
        /// Rotinas Graficos

        // MIGRADO: Novo método SeriesV2 para LiveChartsCore 2.0
        // tipo = 0 -> Line/Column (Geral)   |   tipo = 1 -> StackedColumn percentual (Participação)
        // TitulosRemovidos: lista de estágios desmarcados pelo usuário (definem IsVisible e
        //   também são excluídos do total de normalização para tipo=1).
        private ISeries[] SeriesV2(int tipo = 0, List<string> TitulosRemovidos = null)
        {
            int codCor = 0;
            List<ISeries> seriesList = new List<ISeries>();

            int lim = ProduzidoDtaColheitas.Rows.Count;

            if (dtJunte == null) return seriesList.ToArray();
            DataView oView = dtJunte.AsDataView();

            // Para tipo=1: pré-calcular totais por coluna considerando apenas estágios visíveis
            // (escala 0..100, igual ao WinFrmMain). Sem isso o stack não soma 100%.
            List<double> totaisPorColuna = (tipo == 1) ? CalculaTotaisVisiveisFP(TitulosRemovidos) : null;

            foreach (DataRowView row in oView)
            {
                GraficoModelo omodel = new GraficoModelo { local = row["ESTAGIO"].ToString() };
                int cod = codCor++;

                // Para cada coluna desta linha poe o valor na lista
                foreach (DataColumn col in dtJunte.Columns)
                {
                    if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM")
                                          && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                    {
                        if (row[col.ColumnName] == DBNull.Value) { continue; }
                        omodel.quant.Add(Math.Round(Convert.ToDouble(row[col.ColumnName]), 0));
                    }
                }

                bool visivel = !(TitulosRemovidos != null && TitulosRemovidos.Contains(omodel.local));

                if (tipo == 0)
                {
                    if ((lim - 1) != 0)
                    {
                        seriesList.Add(new LineSeries<double>
                        {
                            Name = omodel.local,
                            Values = omodel.quant.ToArray(),
                            Fill = null,
                            Stroke = new SolidColorPaint(ClassGraficosV2.CorEstagioSK(cod)) { StrokeThickness = 2 },
                            GeometrySize = 10,
                            GeometryFill = new SolidColorPaint(SKColors.White),
                            GeometryStroke = new SolidColorPaint(ClassGraficosV2.CorEstagioSK(cod)) { StrokeThickness = 2 },
                            IsVisible = visivel
                        });
                    }
                    else
                    {
                        seriesList.Add(new ColumnSeries<double>
                        {
                            Name = omodel.local,
                            Values = omodel.quant.ToArray(),
                            Fill = new SolidColorPaint(ClassGraficosV2.CorEstagioASK(cod)),
                            Stroke = new SolidColorPaint(ClassGraficosV2.CorEstagioSK(cod)) { StrokeThickness = 2 },
                            IsVisible = visivel
                        });
                    }
                }
                else if (tipo == 1)
                {
                    // Normalizar valores como % (0..100) do total VISÍVEL por coluna.
                    double[] valoresNormalizados = new double[omodel.quant.Count];
                    for (int i = 0; i < omodel.quant.Count; i++)
                    {
                        if (totaisPorColuna != null && i < totaisPorColuna.Count && totaisPorColuna[i] > 0)
                            valoresNormalizados[i] = (omodel.quant[i] / totaisPorColuna[i]) * 100.0;
                        else
                            valoresNormalizados[i] = 0;
                    }

                    seriesList.Add(new StackedColumnSeries<double>
                    {
                        Name = omodel.local,
                        Values = valoresNormalizados,
                        Fill = new SolidColorPaint(ClassGraficosV2.CorEstagioASK(cod)),
                        Stroke = new SolidColorPaint(ClassGraficosV2.CorEstagioSK(cod)) { StrokeThickness = 2 },
                        IsVisible = visivel
                    });
                }
            }

            return seriesList.ToArray();
        }

        /// <summary>
        /// Calcula totais por coluna considerando apenas estágios VISÍVEIS (não em titulosRemovidos).
        /// Usado para normalizar o gráfico de Participação como %.
        /// </summary>
        private List<double> CalculaTotaisVisiveisFP(List<string> titulosRemovidos)
        {
            List<double> totais = new List<double>();
            if (dtJunte == null) return totais;

            // Conta colunas relevantes (excluindo metadata)
            var colsRelevantes = dtJunte.Columns.Cast<DataColumn>()
                .Where(c => {
                    var nome = c.ColumnName.ToUpper();
                    return nome != "ESTAGIO" && nome != "NUM" && nome != "PERC" && nome != "FRUTOSPLANTA";
                }).ToList();

            for (int i = 0; i < colsRelevantes.Count; i++) totais.Add(0);

            foreach (DataRowView row in dtJunte.AsDataView())
            {
                string estagio = row["ESTAGIO"]?.ToString() ?? "";
                if (titulosRemovidos != null && titulosRemovidos.Contains(estagio))
                    continue;

                for (int i = 0; i < colsRelevantes.Count; i++)
                {
                    if (row[colsRelevantes[i].ColumnName] == DBNull.Value) continue;
                    try { totais[i] += Math.Round(Convert.ToDouble(row[colsRelevantes[i].ColumnName]), 0); }
                    catch { }
                }
            }

            return totais;
        }

        private void JuntaAsDuasPesquisas()
        {
            Dictionary<string, double> dicMaxFrutos = new Dictionary<string, double>();
            if ((lstDataSet.Count == 0) || (lstDataSet.Count == 1) || (lstDataSet[1] == null))
            {
                return;
            }

            dtJunte = lstDataSet[1].Tables[0].Clone();
            dtJunte.TableName = "Junte";
           // dtJunte.Columns.Add("ID", typeof(int));
            dtJunte.Columns.Remove("PERC");
            dtJunte.Columns.Remove("FRUTOSPLANTA");
            foreach (DataColumn col in lstDataSet[0].Tables[0].Columns)
            {
                if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM")
                       && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                {   // inclui as colunas da primeira pesquisa
                    dtJunte.Columns.Add(col.ColumnName, col.DataType);
                }
            }
           /* dtJunte.PrimaryKey = new DataColumn[] { dtJunte.Columns["ID"] };
            dtJunte.Columns["ID"].AutoIncrement = true;
            dtJunte.Columns["ID"].AutoIncrementSeed = 0;
            dtJunte.Columns["ID"].AutoIncrementStep = 1;*/
            double max = 0;
            
            // Inclui 1 linha com os valores das colunas tabela 4 de Produtos da pesquisa mais com as datas mais antigas
            DataRow dataRow = dtJunte.NewRow();
            dataRow["NUM"] = 8;
            dataRow["ESTAGIO"] = divisorPlantas == 1 ? "Produzido" : "Produzido";        // "Produzido(frutos/pl)";
            foreach (DataRow dataRow2 in lstDataSet[1].Tables[4].Rows)
            {
                DateTime dtaColheita = Convert.ToDateTime(dataRow2["dtaColeta1"]);
                string campo = "";
                try
                {
                    campo = dtaColheita.ToString("_dd_MM_yyyy");
                }
                catch (Exception)
                {
                    continue;

                }
                double vlr = Convert.ToDouble(dataRow2["Kilos"]);
                dataRow[campo] = vlr;
                if (vlr > max)
                {
                    max = vlr;
                }
            }
            // Inclui as colunas Produto mais recentes            
            foreach (DataRow dataRow2 in lstDataSet[0].Tables[4].Rows)
            {
                DateTime dtaColheita = Convert.ToDateTime(dataRow2["dtaColeta1"]);
                string campo = "";
                try
                {
                    campo = dtaColheita.ToString("_dd_MM_yyyy");
                }
                catch (Exception)
                {
                    continue;

                }
                double vlr = Convert.ToDouble(dataRow2["Kilos"]);
                dataRow[campo] = vlr;
                if (vlr > max)
                {
                    max = vlr;
                }
            }
            dtJunte.Rows.Add(dataRow);
            dicMaxFrutos.Add(dataRow["ESTAGIO"].ToString().ToUpper(), max);
            max = 0;


            // MEDIOS
            double totalMedios = 0;
            dataRow = dtJunte.NewRow();
            dataRow["ESTAGIO"] = "Medio";
            foreach (DataSet dataSet in lstDataSet)
            {
                DataTable otable = dataSet.Tables[0];
                foreach (DataColumn col in otable.Columns)
                {
                    if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM") && (col.ColumnName.ToUpper() != "ID")
                           && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                    {

                        double vlr =
                           otable.AsEnumerable().Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "MED"
                           ).Sum(r => Convert.ToDouble(r[col.ColumnName]));
                        dataRow[col.ColumnName] = vlr;
                        totalMedios = totalMedios + vlr;
                        if (vlr > max)
                        {
                            max = vlr;
                        }
                    }
                }
            }

            dtJunte.Rows.Add(dataRow);
            dicMaxFrutos.Add(dataRow["ESTAGIO"].ToString().ToUpper(), max);
            max = 0;


            /// Adultos
            dataRow = dtJunte.NewRow();
            dataRow["ESTAGIO"] = "Adultos";
            double totalAdultos = 0;
            foreach (DataSet dataSet in lstDataSet)
            {
                DataTable otable = dataSet.Tables[0];

                foreach (DataColumn col in otable.Columns)
                {
                    if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM") && (col.ColumnName.ToUpper() != "ID")
                            && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                    {

                        double vlr =
                           otable.AsEnumerable().Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "ADU"
                           ).Sum(r => Convert.ToDouble(r[col.ColumnName]));
                        dataRow[col.ColumnName] = vlr;
                        totalAdultos = totalAdultos + vlr;
                        if (vlr > max)
                        {
                            max = vlr;
                        }
                    }
                }
            }
            dtJunte.Rows.Add(dataRow);
            dicMaxFrutos.Add(dataRow["ESTAGIO"].ToString().ToUpper(), max);
            max = 0;

            // MEDIOS e Adultos
            dataRow = dtJunte.NewRow();
            dataRow["ESTAGIO"] = "Medios e Adultos";
            double totalAdultosMedios = 0;
            foreach (DataSet dataSet in lstDataSet)
            {
                DataTable otable = dataSet.Tables[0];
                foreach (DataColumn col in otable.Columns)
                {
                    if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM") && (col.ColumnName.ToUpper() != "ID")
                                                                     && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                    {

                        double vlr =
                           otable.AsEnumerable().Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "ADU"
                           || a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "MED"
                           ).Sum(r => Convert.ToDouble(r[col.ColumnName]));
                        dataRow[col.ColumnName] = vlr;
                        totalAdultosMedios = totalAdultosMedios + vlr;
                        if (vlr > max)
                        {
                            max = vlr;
                        }
                    }
                }
            }
            // lstmap.Add(dataRow["ESTAGIO"].ToString().ToUpper(), totalAdultosMedios);
            dtJunte.Rows.Add(dataRow);



            dtJunte.AcceptChanges();
            dicMaxFrutos.Add(dataRow["ESTAGIO"].ToString().ToUpper(), max);
            max = 0;

            dtJunteAbsoluto = dtJunte.Copy();


            foreach (DataRow oRowJunte in dtJunte.Rows)
            {
                double maxValue = 0;
                dicMaxFrutos.TryGetValue(oRowJunte["ESTAGIO"].ToString().ToUpper(), out maxValue);
                if (maxValue == 0)
                    continue;

                foreach (DataColumn col in dtJunte.Columns)
                {

                    if ((col.ColumnName.ToUpper() != "ESTAGIO") && (col.ColumnName.ToUpper() != "NUM") && (col.ColumnName.ToUpper() != "ID")
                      && (col.ColumnName.ToUpper() != "PERC") && (col.ColumnName.ToUpper() != "FRUTOSPLANTA"))
                    {
                        if (oRowJunte[col.ColumnName] == DBNull.Value)
                            continue;
                        oRowJunte.BeginEdit();
                        oRowJunte[col.ColumnName] = Math.Round((Convert.ToDouble(oRowJunte[col.ColumnName]) / maxValue) * 100, 2);
                        oRowJunte.EndEdit();
                    }
                }

            }
            dtJunte.AcceptChanges();

        }
        private void AltereCamposdtJunte()
        {
            dtJunteAlter = new DataTable();
            dtJunteAlter.Columns.Add("DtaColeta", typeof(string));
            dtJunteAlter.Columns.Add("Produzido", typeof(double));
            dtJunteAlter.Columns.Add("Medio", typeof(double));
            dtJunteAlter.Columns.Add("Adultos", typeof(double));
            dtJunteAlter.Columns.Add("Medios_Adultos", typeof(double));
            dtJunteAlter.Columns.Add("AbsProduzido", typeof(double));
            dtJunteAlter.Columns.Add("AbsMedio", typeof(double));
            dtJunteAlter.Columns.Add("AbsAdultos", typeof(double));
            dtJunteAlter.Columns.Add("AbsMedios_Adultos", typeof(double));



            DataRow orowProd = dtJunte.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 4).ToUpper() == "PROD").FirstOrDefault();
            DataRow orowMed = dtJunte.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "MED").FirstOrDefault();
            DataRow orowAdu = dtJunte.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "ADU").FirstOrDefault();
            DataRow orowMedAdu = dtJunte.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").ToUpper() == "MEDIOS E ADULTOS").FirstOrDefault();

            // Valores Absolutos
            DataRow orowProdAbs = dtJunteAbsoluto.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 4).ToUpper() == "PROD").FirstOrDefault();
            DataRow orowMedAbs = dtJunteAbsoluto.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "MED").FirstOrDefault();
            DataRow orowAduAbs = dtJunteAbsoluto.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").Substring(0, 3).ToUpper() == "ADU").FirstOrDefault();
            DataRow orowMedAduAbs = dtJunteAbsoluto.AsEnumerable()
                        .Where(a => a.Field<System.String>("ESTAGIO").ToUpper() == "MEDIOS E ADULTOS").FirstOrDefault();



            foreach (DataColumn col in dtJunte.Columns)
            {
                if ((col.ColumnName.ToUpper() == "ESTAGIO") || (col.ColumnName.ToUpper() == "NUM") || (col.ColumnName.ToUpper() == "ID")
                  || (col.ColumnName.ToUpper() == "PERC") || (col.ColumnName.ToUpper() == "FRUTOSPLANTA"))
                    continue;
                        if (orowProd[col.ColumnName] == DBNull.Value)
                            continue;
                        DataRow dataRow = dtJunteAlter.NewRow();
                        dataRow["DtaColeta"] = col.ColumnName;
                        dataRow["Produzido"] = Convert.ToDouble(orowProd[col.ColumnName]);
                        dataRow["Medio"] = Convert.ToDouble(orowMed[col.ColumnName]);
                        dataRow["Adultos"] = Convert.ToDouble(orowAdu[col.ColumnName]);
                        dataRow["Medios_Adultos"] = Convert.ToDouble(orowMedAdu[col.ColumnName]);
                     // absolutos
                        dataRow["AbsProduzido"] = Convert.ToDouble(orowProdAbs[col.ColumnName]);
                        dataRow["AbsMedio"] = Convert.ToDouble(orowMedAbs[col.ColumnName]);
                        dataRow["AbsAdultos"] = Convert.ToDouble(orowAduAbs[col.ColumnName]);
                        dataRow["AbsMedios_Adultos"] = Convert.ToDouble(orowMedAduAbs[col.ColumnName]);


                dtJunteAlter.Rows.Add(dataRow);
            }
            dtJunteAlter.AcceptChanges();
        }   


    }

}

