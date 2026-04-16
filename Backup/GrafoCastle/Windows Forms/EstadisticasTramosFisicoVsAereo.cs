using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraCharts;
using System.Collections;
using GrafoCastle.Class;

namespace GrafoCastle.Windows_Forms
{
    public partial class EstadisticasTramosFisicoVsAereo : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public ArrayList puntos;

        public EstadisticasTramosFisicoVsAereo()
        {
            InitializeComponent();
            lenguajes();
        }

        private void EstadisticasTramosFisicoVsAereo_Load(object sender, EventArgs e)
        {

            Estadistica estadistica = new Estadistica(this.puntos);
            estadistica.TramosFisicoAereo();

            // Create a new chart.
            ChartControl FullStackedBarChart = new ChartControl();

            // Create two full-stacked bar series.
            Series series1 = new Series("Series 1", ViewType.FullStackedBar);
            Series series2 = new Series("Series 2", ViewType.FullStackedBar);
            series1.Name = "Fisico";
            series2.Name = "Aereo";

            // llenamos los puntos
            int i = 1;
            foreach (Tramo tramo in estadistica.tramosFisicosAereos)
            {
               
                series1.Points.Add(new SeriesPoint( i, tramo.tiempoFisico));
                series2.Points.Add(new SeriesPoint( i, tramo.tiempoAereo));
                i++;
            }
                    

            // Add both series to the chart.
            FullStackedBarChart.Series.AddRange(new Series[] { series1, series2 });

            // Set the numerical argument scale types for the series,
            // as it is qualitative, by default.
            series1.ArgumentScaleType = ScaleType.Numerical;
            series2.ArgumentScaleType = ScaleType.Numerical;

            // Access the view-type-specific options of the series.
            //((FullStackedBarSeriesView)series1.View).BarWidth = 0.4;

          

            // Add the chart to the form.
            FullStackedBarChart.Dock = DockStyle.Fill;


            FullStackedBarChart.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.LeftOutside;
            FullStackedBarChart.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Bottom;
            
            this.Controls.Add(FullStackedBarChart);
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}