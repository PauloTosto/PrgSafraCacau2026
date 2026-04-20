using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveCharts.Wpf;
using LiveCharts;
using LiveCharts.WinForms;
using Brushes = System.Windows.Media.Brushes;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using Panel = System.Windows.Controls.Panel;
using PrjSafraCacauNOVO.Models;
using System.Data;
using AcessoSqlLib;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.IO;
using static PrjSafraCacauNOVO.Models.TesteClass1;

namespace PrjSafraCacauNOVO.Graphics
{
    
    
    internal class ClassGraficos
    {



        public static SolidColorBrush CorSetor(int cod)
        {
            switch (cod)
            {
                //case 0: return Brushes.LightBlue; //
                //case 1: return Brushes.LightCoral; //
                case 2: return Brushes.Orange;
                case 3: return Brushes.YellowGreen; 
                case 4: return Brushes.BlueViolet; 
                case 5: return Brushes.Chocolate; 
                case 6: return Brushes.Green; 
               // case 7: return Brushes.CornflowerBlue; //august
                case 8: return Brushes.Red; //september
                case 9: return Brushes.Blue; //october
                case 21: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0xFF, 0x40, 0x40, 0x40));
                // case 10: return Brushes.BlanchedAlmond; //november
                // case 11: return Brushes.YellowGreen; //december 
                default: return Brushes.Black;
            }
        }

        public static SolidColorBrush CorEstagio(int cod)
        {
            switch (cod)
            {
                case 0: return Brushes.DarkBlue; //
                case 1: return Brushes.Coral; //
               
                case 2: return Brushes.BlueViolet;
                case 3: return Brushes.YellowGreen;
                case 4: return Brushes.Chocolate;
                case 5: return Brushes.DarkOrange;
                
                case 6: return Brushes.Green;
                case 7: return Brushes.CornflowerBlue; //august
                case 8: return Brushes.Red; //september
                case 9: return Brushes.Blue; //october
                case 10: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0xFF, 0x40, 0x40, 0x40));
                case 11: return Brushes.Azure; //
                case 12: return Brushes.CadetBlue; //
                case 13: return Brushes.DarkCyan;
                case 14: return Brushes.DarkRed;
                case 15: return Brushes.ForestGreen;
                case 16: return Brushes.DarkBlue;
                case 17: return Brushes.Gold;
                //case 18: return Brushes.CornflowerBlue; //august
                





                // case 10: return Brushes.BlanchedAlmond; //november
                // case 11: return Brushes.YellowGreen; //december 
                default: return Brushes.Black;
            }
        }
        public static SolidColorBrush CorEstagioA(int cod)
        {
            switch (cod)
            {
                case 0: return Brushes.LightBlue; //
                case 1: return Brushes.LightCoral; //

                case 2: return Brushes.BlueViolet;
                case 3: return Brushes.YellowGreen;
                case 4: return Brushes.Chocolate;
                case 5: return Brushes.DarkOrange;

                case 6: return Brushes.Green;
                case 7: return Brushes.CornflowerBlue; //august
                case 8: return Brushes.Red; //september
                case 9: return Brushes.Blue; //october
                case 10: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0xFF, 0x40, 0x40, 0x40));
                case 11: return Brushes.Azure; //
                case 12: return Brushes.CadetBlue; //
                case 13: return Brushes.DarkCyan;
                case 14: return Brushes.DarkRed;
                case 15: return Brushes.ForestGreen;
                case 16: return Brushes.DarkBlue;
                case 17: return Brushes.Gold;
                //case 18: return Brushes.CornflowerBlue; //august






                // case 10: return Brushes.BlanchedAlmond; //november
                // case 11: return Brushes.YellowGreen; //december 
                default: return Brushes.Black;
            }
        }



        public static SolidColorBrush CorSetorA(int cod)
        {
            switch (cod)
            {
                //case 0: return Brushes.LightBlue; //
                //case 1: return Brushes.LightCoral; //
               // case 2: return Brushes.Orange;
                case 2: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40,0xFF, 0xA5, 0x00));

                case 13: return Brushes.YellowGreen;
                case 3: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0x9A, 0xCD, 0x32));

                case 4: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0x8A, 0x2B, 0xE2));

                case 5: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0xD2, 0x69, 0x1E));
                case 6: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0x00, 0x80, 0x00)); 
                // case 7: return Brushes.CornflowerBlue; //august
                case 8: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0xFF, 0x00, 0x00));
                case 9: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0x00, 0x00, 0xFF));
                case 21: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0x40, 0x40, 0x40));
                //october
                // case 10: return Brushes.BlanchedAlmond; //november
                // case 11: return Brushes.YellowGreen; //december 
                default: return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x40, 0x00, 0x00, 0x00));
            }
        }

        public static SolidColorBrush CorTipoProd(string cod)
        {
            switch (cod)
            {
                //case 0: return Brushes.LightBlue; //
                //case 1: return Brushes.LightCoral; //
                case "FINO": return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x80, 0x00, 0x00, 0xFF));

                case "BULK": return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x80, 0xFF, 0x00, 0x00)); 
                case "DALTON": return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x80, 0x00, 0x80, 0x00)); 
                case "PO": return Brushes.Gray;
                // case 10: return Brushes.BlanchedAlmond; //november
                // case 11: return Brushes.YellowGreen; //december 
                default: return Brushes.Black;
            }
        }




        public static void ConstruaGrafico(LiveCharts.WinForms.CartesianChart cartesianChart, int ordem
            , LiveCharts.SeriesCollection series)
        {

            //cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Dock = System.Windows.Forms.DockStyle.Fill;
            // cartesianChart.Width = 1000;
            // cartesianChart.Height = 400;
            PrjSafraCacauNOVO.ControleLegendas.ControleLegendas controleLegendas = new ControleLegendas.ControleLegendas();
            cartesianChart.DefaultLegend = controleLegendas;

            cartesianChart.Series.Clear();

           
            cartesianChart.AxisX.Clear();
            cartesianChart.AxisY.Clear();

            var seri = cartesianChart.Base
                .SeriesColors;



            cartesianChart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Anos",
                //Labels = list.ToArray(),
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),

                Separator = new Separator
                {
                     Step = 1.0,
                    IsEnabled = false,
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))
                }

            }
             );
          

            cartesianChart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau",
                LabelFormatter = value => value.ToString("N0"),
                MinValue = 0,
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),
                Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))

                }

            }
            );
            cartesianChart.LegendLocation = LegendLocation.Right;
            cartesianChart.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White);
           
            
            cartesianChart.Series = series;

            cartesianChart.Update();

        }






        public static void ConstruaGraficoPercent(LiveCharts.WinForms.CartesianChart cartesianChart, int ordem
            , LiveCharts.SeriesCollection series)
        {

            //cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Dock = System.Windows.Forms.DockStyle.Fill;
            // cartesianChart.Width = 1000;
            // cartesianChart.Height = 400;
            PrjSafraCacauNOVO.ControleLegendas.ControleLegendas controleLegendas = new ControleLegendas.ControleLegendas();
            cartesianChart.DefaultLegend = controleLegendas;

            cartesianChart.Series.Clear();


            cartesianChart.AxisX.Clear();
            cartesianChart.AxisY.Clear();

            //var seri = cartesianChart.Base
              //  .SeriesColors;



            cartesianChart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Anos",
                //Labels = list.ToArray(),
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),

                Separator = new Separator
                {
                    Step = 1.0,
                    IsEnabled = false,
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))
                }

            }
             );

            
            cartesianChart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau(%)",
                MinValue = 0,
                LabelFormatter = value => (100 * value).ToString("N1"),
               
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),
                /*Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))

                }*/
                //IsMerged = false,
            }
            );
            cartesianChart.LegendLocation = LegendLocation.Right;
            cartesianChart.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White);
            
            cartesianChart.Series = series;

            /* var tooltip = new DefaultTooltip
             {
                 SelectionMode = TooltipSelectionMode.
             };

             cartesianChart.DataTooltip = tooltip;
            */


            cartesianChart.Update();

        }
        public static void ConstruaGraficoPie(LiveCharts.WinForms.PieChart pieChart, int ordem
            , LiveCharts.SeriesCollection series)
        {

            //pieChart.Location = new System.Drawing.Point(10, 10);
            pieChart.Name = "pieChart" + ordem.ToString();
            pieChart.Dock = System.Windows.Forms.DockStyle.Fill;
            // pieChart.Width = 1000;
            // pieChart.Height = 400;
            PrjSafraCacauNOVO.ControleLegendas.ControleLegendas controleLegendas = new ControleLegendas.ControleLegendas();
            pieChart.DefaultLegend = controleLegendas;

            pieChart.Series.Clear();


           // pieChart.AxisX.Clear();
           // pieChart.AxisY.Clear();

            
            /*

            pieChart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Anos",
                //Labels = list.ToArray(),
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),

                Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))
                }

            }
             );


            pieChart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau",
                LabelFormatter = value => value.ToString("N0"),
                MinValue = 0,
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),
                Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))

                }

            }
            );*/
            pieChart.LegendLocation = LegendLocation.Right;
           // pieChart.BackColor = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White);


            pieChart.Series = series;

            /* var tooltip = new DefaultTooltip
             {
                 SelectionMode = TooltipSelectionMode.
             };

             pieChart.DataTooltip = tooltip;
            */


            pieChart.Update();

        }





        public static  void ConstruaGraficoMisto(LiveCharts.WinForms.CartesianChart cartesianChart, int ordem, DataView view,
            AcessoSqlLib.FrequenciaPeriodoInfo periodos,
            PeriodosEnum oper)
        {
            cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Width = 1000;
            cartesianChart.Height = 400;

            cartesianChart.Series.Clear();

            List<string> list = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                list.Add(ano.Inicio.Year.ToString());
            }

            cartesianChart.AxisX.Clear();
            cartesianChart.AxisY.Clear();

            cartesianChart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Anos",
                Labels = list.ToArray()
            }
            );



            cartesianChart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau",
                LabelFormatter = value => value.ToString("N0"),
                MinValue = 0,
                Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(2),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(64, 79, 86))
                }

            }
            );
            cartesianChart.LegendLocation = LegendLocation.Right;
            cartesianChart.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 255, 255));


            LiveCharts.SeriesCollection lineseries = new LiveCharts.SeriesCollection();
            LiveCharts.SeriesCollection barseries = new LiveCharts.SeriesCollection();
            // List<GraficoModelo> lstGraf = new List<GraficoModelo>();

            foreach (DataRowView row in view)
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()
                };
                if (omodel.local.Trim().ToUpper() != "PAINEIRAS")
                    continue;
                for (int i = (int)oper; i >= 0; i--)
                {
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row["QUANT" + (i + 1).ToString()]), 0));
                }
                // lstGraf.Add(omodel);

                LineSeries lineSerie = new LineSeries()
                {
                    Title = omodel.local,
                    Values = new ChartValues<double>(omodel.quant)
                ,
                    Fill = System.Windows.Media.Brushes.Transparent
                 //,Fill = null
                 ,
                    StrokeThickness = 4
                   ,
                    PointGeometrySize = 20
                   ,
                    PointForeground = Brushes.White
                   ,
                    Foreground = Brushes.Blue
                    //,  PointGeometry = null
                };
                
                ColumnSeries barSerie = new ColumnSeries()
                {
                    Values = new ChartValues<double>(omodel.quant)
                    //, Fill = lineSerie.Stroke

                };
                cartesianChart.Series.Add(lineSerie);
                cartesianChart.Series.Add(barSerie);
                Panel.SetZIndex(barSerie, 0);
                Panel.SetZIndex(lineSerie, 1);

            }


          //cartesianChart.Top = sbTotal.Top + sbTotal.Height + 20;
            //cartesianChart.Height = 600;

            var tooltip = new DefaultTooltip
            {
                SelectionMode = TooltipSelectionMode.SharedYValues
            };

            cartesianChart.DataTooltip = tooltip;


            cartesianChart.Update();

        }


        public static  void ConstruaGraficoColuna(LiveCharts.WinForms.CartesianChart cartesianChart, int ordem, DataView view,
            AcessoSqlLib.FrequenciaPeriodoInfo periodos,
            PeriodosEnum oper)
        {
            cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Width = 1000;
            cartesianChart.Height = 400;

            cartesianChart.Series.Clear();

            List<string> list = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                list.Add(ano.Inicio.Year.ToString());
            }

            /*for (int i = 1; i < (int)oper + 1; i++)
            {
                periodos.PeriodoInfoColecao.Add(periodos[0].AddAnos(-1 * i));
            }*/
            cartesianChart.AxisX.Clear();
            cartesianChart.AxisY.Clear();

            cartesianChart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Anos",
                Labels = list.ToArray()
            }
            );

            cartesianChart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau",
                LabelFormatter = value => value.ToString(""),
                MinValue = 0
            }
            );
            cartesianChart.LegendLocation = LegendLocation.Right;

            LiveCharts.SeriesCollection series = new LiveCharts.SeriesCollection();
            List<GraficoModelo> lstGraf = new List<GraficoModelo>();
            foreach (DataRowView row in view)
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()
                };
                for (int i = (int)oper; i >= 0; i--)
                {
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row["QUANT" + (i + 1).ToString()]), 0));
                }
                // lstGraf.Add(omodel);
                series.Add(new ColumnSeries() { Title = omodel.local, Values = new ChartValues<double>(omodel.quant) });
            }
            cartesianChart.Series = series;
          
            cartesianChart.Update();

        }

        public static  void ConstruaGraficoStack(LiveCharts.WinForms.CartesianChart cartesianChart, int ordem, DataView view,
            AcessoSqlLib.FrequenciaPeriodoInfo periodos,
            PeriodosEnum oper)
        {
            cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Width = 1000;
            cartesianChart.Height = 400;


            cartesianChart.Series.Clear();

            List<string> list = new List<string>();
            foreach (var ano in periodos.PeriodoInfoColecao.ToList().OrderBy(a => a.Inicio))
            {
                list.Add(ano.Inicio.Year.ToString());
            }

            cartesianChart.AxisX.Clear();
            cartesianChart.AxisY.Clear();

            cartesianChart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Anos",
                Labels = list.ToArray()
            }
            );

            cartesianChart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Produçao Cacau",
                LabelFormatter = value => value.ToString(""),
                MinValue = 0
            }
            );
            cartesianChart.LegendLocation = LegendLocation.Right;

            LiveCharts.SeriesCollection series = new LiveCharts.SeriesCollection();
            List<GraficoModelo> lstGraf = new List<GraficoModelo>();
            foreach (DataRowView row in view)
            {
                GraficoModelo omodel = new GraficoModelo
                {
                    local = row["DESCRICAO"].ToString()
                };
                for (int i = (int)oper; i >= 0; i--)
                {
                    omodel.quant.Add(Math.Round(Convert.ToDouble(row["QUANT" + (i + 1).ToString()]), 0));
                }
                // lstGraf.Add(omodel);
                series.Add(new StackedColumnSeries { Title = omodel.local, Values = new ChartValues<double>(omodel.quant) });
            }
            cartesianChart.Series = series;
            //cartesianChart.Height = 600;

            cartesianChart.Update();

        }

        public static void ConstruaGrafico_Previsao_linha(LiveCharts.WinForms.CartesianChart cartesianChart, int ordem
            , LiveCharts.SeriesCollection series)
        {

            //cartesianChart.Location = new System.Drawing.Point(10, 10);
            cartesianChart.Name = "cartesianChart" + ordem.ToString();
            cartesianChart.Dock = System.Windows.Forms.DockStyle.Fill;
            // cartesianChart.Width = 1000;
            // cartesianChart.Height = 400;
            PrjSafraCacauNOVO.ControleLegendas.ControleLegendas controleLegendas = new ControleLegendas.ControleLegendas();
            cartesianChart.DefaultLegend = controleLegendas;

            cartesianChart.Series.Clear();


            cartesianChart.AxisX.Clear();
            cartesianChart.AxisY.Clear();

            var seri = cartesianChart.Base
                .SeriesColors;



            cartesianChart.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Datas Coletas",
                //Labels = list.ToArray(),
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),

                Separator = new Separator
                {

                    Step = 2.0,
                    IsEnabled = true,
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))
                }

            }
             );


            cartesianChart.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Frutos (estágios) ",
                LabelFormatter = value => value.ToString("N0"),
                MinValue = 0,
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black),
                Separator = new Separator
                {
                    StrokeThickness = 0.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection(4),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 64, 79, 86))

                }

            }
            );
            cartesianChart.LegendLocation = LegendLocation.Right;
            cartesianChart.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White);


            cartesianChart.Series = series;

            cartesianChart.Update();

        }


        
        public static void saveImage(LiveCharts.WinForms.CartesianChart cartesianChart, string nomecompletoArquivo)
        {
            try
            {
                //cartesianChart.Base.
                // https://github.com/Live-Charts/Live-Charts/blob/master/Examples/Wpf/CartesianChart/Chart%20to%20Image/ChartToImageSample.xaml.cs
                nomecompletoArquivo = nomecompletoArquivo + ".JPEG";
                var encoder = new JpegBitmapEncoder();
                //var encoderj = new JpegBitmapEncoder();

                var bitmap = new RenderTargetBitmap((int)cartesianChart.Base.ActualWidth, (int)cartesianChart.Base.ActualHeight, 96, 96, 
                    PixelFormats.Pbgra32);
                bitmap.Render(cartesianChart.Base);
                var frame = BitmapFrame.Create(bitmap);
                encoder.Frames.Add(frame);
                using (var stream = File.Create(nomecompletoArquivo)) encoder.Save(stream);

                /*

                var hei = cartesianChart.Base.Width;
                Bitmap bmp = new Bitmap(cartesianChart.Width, cartesianChart.Height);
                cartesianChart.DrawToBitmap(bmp, new Rectangle(0, 0, cartesianChart.Width, cartesianChart.Height));
                bmp.Save(nomecompletoArquivo.Trim()+".JPEG", ImageFormat.Jpeg);*/
            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
                
            }
           

        }
    }
}
