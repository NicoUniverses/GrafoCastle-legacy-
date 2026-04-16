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
    public partial class EstadisticaLineForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public ArrayList puntos;
        public int salto = 5;

        public EstadisticaLineForm()
        {
            InitializeComponent();
            lenguajes();
        }

        private void EstadisticaLineForm_Load(object sender, EventArgs e)
        {
            // Create a new chart.
            ChartControl lineChart = new ChartControl();

            // Create a line series.
            Series series1 = new Series("Presion", ViewType.Line);

            int i = 0;
            int skip = 0; // es para que no haya superpoblacion de puntos en el grafico
         
            foreach (Punto punto in this.puntos)
            {

                // Add points to it.

                if (skip > this.salto)
                {
                    series1.Points.Add(new SeriesPoint(i, punto.pres));
                    skip = 0;
                
                }
                
                i++;
                skip++;
            
            }

            

            // Add the series to the chart.
            lineChart.Series.Add(series1);

            // Set the numerical argument scale types for the series,
            // as it is qualitative, by default.
            series1.ArgumentScaleType = ScaleType.Numerical;

            // Access the view-type-specific options of the series.
            // ((LineSeriesView)series1.View).LineMarkerOptions.Kind = MarkerKind.Triangle;
            //((LineSeriesView)series1.View).LineStyle.DashStyle = DashStyle.Dash;

            // Access the type-specific options of the diagram.
            ((XYDiagram)lineChart.Diagram).EnableZooming = true;

            // Hide the legend (if necessary).
            lineChart.Legend.Visible = true;

            // Add a title to the chart (if necessary).
            lineChart.Titles.Add(new ChartTitle());
            lineChart.Titles[0].Text = "Presion";

            // Add the chart to the form.
            lineChart.Dock = DockStyle.Fill;
            this.Controls.Add(lineChart);
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}