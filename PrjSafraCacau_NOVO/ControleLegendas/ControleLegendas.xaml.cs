using LiveCharts.Wpf;
using LiveCharts.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using LiveCharts.Definitions.Series;
//using GalaSoft.MvvmLight;
using LiveCharts.Wpf.Charts.Base;

namespace PrjSafraCacauNOVO.ControleLegendas
{
    /// <summary>
    /// Interaction logic for ControleLegendas.xaml
    ///  https://github.com/renber/lvchartssamples
    ///  https://www.renebergelt.de/blog/2018/05/interactive-legends-for-.net-livecharts/
    ///  https://docs.microsoft.com/pt-br/dotnet/api/system.windows.uielement.updatelayout?view=windowsdesktop-6.0
    /// </summary>
    public partial class ControleLegendas : UserControl, IChartLegend
    {

        public Orientation Orientation
        {
            get { return (Orientation)GetValue(OrientationProperty); }
            set { SetValue(OrientationProperty, value); }
        }

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register("Orientation", typeof(Orientation), typeof(ControleLegendas), new PropertyMetadata(Orientation.Vertical));

        public ControleLegendas()
        {
            InitializeComponent();

            itemsControl.DataContext = this;
        }


        /*protected override void OnRender(DrawingContext dc)
        {
            SolidColorBrush mySolidColorBrush = new SolidColorBrush();
            mySolidColorBrush.Color = Colors.LimeGreen;
            Pen myPen = new Pen(Brushes.Blue, 10);
            // Rect myRect = new Rect(0, 0, 500, 500);
            var eih = this.ActualHeight;
            var oo = this.ActualWidth;   
            //dc.DrawRectangle(mySolidColorBrush, myPen, myRect);
        }*/

        


        public ObservableCollection<CustomSeriesViewModel> LegendEntries { get; } = new ObservableCollection<CustomSeriesViewModel>();

        public List<SeriesViewModel> Series
        {
            get => LegendEntries.Select(x => x.SeriesViewModel).ToList();
            set
            {
                Chart ownerChart = GetOwnerChart();

                // note: value only contains the visible series                
                // remove all entries which also have been removed from the chart
                var removedSeries = LegendEntries.Where(x => !ownerChart.Series.Any(s => s == x.View)).ToList();
                foreach (var rs in removedSeries)
                    LegendEntries.Remove(rs);

                foreach (var svm in value)
                {
                    // add entries which are new                                        
                    // The SeriesViewModel instances are always new, so we have to compare using the title
                    if (!LegendEntries.Any(x => x.Title == svm.Title))
                    {
                        // find the series' UIElement by title
                        var seriesView = ownerChart.Series.FirstOrDefault(x => x.Title == svm.Title);
                        LegendEntries.Add(new CustomSeriesViewModel(svm, seriesView));
                    }
                }
                OnPropertyChanged();
            }
        }
        public List<CustomSeriesViewModel> SeriesAtuais
        {
            get => LegendEntries.Select(x => x).ToList();

        }
        public List<CustomSeriesViewModel> SeriesRemovidas
        {
            get => LegendEntries.Where(x=>x.IsVisible == false).Select(x => x).ToList();
            /*set
            {
                Chart ownerChart = GetOwnerChart();

                // note: value only contains the visible series                
                // remove all entries which also have been removed from the chart
                var removedSeries = LegendEntries.Where(x => !ownerChart.Series.Any(s => s == x.View)).ToList();
                foreach (var rs in removedSeries)
                    LegendEntries.Remove(rs);

                foreach (var svm in value)
                {
                    // add entries which are new                                        
                    // The SeriesViewModel instances are always new, so we have to compare using the title
                    if (!LegendEntries.Any(x => x.Title == svm.Title))
                    {
                        // find the series' UIElement by title
                        var seriesView = ownerChart.Series.FirstOrDefault(x => x.Title == svm.Title);
                        LegendEntries.Add(new CustomSeriesViewModel(svm, seriesView));
                    }
                }
                OnPropertyChanged();
            }*/
        }

        public Chart GetOwnerChart()
        {
            return FindParent<Chart>(this);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            //get parent item
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            //we've reached the end of the tree
            if (parentObject == null) return null;

            //check if the parent matches the type we're looking for
            T parent = parentObject as T;
            if (parent != null)
                return parent;
            else
                return FindParent<T>(parentObject);
        }





  /*      public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
  */
    }

    public class CustomSeriesViewModel : INotifyPropertyChanged
    {
        public string Title { get => SeriesViewModel.Title; }

        public Brush Fill { get => SeriesViewModel.Stroke ?? SeriesViewModel.Stroke; }

        public SeriesViewModel SeriesViewModel { get; }

        public ISeriesView View { get; }

        public bool IsVisible
        {
            get => ((UIElement)View).Visibility == Visibility.Visible;
            set
            {
                if (IsVisible != value)
                {
                    ((UIElement)View).Visibility = value ? Visibility.Visible : Visibility.Hidden;

                    OnPropertyChanged();
                }
            }
        }

        public CustomSeriesViewModel(SeriesViewModel svm, ISeriesView view)
        {
            this.SeriesViewModel = svm;
            this.View = view;
            

        }

        public event PropertyChangedEventHandler PropertyChanged;

        

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        

    }


   

}
