using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PrjSafraCacauNOVO.Models;
using Microsoft.Office.Interop.Excel;

namespace PrjSafraCacauNOVO.ExcelApp
{
    class ModeloTimac
    {

        public System.ComponentModel.BackgroundWorker workerExcel;

        string[] Letras = new string[36] {"A","B","C","D","E","F","G","H","I","J","K",
                                  "L","M","N","O","P","Q","R","S","T","U","V","W","X","Y","Z","AA","AB","AC","AD","AE","AF","AG","AH","AI","AJ"};

        int Modelo = 2;
        public ApiTimacDados apiTimacDados;
        private Dictionary<string, TipoTotalizadores> titulosGerais;
        private Dictionary<KeyConsolidado, ConsolidadoRentabil> consolidadoRentabil;

        private Dictionary<KeyConsolidado, ConsolidadoRentabil> consolidadoProducao;

        private DateTime Inicio, Fim;
        private List<SetorDescricao> lstTitPlanilhas = new List<SetorDescricao>();
        DateTime inicio, fim;
        public ModeloTimac(DateTime Ini, DateTime Fim)
        {
            inicio = Ini;
            fim = Fim;
        }
        public bool ExcelMestre()
        {
            bool resposta = false;
            Inicio = inicio;
            Fim = fim;

            consolidadoRentabil = new Dictionary<KeyConsolidado, ConsolidadoRentabil>();
            consolidadoProducao = new Dictionary<KeyConsolidado, ConsolidadoRentabil>();

            if ((apiTimacDados == null)) return resposta;
            //  if ((lstTitPlanilhas == null) || (lstTitPlanilhas.Count == 0)) return;




           // lstTitPlanilhas.Add(new SetorDescricao("1", "Sr.Bomfim"));
            lstTitPlanilhas.Add(new SetorDescricao("2", "Coração de Maria e SB"));
            lstTitPlanilhas.Add(new SetorDescricao("3", "Pimenteira"));
            lstTitPlanilhas.Add(new SetorDescricao("4", "São José"));
            lstTitPlanilhas.Add(new SetorDescricao("5", "Ladeira Grande"));
            lstTitPlanilhas.Add(new SetorDescricao("6", "Italia Limeira"));
            lstTitPlanilhas.Add(new SetorDescricao("8", "Petrolina"));
            lstTitPlanilhas.Add(new SetorDescricao("9", "Paineiras"));


            titulosGerais = new Dictionary<string, TipoTotalizadores>();

            titulosGerais.Add("RECEITA_TOTAL", new TipoTotalizadores(1, "RECEITA_TOTAL", "RECEITA TOTAL"));
            titulosGerais.Add("INSUMOS_TOTAL", new TipoTotalizadores(1, "INSUMOS_TOTAL", "INSUMOS TOTAL"));
            titulosGerais.Add("CUS_DEFENSIVOS", new TipoTotalizadores(-1, "CUS_DEFENSIVOS", "DEFENSIVOS"));
            titulosGerais.Add("CUS_FERTILIZANTES", new TipoTotalizadores(-1, "CUS_FERTILIZANTES", "FERTILIZANTES"));
            titulosGerais.Add("ENERGIA", new TipoTotalizadores(-1, "ENERGIA", "ENERGIA"));
            titulosGerais.Add("DIVERSOS", new TipoTotalizadores(0, "DIVERSOS", "DIVERSOS"));
            titulosGerais.Add("MANEJO", new TipoTotalizadores(0, "MANEJO", "MANEJO"));
            titulosGerais.Add("BENEFICIAMENTO", new TipoTotalizadores(0, "BENEFICIAMENTO", "BENEFICIAMENTO"));
            titulosGerais.Add("RES_BRUTO", new TipoTotalizadores(2, "RES_BRUTO", "RESULTADO BRUTO"));
            titulosGerais.Add("ADMPESSOAS", new TipoTotalizadores(0, "ADMPESSOAS", "ADMPESSOAS"));
            titulosGerais.Add("RES_OPERACIONAL", new TipoTotalizadores(2, "RES_OPERACIONAL", "RESULTADO OPERACIONAL"));
            titulosGerais.Add("INVESTIMENTO", new TipoTotalizadores(3, "INVESTIMENTO", "INVESTIMENTO"));
            titulosGerais.Add("INV_FERTIL", new TipoTotalizadores(3, "INV_FERTIL", "FERTILIZANTES(I)"));
            titulosGerais.Add("INV_DEFENSIVOS", new TipoTotalizadores(3, "INV_DEFENSIVOS", "DEFENSIVOS(I)"));
            titulosGerais.Add("OUTROS", new TipoTotalizadores(0, "OUTROS", "OUTROS"));
            titulosGerais.Add("RES_ECONOMICO", new TipoTotalizadores(2, "RES_ECONOMICO", "RESULTADO ECONOMICO"));



            System.Windows.Forms.DialogResult result;// = System.Windows.Forms.DialogResult.OK;
            SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
            SaveFileDialog1.DefaultExt = "xlsx";
            SaveFileDialog1.AddExtension = true;

            SaveFileDialog1.CheckFileExists = false;
            result = SaveFileDialog1.ShowDialog();


            if (result == System.Windows.Forms.DialogResult.OK)
            {


                Microsoft.Office.Interop.Excel.Application ExcelObj = new Microsoft.Office.Interop.Excel.Application();

                Cursor.Current = Cursors.WaitCursor;
                if (ExcelObj == null)
                {
                    MessageBox.Show("ERROR: EXCEL não pôde ser iniciado!");
                    Cursor.Current = Cursors.Default;
                    return resposta;
                }

                try
                {
                    // ExcelObj.Visible = true;


                        Microsoft.Office.Interop.Excel.Workbook oWorkbook =
                        ExcelObj.Workbooks.Add(Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);
                    Microsoft.Office.Interop.Excel.Sheets sheets = oWorkbook.Worksheets;
                    int planilha = 1;
                    List<Microsoft.Office.Interop.Excel._Worksheet> lstWorkSheet = new List<Microsoft.Office.Interop.Excel._Worksheet>();

                    foreach (var setordesc in lstTitPlanilhas)
                    {
                        //if (planilha != 1)
                        // {
                        sheets.Add(Type.Missing, sheets.get_Item(sheets.Count), Type.Missing, Type.Missing);
                        // }
                        lstWorkSheet.Add((Microsoft.Office.Interop.Excel.Worksheet)sheets.get_Item(planilha));

                        lstWorkSheet[lstWorkSheet.Count - 1].Name = setordesc.Descricao.Trim();
                        ExportaExcelMulti(lstWorkSheet[lstWorkSheet.Count - 1], lstTitPlanilhas[planilha - 1]);
                        planilha++;

                    }

                    lstTitPlanilhas.Add(new SetorDescricao("99", "TOTAL"));
                    sheets.Add(Type.Missing, sheets.get_Item(sheets.Count), Type.Missing, Type.Missing);
                    // }
                    //var op = (Microsoft.Office.Interop.Excel.Worksheet)sheets.Add(null,null, planilha,Microsoft.Office.Interop.Excel.XlSheetType);
                    lstWorkSheet.Add((Microsoft.Office.Interop.Excel.Worksheet)sheets.get_Item(planilha));

                    lstWorkSheet[lstWorkSheet.Count - 1].Name = "CONSOLIDADO(Produção)";
                    ExportaExcel_ConsolidadoProducao(lstWorkSheet[lstWorkSheet.Count - 1]);

                    planilha++;
                    lstWorkSheet.Add((Microsoft.Office.Interop.Excel.Worksheet)sheets.get_Item(planilha));

                    lstWorkSheet[lstWorkSheet.Count - 1].Name = "CONSOLIDADO(Rentabilidade)";
                    ExportaExcel_ConsolidadoRentabilidade(lstWorkSheet[lstWorkSheet.Count - 1]);

                    lstWorkSheet[0].Activate();
                    oWorkbook.SaveAs(SaveFileDialog1.FileName, Type.Missing,
                           Type.Missing, Type.Missing, false, false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlShared,
                        Microsoft.Office.Interop.Excel.XlSaveConflictResolution.xlUserResolution, true, Type.Missing, Type.Missing, false);

                    ExcelObj.Quit();
                    MessageBox.Show("Excel  salvo!");
                }
                finally
                {

                    if (ExcelObj != null) { ExcelObj.Quit(); }


                    Cursor.Current = Cursors.Default;
                    //return resposta;
                }
             
            }
            resposta = true;
            return resposta;
        }

        private void ExportaExcelMulti(Microsoft.Office.Interop.Excel._Worksheet oworksheet, SetorDescricao setorDescricao)
        {
            try
            {
                oworksheet.Activate();


                string nomecol = "A:Z";
                oworksheet.Range[nomecol].EntireColumn.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                oworksheet.Range[nomecol].EntireColumn.Font.Name = "Calibri";

                int colunaInicial = 1;
                int colunaFinal = 14;
                nomecol = Letras[colunaInicial] + ":" + Letras[colunaFinal];
                oworksheet.Range[nomecol].EntireColumn.ColumnWidth = 17.89;
                oworksheet.Range[nomecol].EntireColumn.VerticalAlignment  = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;


                ExportaExcel_Quadro_Producao(oworksheet, setorDescricao);

                ExportaExcel_QuadroValor(oworksheet, setorDescricao);

            }
            catch (Exception E)
            {
                MessageBox.Show("Erro  192", E.Message,
                MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return;
            }


        }

        // VALORES DE PRODUÇÔA
        private void ExportaExcel_Quadro_Producao(Microsoft.Office.Interop.Excel._Worksheet oworksheet, SetorDescricao setorDescricao)
        {
            try
            {
               
                /////////////////  VALORES QUADRO
                const int linhasinicio = 2;
                const int colunainicio = 1;
                int colunaInicial = colunainicio;
                string nomecol;

                /*if (TituloExcel != "")
                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = TituloExcel;
                    */

                int linhas = linhasinicio;



                // 5296274


                //int i = 0;
                colunaInicial = colunainicio;
                int colunaFinal = 5;
                nomecol = Letras[colunaInicial] + ":" + Letras[colunaInicial];
                oworksheet.Range[nomecol].EntireColumn.ColumnWidth = 30.89;
                oworksheet.Range[nomecol].EntireColumn.VerticalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;

                // CABEÇALHO
                colunaInicial = colunainicio;
                string linhastr = linhas.ToString();
                int cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                int corpreenchimento = 5296274; // verde 
                int tam = 11; //.FontStyle = "Bold Italic"


                //colunaFinal = colunaInicial + 5;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).Font.Size = tam;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).Font.Bold = true;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).HorizontalAlignment =
                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                // oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).Font.Italic = true;

                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                    = setorDescricao.Descricao.ToUpper();


                colunaInicial = colunaInicial + 1;
                corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                string ano = Inicio.Year.ToString();
                if (Inicio.Year != Fim.Year)
                { ano = ano + " - " + Fim.Year.ToString(); }
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = ano;
                colunaInicial = colunaInicial + 1;
                //oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = false;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = "Select";
                colunaInicial = colunaInicial + 1;
                //oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = false;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = "NSelect";
                colunaInicial = colunaInicial + 1;
               // oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = false;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = "SAF";

                linhas = linhas + 1;

                TipoTotalizadores tipoLancamento;
                double[] areas = new double[4];
                areas[0] = 0;
                areas[1] = 0;
                areas[2] = 0;
                areas[3] = 0;
                string nome;
                foreach (var apiresul in apiTimacDados.apiProdutosCacaus.Where(res => (res.Setor.Trim() == setorDescricao.Cod) &&
                     (res.Nome.Trim() == "AREA")))
                {
                    // Prepara p/ Total
                    KeyConsolidado keyConsolidado = new KeyConsolidado();
                    keyConsolidado.Nome = "AREA";
                    keyConsolidado.Setor = setorDescricao.Cod;
                    ConsolidadoRentabil retorno = new ConsolidadoRentabil();
                    retorno.Geral = apiresul.Geral;
                    retorno.Q_Select = apiresul.Q_Select;
                    retorno.Saf = apiresul.Saf;
                    retorno.Q_NSelect = apiresul.Q_NSelect;
                    consolidadoProducao.Add(keyConsolidado, retorno);

                    colunaInicial = colunainicio;
                    linhastr = linhas.ToString();
                    nome = "AREA TOTAL (Ha)";
                    areas[0] = apiresul.Geral;
                    areas[1] = apiresul.Q_Select;
                    areas[2] = apiresul.Q_NSelect;
                    areas[3] = apiresul.Saf;


                    cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                    corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                    tam = 11;

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = true;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).WrapText = true;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                        = nome;
                    colunaInicial = colunaInicial + 1;
                    foreach (var area in areas)
                    {
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0.0";
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                             = area;
                        colunaInicial = colunaInicial + 1;
                    }

                    linhas = linhas + 1;
                }

                double[] producao = new double[4];
                producao[0] = 0;
                producao[1] = 0;
                producao[2] = 0;
                producao[3] = 0;
                foreach (var apiresul in apiTimacDados.apiProdutosCacaus.Where(res => (res.Setor.Trim() == setorDescricao.Cod) &&
                     (res.Nome.Trim() == "TOTAL CACAU")))
                {

                    // Prepara p/ Total
                    KeyConsolidado keyConsolidado = new KeyConsolidado();
                    keyConsolidado.Nome = "TOTAL CACAU";
                    keyConsolidado.Setor = setorDescricao.Cod;
                    ConsolidadoRentabil retorno = new ConsolidadoRentabil();
                    retorno.Geral = apiresul.Geral;
                    retorno.Q_Select = apiresul.Q_Select;
                    retorno.Saf = apiresul.Saf;
                    retorno.Q_NSelect = apiresul.Q_NSelect;
                    consolidadoProducao.Add(keyConsolidado, retorno);



                    colunaInicial = colunainicio;
                    linhastr = linhas.ToString();
                    nome = "PRODUÇÃO (Kg)";
                    producao[0] = apiresul.Geral;
                    producao[1] = apiresul.Q_Select;
                    producao[2] = apiresul.Q_NSelect;
                    producao[3] = apiresul.Saf;
                    cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                    corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                    tam = 11; //.FontStyle = "Bold Italic"

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = true;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).WrapText = true;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                        = nome;
                    colunaInicial = colunaInicial + 1;
                    foreach (var prod in producao)
                    {
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                             = prod;
                        colunaInicial = colunaInicial + 1;
                    }

                    linhas = linhas + 1;
                }
                double[] produtiv = new double[4];
                produtiv[0] = 0;
                produtiv[1] = 0;
                produtiv[2] = 0;
                produtiv[3] = 0;
                for (int i = 0; i < 4; i++)
                {
                    if (areas[i] > 0) { produtiv[i] = Math.Round(producao[i] / areas[i], 2); }
                }

                colunaInicial = colunainicio;
                linhastr = linhas.ToString();
                nome = "PRODUÇÃO/Ha";
                cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                tam = 11; //.FontStyle = "Bold Italic"

                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = true;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).WrapText = true;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                    = nome;
                colunaInicial = colunaInicial + 1;
                foreach (var area in produtiv)
                {
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                         = area;
                    colunaInicial = colunaInicial + 1;
                }

                linhas = linhas + 1;
                
                List<string> tiposcacau = new List<string>();
                tiposcacau.Add("BULK");
                tiposcacau.Add("FINO");
               // tiposcacau.Add("DALTON");
                tiposcacau.Add("PO_FINO");
                foreach (var tipo in tiposcacau)
                {
                    foreach (var apiresul in apiTimacDados.apiProdutosCacaus.Where(res => (res.Setor.Trim() == setorDescricao.Cod) &&
                     (res.Nome.Trim() == tipo)))
                    {
                        KeyConsolidado keyConsolidado = new KeyConsolidado();
                        keyConsolidado.Nome = tipo;
                        keyConsolidado.Setor = setorDescricao.Cod;
                        ConsolidadoRentabil retorno = new ConsolidadoRentabil();
                        retorno.Geral = apiresul.Geral;
                        retorno.Q_Select = apiresul.Q_Select;
                        retorno.Saf = apiresul.Saf;
                        retorno.Q_NSelect = apiresul.Q_NSelect;
                        
                        colunaInicial = colunainicio;
                        linhastr = linhas.ToString();
                        if (tipo == "BULK") { nome = "TIPO BULK(Kg)"; }
                        else if (tipo == "FINO") {
                            nome = "TIPO FINO(Kg)";
                            // soma o DALTON ao FINO
                            var dalton = apiTimacDados.apiProdutosCacaus.Where(res => (res.Setor.Trim() == setorDescricao.Cod) &&
                             (res.Nome.Trim() == "DALTON")).FirstOrDefault();
                            if (dalton != null)
                            {
                                retorno.Geral = retorno.Geral + dalton.Geral;
                                retorno.Q_Select = retorno.Q_Select + dalton.Q_Select; 
                                retorno.Saf = retorno.Saf + dalton.Saf;
                                retorno.Q_NSelect = retorno.Q_NSelect + dalton.Q_NSelect;
                            }


                        }
                       
                        else { nome = "Pó(Kg)"; }
                        consolidadoProducao.Add(keyConsolidado, retorno);

                        producao[0] = retorno.Geral;
                        producao[1] = retorno.Q_Select;
                        producao[2] = retorno.Q_NSelect;
                        producao[3] = retorno.Saf;
                        cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                        corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                        tam = 11; //.FontStyle = "Bold Italic"

                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = true;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).WrapText = true;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                            = nome;
                        colunaInicial = colunaInicial + 1;
                        foreach (var prod in producao)
                        {
                            oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                            oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                            oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                            oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                            oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                            oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                                 = prod;
                            colunaInicial = colunaInicial + 1;
                        }

                        linhas = linhas + 1;
                    }




                }



                colunaInicial = colunaInicial - 1;
                var oRange = oworksheet.get_Range(Letras[colunainicio] + linhasinicio.ToString(),
                    Letras[colunaInicial] + (linhas - 1).ToString());//.Borders.
                                                                     // oRange = SHEET2.get_Range("a1", "a10");
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft).LineStyle =
                           Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideVertical).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

            }
            catch (Exception E)
            {
                MessageBox.Show("Erro  521", E.Message,
                MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return;
            }
        }



        private void ExportaExcel_QuadroValor(Microsoft.Office.Interop.Excel._Worksheet oworksheet, SetorDescricao setorDescricao)
        {
            try
            {


                /////////////////  VALORES QUADRO
                ///
                int linhasinicio = 2;
                int colunainicio = 7;

                if (Modelo == 2)
                {
                    linhasinicio = 13;
                    colunainicio = 1;
                }



                int colunaInicial = colunainicio;
                string nomecol;
                int linhas = 1;

                string linhastr = linhas.ToString();

                /*if (TituloExcel != "")
                    oworksheet.get_Range(Letras[numcol] + linhastr, Letras[numcol] + linhastr).Value2 = TituloExcel;
                    */

                linhas = linhasinicio;


                int cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                int corpreenchimento = 5296274; //System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                int tam = 11; //.FontStyle = "Bold Italic"

                // 5296274


                // int i = 0;
                // colunaInicial = 1;

                // coluna entre um quadro e outro
                if (Modelo != 2)
                {
                    nomecol = Letras[colunainicio - 1] + ":" + Letras[colunainicio - 1];
                    oworksheet.Range[nomecol].EntireColumn.ColumnWidth = 8.11;
                }

                // CABEÇALHO
                colunaInicial = colunainicio;
                linhastr = linhas.ToString();
                int colunaFinal;
                colunaFinal = colunaInicial + 5;

                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).Font.Size = tam;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).Font.Bold = true;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).HorizontalAlignment =
                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                // oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaFinal] + linhastr).Font.Italic = true;

                // colunaInicial = 6;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                    = setorDescricao.Descricao.ToUpper();




                colunaInicial = colunaInicial + 1;
                corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                string ano = Inicio.Year.ToString();
                if (Inicio.Year != Fim.Year)
                { ano = ano + " - " + Fim.Year.ToString(); }
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = ano;
                colunaInicial = colunaInicial + 1;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = false;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = "Select";
                colunaInicial = colunaInicial + 1;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = false;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = "NSelect";
                colunaInicial = colunaInicial + 1;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = false;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = "SAF";
                colunaInicial = colunaInicial + 1;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = false;
                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                     = "ARatear";
                linhas = linhas + 1;

                TipoTotalizadores tipoLancamento;
                foreach (var apiresul in apiTimacDados.apiResultados.Where(res => res.Setor.Trim() == setorDescricao.Cod))
                {
                    colunaInicial = colunainicio;
                    linhastr = linhas.ToString();
                    string nome = apiresul.Nome;
                    cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.DarkBlue);
                    corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                    tam = 9; //.FontStyle = "Bold Italic"

                    // IndentLevel = 2
                    try
                    {
                        tipoLancamento = this.titulosGerais[nome.Trim()];
                        try
                        {
                            if ((nome.Trim() == "RECEITA_TOTAL") || (nome.Trim() == "RES_BRUTO")
                           || (nome.Trim() == "RES_OPERACIONAL") || (nome.Trim() == "RES_ECONOMICO"))
                            {
                                KeyConsolidado keyConsolidado = new KeyConsolidado();
                                keyConsolidado.Nome = nome.Trim();
                                keyConsolidado.Setor = setorDescricao.Cod;
                                ConsolidadoRentabil retorno = null;
                                if (consolidadoRentabil.Keys.Contains(keyConsolidado))
                                {
                                    retorno = consolidadoRentabil[keyConsolidado];
                                }
                                else
                                {
                                    retorno = new ConsolidadoRentabil();
                                    retorno.Geral = apiresul.Geral;
                                    retorno.Q_Select = apiresul.Q_Select;
                                    retorno.Saf = apiresul.Saf;
                                    retorno.Q_NSelect = apiresul.Q_NSelect;
                                    retorno.ARatear = apiresul.ARatear;
                                    consolidadoRentabil.Add(keyConsolidado, retorno);
                                }

                                if (retorno == null)
                                {
                                    MessageBox.Show("Não Encontrado:" + nome + "na fazenda " + setorDescricao.Descricao);
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            MessageBox.Show(e.Message);
                        }

                    }
                    catch (Exception)
                    {

                        tipoLancamento = null;
                    }


                    if (tipoLancamento != null)
                    {
                        tam = 11;
                        nome = tipoLancamento.OutroNome;
                        // tipo 1
                        cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                        corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                        if (tipoLancamento.Totalizador == 2)
                        {
                            cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                            corpreenchimento = 14806254; // System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.WhiteSmoke);

                        }
                        else if (tipoLancamento.Totalizador == -1)
                        {
                            tam = 9;
                            cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.DarkBlue);
                            corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                        }
                        else if (tipoLancamento.Totalizador == 1)
                        {
                            corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.WhiteSmoke);
                        }

                    }
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Bold = true;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).WrapText = true;
                    if ((tipoLancamento == null) || (tipoLancamento.Totalizador == -1))
                    {
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Italic = true;
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).IndentLevel = 2;
                    }
                    if ((tipoLancamento != null) && (tipoLancamento.Totalizador == 3))
                    {
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).IndentLevel = 1;
                    }

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                        = nome;


                    colunaInicial = colunaInicial + 1;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    if ((tipoLancamento == null) || (tipoLancamento.Totalizador == -1)) { oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Italic = true; }
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                         = apiresul.Geral;
                    colunaInicial = colunaInicial + 1;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    if ((tipoLancamento == null) || (tipoLancamento.Totalizador == -1))
                    {
                        oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Italic = true;
                    }
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    //oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = Microsoft.Office.Interop.Excel.Ho 

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                            = apiresul.Q_Select;

                    colunaInicial = colunaInicial + 1;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    if ((tipoLancamento == null) || (tipoLancamento.Totalizador == -1)) { oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Italic = true; }
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                         = apiresul.Q_NSelect;
                    colunaInicial = colunaInicial + 1;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    if ((tipoLancamento == null) || (tipoLancamento.Totalizador == -1)) { oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Italic = true; }
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                         = apiresul.Saf;
                    colunaInicial = colunaInicial + 1;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Size = tam;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Color = cortexto;
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Interior.Color = corpreenchimento;
                    if ((tipoLancamento == null) || (tipoLancamento.Totalizador == -1)) { oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Font.Italic = true; }
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).NumberFormat = "###,##0";
                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                         = apiresul.ARatear;

                    linhas = linhas + 1;
                }

                var oRange = oworksheet.get_Range(Letras[colunainicio] + linhasinicio.ToString(),
                     Letras[colunaInicial] + (linhas - 1).ToString());//.Borders.
                                                                      // oRange = SHEET2.get_Range("a1", "a10");
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft).LineStyle =
                           Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideVertical).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

            }
            catch (Exception E)
            {
                MessageBox.Show("Erro 801 ", E.Message,
                MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return;
            }
        }



        private void ExportaExcel_ConsolidadoProducao(Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {
            // remove sr.Bomfim
           /* List<string> setores = new List<string>();
            setores.Add("1");
            setores.Add("2");
            MesclaSetores(setores, "2"); // junta os dois setores no setor
            lstTitPlanilhas[1].Descricao = "Coração de Maria & SB";
            SetorDescricao bomfim = lstTitPlanilhas[0];
            if (bomfim.Cod == "1")
            {
                lstTitPlanilhas.Remove(bomfim);
            }

            Dictionary<KeyConsolidado, ConsolidadoRentabil> Total_consolidadoRentabil =
                AgregueTotal();
            lstTitPlanilhas.Add(new SetorDescricao("99", "TOTAL"));
            foreach (var agregue in Total_consolidadoRentabil)
            {
                consolidadoRentabil.Add(agregue.Key, agregue.Value);
            }
            */
            try
            {
                Dictionary<KeyConsolidado, ConsolidadoRentabil> Total_consolidadoRentabil =
                AgregueTotalProducao();
                foreach (var agregue in Total_consolidadoRentabil)
                {
                    consolidadoProducao.Add(agregue.Key, agregue.Value);
                }



                List<string> setoresSAF = new List<string>();
                setoresSAF.Add("6");
                setoresSAF.Add("9");
                setoresSAF.Add("4");
                setoresSAF.Add("99");
                int tam = 11; //.FontStyle = "Bold Italic"
                string nomecol = "A:AH";
                int cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                oworksheet.Rows.RowHeight = 42;
                oworksheet.Range["A:A"].EntireRow.RowHeight = 14.4;
                oworksheet.Range[nomecol].EntireColumn.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                oworksheet.Range[nomecol].EntireColumn.Font.Name = "Calibri";
                oworksheet.Range[nomecol].EntireColumn.Font.Size = tam;
                oworksheet.Range[nomecol].EntireColumn.Font.Bold = true;
                oworksheet.Range["A:A"].EntireColumn.WrapText = true;
                oworksheet.Range[nomecol].EntireColumn.HorizontalAlignment =
                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                int colunaInicial = 0;
                int colunaFinal = Letras.Length-1;

                nomecol = Letras[colunaInicial] + ":" + Letras[colunaFinal];
                oworksheet.Range[nomecol].EntireColumn.ColumnWidth = 8.56;
                oworksheet.Range[nomecol].EntireColumn.VerticalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;


            
                const int linhasinicio = 2;
                const int colunainicio = 0;


                int linhas = linhasinicio;
                colunaInicial = colunainicio; // zero-based

                // largura coluna nome
                nomecol = Letras[colunaInicial] + ":" + Letras[colunaInicial];
                oworksheet.Range[nomecol].EntireColumn.ColumnWidth = 18.89;

                // CABEÇALHO
                colunaInicial = colunainicio;
                string linhastr = linhas.ToString();

                //int corpreenchimento = 5296274; // verde 



                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2 = "FAZENDA";
                colunaInicial = colunaInicial + 1;

                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    int saf = 2;
                    if (setoresSAF.IndexOf(setorDescricao.Cod) >= 0) { saf = 3; }
                    var range2 = oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial + saf] + linhastr);
                    // 

                    range2.Merge(false);
                    range2.Font.Size = tam;
                    // range2.Font.Bold = true;
                    // range2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    range2.Value2 = setorDescricao.Descricao.ToUpper();
                    colunaInicial = colunaInicial + (saf+1);

                }
                // bordas
                var oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhasinicio.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);


                linhas = linhas + 1;
                // segunda linha de cabeçãlho
                colunaInicial = colunainicio;
                var range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "ANO";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    string ano = Inicio.Year.ToString();
                    if (Inicio.Year != Fim.Year)
                    { ano = ano + "-" + Fim.Year.ToString(); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Value2 = ano;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.Value2 = "Select";
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Value2 = "NSelect";
                    range.Font.Bold = false;
                    colunaInicial = colunaInicial + 1;

                    if (setoresSAF.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Value2 = "SAF";
                        range.Font.Bold = false;
                        colunaInicial = colunaInicial + 1;
                    }
                }
            

                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);

                double[] areas = new double[4];
                areas[0] = 0;
                areas[1] = 0;
                areas[2] = 0;
                areas[3] = 0;

                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "AREA TOTAL(Ha)";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    // colunaFinal = colunaInicial + 2;
                    ConsolidadoRentabil retorno = this.ConsolidadoProducao(setorDescricao.Cod, "AREA");
                    if (retorno == null)
                    {
                        continue;
                    }
                    areas[0] = retorno.Geral;
                    areas[1] = retorno.Q_Select;
                    areas[2] = retorno.Q_NSelect;
                    areas[3] = -1;
                    if (setoresSAF.IndexOf(setorDescricao.Cod) >= 0)
                    { areas[3] = retorno.Saf; }
                    foreach (var area in areas)
                    {
                        if (area < 0) continue;
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Font.Bold = false;
                        range.NumberFormat = "###,##0.0";
                        range.Value2 = area;
                        colunaInicial = colunaInicial + 1;
                    }


                    
                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);

                double[] producao = new double[4];
                producao[0] = 0;
                producao[1] = 0;
                producao[2] = 0;
                producao[3] = 0;
               

                    linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "PRODUCAO(Kg)";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoProducao(setorDescricao.Cod, "TOTAL CACAU");
                    if (retorno == null)
                    {
                        continue;
                    }
                    producao[0] = retorno.Geral;
                    producao[1] = retorno.Q_Select;
                    producao[2] = retorno.Q_NSelect;
                    producao[3] = -1;
                    if (setoresSAF.IndexOf(setorDescricao.Cod) >= 0)
                        producao[3] = retorno.Saf;

                    foreach (var area in producao)
                    {
                        if (area < 0) continue;
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Font.Bold = false;
                        range.NumberFormat = "###,##0";
                        range.Value2 = area;
                        colunaInicial = colunaInicial + 1;
                    }

                    
                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);


                double[] produtiv = new double[4];
                produtiv[0] = 0;
                produtiv[1] = 0;
                produtiv[2] = 0;
                produtiv[3] = 0;
                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "PRODUÇÃO/Ha";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoProducao(setorDescricao.Cod, "AREA");
                    if (retorno == null)
                    {
                        continue;
                    }
                    areas[0] = retorno.Geral;
                    areas[1] = retorno.Q_Select;
                    areas[2] = retorno.Q_NSelect;
                    areas[3] = retorno.Saf;

                    retorno = this.ConsolidadoProducao(setorDescricao.Cod, "TOTAL CACAU");
                    if (retorno == null)
                    {
                        continue;
                    }
                    producao[0] = retorno.Geral;
                    producao[1] = retorno.Q_Select;
                    producao[2] = retorno.Q_NSelect;
                    producao[3] = retorno.Saf;

                    produtiv[0] = 0;
                    produtiv[1] = 0;
                    produtiv[2] = 0;
                    produtiv[3] = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        if (areas[i] > 0) { produtiv[i] = Math.Round(producao[i] / areas[i], 2); }
                    }
                    if (setoresSAF.IndexOf(setorDescricao.Cod) < 0)
                        produtiv[3] = -1;

                    foreach (var area in produtiv)
                    {
                        if (area < 0) continue;

                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Font.Bold = false;
                        range.NumberFormat = "###,##0";
                        range.Value2 = area;
                        colunaInicial = colunaInicial + 1;
                    }
                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);
                //////

                List<string> tiposcacau = new List<string>();
                tiposcacau.Add("BULK");
                tiposcacau.Add("FINO");
                tiposcacau.Add("PO_FINO");
              //  tiposcacau.Add("DALTON");
                foreach (var tipo in tiposcacau)
                {
                    string nome = "";
                    if (tipo == "BULK") { nome = "TIPO BULK(Kg)"; }
                    else if (tipo == "FINO") { nome = "TIPO FINO(Kg)"; }
                //    else if (tipo == "DALTON") { nome = "TIPO DALTON(Kg)"; }
                    else { nome = "Pó(Kg)"; }

                    linhas = linhas + 1;
                    colunaInicial = colunainicio;
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Value2 = nome;
                    colunaInicial = colunaInicial + 1;
                    foreach (var setorDescricao in this.lstTitPlanilhas)
                    {
                        ConsolidadoRentabil retorno = this.ConsolidadoProducao(setorDescricao.Cod, tipo);
                        if (retorno == null)
                        {
                            colunaInicial = colunaInicial + 1;
                            continue;
                        }
                        producao[0] = retorno.Geral;
                        producao[1] = retorno.Q_Select;
                        producao[2] = retorno.Q_NSelect;
                        producao[3] = -1;
                       if (setoresSAF.IndexOf(setorDescricao.Cod) >= 0) producao[3] = retorno.Saf;
                        foreach (var prod in producao)
                        {
                            if (prod < 0)
                            {  continue; }
                            range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                            range.Font.Bold = false;
                            range.NumberFormat = "###,##0";
                            range.Value2 = prod;
                            colunaInicial = colunaInicial + 1;
                        }


                    }
                    oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                    Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                    this.BordasRel(oRange1);

                }


                
            }
            catch (Exception E)
            {
                MessageBox.Show("Erro 1151", E.Message,
                MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return;
            }
        }







        private void ExportaExcel_ConsolidadoRentabilidade(Microsoft.Office.Interop.Excel._Worksheet oworksheet)
        {
            // remove sr.Bomfim
            List<string> setores = new List<string>();
           /* setores.Add("1");
            setores.Add("2");
            MesclaSetores(setores, "2"); // junta os dois setores no setor
            lstTitPlanilhas[1].Descricao = "Coração de Maria & SB";
            SetorDescricao bomfim = lstTitPlanilhas[0];
            if (bomfim.Cod == "1")
            {
                lstTitPlanilhas.Remove(bomfim);
            }
            */
            // SAF
            setores.Clear();
            setores.Add("6");
            setores.Add("9");
            setores.Add("4");
            setores.Add("99");

            Dictionary<KeyConsolidado, ConsolidadoRentabil> Total_consolidadoRentabil =
                AgregueTotal();
         //   lstTitPlanilhas.Add(new SetorDescricao("99", "TOTAL"));
            foreach (var agregue in Total_consolidadoRentabil)
            {
                consolidadoRentabil.Add(agregue.Key, agregue.Value);
            }

            try
            {
                int tam = 11; //.FontStyle = "Bold Italic"
                string nomecol = "A:AF";
                int cortexto = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
                oworksheet.Rows.RowHeight = 42;
                oworksheet.Range[nomecol].EntireColumn.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                oworksheet.Range[nomecol].EntireColumn.Font.Name = "Calibri";
                oworksheet.Range[nomecol].EntireColumn.Font.Size = tam;
                oworksheet.Range[nomecol].EntireColumn.Font.Bold = true;
                oworksheet.Range["A:A"].EntireColumn.WrapText = true;
                oworksheet.Range[nomecol].EntireColumn.HorizontalAlignment =
                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                int colunaInicial = 0;
                int colunaFinal = 30;

                nomecol = Letras[colunaInicial] + ":" + Letras[colunaFinal];
                oworksheet.Range[nomecol].EntireColumn.ColumnWidth = 8.56;
                oworksheet.Range[nomecol].EntireColumn.VerticalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;


                /////////////////  VALORES QUADRO
                const int linhasinicio = 2;
                const int colunainicio = 0;


                int linhas = linhasinicio;
                colunaInicial = colunainicio; // zero-based

                // largura coluna nome
                nomecol = Letras[colunaInicial] + ":" + Letras[colunaInicial];
                oworksheet.Range[nomecol].EntireColumn.ColumnWidth = 18.89;

                // CABEÇALHO
                colunaInicial = colunainicio;
                string linhastr = linhas.ToString();

                //int corpreenchimento = 5296274; // verde 



                oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2 = "FAZENDA";
                colunaInicial = colunaInicial + 1;

                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    int saf = 2;
                    if (setores.IndexOf(setorDescricao.Cod) >= 0) { saf = 3; }
                    var range2 = oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial + saf] + linhastr);
                    // 
                    range2.Merge(false);
                    range2.Font.Size = tam;
                    // range2.Font.Bold = true;
                    // range2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    range2.Value2 = setorDescricao.Descricao.ToUpper();
                    colunaInicial = colunaInicial + (saf+1);

                }
                // bordas
                var oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhasinicio.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);


                linhas = linhas + 1;
                // segunda linha de cabeçãlho
                colunaInicial = colunainicio;
                var range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "ANO";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    string ano = Inicio.Year.ToString();
                    if (Inicio.Year != Fim.Year)
                    { ano = ano + "-" + Fim.Year.ToString(); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Value2 = ano;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Value2 = "Select";
                    range.Font.Bold = false;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Value2 = "NSelect";
                    range.Font.Bold = false;
                    colunaInicial = colunaInicial + 1;

                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Value2 = "SAF";
                        range.Font.Bold = false;
                        colunaInicial = colunaInicial + 1;

                    }
                }

                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);

                /*
                 *  if ((nome.Trim() == "RECEITA_TOTAL") || (nome.Trim() == "RES_BRUTO")
                           || (nome.Trim() == "RES_OPERACIONAL") || (nome.Trim() == "RES_ECONOMICO"))
                 */
                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "RECEITA LÍQUIDA";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    // colunaFinal = colunaInicial + 2;
                    ConsolidadoRentabil retorno = this.ConsolidadoValue(setorDescricao.Cod, "RECEITA_TOTAL");
                    if (retorno == null)
                    {
                        continue;
                    }
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.NumberFormat = "###,##0";
                    range.Font.Bold = false;
                    range.Value2 = retorno.Geral;
                    colunaInicial = colunaInicial + 1;
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "###,##0";
                    range.Value2 = retorno.Q_Select;
                    colunaInicial = colunaInicial + 1;
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "###,##0";
                    range.Value2 = retorno.Q_NSelect;
                    colunaInicial = colunaInicial + 1;
                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.NumberFormat = "###,##0";
                        range.Font.Bold = false;
                        range.Value2 = retorno.Saf;
                        colunaInicial = colunaInicial + 1;
                    }

                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);

                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "RESULTADO BRUTO";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoValue(setorDescricao.Cod, "RES_BRUTO");
                    if (retorno == null)
                    {
                        continue;
                    }


                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "###,##0";
                    range.Value2 = retorno.Geral;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "###,##0";
                    range.Value2 = retorno.Q_Select;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "###,##0";
                    range.Value2 = retorno.Q_NSelect;
                    colunaInicial = colunaInicial + 1;

                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.NumberFormat = "###,##0";
                        range.Font.Bold = false;
                        range.Value2 = retorno.Saf;
                        colunaInicial = colunaInicial + 1;
                    }
                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);

                // Percentual res_bruto/receita_total

                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "%";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoValue(setorDescricao.Cod, "RES_BRUTO");
                    if (retorno == null)
                    {
                        continue;
                    }
                    ConsolidadoRentabil retorno2 = this.ConsolidadoValue(setorDescricao.Cod, "RECEITA_TOTAL");
                    if (retorno2 == null)
                    {
                        continue;
                    }

                    double percent = 0;
                    if (retorno2.Geral != 0)
                    { percent = (retorno.Geral / retorno2.Geral); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "##0%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;
                    percent = 0;
                    if (retorno2.Q_Select != 0)
                    { percent = (retorno.Q_Select / retorno2.Q_Select); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "#%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;

                    percent = 0;
                    if (retorno2.Q_NSelect != 0)
                    { percent = (retorno.Q_NSelect / retorno2.Q_NSelect); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "##0%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;

                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        percent = 0;
                        if (retorno2.Saf != 0)
                        { percent = (retorno.Saf / retorno2.Saf); }

                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Font.Bold = false;
                        range.NumberFormat = "##0%";
                        range.Value2 = percent;
                        colunaInicial = colunaInicial + 1;

                    } 
                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);
                //////


                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "RESULTADO OPERACIONAL";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoValue(setorDescricao.Cod, "RES_OPERACIONAL");
                    if (retorno == null)
                    { continue; }
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.NumberFormat = "###,##0";
                    range.Font.Bold = false;
                    range.Value2 = retorno.Geral;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.NumberFormat = "###,##0";
                    range.Font.Bold = false;
                    range.Value2 = retorno.Q_Select;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.NumberFormat = "###,##0";
                    range.Font.Bold = false;
                    range.Value2 = retorno.Q_NSelect;
                    colunaInicial = colunaInicial + 1;

                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.NumberFormat = "###,##0";
                        range.Font.Bold = false;
                        range.Value2 = retorno.Saf;
                        colunaInicial = colunaInicial + 1;


                    }
                }
                    oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);


                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "%";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoValue(setorDescricao.Cod, "RES_OPERACIONAL");
                    if (retorno == null)
                    {
                        continue;
                    }
                    ConsolidadoRentabil retorno2 = this.ConsolidadoValue(setorDescricao.Cod, "RECEITA_TOTAL");
                    if (retorno2 == null)
                    {
                        continue;
                    }

                    double percent = 0;
                    if (retorno2.Geral != 0)
                    { percent = (retorno.Geral / retorno2.Geral); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "#%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;
                    percent = 0;

                    if (retorno2.Q_Select != 0)
                    { percent = (retorno.Q_Select / retorno2.Q_Select); }
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "0%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;

                    if (retorno2.Q_NSelect != 0)
                    { percent = (retorno.Q_NSelect / retorno2.Q_NSelect); }
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "0%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;
                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        percent = 0;
                        if (retorno2.Saf != 0)
                        { percent = (retorno.Saf / retorno2.Saf); }

                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Font.Bold = false;
                        range.NumberFormat = "##0%";
                        range.Value2 = percent;
                        colunaInicial = colunaInicial + 1;

                    }
                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);
                //////





                linhas = linhas + 1;




                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "RESULTADO ECONOMICO";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoValue(setorDescricao.Cod, "RES_ECONOMICO");
                    if (retorno == null)
                    { continue; }
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.NumberFormat = "###,##0";
                    range.Font.Bold = false;
                    range.Value2 = retorno.Geral;
                    colunaInicial = colunaInicial + 1;
                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.NumberFormat = "###,##0";
                    range.Font.Bold = false;
                    range.Value2 = retorno.Q_Select;
                    colunaInicial = colunaInicial + 1;

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.NumberFormat = "###,##0";
                    range.Font.Bold = false;
                    range.Value2 = retorno.Q_NSelect;
                    colunaInicial = colunaInicial + 1;

                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.NumberFormat = "###,##0";
                        range.Font.Bold = false;
                        range.Value2 = retorno.Saf;
                        colunaInicial = colunaInicial + 1;


                    }

                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);

                linhas = linhas + 1;
                colunaInicial = colunainicio;
                range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                range.Value2 = "%";
                colunaInicial = colunaInicial + 1;
                foreach (var setorDescricao in this.lstTitPlanilhas)
                {
                    ConsolidadoRentabil retorno = this.ConsolidadoValue(setorDescricao.Cod, "RES_ECONOMICO");
                    if (retorno == null)
                    {
                        continue;
                    }
                    ConsolidadoRentabil retorno2 = this.ConsolidadoValue(setorDescricao.Cod, "RECEITA_TOTAL");
                    if (retorno2 == null)
                    {
                        continue;
                    }

                    double percent = 0;
                    if (retorno2.Geral != 0)
                    { percent = (retorno.Geral / retorno2.Geral); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "0%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;
                    percent = 0;
                    if (retorno2.Q_Select != 0)
                    { percent = (retorno.Q_Select / retorno2.Q_Select); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "0%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;

                    percent = 0;
                    if (retorno2.Q_NSelect != 0)
                    { percent = (retorno.Q_NSelect / retorno2.Q_NSelect); }

                    range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                    range.Font.Bold = false;
                    range.NumberFormat = "0%";
                    range.Value2 = percent;
                    colunaInicial = colunaInicial + 1;

                    if (setores.IndexOf(setorDescricao.Cod) >= 0)
                    {
                        percent = 0;
                        if (retorno2.Saf != 0)
                        { percent = (retorno.Saf / retorno2.Saf); }

                        range = oworksheet.get_Range(Letras[colunaInicial] + linhas.ToString(), Letras[colunaInicial] + linhas.ToString());
                        range.Font.Bold = false;
                        range.NumberFormat = "##0%";
                        range.Value2 = percent;
                        colunaInicial = colunaInicial + 1;

                    }

                }
                oRange1 = oworksheet.get_Range(Letras[colunainicio] + linhas.ToString(),
                Letras[colunaInicial - 1] + (linhas).ToString());//.Borders.
                this.BordasRel(oRange1);
                //////

                //                .RowHeight = 42



                /* colunaInicial = colunaInicial + 1;
                 corpreenchimento = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                 string ano = Inicio.Year.ToString();
                 if (Inicio.Year != Fim.Year)
                 { ano = ano + " - " + Fim.Year.ToString(); }
                 oworksheet.get_Range(Letras[colunaInicial] + linhastr, Letras[colunaInicial] + linhastr).Value2
                      = ano;
                colunaInicial = colunaInicial - 1;
               var oRange = oworksheet.get_Range(Letras[colunainicio] + linhasinicio.ToString(),
                    Letras[colunaInicial] + (linhas - 1).ToString());//.Borders.
                                                                     // oRange = SHEET2.get_Range("a1", "a10");
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft).LineStyle =
                           Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideVertical).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                oRange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom).LineStyle =
                      Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                      */
            }
            catch (Exception E)
            {
                MessageBox.Show("Erro  1712", E.Message,
                MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                return;
            }
        }

        private ConsolidadoRentabil ConsolidadoProducao(string setor, string nome)
        {
            ConsolidadoRentabil retorno = null;
            KeyConsolidado key = new KeyConsolidado();
            key.Setor = setor;
            key.Nome = nome;

            foreach (var resposta in consolidadoProducao)
            {
                if ((resposta.Key.Nome == key.Nome) && (resposta.Key.Setor == key.Setor))
                {
                    retorno = resposta.Value;
                    break;
                }
            }
            return retorno;
        }



        private ConsolidadoRentabil ConsolidadoValue(string setor, string nome)
        {
            ConsolidadoRentabil retorno = null;
            KeyConsolidado key = new KeyConsolidado();
            key.Setor = setor;
            key.Nome = nome;

            foreach (var resposta in consolidadoRentabil)
            {
                if ((resposta.Key.Nome == key.Nome) && (resposta.Key.Setor == key.Setor))
                {
                    retorno = resposta.Value;
                    break;
                }
            }
            return retorno;
        }

        private Boolean DeleteDicionario(string setor, string nome)
        {
            Boolean resposta = false;
            Dictionary<KeyConsolidado, ConsolidadoRentabil> Total_consolidadoRentabil = new Dictionary<KeyConsolidado, ConsolidadoRentabil>();
            KeyConsolidado key = new KeyConsolidado();
            key.Setor = setor;
            key.Nome = nome;

            foreach (var agregue in consolidadoRentabil)
            {
                if ((key.Setor == agregue.Key.Setor) && (key.Nome == agregue.Key.Nome)) continue;
                Total_consolidadoRentabil.Add(agregue.Key, agregue.Value);
            }

            consolidadoRentabil = Total_consolidadoRentabil;
            return resposta;
        }

        private void BordasRel(Microsoft.Office.Interop.Excel.Range orange) //, Microsoft.Office.Interop.Excel.XlBorderWeight traco)
        {
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft).LineStyle =
                            Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight).LineStyle =
                  Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlInsideVertical).LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop).LineStyle =
                  Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            orange.Borders.get_Item(Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom).LineStyle =
                  Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
        }

        private Dictionary<KeyConsolidado, ConsolidadoRentabil> AgregueTotal()
        {
            Dictionary<KeyConsolidado, ConsolidadoRentabil> Total_consolidadoRentabil = new Dictionary<KeyConsolidado, ConsolidadoRentabil>();

            ConsolidadoRentabil total = new ConsolidadoRentabil();
            KeyConsolidado keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RECEITA_TOTAL";
            keyConsolidado.Setor = "99";

            foreach (var setorDescricao in this.lstTitPlanilhas.Where(res => res.Cod != "99"))
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao.Cod, "RECEITA_TOTAL");
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_BRUTO";
            keyConsolidado.Setor = "99";

            foreach (var setorDescricao in this.lstTitPlanilhas.Where(res => res.Cod != "99"))
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao.Cod, keyConsolidado.Nome);
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_OPERACIONAL";
            keyConsolidado.Setor = "99";

            foreach (var setorDescricao in this.lstTitPlanilhas.Where(res => res.Cod != "99"))
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao.Cod, keyConsolidado.Nome);
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_ECONOMICO";
            keyConsolidado.Setor = "99";

            foreach (var setorDescricao in this.lstTitPlanilhas.Where(res => res.Cod != "99"))
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao.Cod, keyConsolidado.Nome);
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            return Total_consolidadoRentabil;
        }

        private Dictionary<KeyConsolidado, ConsolidadoRentabil> AgregueTotalProducao()
        {
            Dictionary<KeyConsolidado, ConsolidadoRentabil> Total_consolidadoRentabil = new Dictionary<KeyConsolidado, ConsolidadoRentabil>();
            List<string> contas = new List<string>();
            contas.Add("AREA");
            contas.Add("TOTAL CACAU");
            contas.Add("BULK");
            contas.Add("FINO");
            contas.Add("DALTON");
            contas.Add("PO_FINO");


            foreach (var conta in contas)
            {
                ConsolidadoRentabil total = new ConsolidadoRentabil();
                KeyConsolidado keyConsolidado = new KeyConsolidado();
                keyConsolidado.Nome = conta;
                keyConsolidado.Setor = "99";

                foreach (var setorDescricao in this.lstTitPlanilhas.Where(res => res.Cod != "99"))
                {
                    ConsolidadoRentabil pesquisa = this.ConsolidadoProducao(setorDescricao.Cod, conta);
                    if (pesquisa != null)
                    {
                        total.Geral = total.Geral + pesquisa.Geral;
                        total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                        total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                        total.Saf = total.Saf + pesquisa.Saf;
                    }
                }
                Total_consolidadoRentabil.Add(keyConsolidado, total);
            }

            
           /* total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_BRUTO";
            keyConsolidado.Setor = "99";

            foreach (var setorDescricao in this.lstTitPlanilhas)
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao.Cod, keyConsolidado.Nome);
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_OPERACIONAL";
            keyConsolidado.Setor = "99";

            foreach (var setorDescricao in this.lstTitPlanilhas)
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao.Cod, keyConsolidado.Nome);
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_ECONOMICO";
            keyConsolidado.Setor = "99";

            foreach (var setorDescricao in this.lstTitPlanilhas)
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao.Cod, keyConsolidado.Nome);
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);*/
            return Total_consolidadoRentabil;
        }



        private void MesclaSetores(List<string> setores, string setorpivot)
        {
            Dictionary<KeyConsolidado, ConsolidadoRentabil> Total_consolidadoRentabil = new Dictionary<KeyConsolidado, ConsolidadoRentabil>();

            ConsolidadoRentabil total = new ConsolidadoRentabil();
            KeyConsolidado keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RECEITA_TOTAL";
            keyConsolidado.Setor = setorpivot;

            foreach (var setorDescricao in setores)
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao, "RECEITA_TOTAL");
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
                DeleteDicionario(setorDescricao, keyConsolidado.Nome);
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_BRUTO";
            keyConsolidado.Setor = setorpivot;

            foreach (var setorDescricao in setores)
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao, keyConsolidado.Nome);
                if (pesquisa != null)
                {
                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
                DeleteDicionario(setorDescricao, keyConsolidado.Nome);
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_OPERACIONAL";
            keyConsolidado.Setor = setorpivot;

            foreach (var setorDescricao in setores)
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao, keyConsolidado.Nome);
                if (pesquisa != null)
                {

                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
                DeleteDicionario(setorDescricao, keyConsolidado.Nome);
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);
            total = new ConsolidadoRentabil();
            keyConsolidado = new KeyConsolidado();
            keyConsolidado.Nome = "RES_ECONOMICO";
            keyConsolidado.Setor = setorpivot;

            foreach (var setorDescricao in setores)
            {
                ConsolidadoRentabil pesquisa = this.ConsolidadoValue(setorDescricao, keyConsolidado.Nome);
                if (pesquisa != null)
                {

                    total.Geral = total.Geral + pesquisa.Geral;
                    total.Q_Select = total.Q_Select + pesquisa.Q_Select;
                    total.Q_NSelect = total.Q_NSelect + pesquisa.Q_NSelect;
                    total.Saf = total.Saf + pesquisa.Saf;
                }
                DeleteDicionario(setorDescricao, keyConsolidado.Nome);
            }
            Total_consolidadoRentabil.Add(keyConsolidado, total);

            foreach (var agregue in Total_consolidadoRentabil)
            {
                consolidadoRentabil.Add(agregue.Key, agregue.Value);
            }

        }

    }
}
