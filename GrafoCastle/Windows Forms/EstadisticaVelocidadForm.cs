using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using System.Collections;
using GrafoCastle.Class;
using DevExpress.XtraCharts;

namespace GrafoCastle.Windows_Forms
{
    public partial class EstadisticaVelocidadForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public ArrayList puntos;

        public Boolean percent = true;

        public EstadisticaVelocidadForm()
        {
            InitializeComponent();
            lenguajes();
        }

        private void EstadisticaVelocidadForm_Load(object sender, EventArgs e)
        {
            Estadistica estadistica = new Estadistica(this.puntos);
            estadistica.avanceVelocidadTramo();




            // Create an empty chart.
            ChartControl DoughnutChart3D = new ChartControl();
                               
            int i = 1;
            // Create a doughnut series.
            Series series1 = new Series("Grafico Tramos", ViewType.Doughnut3D);

            // En caso de que sea tramos fisicos o aereos. Solo cambia el tramo.tiempoFisico / aereo
            


                foreach (Tramo tramo in estadistica.tramosAvance)
                {
                    series1.Points.Add(new SeriesPoint("Unidad" + i, tramo.avance));
                    i++;
                }
                  
             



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