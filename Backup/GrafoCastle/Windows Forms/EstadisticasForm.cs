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

namespace GrafoCastle.Windows_Forms
{
    public partial class EstadisticasForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public ArrayList puntos;

        public EstadisticasForm()
        {
            InitializeComponent();
            lenguaje();
        }

        private void tramosAereosBto_Click(object sender, EventArgs e)
        {
            EstadisticasTramosDonutForm estadisticasTramosDonutForm = new EstadisticasTramosDonutForm();
            estadisticasTramosDonutForm.puntos = this.puntos;
            estadisticasTramosDonutForm.tipoGrafico = "tramosAereos";
            estadisticasTramosDonutForm.Show();
        }

        private void tramosFisicosBto_Click(object sender, EventArgs e)
        {
            EstadisticasTramosDonutForm estadisticasTramosDonutForm = new EstadisticasTramosDonutForm();
            estadisticasTramosDonutForm.puntos = this.puntos;
            estadisticasTramosDonutForm.tipoGrafico = "tramosFisicos";
            estadisticasTramosDonutForm.Show();

        }

        private void tramosAereosValueBto_Click(object sender, EventArgs e)
        {

            EstadisticaBarForm estadisticasBarForm = new EstadisticaBarForm();
            estadisticasBarForm.puntos = this.puntos;
            estadisticasBarForm.tipoGrafico = "tramosAereos"; // porque tiene que ser fisico
            
            estadisticasBarForm.Show();

        }

        private void tramosFisicosValuesBto_Click(object sender, EventArgs e)
        {
            EstadisticaBarForm estadisticasBarForm = new EstadisticaBarForm();
            estadisticasBarForm.puntos = this.puntos;
            estadisticasBarForm.tipoGrafico = "tramosFisicos";
            
            estadisticasBarForm.Show();

        }

        private void tramosFisicosVsAereosBto_Click(object sender, EventArgs e)
        {
            EstadisticasTramosFisicoVsAereo estadisticasTramosFisicoVsAereo = new EstadisticasTramosFisicoVsAereo();
            estadisticasTramosFisicoVsAereo.puntos = this.puntos;
            estadisticasTramosFisicoVsAereo.Show();

        }
        // es avance:
        private void tramosVelocidad_Click(object sender, EventArgs e)
        {
            EstadisticasTramosDonutForm estadisticasTramosDonutForm = new EstadisticasTramosDonutForm();
            estadisticasTramosDonutForm.puntos = this.puntos;
            estadisticasTramosDonutForm.percent = true;
            estadisticasTramosDonutForm.tipoGrafico = "tramosAvance";
            estadisticasTramosDonutForm.Show();
        }

        private void tramosVelocidad_Click_1(object sender, EventArgs e)
        {
            EstadisticasTramosDonutForm estadisticasTramosDonutForm = new EstadisticasTramosDonutForm();
            estadisticasTramosDonutForm.puntos = this.puntos;
            estadisticasTramosDonutForm.percent = true;
            estadisticasTramosDonutForm.tipoGrafico = "tramosVelocidad";
            estadisticasTramosDonutForm.Show();


        }

        private void presionTramosBto_Click(object sender, EventArgs e)
        {
            EstadisticaBarForm estadisticaLineForm = new EstadisticaBarForm();
            estadisticaLineForm.puntos = this.puntos;
            estadisticaLineForm.tipoGrafico = "presionPromedioMaxima";
            estadisticaLineForm.Show();
        }

        private void tramosVelocidadValor_Click(object sender, EventArgs e)
        {
            EstadisticaBarForm estadisticasBarForm = new EstadisticaBarForm();
            estadisticasBarForm.puntos = this.puntos;
           
            estadisticasBarForm.tipoGrafico = "tramosVelocidad";
            estadisticasBarForm.Show();

        }

        private void tramosAvanceValor_Click(object sender, EventArgs e)
        {
            EstadisticaBarForm estadisticasBarForm = new EstadisticaBarForm();
            estadisticasBarForm.puntos = this.puntos;

            estadisticasBarForm.tipoGrafico = "tramosAvance";
            estadisticasBarForm.Show();

        }

        private void ribbon_Click(object sender, EventArgs e)
        {
            //abrimos el sitio oficial de grafocastle
            Presentacion.openGrafocastleSite(((MouseEventArgs)e).X, ((MouseEventArgs)e).Y);
        }
    }
}