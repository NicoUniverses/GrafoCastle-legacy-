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
    public partial class EstadisticasTramosDonutForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public ArrayList puntos;
        public Boolean fisico; // es para poder reutilizar el form tanto para tramos fisicos como aereos
        public Boolean percent = true; // switch entre mostrar los graficos por valores o por porcentaje
        public String tipoGrafico;


        public EstadisticasTramosDonutForm()
        {
            InitializeComponent();
            lenguajes();
        }

        private void EstadisticasForm_Load(object sender, EventArgs e)
        {

            Estadistica estadistica = new Estadistica(this.puntos);
            estadistica.TramosFisicoAereo();
            estadistica.avanceVelocidadTramo();
                        
            
            int i = 1;
            // Create a doughnut series.
            Series series1 = new Series("Grafico Tramos", ViewType.Doughnut3D);

           
            
            switch(this.tipoGrafico)
            {
            case "tramosFisicos":
                  foreach (Tramo tramo in estadistica.tramosFisicosAereos)
                  {
                      series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.tiempoFisico));
                      i++;
                  }
          
            break;
            case "tramosAereos":
                foreach (Tramo tramo in estadistica.tramosFisicosAereos)
                {
                    series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.tiempoAereo));
                    i++;
                }
          
            break;
            case "tramosAvance":
            foreach (Tramo tramo in estadistica.tramosAvance)
                {
                    series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.avance));
                    i++;
                }
            break;
            case "tramosVelocidad":
            foreach (Tramo tramo in estadistica.tramosAvance)
            {
                series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.velocidad));
                i++;
            }
            break; 
                default:
         
            break;
            }
            
          
              this.dibujarGrafico(series1);
            
        }

        private void dibujarGrafico(Series series1)
        {

            // Create an empty chart.
            ChartControl DoughnutChart3D = new ChartControl();



            // Add the series to the chart.
            DoughnutChart3D.Series.Add(series1);



            // Podemos elegir si mostrar los tramos en porcentaje o en valor 
            if (this.percent)
            {
                series1.PointOptions.ValueNumericOptions.Format = NumericFormat.Percent;
            }

            series1.PointOptions.ValueNumericOptions.Precision = 2;
            series1.PointOptions.PointView = DevExpress.XtraCharts.PointView.ArgumentAndValues;

            //series1.Label.ResolveOverlappingMode = DevExpress.XtraCharts.ResolveOverlappingMode.None;


            // Adjust the view-type-specific options of the series.
            ((Doughnut3DSeriesView)series1.View).HoleRadiusPercent = 30;
            ((Doughnut3DSeriesView)series1.View).ExplodedPoints.Add(series1.Points[0]);

            // Access the diagram's options.
            ((SimpleDiagram3D)DoughnutChart3D.Diagram).RotationType = RotationType.UseAngles;
            ((SimpleDiagram3D)DoughnutChart3D.Diagram).RotationAngleX = -35;

            // Add a title to the chart and hide the legend.
            ChartTitle chartTitle1 = new ChartTitle();
            //chartTitle1.Text = "Grafico unidades escritura físicos";
            DoughnutChart3D.Titles.Add(chartTitle1);
            DoughnutChart3D.Legend.Visible = true;



            // Add the chart to the form.
            DoughnutChart3D.Dock = DockStyle.Fill;

            this.Controls.Add(DoughnutChart3D);
        
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}