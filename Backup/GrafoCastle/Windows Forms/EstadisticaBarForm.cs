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
    public partial class EstadisticaBarForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public ArrayList puntos;
        public String tipoGrafico;

        public EstadisticaBarForm()
        {
            InitializeComponent();
            lenguajes();
        }

        private void EstadisticaLineForm_Load(object sender, EventArgs e)
        {
            Estadistica estadistica = new Estadistica(this.puntos);
            estadistica.TramosFisicoAereo();
            estadistica.avanceVelocidadTramo();


            // Add a bar series to it.
            Series series1 = new Series("Serie 1", ViewType.Bar);
            Series series2 = new Series("Serie 2", ViewType.Bar);

           
            
            int i = 1;


            switch (this.tipoGrafico)
            {
                case "presionPromedioMaxima":
                    foreach (Tramo tramo in estadistica.tramosFisicosAereos)
                    {
                        series1.Points.Add(new SeriesPoint(i, tramo.presionPromedio));
                        series2.Points.Add(new SeriesPoint(i, tramo.presionMaxima));

                        i++;
                   }
                   
                    series1.Name = "Presióm Promedio (niv)";
                    series2.Name = "Presión Máxima (niv)";

                    this.dibujarGrafico(series1, series2);
                    break;

                case "tramosFisicos":
                    foreach (Tramo tramo in estadistica.tramosFisicosAereos)
                    {
                        series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.tiempoFisico));
                        i++;
                    }
                    series1.Name = "Tiempo Físico (seg)";
                    this.dibujarGrafico(series1);

                    break;

                case "tramosAereos":
                    foreach (Tramo tramo in estadistica.tramosFisicosAereos)
                    {
                        series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.tiempoAereo));
                        i++;
                    }
                    series1.Name = "Tiempo Aéreos (seg)";
                    series1.View.Color = Color.DeepSkyBlue;
                    this.dibujarGrafico(series1);

                    break;
                case "tramosAvance":
                    foreach (Tramo tramo in estadistica.tramosAvance)
                    {
                        series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.avance));
                        i++;
                    }
                    series1.Name = "Puntos (p)";
                    this.dibujarGrafico(series1);

                    break;

                case "tramosVelocidad":
                    foreach (Tramo tramo in estadistica.tramosAvance)
                    {
                        series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.velocidad));
                        i++;
                    }
                    series1.Name = "Puntos por Segundo (p/seg)";
                    this.dibujarGrafico(series1);

                    break;
                        
            }

        }

        /// <summary>
        /// para una unica serie
        /// </summary>
        /// <param name="series1"></param>
        private void dibujarGrafico(Series series1)
        {
            // Create an empty chart.
            ChartControl sideBySideBarChart = new ChartControl();


            // Add the series to the chart.
            sideBySideBarChart.Series.Add(series1);
             

            // Hide the legend (if necessary).
            sideBySideBarChart.Legend.Visible = true;

            // Rotate the diagram (if necessary).
            //((XYDiagram)sideBySideBarChart.Diagram).Rotated = true;

            // Add a title to the chart (if necessary).
            ChartTitle chartTitle1 = new ChartTitle();
            chartTitle1.Text = "Side-by-Side Bar Chart";
            sideBySideBarChart.Titles.Add(chartTitle1);

            // Add the chart to the form.
            sideBySideBarChart.Dock = DockStyle.Fill;
            this.Controls.Add(sideBySideBarChart);
        
        }

        /// <summary>
        /// para dos series
        /// </summary>
        /// <param name="series1"></param>
        /// <param name="series2"></param>
        private void  dibujarGrafico(Series series1,Series series2)
        {
            // Create an empty chart.
            ChartControl sideBySideBarChart = new ChartControl();


            // Add the series to the chart.
            sideBySideBarChart.Series.Add(series1);
            sideBySideBarChart.Series.Add(series2);

            // Hide the legend (if necessary).
            sideBySideBarChart.Legend.Visible = true;

            // Rotate the diagram (if necessary).
            //((XYDiagram)sideBySideBarChart.Diagram).Rotated = true;

            // Add a title to the chart (if necessary).
            ChartTitle chartTitle1 = new ChartTitle();
            chartTitle1.Text = "Side-by-Side Bar Chart";
            sideBySideBarChart.Titles.Add(chartTitle1);

            // Add the chart to the form.
            sideBySideBarChart.Dock = DockStyle.Fill;
            this.Controls.Add(sideBySideBarChart);

        
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}