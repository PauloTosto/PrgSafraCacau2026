using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PrjSafraCacauNOVO
{
    public partial class WinFrmImprime : Form
    {

        private
         int numpaginas, countitem, count, Height_cabecalho;
        
     
        public WinFrmImprime()
        {
            InitializeComponent();
            countitem = 0;
            numpaginas = 0;
            defaultfont = new System.Drawing.Font("arial",10);
        }


        private int Redimencione(int tamanho)
        {
            int result = tamanho;
            if (DefaultFont.Unit != DGimp.Font.Unit)
            {
                result = Convert.ToInt32(Convert.ToSingle(result) * (DefaultFont.SizeInPoints /
                         DGimp.Font.SizeInPoints));
            }
            else
                if (DefaultFont.Size != DGimp.Font.Size)
                {
                    result = Convert.ToInt32(Convert.ToSingle(result) * (DefaultFont.Size /
                            DGimp.Font.Size));
                }
            return result;

        }

        private void ImpCabecalhoGrid(System.Drawing.Printing.PrintPageEventArgs e)
        {

            SizeF layoutsize, stringsize;
            System.Drawing.Font printFont = DefaultFont;
            Single leftMargin = e.MarginBounds.Left;
            Single topMargin = e.MarginBounds.Top;
            Single yPos = (topMargin + Height_cabecalho) + (count *
               printFont.GetHeight(e.Graphics)); // posiçao da linha
            string line = "";

            /* VER MAIS TARDE
            for (int j = 0; j < DGimp.TableStyles[0].GridColumnStyles.Count; j++)
            {
                line = DGimp.TableStyles[0].GridColumnStyles[j].HeaderText;

                StringFormat ostringformat = new StringFormat();
                int implemento = 0;
                if (DGimp.TableStyles[0].GridColumnStyles[j].Alignment == HorizontalAlignment.Right)
                {
                    ostringformat.Alignment = StringAlignment.Far;
                    line = line.Trim();
                    implemento = Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width);
                }
                else
                { ostringformat.Alignment = StringAlignment.Near; }

                layoutsize = new SizeF();
                layoutsize.Width = Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width);
                layoutsize.Height = printFont.GetHeight(e.Graphics);

                stringsize = e.Graphics.MeasureString(line, printFont,
                   layoutsize, ostringformat);

                //  if implemento > stringsize.Width 
                //    implemento = convert.ToInt16(stringsize.Width);

                e.Graphics.DrawRectangle(
                new Pen(Color.Black, 1),
                  leftMargin, yPos, Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width),
                  printFont.GetHeight(e.Graphics));
                //

                e.Graphics.DrawString(line, printFont, Brushes.Black,
                   leftMargin + implemento, yPos, ostringformat);


                leftMargin = leftMargin +
                Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width);
            };

            */




        }
        private void CabecalhoGeral(System.Drawing.Printing.PrintPageEventArgs e)
        {
            Height_cabecalho = 0;
            if (Empresa == null) { return; }
            if (Empresa.Font == null)
            { Empresa.Font = DefaultFont; }
            Single leftMargin = e.MarginBounds.Left;
            Single topMargin = e.MarginBounds.Top;
            Single yPos = topMargin;// (count *
            e.Graphics.DrawString(Empresa.Text, Empresa.Font, Brushes.Black,
                   leftMargin, yPos);
            Height_cabecalho = Height_cabecalho + Convert.ToInt32(Empresa.Font.GetHeight(e.Graphics));
            // número da página
            StringFormat ostringformat = new StringFormat();
            ostringformat.Alignment = StringAlignment.Far;
            string litPage = "Página: " + (numpaginas as Object).ToString();
            e.Graphics.DrawString(litPage, Empresa.Font, Brushes.Black,
                   leftMargin + e.MarginBounds.Width, yPos, ostringformat);
            Height_cabecalho = Height_cabecalho + Convert.ToInt32(Empresa.Font.GetHeight(e.Graphics));
        }

        private void TituloRelatorio(System.Drawing.Printing.PrintPageEventArgs e)
        {

            if (Titulo_Relatorio == null) return;
            if (Titulo_Relatorio.Font == null)
                Titulo_Relatorio.Font = DefaultFont;

            Single leftMargin = e.MarginBounds.Left;
            Single topMargin = e.MarginBounds.Top;
            Single yPos = topMargin + Height_cabecalho;// (count *


            string litData = "Emissão:" + DateTime.Now.ToString("d");

            e.Graphics.DrawString(litData, Titulo_Relatorio.Font, Brushes.Black,
                    leftMargin, yPos);

            SizeF stringsize = e.Graphics.MeasureString(Titulo_Relatorio.Text, Titulo_Relatorio.Font);

            leftMargin = e.MarginBounds.Left + ((e.MarginBounds.Width - stringsize.Width) / 2);
            // número da página
            stringsize = e.Graphics.MeasureString(litData, Titulo_Relatorio.Font);
            if (leftMargin < (stringsize.Width + e.MarginBounds.Left))
                leftMargin = (stringsize.Width + e.MarginBounds.Left) + 10;

            e.Graphics.DrawString(Titulo_Relatorio.Text, Titulo_Relatorio.Font, Brushes.Black,
              leftMargin, yPos);

            Height_cabecalho = Height_cabecalho + Convert.ToInt32(Titulo_Relatorio.Font.GetHeight(e.Graphics));

        }

        /*private void TotalRelatorio(System.Drawing.Printing.PrintPageEventArgs e,
            GridColumnStylesCollection oGridColumnStyles, System.Drawing.Font PrintFont, Single ypos)
        {


            if (linhaTotal == null) { return; }

            int leftmargin = e.MarginBounds.Left;
            String line = "";
            Object oColuna;
            Boolean naoimprimiu = true;
            for (int j = 0; j < oGridColumnStyles.Count; j++)
            {
                try
                {
                    oColuna = linhaTotal[oGridColumnStyles[j].MappingName];
                }
                catch
                {
                    leftmargin = leftmargin +
                    Redimencione(oGridColumnStyles[j].Width);
                    continue;
                }

                StringFormat ostringformat = new StringFormat();
                int implemento = 0;
                if (oGridColumnStyles[j].Alignment == HorizontalAlignment.Right)
                {
                    if ((oGridColumnStyles[j] as DataGridTextBoxColumn).Format != "")
                    {
                        double numcoluna = Convert.ToDouble(oColuna);
                        line = numcoluna.ToString((oGridColumnStyles[j] as DataGridTextBoxColumn).Format,
                       (oGridColumnStyles[j] as DataGridTextBoxColumn).FormatInfo);
                    }
                    else
                    { line = oColuna.ToString(); }
                    line = line.Trim();
                    ostringformat.Alignment = StringAlignment.Far;
                    implemento = Redimencione(oGridColumnStyles[j].Width);
                }
                else
                {
                    line = oColuna.ToString();
                    if (naoimprimiu)
                    { line = "Totais"; }
                    else
                    { line = " "; }

                    naoimprimiu = false;
                }
                e.Graphics.DrawRectangle(
                    new Pen(Color.Black, 1),
                    leftmargin, ypos, Redimencione(oGridColumnStyles[j].Width),
                   PrintFont.GetHeight(e.Graphics));

                e.Graphics.DrawString(line, PrintFont, Brushes.Black,
                   leftmargin + implemento, ypos, ostringformat);

                leftmargin = leftmargin +
                         Redimencione(oGridColumnStyles[j].Width);



            }

        }
        */
        private void PD_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            DataRowView linha;
            String line;
            System.Drawing.Font printFont;
           // DataGridTextBoxColumn  Coluna;
            // int i, j;
          //  CurrencyManager myCurrencyManager;

            Single linesPerPage = 0;
            Single yPos = 0;

            count = 0;

            CabecalhoGeral(e);
            TituloRelatorio(e);

            ImpCabecalhoGrid(e);

            Single leftMargin = e.MarginBounds.Left;
            Single topMargin = e.MarginBounds.Top + Height_cabecalho;
            printFont = DefaultFont;
            linesPerPage = (e.MarginBounds.Height - Height_cabecalho) /
                   printFont.GetHeight(e.Graphics);
            // imprima o cabecalho do Datagrid
            count = count + 1;
            line = "";
            yPos = topMargin + (count *
                   printFont.GetHeight(e.Graphics)); // posiçao da linha
            /* VER MAIS TARDE
            while (((count < linesPerPage) &
                         (meudataview.Count > countitem)))
            {
                leftMargin = e.MarginBounds.Left;
                linha = meudataview[countitem];
                line = "";
                yPos = topMargin + (count *
                  printFont.GetHeight(e.Graphics)); // posiçao da linha
                StringFormat ostringformat = new StringFormat();
                for (int j = 0; j < DGimp.TableStyles[0].GridColumnStyles.Count; j++)
                {
                    object ocoluna = linha[DGimp.TableStyles[0].GridColumnStyles[j].MappingName];

                    Single implemento = 0;
                    if (DGimp.TableStyles[0].GridColumnStyles[j].Alignment == HorizontalAlignment.Right)
                    {
                        if ((DGimp.TableStyles[0].GridColumnStyles[j] as DataGridTextBoxColumn).Format != "")
                        {
                            double numcoluna = Convert.ToDouble(ocoluna);
                            line = numcoluna.ToString((DGimp.TableStyles[0].GridColumnStyles[j] as DataGridTextBoxColumn).Format,
                            (DGimp.TableStyles[0].GridColumnStyles[j] as DataGridTextBoxColumn).FormatInfo);
                        }
                        else
                            line = ocoluna.ToString();

                        line = line.Trim();
                        ostringformat.Alignment = StringAlignment.Far;
                        implemento = Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width);
                    }
                    else
                    {
                        line = ocoluna.ToString();

                    }


                    e.Graphics.DrawRectangle(
                     new Pen(Color.Black, 1),
                     leftMargin, yPos, Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width),
                    printFont.GetHeight(e.Graphics));


                    e.Graphics.DrawString(line, printFont, Brushes.Black,
                    leftMargin + implemento, yPos, ostringformat);



                    leftMargin = leftMargin +
                       Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width);
                    // end;


                }
                count = count + 1;
                countitem = countitem + 1;
            }


            // If more lines exist, print another page.
            if (countitem < meudataview.Count)
            { e.HasMorePages = true; }
            else
            {
                yPos = topMargin + (count *
                  printFont.GetHeight(e.Graphics)); // posiçao da linha
                TotalRelatorio(e, DGimp.TableStyles[0].GridColumnStyles, printFont, yPos);
                e.HasMorePages = false;
            }
            */





        }

        private void PD_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //
            numpaginas = 0;
            countitem = 0;

        }

        private void PD_EndPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            NumericUpDown1.Maximum = numpaginas;
        }

        private void PD_QueryPageSettings(object sender, System.Drawing.Printing.QueryPageSettingsEventArgs e)
        {
            numpaginas = numpaginas + 1;
        }

        private void NumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (PrintPreviewControl1.StartPage != Convert.ToInt16((sender as NumericUpDown).Value - 1))
                PrintPreviewControl1.StartPage = Convert.ToInt16((sender as NumericUpDown).Value - 1);
        }

        private void PrintPreviewControl1_StartPageChanged(object sender, EventArgs e)
        {
            if ((NumericUpDown1.Value - 1) != (sender as PrintPreviewControl).StartPage)
                NumericUpDown1.Value = (sender as PrintPreviewControl).StartPage + 1;
        }

        private void WinFrmImprime_Load(object sender, EventArgs e)
        {
            // VER MAIS TARDE
            /*Single tamrel = 0;
            for (int j = 0; j < DGimp.TableStyles[0].GridColumnStyles.Count; j++)
            {
                tamrel = tamrel +
                Redimencione(DGimp.TableStyles[0].GridColumnStyles[j].Width);
            }
            if ((tamrel > PD.DefaultPageSettings.Bounds.Width) &&
                      !(PD.DefaultPageSettings.Landscape))
            {
                PD.DefaultPageSettings.Landscape = true;
            }
            */
        }

        private void BtnProximo_Click(object sender, EventArgs e)
        {
            if (PrintPreviewControl1.StartPage < numpaginas)
                PrintPreviewControl1.StartPage = PrintPreviewControl1.StartPage + 1;

        }

        private void BtnAnterior_Click(object sender, EventArgs e)
        {
            if (PrintPreviewControl1.StartPage > 0)
                PrintPreviewControl1.StartPage = PrintPreviewControl1.StartPage - 1;

        }

        private void BtnFonte_Click(object sender, EventArgs e)
        {

            if (FontDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                defaultfont = FontDialog1.Font;
                PrintPreviewControl1.Document = PD;
                PrintPreviewControl1.Update();
            }
     

   

        }

        private void BtnSelecione_Click(object sender, EventArgs e)
        {
            if (PrintDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                PD.Print();
 

        }

        private void BtnConfig_Click(object sender, EventArgs e)
        {
            if (PageSetupDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                 
                      
                PrintPreviewControl1.Document = PD;
                PrintPreviewControl1.Update();
                

            }
        }
    }
}