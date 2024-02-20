using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Excel = Microsoft.Office.Interop.Excel;
using System.Data;
using System.Windows.Forms;
using System.Data.OleDb;
using ClassFiltroEdite;
using PrjSafraCacauNOVO.ExcelApp;
using AcessoSqlLib;
//using System.Net.Http;
//using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;




namespace PrjSafraCacauNOVO

{
    public class ExcelMulti
    {
        public List<MonteGrid> lstoSetorProdutoTp;
        public List<string> lstTitPlanilhas;

        public void ExcelMestre()
        {
            if ((lstoSetorProdutoTp == null) || (lstoSetorProdutoTp.Count == 0)) return;
            if ((lstTitPlanilhas == null) || (lstTitPlanilhas.Count == 0)) return;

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
                    return;
                }

                try
                {
                    // ExcelObj.Visible = true;

                    Microsoft.Office.Interop.Excel.Workbook oWorkbook =
                        ExcelObj.Workbooks.Add(Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);
                    Microsoft.Office.Interop.Excel.Sheets sheets = oWorkbook.Worksheets;
                    int planilha = 1;
                    List<Microsoft.Office.Interop.Excel._Worksheet> lstWorkSheet = new List<Microsoft.Office.Interop.Excel._Worksheet>();
                    foreach (MonteGrid omonte in lstoSetorProdutoTp)
                    {
                        if (planilha != 1)
                        {
                            sheets.Add(Type.Missing, sheets.get_Item(sheets.Count), Type.Missing, Type.Missing);
                        }
                        //var op = (Microsoft.Office.Interop.Excel.Worksheet)sheets.Add(null,null, planilha,Microsoft.Office.Interop.Excel.XlSheetType);
                        lstWorkSheet.Add((Microsoft.Office.Interop.Excel.Worksheet)sheets.get_Item(planilha));
                        lstWorkSheet[lstWorkSheet.Count - 1].Name =  lstTitPlanilhas[planilha - 1].Trim();  //           "Planilha"+planilha.ToString();
                        planilha++;
                        omonte.ExportaExcelMulti(lstWorkSheet[lstWorkSheet.Count - 1]);
                    }
                    // oWorkbook.SaveAs(SaveFileDialog1.FileName);
                    // oWorkbook.SaveAs(SaveFileDialog1.FileName,);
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
                }
            }
        }


        
    }


    /*  public static class My_DataTable_Extensions
      {

          // Export DataTable into an excel file with field names in the header line
          // - Save excel file without ever making it visible if filepath is given
          // - Don't save excel file, just make it visible if no filepath is given

          public static void PtExportToExcel(DataGridView DataTable, string ExcelFilePath = null)
          {
              try
              {
                  int ColumnsCount;
                 // Char[] Letras = new Char[21] {'A','B','C','D','E','F','G','H','I','J','K',
                   //                 'L','M','N','O','P','Q','R','S','T','U'};
                  List<string> colunas = new List<string>();
                  colunas.Add("A"); colunas.Add("B"); colunas.Add("C"); colunas.Add("D"); colunas.Add("E"); colunas.Add("F");
                  colunas.Add("G"); colunas.Add("H"); colunas.Add("I"); colunas.Add("J"); colunas.Add("K"); colunas.Add("L");
                  colunas.Add("M"); colunas.Add("N"); colunas.Add("O"); colunas.Add("P"); colunas.Add("Q"); colunas.Add("R");
                  colunas.Add("S"); colunas.Add("T"); colunas.Add("U"); colunas.Add("V"); colunas.Add("X"); colunas.Add("Z");
                  if (DataTable == null || (ColumnsCount = DataTable.Columns.Count) == 0)
                      throw new Exception("ExportToExcel: Null or empty input table!\n");

                  // load excel, and create a new workbook
                  Microsoft.Office.Interop.Excel.Application Excel = new Microsoft.Office.Interop.Excel.Application();
                  Excel.Workbooks.Add();

                  // single worksheet
                  Microsoft.Office.Interop.Excel._Worksheet Worksheet = Excel.ActiveSheet;

                  // Microsoft.Office.Interop.Excel.ListColumn excelCol;


                  ///Or set width to AutoFit

                  // Worksheet.Columns.AutoFit();

                  foreach (DataGridViewColumn ocol in DataTable.Columns)
                  {
                      string nomecol = colunas[ocol.Index] + ":" + colunas[ocol.Index];
                      Worksheet.Range[nomecol].EntireColumn.ColumnWidth = ocol.Width / 8;
                      if (ocol.ValueType == Type.GetType("System.Decimal")) {
                         // Worksheet.Columns[nomecol].NumberFormat = ocol.
                                  }
                      // Worksheet.Columns[nomecol].
                  }

                  object[] Header = new object[ColumnsCount];

                  // column headings               
                  for (int i = 0; i < ColumnsCount; i++)
                      Header[i] = DataTable.Columns[i].HeaderText;

                  Microsoft.Office.Interop.Excel.Range HeaderRange =
                      Worksheet.get_Range((Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[1, 1]),
                                     (Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[1, ColumnsCount]));
                  HeaderRange.Value = Header;
                  HeaderRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                  HeaderRange.Font.Bold = true;

                  // DataCells
                  int RowsCount = DataTable.Rows.Count;
                  object[,] Cells = new object[RowsCount, ColumnsCount];

                  for (int j = 0; j < RowsCount; j++)
                      for (int i = 0; i < ColumnsCount; i++)
                          Cells[j, i] = DataTable.Rows[j].Cells[i].Value;
                  try
                  {
                      Worksheet.get_Range(
                          (Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[2, 1]),
                          (Microsoft.Office.Interop.Excel.Range)(Worksheet.Cells[RowsCount + 1, ColumnsCount])).Value = Cells;
                  }
                  catch
                  {

                  }
                  // check fielpath
                  if (ExcelFilePath != null && ExcelFilePath != "")
                  {
                      try
                      {
                          Worksheet.SaveAs(ExcelFilePath);
                          Excel.Quit();
                          System.Windows.MessageBox.Show("Excel file saved!");
                      }
                      catch (Exception ex)
                      {
                          throw new Exception("ExportToExcel: Excel file could not be saved! Check filepath.\n"
                              + ex.Message);
                      }
                  }
                  else    // no filepath is given
                  {
                      Excel.Visible = true;
                  }
              }
              catch (Exception ex)
              {
                  throw new Exception("ExportToExcel: \n" + ex.Message);
              }
          }

          private static Microsoft.Office.Interop.Excel.Range Colunas_exc(string colunas, Microsoft.Office.Interop.Excel._Worksheet oworksheet)
          {
              string coluna1 = "";
              coluna1 = colunas.Trim();
              return oworksheet.get_Range(coluna1 + "1", coluna1 + "65536");
          }

          private static Microsoft.Office.Interop.Excel.Range Colunas_exc(string Coluna1, string Coluna2, int Linha1, int Linha2, Microsoft.Office.Interop.Excel._Worksheet oworksheet)
          {
              string coluna1 = "";
              string coluna2 = "";
              coluna1 = Coluna1.Trim();
              coluna2 = Coluna2.Trim();
              return oworksheet.get_Range(coluna1 + Linha1.ToString().Trim(), coluna2 + Linha2.ToString().Trim());
          }


      */





}

