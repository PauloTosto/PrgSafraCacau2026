using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// MIGRAÇÃO PARA LIVECHARTCORE 2.0 - POC
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using Brushes = System.Windows.Media.Brushes;




namespace PrjSafraCacauNOVO.Models
{
    internal class TesteClass1
    {
        public class OutroTeste
        {
            // MIGRADO PARA LIVECHARTCORE 2.0
            public ISeries[] senderChart { get; set; }
            public double[] dataValues = { 1, 7, 4, 8, 3, 12, 4, 3, 2, 21, 4, 2, 7, 3, 23, 34, 5, 47, 2, 3, 45, 58, 3, 4 };
            public string[] dateValues = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
                                 , "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            public void ssMainWindow()
            {
                // MIGRADO: LiveChartsCore usa um sistema de cores diferente
                // As cores agora são aplicadas diretamente nas séries usando SkiaSharp (SKColor)
                var colors = new SKColor[]
                {
                    SKColors.LightBlue,      // january
                    SKColors.LightCoral,     // february
                    SKColors.PaleGoldenrod,  // march
                    SKColors.OrangeRed,      // april
                    SKColors.BlueViolet,     // may
                    SKColors.Chocolate,      // june
                    SKColors.PaleVioletRed,  // july
                    SKColors.CornflowerBlue, // august
                    SKColors.Orchid,         // september
                    SKColors.Thistle,        // october
                    SKColors.BlanchedAlmond, // november
                    SKColors.YellowGreen     // december
                };

                // MIGRADO: SeriesCollection agora é ISeries[]
                var columnSeries = new ColumnSeries<double>
                {
                    Values = dataValues.ToList(),
                    DataLabelsSize = 12,
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    Name = "Appointments",
                    // Aplicar cores por valor
                    Fill = new SolidColorPaint(SKColors.CornflowerBlue),
                    Stroke = null
                };

                this.senderChart = new ISeries[] { columnSeries };

                // NOTA: Para cores diferentes por coluna, seria necessário criar
                // múltiplas séries ou usar um mapper customizado diferente
                // Exemplo documentado em: https://lvcharts.com/docs/winforms/2.0.0-rc3.2/gallery
            }
        }
    }
}
