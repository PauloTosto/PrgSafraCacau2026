using ClassFiltroEdite;
using PrjSafraCacauNOVO.Servicos;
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
    public partial class FrmDisponivel : Form
    {
        private MonteGrid monteGrid;
        public FrmDisponivel(DateTime inicio, DateTime fim)
        {
            InitializeComponent();
            dtData1.Value = inicio;
            dtData1.Value = new DateTime(fim.Year, fim.Month, 1);
            dtData2.Value = fim;
            Monte();
        }
        private void Monte()
        {
            monteGrid = new MonteGrid();    
            monteGrid.Clear();
            monteGrid.AddValores("DESCRICAO", "Descrição", 40, "", false, 0, "");
            monteGrid.AddValores("SDOANT", "Sdo Anterior", 12, "##,###,##0", true, 0, "");
            monteGrid.AddValores("ENTRADAS", "Entradas", 12, "##,###,##0", true, 0, "");
            monteGrid.AddValores("SAIDAS", "Saidas", 12, "##,###,##0", true, 0, "");
            monteGrid.AddValores("SDOATUAL", "Sdo Atual", 12, "##,###,##0", true, 0, "");
        }


        private async void BtnConsulta_Click(object sender, EventArgs e)
        {
            DateTime dataDe, dataAte;
            dataDe = dtData1.Value;
            dataAte = dtData2.Value;
            // http://localhost:5001/api/LinhaTempo/1?param=Inicio=2018-12-01;Fim=2019-03-31;AtualTarefa=0;SP_NUMERO=402;
            // DataSet result = new DataSet();

            // Passou a usar a versao LONG (registry-driven pela tabela PROD_TIPO): gera as linhas por
            // tipo dinamicamente, INCLUINDO TIPO1 (cod 31) e qualquer tipo futuro ativo. E a MESMA SP que
            // o ProducaoApp usa (fonte unica de verdade). NAO toca a sp_Disponivel_Novo/211 que o Delphi
            // consome -> Delphi segue intacto. Colunas de saida (DESCRICAO/SDOANT/ENTRADAS/SAIDAS/SDOATUAL)
            // sao compativeis com o grid montado abaixo.
            string ini = dataDe.ToString("yyyy-MM-dd");
            string fim = dataAte.ToString("yyyy-MM-dd");
            string exec = "EXEC [relatorio.sp_Disponivel_Novo_Long] '" + ini + "','" + fim + "','  1'";
            List<string> list = new List<string>() { exec };
            try
            {
                DataSet odataset = await ApiServices.Api_QueryMulti(list);
                if ((odataset != null) && (odataset.Tables.Count > 0))
                {
                    // para ficar comp9atível com o Delphi é necessário atualizar o sdoatual
                    DataTable dtModificada = new DataTable();
                    foreach (DataColumn col in odataset.Tables[0].Columns)
                    {
                        DataColumn col1 = new DataColumn();
                        col1.ColumnName = col.ColumnName;
                        col1.DataType = col.DataType;
                        col1.MaxLength = col.MaxLength;

                        dtModificada.Columns.Add(col1);
                        if (col.ColumnName.ToUpper() == "SDOATUAL")
                        {
                            DataColumn col2 = new DataColumn();
                            col2.ColumnName = "SOMA";
                            col2.DataType = col.DataType;
                            col2.MaxLength = col.MaxLength;
                            col2.AllowDBNull = col.AllowDBNull;
                            dtModificada.Columns.Add(col2);
                        }
                    }


                    foreach (DataRow orow in odataset.Tables[0].Rows)
                    {

                        DataRow rownew = dtModificada.NewRow();
                        foreach (DataColumn col in odataset.Tables[0].Columns)
                        {
                            rownew[col.ColumnName] = orow[col.ColumnName];
                            if (col.ColumnName.ToUpper() == "SDOATUAL")
                            {
                                rownew["SDOANT"] =
                                    Convert.IsDBNull(orow["SDOANT"]) ? 0 : Convert.ToDouble(orow["SDOANT"]);
                                rownew["ENTRADAS"] = Convert.IsDBNull(orow["ENTRADAS"]) ? 0 : Convert.ToDouble(orow["ENTRADAS"]);
                                rownew["SAIDAS"] = Convert.IsDBNull(orow["SAIDAS"]) ? 0 : Convert.ToDouble(orow["SAIDAS"]);

                                rownew[col.ColumnName] = (Convert.ToDouble(rownew["SDOANT"])
                                    + Convert.ToDouble(rownew["ENTRADAS"])) - Convert.ToDouble(rownew["SAIDAS"]);
                             }

                        }

                        dtModificada.Rows.Add(rownew);
                    }
                    monteGrid.oDataGridView = dgDisponivel;
                    monteGrid.oDataGridView.DataSource = dtModificada.AsDataView();
                    monteGrid.ConfigureDBGridViewAlternativo();
                    
                }

            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
                throw;
            }
        }
    }
}
